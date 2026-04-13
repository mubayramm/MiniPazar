using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniPazar.Data;
using MiniPazar.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniPazar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        // kayıt işlemi 
        [HttpPost("kayit")]
        public async Task<IActionResult> Kayit([FromBody] KayitDto dto)
        {
            // aynı mail varmı kontrol edelim
            if (await _db.Kullanicilar.AnyAsync(k => k.Eposta == dto.Eposta))
                return BadRequest("Bu e-posta zaten kayıtlı.");

            // admin eklenemez sadece satici ve müsteri kaydolabilir
            if (dto.Rol != "Satici" && dto.Rol != "Musteri")
                return BadRequest("Rol sadece 'Satici' veya 'Musteri' olabilir.");

            var kullanici = new Kullanici
            {
                Ad = dto.Ad,
                Eposta = dto.Eposta,
                SifreHash = BCrypt.Net.BCrypt.HashPassword(dto.Sifre),
                Rol = dto.Rol,
                // 
                OnayliMi = dto.Rol == "Musteri"
            };

            _db.Kullanicilar.Add(kullanici);
            await _db.SaveChangesAsync();

            return Ok("Kayıt başarılı.");
        }

        
        [HttpPost("giris")]
        public async Task<IActionResult> Giris([FromBody] GirisDto dto)
        {
            var kullanici = await _db.Kullanicilar
                .FirstOrDefaultAsync(k => k.Eposta == dto.Eposta);

            if (kullanici == null)
                return Unauthorized("E-posta veya şifre hatalı.");

            if (!BCrypt.Net.BCrypt.Verify(dto.Sifre, kullanici.SifreHash))
                return Unauthorized("E-posta veya şifre hatalı.");

            if (!kullanici.OnayliMi)
                return Unauthorized("Hesabınız henüz onaylanmamış.");

            var token = TokenUret(kullanici);
            return Ok(new { token });
        }

        // 
        private string TokenUret(Kullanici kullanici)
        {
            var jwtAyarlari = _config.GetSection("JwtAyarlari");
            var anahtar = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtAyarlari["Anahtar"]!));

            var token = new JwtSecurityToken(
                issuer: jwtAyarlari["Yayinci"],
                audience: jwtAyarlari["Hedef"],
                claims: new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
                    new Claim(ClaimTypes.Email, kullanici.Eposta),
                    new Claim(ClaimTypes.Role, kullanici.Rol)
                },
                expires: DateTime.Now.AddHours(8),
                signingCredentials: new SigningCredentials(
                    anahtar, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    
    public class KayitDto
    {
        public string Ad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }

    public class GirisDto
    {
        public string Eposta { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
    }
}