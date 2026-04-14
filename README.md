# MiniPazar API

Bootcamp bitirme projesi. ASP.NET Core Web API ile 
geliştirilmiş basit bir e-ticaret backend'i.

## Kullanılan Teknolojiler
- ASP.NET Core 8 Web API
- SQL Server LocalDB
- Entity Framework Core 8
- JWT Authentication
- BCrypt şifreleme
- Swagger UI

## Kurulum

1. Projeyi klonla veya zip olarak indir
2. Visual Studio'da aç
3. appsettings.json içinde bağlantı dizesini kontrol et
4. Paket Yöneticisi Konsolunda çalıştır:
   Update-Database
5. F5 ile başlat, Swagger otomatik açılır

## Admin Kullanıcısı

Veritabanına manuel ekle:
- Eposta: admin@minipazar.com
- Şifre: password (BCrypt hash)
- Rol: Admin
- OnayliMi: true

## Test Sırası

1. Satıcı kaydı yap
2. Müşteri kaydı yap  
3. Admin ile giriş yap, satıcıyı onayla
4. Satıcı ile giriş yap, ürün ekle
5. Admin ile ürünü onayla
6. Müşteri ile giriş yap, sepete ekle, satın al

## Örnek İstekler

### Kayıt
POST /api/auth/kayit
{
  "ad": "Ahmet",
  "eposta": "ahmet@test.com",
  "sifre": "Sifre123!",
  "rol": "Musteri"
}

### Giriş
POST /api/auth/giris
{
  "eposta": "ahmet@test.com",
  "sifre": "Sifre123!"
}
Yanıt: { "token": "eyJhbG..." }

### Ürün Listele
GET /api/katalog
Yanıt:
[
  {
    "id": 1,
    "ad": "iPhone 15",
    "fiyat": 45000,
    "stok": 10,
    "kategori": "Elektronik"
  }
]

### Checkout
POST /api/checkout
Header: Authorization: Bearer {token}
Yanıt:
{
  "sonuc": "Başarılı",
  "mesaj": "Siparişiniz oluşturuldu.",
  "siparisId": 1
}

## Notlar
- Ödeme sistemi sahtedir, rastgele başarılı/başarısız döner
- Satıcılar admin onayı olmadan ürün satamaz
- Stok yetersizse satın alma reddedilir
