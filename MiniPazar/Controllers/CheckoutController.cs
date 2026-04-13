using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniPazar.Data;
using MiniPazar.Models;
using System.Security.Claims;

namespace MiniPazar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Musteri")]
    public class CheckoutController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CheckoutController(AppDbContext db)
        {
            _db = db;
        }

        private int MusteriId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpPost]
        public async Task<IActionResult> SatinAl()
        {
            // sepeti getir
            var sepet = await _db.Sepetler
                .Include(s => s.Urun)
                .Where(s => s.MusteriId == MusteriId())
                .ToListAsync();

            if (!sepet.Any())
                return BadRequest("Sepetiniz boş.");

            // stokta varmı yokmu kontrol et
            foreach (var kalem in sepet)
            {
                if (kalem.Urun.Stok < kalem.Adet)
                    return BadRequest($"{kalem.Urun.Ad} için yeterli stok yok.");
            }

            // 0-1 ile ödeme kontrolü
            var odemeBasarili = new Random().Next(0, 2) == 1;

            if (!odemeBasarili)
            {
                return Ok(new
                {
                    sonuc = "Başarısız",
                    mesaj = "Ödeme başarısız. Sipariş oluşturulmadı."
                });
            }

            // sipariş oluştur
            var siparis = new Siparis
            {
                MusteriId = MusteriId(),
                Durum = "Onaylandi",
                OlusturulmaTarihi = DateTime.Now
            };

            _db.Siparisler.Add(siparis);
            await _db.SaveChangesAsync();

            // sipariş kalemlerini oluştur ve stok düş
            foreach (var kalem in sepet)
            {
                _db.SiparisKalemleri.Add(new SiparisKalemi
                {
                    SiparisId = siparis.Id,
                    UrunId = kalem.UrunId,
                    Adet = kalem.Adet,
                    BirimFiyat = kalem.Urun.Fiyat,
                    Toplam = kalem.Urun.Fiyat * kalem.Adet
                });

                // stoktan düşelim
                kalem.Urun.Stok -= kalem.Adet;
            }

            // sepettekileri sil
            _db.Sepetler.RemoveRange(sepet);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                sonuc = "Başarılı",
                mesaj = "Siparişiniz oluşturuldu.",
                siparisId = siparis.Id
            });
        }
    }
}