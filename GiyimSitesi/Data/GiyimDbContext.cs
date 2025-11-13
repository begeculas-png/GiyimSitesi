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
    }
}
