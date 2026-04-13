using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniPazar.Data;

namespace MiniPazar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KatalogController : ControllerBase
    {
        private readonly AppDbContext _db;

        public KatalogController(AppDbContext db)
        {
            _db = db;
        }

        // Tüm onaylı ürünleri listele (kategori ve arama filtresi ile)
        [HttpGet]
        public async Task<IActionResult> Listele(string? arama, int? kategoriId)
        {
            var urunler = _db.Urunler
                .Where(u => u.Durum == "Onaylı")
                .AsQueryable();

            if (!string.IsNullOrEmpty(arama))
                urunler = urunler.Where(u => u.Ad.Contains(arama));

            if (kategoriId.HasValue)
                urunler = urunler.Where(u => u.KategoriId == kategoriId);

            var sonuc = await urunler
                .Select(u => new
                {
                    u.Id,
                    u.Ad,
                    u.Fiyat,
                    u.Stok,
                    Kategori = u.Kategori.Ad
                })
                .ToListAsync();

            return Ok(sonuc);
        }

        // Ürün detayı
        [HttpGet("{id}")]
        public async Task<IActionResult> Detay(int id)
        {
            var urun = await _db.Urunler
                .Where(u => u.Id == id && u.Durum == "Onaylı")
                .Select(u => new
                {
                    u.Id,
                    u.Ad,
                    u.Aciklama,
                    u.Fiyat,
                    u.Stok,
                    u.SKU,
                    Kategori = u.Kategori.Ad,
                    Satici = u.Satici.Ad
                })
                .FirstOrDefaultAsync();

            if (urun == null)
                return NotFound("Ürün bulunamadı.");

            return Ok(urun);
        }
    }
}