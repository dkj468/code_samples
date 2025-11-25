using ComputedProperty.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ComputedProperty.Data
{
    public class DataContext: DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        public DbSet<Person> Person { get; set; }
        public DbSet<Marks> Marks { get; set; }

        //public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        //{
        //    foreach (var entityEntry in ChangeTracker.Entries())
        //    {
        //        entityEntry.Property(
        //        // Any entity that has been modified should have its modified date time updated.
        //        if (entityEntry.State == EntityState.Modified || entityEntry.State == EntityState.Added)
        //        {
        //            entityEntry.Entity.SetModifiedDateTime(DateTime.Now);
        //        }
        //    }
        //    int baseResult;
        //    try
        //    {
        //        baseResult = await base.SaveChangesAsync(cancellationToken);
        //    }
        //    catch (DbUpdateConcurrencyException ex)
        //    {
        //        throw new EfCoreConcurrencyException(ex);
        //    }
        //    await _domainEventDispatcher.DispatchAsync(this);
        //    return baseResult;
        //}

    }
}
