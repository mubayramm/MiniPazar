using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniPazar.Data;
using MiniPazar.Models;

namespace MiniPazar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        // kategori ekle
        [HttpPost("kategoriler")]
        public async Task<IActionResult> KategoriEkle([FromBody] KategoriEkleDto dto)
        {
            _db.Kategoriler.Add(new Kategori
            {
                Ad = dto.Ad,
                AktifMi = true
            });

            await _db.SaveChangesAsync();
            return Ok("Kategori eklendi.");
        }

        // kategori sil
        [HttpDelete("kategoriler/{id}")]
        public async Task<IActionResult> KategoriSil(int id)
        {
            var kategori = await _db.Kategoriler.FindAsync(id);

            if (kategori == null)
                return NotFound("Kategori bulunamadı.");

            kategori.AktifMi = false;
            await _db.SaveChangesAsync();
            return Ok("Kategori silindi.");
        }

        // satıcıları listele
        [HttpGet("satircilar")]
        public async Task<IActionResult> Saticilar()
        {
            var saticilar = await _db.Kullanicilar
                .Where(k => k.Rol == "Satici")
                .Select(k => new
                {
                    k.Id,
                    k.Ad,
                    k.Eposta,
                    k.OnayliMi
                })
                .ToListAsync();

            return Ok(saticilar);
        }

        // satıcı onayla veya reddet
        [HttpPatch("saticilar/{id}")]
        public async Task<IActionResult> SaticiOnayla(int id, [FromBody] OnayDto dto)
        {
            var satici = await _db.Kullanicilar
                .FirstOrDefaultAsync(k => k.Id == id && k.Rol == "Satici");

            if (satici == null)
                return NotFound("Satıcı bulunamadı.");

            satici.OnayliMi = dto.Onayla;
            await _db.SaveChangesAsync();
            return Ok(dto.Onayla ? "Satıcı onaylandı." : "Satıcı reddedildi.");
        }

        // Onay bekleyen ürünleri listele
        [HttpGet("urunler")]
        public async Task<IActionResult> OnayBekleyenUrunler()
        {
            var urunler = await _db.Urunler
                .Where(u => u.Durum == "Taslak")
                .Select(u => new
                {
                    u.Id,
                    u.Ad,
                    u.SKU,
                    u.Fiyat,
                    u.Stok,
                    Satici = u.Satici.Ad,
                    Kategori = u.Kategori.Ad
                })
                .ToListAsync();

            return Ok(urunler);
        }

        // ürünün sadece durumunu değiştiremek istediğimiz için put yerine patch kullandık.
        [HttpPatch("urunler/{id}")]
        public async Task<IActionResult> UrunOnayla(int id, [FromBody] OnayDto dto)
        {
            var urun = await _db.Urunler.FindAsync(id);

            if (urun == null)
                return NotFound("Ürün bulunamadı.");

            urun.Durum = dto.Onayla ? "Onaylı" : "Reddedildi";
            await _db.SaveChangesAsync();// veritabanına yazmak için kullandık.
            return Ok(dto.Onayla ? "Ürün onaylandı." : "Ürün reddedildi.");
        }
    }

    public class KategoriEkleDto
    {
        public string Ad { get; set; } = string.Empty;
    }

    public class OnayDto
    {
        public bool Onayla { get; set; }
    }
}