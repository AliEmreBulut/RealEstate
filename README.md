# Real Estate Management Platform

ASP.NET Core 8, Dapper ve SQL Server tabanlı; emlak vitrini, çoklu rol yönetimi, onay iş akışları ve içerik yönetim paneli (CMS) barındıran tam kapsamlı emlak yönetim uygulaması.

> Detaylı iş akışları, alan kararları ve bakım notları için: [docs/project-overview.md](docs/project-overview.md)

---

## Teknoloji Yığını

| Katman | Teknoloji |
|--------|-----------|
| **Backend** | ASP.NET Core 8 Web API, Dapper, FluentValidation, JWT Bearer |
| **Frontend** | ASP.NET Core 8 MVC, ViewComponent tabanlı modüler arayüz |
| **Veritabanı** | SQL Server (migration zinciri + baseline & demo seed) |
| **DevOps & CI** | Docker Compose (`sql`, `db-init`, `api`, `ui`), GitHub Actions CI |
| **Test** | xUnit, Playwright E2E, contract/yetki ve SQL concurrency testleri |

---

## Öne Çıkan Mimari ve Teknik Özellikler

- **Katı Katman Ayrımı:** UI katmanı veritabanına doğrudan bağlanmaz; tüm veri akışı `IApiService` üzerinden REST API'ye gider. API tarafında veri erişimi yalnızca `Repositories/` katmanında izole edilmiştir; controller'lar doğrudan Dapper Context kullanmaz ([docs/architecture.md](docs/architecture.md)).
- **Rol Bazlı Yetkilendirme:** `Admin`, `Agent` (Danışman) ve `Member` (Üye) rolleri için ayrıştırılmış alanlar ve uç noktalar.
- **Kimlik Doğrulama & Güvenlik:** JWT Bearer (UI'da cookie tabanlı taşıma), BCrypt parola hashleme, login lockout, `AuthVersion` ile token invalidation ve admin kontrollü danışman davet linki akışı.
- **Explicit Onay İş Akışı:** Üyeden gelen ilan talepleri danışman tarafından hazırlanır; taslak kayıt otomatik olarak onaya düşmez, ayrı bir `SubmitForApprovalAsync` adımıyla `Reviewing` durumuna alınır ve bildirim tetiklenir.
- **Otomatik Test & CI (~94 Test):** Sözleşme, yetki, SQL eşzamanlılık (concurrency) ve Playwright E2E testleri GitHub Actions üzerinde otomatik çalışır. Yazma testleri güvenlik kuralı gereği yalnızca `*Tests` ile biten veritabanlarında çalışır.

---

## Hızlı Başlangıç (Docker — Önerilen)

**Gereksinim:** [Docker Desktop](https://www.docker.com/products/docker-desktop/)

```powershell
git clone [https://github.com/AliEmreBulut/RealEstate.git](https://github.com/AliEmreBulut/RealEstate.git)
cd RealEstate
docker compose up --build
```

İlk çalıştırma SQL Server kurulumu ve derleme nedeniyle 2–3 dakika sürebilir. Şema ve demo verileri (`12 ilan`, CMS içerikleri, örnek talepler ve favoriler) `db-init` servisi tarafından otomatik yüklenir.

| Servis | Adres |
|--------|-------|
| **Web Arayüzü** | http://localhost:5109 |
| **API (Swagger)** | http://localhost:5108/swagger |

**Demo Hesaplar:**
- **Admin:** `admin.test` / `Test123!`
- **Danışman:** `agent.test` / `Test123!`
- **Üye:** `member.test` / `Test123!`

Durdurmak için `Ctrl+C`, volume'lar dahil temizlemek için `docker compose down -v` komutunu kullanabilirsiniz.

---

## Manuel Kurulum (Docker Olmadan)

| Proje | Rol | Varsayılan Adres |
|-------|-----|------------------|
| `RealEstate_Dapper_Api` | REST API + JWT | `https://localhost:44310` |
| `RealEstate_Dapper_UI` | MVC Arayüz | `http://localhost:5101` |

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Express yeterli; varsayılan: `.\SQLEXPRESS`)
- `sqlcmd`

### Adımlar

```powershell
dotnet restore

dotnet user-secrets set "JwtSettings:Key" "LocalDevSecretKey-Minimum32Bytes!!" --project .\RealEstate_Dapper_Api
.\scripts\setup-test-database.ps1 -Recreate
dotnet user-secrets set "ConnectionStrings:connection" "Server=.\SQLEXPRESS;Database=RealEstateTests;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True" --project .\RealEstate_Dapper_Api

# Terminal 1
dotnet run --project .\RealEstate_Dapper_Api

# Terminal 2
dotnet run --project .\RealEstate_Dapper_UI
```

Tarayıcı: `http://localhost:5101` (`admin.test` / `Test123!`)

---

## Veritabanı ve Migration Yönetimi

| Senaryo | Yapılacak İşlem |
|---------|-----------------|
| **Docker ile kurulum** | Ek işlem gerekmez (`docker compose up` şema ve demo veriyi otomatik kurar) |
| **Sıfırdan manuel kurulum** | `.\scripts\setup-test-database.ps1` çalıştırmak yeterlidir |
| **Mevcut bir veritabanını şema olarak güncelleme** | Yedek aldıktan sonra `migrations/001`–`012` dosyalarını sırayla uygulayın |

> `scripts/legacy/` altındaki eski SQL dosyaları arşiv amaçlıdır, çalıştırılmamalıdır ([scripts/legacy/README.md](scripts/legacy/README.md)).

---

## Production Yapılandırması

Ortam değişkenleri (Environment Variables):

- **JWT:** `JwtSettings__Key`
- **UI → API:** `ApiSettings__BaseUrl`
- **Veritabanı:** `ConnectionStrings__connection`
- **CORS:** `Cors__AllowedOrigins__0`, ...

---

## Otomatik Testler

```powershell
dotnet test .\RealEstate_Dapper_Api.Tests\RealEstate_Dapper_Api.Tests.csproj
```

SQL ve Playwright test kurulum detayları için: [RealEstate_Dapper_Api.Tests/README.md](RealEstate_Dapper_Api.Tests/README.md)

---

## Lisans

Bu proje, MIT lisanslı açık kaynak şablon (`EvokSoftwareOrganization`) temel alınarak mimari, güvenlik, iş akışları, Dockerizasyon ve test altyapısı açısından kapsamlı şekilde yeniden yapılandırılmış ve geliştirilmiştir. Detaylar için [LICENSE](LICENSE) dosyasına bakabilirsiniz.