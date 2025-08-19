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
    }
}
