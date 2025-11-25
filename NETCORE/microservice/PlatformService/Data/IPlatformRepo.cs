using PlatformService.Model;

namespace PlatformService.Data
{
    public interface IPlatformRepo
    {
        public Task<List<Platform>> GetAllPlatforms();

        public Task<Platform> GetPlatformById(Guid Id);
        public Task CreatePlatform(Platform thisPlatform);
        public Task DeletePlatform(Platform thisPlatform);

        public Task<Platform> UpdatePlatform(Guid Id, Platform thisPlatform);
    }
}
