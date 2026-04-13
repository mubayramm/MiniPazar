using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniPazar.Data;
using System.Security.Claims;

namespace MiniPazar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SiparisController : ControllerBase
    {
        private readonly AppDbContext _db;

        public SiparisController(AppDbContext db)
        {
            _db = db;
        }

        private int KullaniciId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // Müşterinin kendi siparişleri
        [HttpGet("benim")]
        [Authorize(Roles = "Musteri")]
        public async Task<IActionResult> BenimSiparislerim()
        {
            var siparisler = await _db.Siparisler
                .Where(s => s.MusteriId == KullaniciId())
                .Select(s => new
                {
                    s.Id,
                    s.Durum,
                    s.OlusturulmaTarihi,
                    Kalemler = s.Kalemler.Select(k => new
                    {
                        Urun = k.Urun.Ad,
                        k.Adet,
                        k.BirimFiyat,
                        k.Toplam
                    })
                })
                .ToListAsync();

            return Ok(siparisler);
        }

        // Satıcıya gelen  siparişleri
        [HttpGet("satici")]
        [Authorize(Roles = "Satici")]
        public async Task<IActionResult> SaticiSiparislerim()
        {
            var siparisler = await _db.SiparisKalemleri
                .Where(k => k.Urun.SaticiId == KullaniciId())
                .Select(k => new
                {
                    k.SiparisId,
                    Urun = k.Urun.Ad,
                    k.Adet,
                    k.BirimFiyat,
                    k.Toplam,
                    k.Siparis.Durum,
                    k.Siparis.OlusturulmaTarihi
                })
                .ToListAsync();

            return Ok(siparisler);
        }
    }
}