using Microsoft.EntityFrameworkCore;
using PlatformService.Model;

namespace PlatformService.Data
{
    public class PlatformRepo : IPlatformRepo
    {
        private readonly AppDataContext _context;

        public PlatformRepo(AppDataContext context)
        {
            _context = context;
        }
        public async Task CreatePlatform(Platform thisPlatform)
        {
            _context.Platforms.Add(thisPlatform);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Platform>> GetAllPlatforms()
        {
            return await _context.Platforms.ToListAsync();
        }

        public async Task<Platform> GetPlatformById(Guid Id)
        {
            return await _context.Platforms.FindAsync(Id);
        }

        public async Task DeletePlatform(Platform thisPlatform)
        {
            _context.Platforms.Remove(thisPlatform);
            await _context.SaveChangesAsync();
        }

        public async Task<Platform> UpdatePlatform(Guid Id, Platform thisPlatform)
        {
            // get the platform based on ID
            var platform = await _context.Platforms.FindAsync(Id);
            if (platform == null)
            {
                return null;
            }

            platform.Name = (thisPlatform.Name == null) ? platform.Name : thisPlatform.Name;
            platform.Publisher = (thisPlatform.Publisher == null) ? platform.Publisher : thisPlatform.Publisher;
            platform.Cost = (thisPlatform.Cost != platform.Cost) ? thisPlatform.Cost : platform.Cost;
            await _context.SaveChangesAsync();
            return platform;
        }
    }
}
