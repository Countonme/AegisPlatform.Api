using System.Reflection.Emit;
using AegisPlatform.Domain.Authorization;
using Microsoft.EntityFrameworkCore;
namespace AegisPlatform.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<SysRole> SysRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SysRole>().ToTable("sys_role");
            modelBuilder.Entity<SysRole>().HasKey(x => x.id);
        }


    }
}
