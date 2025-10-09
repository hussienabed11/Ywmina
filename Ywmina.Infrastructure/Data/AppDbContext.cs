using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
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
        public virtual DbSet<Company> Companies { get; set; }
        public virtual DbSet<CompanyRequest> CompanyRequests { get; set; }
        public virtual DbSet<CompanyAgent> CompanyAgents { get; set; }
        public virtual DbSet<Shift> Shifts { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<AgentProfile>()
                .HasOne(ap => ap.AppUser)
                .WithOne(u => u.AgentProfile)
                .HasForeignKey<AgentProfile>(ap => ap.UserId);

            builder.Entity<Company>()
                 .HasOne(ap => ap.AppUser)
                 .WithOne(u => u.Company)
                 .HasForeignKey<Company>(ap => ap.UserId);

            builder.Entity<AgentProfile>()
                   .HasOne(a => a.Company)
                   .WithMany(c => c.Agents)
                   .HasForeignKey(a => a.CompanyId)
                   .OnDelete(DeleteBehavior.Restrict);



            builder.Entity<CompanyAgent>()
        .HasKey(ca => new { ca.CompanyId, ca.AgentId });

            builder.Entity<CompanyAgent>()
                .HasOne(ca => ca.Company)
                .WithMany(c => c.CompanyAgents)
                .HasForeignKey(ca => ca.CompanyId)
                .OnDelete(DeleteBehavior.NoAction);  

            builder.Entity<CompanyAgent>()
                .HasOne(ca => ca.Agent)
                .WithMany(a => a.CompanyAgents)
                .HasForeignKey(ca => ca.AgentId)
                .OnDelete(DeleteBehavior.NoAction); 
        }

    }
}