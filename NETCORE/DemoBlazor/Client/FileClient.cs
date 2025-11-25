using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.StaticFiles;

namespace DemoBlazor.Client
{
    public class FileClient : IFileClient
    {
        private const int MAX_FILE_SIZE = 20 * 1024 * 1024; // raise as needed
        private readonly IWebHostEnvironment _env;
        public FileClient(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void DeleteFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return;

            var filePath = Path.Combine(_env.WebRootPath, fileName.TrimStart('/', '\\'));
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    Console.WriteLine($"File deleted successfully - {fileName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting file from server - {fileName}, Errror : {ex.Message}");
            }
        }

        public async Task<string> UploadFile(IBrowserFile file)
        {
            if (file is null) return string.Empty;

            // Quick size check
            if (file.Size > MAX_FILE_SIZE)
            {
                Console.WriteLine($"Upload rejected: file too large - {file.Name} ({file.Size} bytes)");
                return string.Empty;
            }

            var uploadDirPath = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadDirPath);

            // Sanitize name and make it unique to avoid collisions
            var safeName = Path.GetFileName(file.Name) ?? "upload";
            var uniqueName = $"{Guid.NewGuid():N}_{safeName}";
            var filePath = Path.Combine(uploadDirPath, uniqueName);

            try
            {
                await using var stream = file.OpenReadStream(MAX_FILE_SIZE);
                await using var fileStream = File.Create(filePath);
                await stream.CopyToAsync(fileStream);

                // Return public URL (leading slash) only if saved successfully
                return $"/uploads/{uniqueName}";
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error uploading file to server ({file.Name}): {e.Message}");
                return string.Empty;
            }
        }
    }
}
