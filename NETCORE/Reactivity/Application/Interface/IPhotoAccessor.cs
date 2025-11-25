using System.Threading.Tasks;
using Application.Photos;
using Microsoft.AspNetCore.Http;

namespace Application.Interface {

    public interface IPhotoAccessor {

        Task<PhotoUploadResult> UploadPhoto (IFormFile file);

        Task<string> DeletePhoto (string publicId);
    }
}