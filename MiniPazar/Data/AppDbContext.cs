using Microsoft.EntityFrameworkCore;
using MiniPazar.Models;

namespace MiniPazar.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Sepet> Sepetler { get; set; }
        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisKalemi> SiparisKalemleri { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // satıcı ürün eklerken satıcının idsina bakıp unique sayeinde aynı sku'ya izin yok 
            modelBuilder.Entity<Urun>()
                .HasIndex(u => new { u.SaticiId, u.SKU })
                .IsUnique();

            
            modelBuilder.Entity<Urun>()
                .Property(u => u.Fiyat)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<SiparisKalemi>()
                .Property(s => s.BirimFiyat)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<SiparisKalemi>()
                .Property(s => s.Toplam)
                .HasColumnType("decimal(18,2)");

            // Zincirleme silme olmasın diye restrict kullandıkki bağlı olanlarda silinmesin.
            modelBuilder.Entity<Sepet>()
                .HasOne(s => s.Urun)
                .WithMany()
                .HasForeignKey(s => s.UrunId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SiparisKalemi>()
                .HasOne(s => s.Urun)
                .WithMany()
                .HasForeignKey(s => s.UrunId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Siparis>()
                .HasOne(s => s.Musteri)
                .WithMany()
                .HasForeignKey(s => s.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}