using ChurchApp.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChurchApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<ApplicationMessage> ApplicationMessages { get; set; }

        public DbSet<MemberProfile> MemberProfiles { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<OfferingCategory> ContributionCategories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<MemberProfile>()
                .OwnsOne(m => m.personalDetails, builder => { builder.ToJson(); });

            builder.Entity<MemberProfile>()
                .OwnsOne(m => m.contactInfo, builder => { builder.ToJson(); });

            builder.Entity<MemberProfile>()
                .OwnsOne(m => m.emergencyContactInfo, builder => { builder.ToJson(); });

            builder.Entity<MemberProfile>()
                .OwnsOne(m => m.churchBackground, builder => { builder.ToJson(); });

            builder.Entity<MemberProfile>()
                .OwnsOne(m => m.departmentInfo, builder => { builder.ToJson(); });

            builder.Entity<MemberProfile>()
                .OwnsOne(m => m.baptismInfo, builder => { builder.ToJson(); });

            // Map the Member relationship
            builder.Entity<ApplicationMessage>()
                .HasOne(m => m.User)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade); // If the member is deleted, delete their messages

            // Map the Admin relationship
            builder.Entity<ApplicationMessage>()
                .HasOne(m => m.Admin)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.AdminId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent admins from being deleted if they have sent messages
        }
    }
}
