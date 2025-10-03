using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GiftofTheGiversApp.Models;

namespace GiftofTheGiversApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Identity tables in "app" schema
            builder.Entity<ApplicationUser>().ToTable("Users", "app");
            builder.Entity<IdentityRole>().ToTable("Roles", "app");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles", "app");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims", "app");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins", "app");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims", "app");
            builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens", "app");

            // Custom entities
            builder.Entity<Donation>().ToTable("Donations", "app");
            builder.Entity<Incident>().ToTable("Incidents", "app");
            builder.Entity<Volunteer>().ToTable("Volunteers", "app");
        }

        // DbSets
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
    }
}
