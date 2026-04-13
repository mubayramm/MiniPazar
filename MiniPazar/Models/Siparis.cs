namespace MiniPazar.Models
{
    public class Siparis
    {
        public int Id { get; set; }
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        // Durum: "Beklemede", "Onaylandi", "Iptal"
        public string Durum { get; set; } = "Beklemede";

        public int MusteriId { get; set; }
        public Kullanici Musteri { get; set; } = null!;

        public List<SiparisKalemi> Kalemler { get; set; } = new();
    }
}
