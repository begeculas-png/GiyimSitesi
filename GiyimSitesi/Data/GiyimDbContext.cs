using GiyimSitesi.Models;
using Microsoft.EntityFrameworkCore;

namespace GiyimSitesi.Data
{
    public class GiyimDbContext : DbContext
    {
        public GiyimDbContext(DbContextOptions<GiyimDbContext> options): base(options) 
        {

        }
        public DbSet<Kullanicilar> Kullanicilars { get; set; }
        public DbSet<Kategoriler> Kategorilers { get; set; }
        public DbSet<Urunler>? Urunlers { get; set; }
        public DbSet<UrunYildiz>? UrunYildizs { get; set; }
        public DbSet<Comments>? Commentss { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kategoriler>()
                .HasMany(k => k.Urunlers)
                .WithOne(u => u.Kategoriler)
                .HasForeignKey(u => u.KategoriId);

            modelBuilder.Entity<Urunler>()
                .HasMany(u => u.Comments)
                .WithOne(c => c.urunler)
                .HasForeignKey(c => c.UrunId);

        }
    }
}
