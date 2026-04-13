namespace MiniPazar.Models
{
    public class SiparisKalemi
    {
        public int Id { get; set; }
        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal Toplam { get; set; }

        public int SiparisId { get; set; }
        public Siparis Siparis { get; set; } = null!;

        public int UrunId { get; set; }
        public Urun Urun { get; set; } = null!;
    }
}
