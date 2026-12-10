# Real Estate — Proje Özeti ve İş Akışları

## Genel Bakış

Türkiye odaklı bir emlak vitrini ve yönetim paneli uygulamasıdır. Ziyaretçiler ilanları arayıp inceleyebilir; üyeler ilan talebi gönderebilir ve favori ekleyebilir; danışmanlar kendilerine atanan talepleri yönetip taslak ilan hazırlar; yöneticiler kullanıcı, içerik, istatistik ve onay süreçlerini yönetir.

- **Solution:** `RealEstate_Dapper_Api.sln`
- **Mimari Kurallar:** [docs/architecture.md](architecture.md)

---

## Kullanıcı Rolleri

| Rol | ID | Ana Yetkiler |
|-----|----|--------------|
| **Admin** | `1` | Kullanıcı/danışman yönetimi, ilan onayı, CMS yönetimi, istatistikler, talep atama |
| **Member** | `2` | Kayıt, ilan talebi oluşturma, favoriler, profil yönetimi, bildirimler |
| **Agent** | `3` | Atanan talepleri yönetme, taslak ilan hazırlama, süreç güncelleme, onaya gönderme |

---

## Ana İş Akışları

### 1. İlan Vitrini (Herkese Açık)
- ViewComponent tabanlı ana sayfa bileşenleri: öne çıkan ilanlar, şehirler, referanslar ve Owl Carousel destekli BottomGrid.
- Arama ve filtreleme: `PropertyController`, `ListingController`.
- İlan detay sayfası: fiyat, oda/m², görseller ve sorumlu danışman bilgisi.

### 2. İlan Talebi Süreci (`Member → Admin → Agent`)
- **Tasarım Kararı:** Danışman taslak ilanı kaydettiğinde talep otomatik olarak `Reviewing` durumuna geçmez. Danışman önce iletişim ve hazırlık aşamalarını tamamlayıp `Preparing` durumuna geçer, ardından ayrı bir **"Onaya Gönder"** adımıyla `Reviewing` durumuna alır.
- **API Uç Noktası / Metot:** `SubmitForApprovalAsync` (`PropertyRequestRepository.cs`).
- Onaya gönderilen taleplerde admin ve danışman için `PropertyRequestReadyForApproval` bildirimi tetiklenir.

### 3. İlan Yönetimi
- Admin ve danışman ilan CRUD işlemleri, yayın onayı (`IsApproved`) ve günün fırsatı (`DealOfTheDay`) yönetimi.
- Danışman paneli: `Areas/EstateAgent/MyAdverts`.
- Fiyat düşüşü ve danışman yeniden atama bildirimleri.

### 4. CMS ve Site İçeriği
Admin paneli üzerinden yönetilen dinamik içerik alanları: kategoriler, hizmetler, BottomGrid, popüler lokasyonlar, referanslar, hakkımızda ve iletişim mesajları.

### 5. Kimlik Doğrulama ve Güvenlik
- **JWT Bearer:** UI tarafında token cookie içerisinde taşınır.
- **Parola & Oturum Güvenliği:** BCrypt parola hashleme, hatalı giriş kilidi (login lockout) ve `AuthVersion` mekanizması ile anlık token geçersiz kılma (invalidation).
- **Danışman Davet Akışı:** Admin danışman kaydını oluşturur → davet linki üretilir → danışman kendi parolasını belirleyerek hesabı aktifleştirir.

---

## Proje Yapısı

```text
RealEstate/
├── RealEstate_Dapper_Api/        # REST API (~18 controller)
├── RealEstate_Dapper_UI/         # MVC arayüz (public + admin + EstateAgent area)
├── RealEstate_Dapper_Api.Tests/  # xUnit + Playwright E2E testleri
├── migrations/                   # Şema geçiş dosyaları (001-012.sql)
├── scripts/
│   ├── 000_baseline_schema.sql
│   ├── test-db/seed.sql          # Minimal test verisi
│   ├── test-db/seed-demo.sql     # Docker demo verisi (12 ilan + CMS)
│   └── docker/init-db.sh
├── docs/
│   ├── architecture.md
│   └── project-overview.md
├── docker-compose.yml
└── README.md
```

---

## Test ve CI Altyapısı

- **Kapsam:** ~94 otomatik test (sözleşme, yetki, SQL eşzamanlılık ve Playwright E2E).
- **CI Pipeline:** `.github/workflows/ci.yml` üzerinden build, contract testleri ve SQL/Playwright işleri çalıştırılır.
- **Veritabanı Güvenlik Kuralı:** Yanlışlıkla farklı bir veritabanına yazılmasını önlemek için yazma testleri yalnızca `*Tests` ile biten veritabanı adlarında çalışacak şekilde kısıtlanmıştır.

---

## Geliştirici ve Bakım Notları

- **Legacy SQL Dosyaları:** `scripts/legacy/` altındaki SQL dosyaları eski şema arşividir, çalıştırılmaz.
- **Şema Geçişleri:** Mevcut eski bir veritabanını güncel şemaya taşımak için `migrations/001`–`012` dosyaları yedek alındıktan sonra sırayla uygulanır.
- **Bootstrap Ayrımı:** Public vitrin tarafında **Bootstrap 4**, yönetim paneli tarafında **Bootstrap 5** bilinçli olarak ayrı tutulmuştur.
- **Tema Özelleştirme:** Ana tema dosyası (`style-starter.css`) doğrudan değiştirilmez; görsel güncellemeler ayrı override katmanı üzerinden yapılır.