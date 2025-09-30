using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Ywmina.Infrastructure.Entites;

namespace Ywmina.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        public virtual DbSet<Subscription> Subscriptions { get; set; }
        public virtual DbSet<Contact> Contacts { get; set; }
        public virtual DbSet<AgentProfile> AgentProfiles { get; set; }
        public DbSet<Company> Companies { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<AgentProfile>()
                .HasOne(ap => ap.AppUser)
                .WithOne(u => u.AgentProfile)
                .HasForeignKey<AgentProfile>(ap => ap.UserId);


            builder.Entity<AgentProfile>()
                .HasOne(ap => ap.Company)
                .WithMany(c => c.Agents)
                .HasForeignKey(ap => ap.CompanyId)
                .OnDelete(DeleteBehavior.SetNull);
        }

    }
}
