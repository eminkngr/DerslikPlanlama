using DerslikPlanlama.Models;
using Microsoft.EntityFrameworkCore;
using DerslikPlanlama.Services;

namespace DerslikPlanlama.Data
{
    public class OkulContext : DbContext
    {
        
        public DbSet<AtanamayanDersLog> AtanamayanDersLoglari { get; set; }
        public DbSet<Donem> Donemler { get; set; }
        public DbSet<Bina> Binalar { get; set; }
        public DbSet<Derslik> Derslikler { get; set; }
        public DbSet<Ders> Dersler { get; set; }
        public DbSet<OgretimElemani> OgretimElemanlari { get; set; }
        public DbSet<DersProgrami> DersProgramlari { get; set; }

    }
}