namespace MiniPazar.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string SifreHash { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;

        // Admin'in satıcıyı onayladımı onaylamadımı tutar
        public bool OnayliMi { get; set; } = false;
    }
}
