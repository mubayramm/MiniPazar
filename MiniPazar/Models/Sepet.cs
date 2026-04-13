namespace MiniPazar.Models
{
    public class Sepet
    {
        public int Id { get; set; }

        public int MusteriId { get; set; }
        public Kullanici Musteri { get; set; } = null!;

        public int UrunId { get; set; }
        public Urun Urun { get; set; } = null!;

        public int Adet { get; set; }

    }
}
