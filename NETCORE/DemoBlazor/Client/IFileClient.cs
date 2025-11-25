using Microsoft.AspNetCore.Components.Forms;

namespace DemoBlazor.Client
{
    public interface IFileClient
    {
        Task<string> UploadFile(IBrowserFile file);
        void DeleteFile(string fileName);
    }
}
