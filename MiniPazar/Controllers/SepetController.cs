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
    public class SepetController : ControllerBase
    {
        private readonly AppDbContext _db;

        public SepetController(AppDbContext db)
        {
            _db = db;
        }

        // Giriş yapan müşterinin id'sini token'dan al
        private int MusteriId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // Sepeti görüntüle
        [HttpGet]
        public async Task<IActionResult> Listele()
        {
            var sepet = await _db.Sepetler
                .Where(s => s.MusteriId == MusteriId())
                .Select(s => new
                {
                    s.Id,
                    Urun = s.Urun.Ad,
                    s.Urun.Fiyat,
                    s.Adet,
                    Toplam = s.Urun.Fiyat * s.Adet
                })
                .ToListAsync();

            return Ok(sepet);
        }

        // Sepete ürün ekle
        [HttpPost]
        public async Task<IActionResult> Ekle([FromBody] SepetEkleDto dto)
        {
            // Ürün onaylı ve aktif mi kontrolü 
            var urun = await _db.Urunler
                .FirstOrDefaultAsync(u => u.Id == dto.UrunId && u.Durum == "Onaylı");

            if (urun == null)
                return NotFound("Ürün bulunamadı.");

            if (urun.Stok < dto.Adet)
                return BadRequest("Yeterli stok yok.");

            // Zaten sepette var mı kontrol et
            var mevcutKalem = await _db.Sepetler
                .FirstOrDefaultAsync(s => s.MusteriId == MusteriId() && s.UrunId == dto.UrunId);

            if (mevcutKalem != null)
            {
                mevcutKalem.Adet += dto.Adet;
            }
            else
            {
                _db.Sepetler.Add(new Sepet
                {
                    MusteriId = MusteriId(),
                    UrunId = dto.UrunId,
                    Adet = dto.Adet
                });
            }

            await _db.SaveChangesAsync();
            return Ok("Ürün sepete eklendi.");
        }

        // Sepetteki ürün adedini güncelle
        [HttpPut("{id}")]
        public async Task<IActionResult> Guncelle(int id, [FromBody] SepetGuncelleDto dto)
        {
            var kalem = await _db.Sepetler
                .FirstOrDefaultAsync(s => s.Id == id && s.MusteriId == MusteriId());

            if (kalem == null)
                return NotFound("Sepet kalemi bulunamadı.");

            if (dto.Adet <= 0)
                return BadRequest("Adet 0'dan büyük olmalı.");

            kalem.Adet = dto.Adet;
            await _db.SaveChangesAsync();
            return Ok("Adet güncellendi.");
        }

        // Sepetten ürün çıkar
        [HttpDelete("{id}")]
        public async Task<IActionResult> Sil(int id)
        {
            var kalem = await _db.Sepetler
                .FirstOrDefaultAsync(s => s.Id == id && s.MusteriId == MusteriId());

            if (kalem == null)
                return NotFound("Sepet kalemi bulunamadı.");

            _db.Sepetler.Remove(kalem);
            await _db.SaveChangesAsync();
            return Ok("Ürün sepetten çıkarıldı.");
        }
    }

    public class SepetEkleDto
    {
        public int UrunId { get; set; }
        public int Adet { get; set; }
    }

    public class SepetGuncelleDto
    {
        public int Adet { get; set; }
    }
}