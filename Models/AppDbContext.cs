using Microsoft.EntityFrameworkCore;
using BT.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace BT.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<DonanimTalep> DonanimTalepleri { get; set; }
        public DbSet<BakimTalep> BakimTalepleri { get; set; }
        public DbSet<ArizaBildir> ArizaBildir { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    modelBuilder.Entity<User>().HasData(
        //        new User { Id = 1, KullaniciAdi = "admin", Sifre = "admin123", Rol = "Admin" },
        //        new User { Id = 2, KullaniciAdi = "enise", Sifre = "ugur123", Rol = "Employee" }
        //    );
        //}
    }
}




