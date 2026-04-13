namespace MiniPazar.Models
{
    public class Urun
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public int Stok { get; set; }

        // Durum taslak admin onaylarsa onaylı olacak 
        public string Durum { get; set; } = "Taslak";

       
        public int SaticiId { get; set; }
        public Kullanici Satici { get; set; } = null!;

        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; } = null!;
    }
}
