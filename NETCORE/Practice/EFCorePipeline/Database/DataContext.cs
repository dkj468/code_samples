using EFCorePipeline.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCorePipeline.Database
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            SavingChanges += DataContext_SavingChanges;
            SavedChanges += DataContext_SavedChanges;
            SaveChangesFailed += DataContext_SaveChangesFailed;
            ChangeTracker.StateChanged += ChangeTracker_StateChanged;
            ChangeTracker.StateChanging += ChangeTracker_StateChanging;
        }

        private void ChangeTracker_StateChanging(object sender, Microsoft.EntityFrameworkCore.ChangeTracking.EntityStateChangingEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void ChangeTracker_StateChanged(object sender, Microsoft.EntityFrameworkCore.ChangeTracking.EntityStateChangedEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void DataContext_SaveChangesFailed(object sender, SaveChangesFailedEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void DataContext_SavedChanges(object sender, SavedChangesEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void DataContext_SavingChanges(object sender, SavingChangesEventArgs e)
        {
            throw new NotImplementedException();
            
        }

        public override int SaveChanges()
        {
            var result = base.SaveChanges();
            return result;
        }

        public DbSet<Product> Products { get; set; }
    }

}
