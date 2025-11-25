using System;
using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Persistence
{
    public class DataContext : IdentityDbContext<AppUser>
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        public DbSet<Activity> Activities {get; set;}
        public DbSet<ActivityAteendee> ActivityAteendees {get; set;}
        public DbSet<Photo> photos {get; set;}
        public DbSet<Comment> comment {get; set;}
        public DbSet<UserFollowing> UserFollowings { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            
            builder.Entity<ActivityAteendee>(x => x.HasKey(aa => new {aa.AppUserId, aa.ActivityId}));
            
            builder.Entity<ActivityAteendee>()
                .HasOne(x => x.AppUser)
                .WithMany(y => y.Activities)
                .HasForeignKey(x => x.AppUserId);

            builder.Entity<ActivityAteendee>()
                .HasOne(x => x.Activity)
                .WithMany(y => y.Attendee)
                .HasForeignKey(x => x.ActivityId);

            // configure comments to be deleted when activity is deleted
            builder.Entity<Comment>()
                .HasOne(c => c.Activity)
                .WithMany(a => a.Comments)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UserFollowing>(b => {
                b.HasKey(x => new {x.ObserverId, x.TargetId});

                b.HasOne(o => o.Observer)
                 .WithMany(t => t.Following)
                 .HasForeignKey(t => t.ObserverId);

                b.HasOne(t => t.Target)
                 .WithMany(o => o.Followers)
                 .HasForeignKey(f => f.TargetId);  
            });
        }


    }
}