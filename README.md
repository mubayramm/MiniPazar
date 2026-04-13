# MiniPazar 🛒

Modern e-ticaret platformu için RESTful API. Satıcılar ve müşteriler arasında ürün alışverişini sağlayan tam özellikli bir sistem.

## ✨ Özellikler

- 🔐 **JWT Kimlik Doğrulama** - Güvenli token tabanlı giriş
- 👥 **Rol Tabanlı Erişim** - Admin, Satıcı, Müşteri rolleri
- 📦 **Ürün Yönetimi** - Satıcıların ürün eklemesi ve güncelleme
- ✅ **Onay Sistemi** - Admin ürün onayı, satıcı doğrulama
- 🛍️ **Alışveriş Sepeti** - Ürün ekleme, güncelleme, silme
- 💳 **Checkout** - Sipariş oluşturma ve ödeme
- 🔍 **Katalog** - Ürün arama ve kategori filtreleme
- 📋 **Sipariş Yönetimi** - Müşteri ve satıcı sipariş takibi

## 🛠️ Teknoloji Stack

- **Framework:** ASP.NET Core 8
- **Veritabanı:** SQL Server
- **ORM:** Entity Framework Core 8
- **Kimlik Doğrulama:** JWT Bearer
- **API Dokümantasyonu:** Swagger/OpenAPI
- **Şifreleme:** BCrypt.Net

## 📋 Sistem Gereksinimleri

- .NET 8.0 SDK
- SQL Server (veya LocalDB)
- Visual Studio 2022 / VS Code

## 🚀 Kurulum

1. **Projeyi klonlayın:**
   ```bash
   git clone https://github.com/kullaniciadi/MiniPazar.git
   cd MiniPazar
   ```

2. **Bağımlılıkları yükleyin:**
   ```bash
   dotnet restore
   ```

3. **Veritabanı migrasyonlarını çalıştırın:**
   ```bash
   dotnet ef database update
   ```

4. **Uygulamayı başlatın:**
   ```bash
   dotnet run
   ```

5. **API'ye erişin:**
   - Swagger UI: `https://localhost:7039/swagger`
   - HTTP Endpoint: `http://localhost:5004`

## 📚 API Endpoints

### Kimlik Doğrulama
- `POST /api/auth/kayit` - Kayıt ol
- `POST /api/auth/giris` - Giriş yap

### Admin
- `GET /api/admin/satircilar` - Satıcı listesi
- `PATCH /api/admin/satircilar/{id}` - Satıcı onayla
- `GET /api/admin/urunler` - Onay bekleyen ürünler
- `POST /api/admin/kategoriler` - Kategori ekle

### Katalog
- `GET /api/katalog` - Ürün listesi
- `GET /api/katalog/{id}` - Ürün detayı

### Satıcı
- `GET /api/satici/urunler` - Satıcının ürünleri
- `POST /api/satici/urunler` - Ürün ekle
- `PUT /api/satici/urunler/{id}` - Ürün güncelle

### Müşteri
- `GET /api/sepet` - Sepeti görüntüle
- `POST /api/sepet` - Sepete ürün ekle
- `DELETE /api/sepet/{id}` - Sepetten sil
- `POST /api/checkout` - Sipariş oluştur
- `GET /api/siparis/benim` - Siparişlerimi görüntüle

## 🔑 Kimlik Doğrulama

API JWT token kullanır. Giriş sonrası token alın ve isteklerde Header'da gönderin:

```
Authorization: Bearer {token}
```

## 📝 Veritabanı Şeması

- **Kullanicilar** - Sistem kullanıcıları
- **Kategoriler** - Ürün kategorileri
- **Urunler** - Ürün katalog (satıcı başına benzersiz SKU)
- **Sepetler** - Müşteri sepetleri
- **Siparisler** - Sipariş başlıkları
- **SiparisKalemleri** - Sipariş detayları

## ⚡ Hızlı Başlangıç

1. Admin kullanıcısı oluşturun (veritabanında manuel)
2. Satıcı olarak kayıt olun
3. Ürün ekleyin (onay beklenir)
4. Admin ürünü onaylayın
5. Müşteri olarak katalogdan ürün satın alın

## 📄 Lisans

MIT License

## 🤝 Katkıda Bulunma

Pull request'ler çerçevesinde katkıları kabul ediyoruz. Büyük değişiklikler için lütfen önce bir issue açın.

---

**Geliştirici:** [Adınız]  
**Son Güncelleme:** April 2026
