using FileManager.Models;
using Microsoft.AspNetCore.Components.Forms;
using System.Threading.Tasks;

namespace FileManager.Services
{
    public class FileService : IFileService
    {
        private readonly string _uploadsFolder;
        private const long MaxFileSize = 1024 * 1024 * 100; // 100 MB limit for safety

        public FileService(IWebHostEnvironment env)
        {
            _uploadsFolder = Path.Combine(env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");
            if (!Directory.Exists(_uploadsFolder)) Directory.CreateDirectory(_uploadsFolder);
        }

        public async Task<FileItem> SaveFileAsync(IBrowserFile file)
        {
            var safeName = Path.GetFileName(file.Name);
            var outPath = Path.Combine(_uploadsFolder, safeName);

            // Avoid overwriting by adding suffix if exists
            outPath = EnsureUniquePath(outPath);
            var fileInfo = new FileInfo(outPath);

            await using (var fs = File.OpenWrite(outPath))
            await using (var stream = file.OpenReadStream(MaxFileSize))
            {
                await stream.CopyToAsync(fs);
            }

            return new FileItem
            {
                Name = fileInfo.Name,
                Size = fileInfo.Length,
                ContentType = file.ContentType ?? "application/octet-stream",
                UploadedOn = fileInfo.CreationTimeUtc
            };
        }

        public Task<IEnumerable<FileItem>> GetFilesAsync()
        {
            var dir = new DirectoryInfo(_uploadsFolder);
            var files = dir.GetFiles().Select(fi => new FileItem
            {
                Name = fi.Name,
                Size = fi.Length,
                ContentType = GetContentTypeByExtension(fi.Extension),
                UploadedOn = fi.CreationTimeUtc
            }).OrderByDescending(f => f.UploadedOn)
              .AsEnumerable(); // Fix: Convert IOrderedEnumerable<FileItem> to IEnumerable<FileItem>

            return Task.FromResult(files);
        }

        public Task DeleteFileAsync(string fileName)
        {
            var safe = Path.GetFileName(fileName);
            var path = Path.Combine(_uploadsFolder, safe);
            if (File.Exists(path)) File.Delete(path);
            return Task.CompletedTask;
        }

        private string EnsureUniquePath(string path)
        {
            var dir = Path.GetDirectoryName(path) ?? string.Empty;
            var name = Path.GetFileNameWithoutExtension(path);
            var ext = Path.GetExtension(path);
            var candidate = path;
            var counter = 1;
            while (File.Exists(candidate))
            {
                candidate = Path.Combine(dir, $"{name}({counter}){ext}");
                counter++;
            }
            return candidate;
        }

        private string GetContentTypeByExtension(string extension)
        {
            if (string.IsNullOrEmpty(extension)) return "application/octet-stream";
            extension = extension.ToLowerInvariant();
            return extension switch
            {
                ".png" or ".jpg" or ".jpeg" or ".gif" => "image/*",
                ".pdf" => "application/pdf",
                ".txt" or ".log" or ".csv" => "text/plain",
                ".mp4" or ".webm" or ".ogg" => "video/*",
                _ => "application/octet-stream",
            };
        }
    }
}
