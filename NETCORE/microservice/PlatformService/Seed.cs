using Microsoft.EntityFrameworkCore;
using PlatformService.Data;
using PlatformService.Model;

namespace PlatformService
{
    public static class Seed
    {
        public async static Task SeedDatabase (AppDataContext dbContext)
        {
            if (await dbContext.Platforms.AnyAsync())
            {
                return;
            }

            var platforms = new List<Platform>
                {
                    new Platform {Id = Guid.NewGuid(), Name="Azure App Service" , Publisher="Microsoft Azure", Cost=234},
                    new Platform {Id = Guid.NewGuid(),Name="Azure DataBrick" , Publisher="Microsoft Azure", Cost=309},
                    new Platform {Id = Guid.NewGuid(),Name="Azure CLI" , Publisher="Microsoft Azure", Cost=50}

                };

            await dbContext.Platforms.AddRangeAsync(platforms);
            await dbContext.SaveChangesAsync();
        }
    }
}
