using ContentNegotiationDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace ContentNegotiationDemo.Data
{
    public class VehicleContext : DbContext
    {
        public VehicleContext(DbContextOptions<VehicleContext> options) : base(options) 
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);   
        }
        public DbSet<Vehicle> Vehicles { get; set; }
    }
}
