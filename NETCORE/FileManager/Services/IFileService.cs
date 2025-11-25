using FileManager.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace FileManager.Services
{
    public interface IFileService
    {
        Task<FileItem> SaveFileAsync(IBrowserFile file);
        Task<IEnumerable<FileItem>> GetFilesAsync();
        Task DeleteFileAsync(string fileName);
    }
}
