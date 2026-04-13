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
    [Authorize(Roles = "Satici")]
    public class SaticiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public SaticiController(AppDbContext db)
        {
            _db = db;
        }

        private int SaticiId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // satıcının ürünlerini listele
        [HttpGet("urunler")]
        public async Task<IActionResult> Urunler()
        {
            var urunler = await _db.Urunler
                .Where(u => u.SaticiId == SaticiId())
                .Select(u => new
                {
                    u.Id,
                    u.Ad,
                    u.SKU,
                    u.Fiyat,
                    u.Stok,
                    u.Durum,
                    Kategori = u.Kategori.Ad
                })
                .ToListAsync();

            return Ok(urunler);
        }

        // ürün ekle
        [HttpPost("urunler")]
        public async Task<IActionResult> UrunEkle([FromBody] UrunEkleDto dto)
        {
            // Aynı SKU var mı onu kontrol edelim. 
            var skuVar = await _db.Urunler
                .AnyAsync(u => u.SaticiId == SaticiId() && u.SKU == dto.SKU);

            if (skuVar)
                return BadRequest("Bu SKU zaten mevcut.");

            if (dto.Fiyat <= 0)
                return BadRequest("Fiyat 0'dan büyük olmalı.");

            if (dto.Stok < 0)
                return BadRequest("Stok 0'dan küçük olamaz.");

            var urun = new Urun
            {
                Ad = dto.Ad,
                Aciklama = dto.Aciklama,
                SKU = dto.SKU,
                Fiyat = dto.Fiyat,
                Stok = dto.Stok,
                KategoriId = dto.KategoriId,
                SaticiId = SaticiId(),
                Durum = "Taslak"
            };

            _db.Urunler.Add(urun);
            await _db.SaveChangesAsync();
            return Ok("Ürün eklendi, admin onayı bekleniyor.");
        }

        // üründe update güncelleme yapalım.
        [HttpPut("urunler/{id}")]
        public async Task<IActionResult> UrunGuncelle(int id, [FromBody] UrunEkleDto dto)
        {
            var urun = await _db.Urunler
                .FirstOrDefaultAsync(u => u.Id == id && u.SaticiId == SaticiId());

            if (urun == null)
                return NotFound("Ürün bulunamadı.");

            if (dto.Fiyat <= 0)
                return BadRequest("Fiyat 0'dan büyük olmalı.");

            if (dto.Stok < 0)
                return BadRequest("Stok 0'dan küçük olamaz.");

            urun.Ad = dto.Ad;
            urun.Aciklama = dto.Aciklama;
            urun.Fiyat = dto.Fiyat;
            urun.Stok = dto.Stok;
            urun.KategoriId = dto.KategoriId;

            await _db.SaveChangesAsync();
            return Ok("Ürün güncellendi.");
        }

        // Ürün silme
        [HttpDelete("urunler/{id}")]
        public async Task<IActionResult> UrunSil(int id)
        {
            var urun = await _db.Urunler
                .FirstOrDefaultAsync(u => u.Id == id && u.SaticiId == SaticiId());

            if (urun == null)
                return NotFound("Ürün bulunamadı.");

            
            urun.Durum = "Silindi";
            await _db.SaveChangesAsync();
            return Ok("Ürün silindi.");
        }

        // Fiyat ve stok güncelle
        [HttpPatch("urunler/{id}/fiyat-stok")]
        public async Task<IActionResult> FiyatStokGuncelle(int id, [FromBody] FiyatStokDto dto)
        {
            var urun = await _db.Urunler
                .FirstOrDefaultAsync(u => u.Id == id && u.SaticiId == SaticiId());

            if (urun == null)
                return NotFound("Ürün bulunamadı.");

            if (dto.Fiyat <= 0)
                return BadRequest("Fiyat 0'dan büyük olmalı.");

            if (dto.Stok < 0)
                return BadRequest("Stok 0'dan küçük olamaz.");

            urun.Fiyat = dto.Fiyat;
            urun.Stok = dto.Stok;
            await _db.SaveChangesAsync();
            return Ok("Fiyat ve stok güncellendi.");
        }
    }

    public class UrunEkleDto
    {
        public string Ad { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public int Stok { get; set; }
        public int KategoriId { get; set; }
    }

    public class FiyatStokDto
    {
        public decimal Fiyat { get; set; }
        public int Stok { get; set; }
    }
}