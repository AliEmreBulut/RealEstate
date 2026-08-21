# Real Estate — Proje Özeti

## Ne yapar?

Türkiye odaklı bir **emlak vitrini + yönetim paneli** uygulamasıdır. Ziyaretçiler ilanları arayıp inceleyebilir; üyeler ilan talebi gönderebilir ve favori ekleyebilir; danışmanlar kendilerine atanan talepleri yönetip taslak ilan hazırlar; yöneticiler kullanıcı, içerik, istatistik ve onay süreçlerini yönetir.

---

## Teknoloji yığını

| Katman | Teknoloji |
|--------|-----------|
| Backend | ASP.NET Core 8 Web API, Dapper, FluentValidation, JWT Bearer |
| Frontend | ASP.NET Core 8 MVC, ViewComponent tabanlı sayfalar |
| Veritabanı | SQL Server (migration zinciri + test baseline) |
| DevOps | Docker Compose (SQL + db-init + API + UI), GitHub Actions CI |
| Test | xUnit, Playwright UI testleri, sözleşme/yetki testleri |

**Solution:** [`RealEstate_Dapper_Api.sln`](RealEstate_Dapper_Api.sln)

---

## Mimari (yüksek seviye)

```mermaid
flowchart LR
    subgraph client [Kullanici]
        Browser[Tarayici]
    end
    subgraph ui [RealEstate_Dapper_UI]
        MVC[MVC Controller / ViewComponent]
        ApiService[IApiService]
    end
    subgraph api [RealEstate_Dapper_Api]
        Controllers[Controllers]
        Repos[Repositories / Dapper]
    end
    subgraph data [Veritabani]
        SQL[(SQL Server)]
    end

    Browser --> MVC
    MVC --> ApiService
    ApiService -->|HTTP + JWT| Controllers
    Controllers --> Repos
    Repos --> SQL
```

- UI **doğrudan SQL'e bağlanmaz**; tüm veri [`IApiService`](RealEstate_Dapper_UI/Services/IApiService.cs) üzerinden API'ye gider.
- API'de veri erişimi yalnızca `Repositories/` altındadır; controller'lar Dapper `Context` kullanmaz.
- Detaylı kurallar: [`docs/architecture.md`](docs/architecture.md)

---

## Kullanıcı rolleri

| Rol | Kim? | Ana yetkiler |
|-----|------|--------------|
| **Admin** (1) | Yönetici | Kullanıcı/danışman yönetimi, ilan onayı, CMS, istatistik, talep atama |
| **Member** (2) | Üye | Kayıt, ilan talebi, favori, profil, bildirim |
| **Agent** (3) | Danışman | Atanan talepler, taslak ilan, süreç güncelleme, onaya gönderme |

Demo hesaplar (Docker): `admin.test`, `agent.test`, `member.test` — parola: `Test123!`

---

## Ana iş akışları

### 1. İlan vitrini (herkese açık)

- Ana sayfa ViewComponent'lerle: öne çıkan ilanlar, şehirler, referanslar, BottomGrid carousel
- Arama/filtre: [`PropertyController`](RealEstate_Dapper_UI/Controllers/PropertyController.cs), [`ListingController`](RealEstate_Dapper_UI/Controllers/ListingController.cs)
- İlan detay: fiyat, oda/m², görseller, danışman bilgisi

### 2. İlan talebi (Member → Admin → Agent)

```mermaid
stateDiagram-v2
    [*] --> Pending: Uye talep gonderir
    Pending --> Assigned: Admin danisman atar
    Assigned --> ContactAttempted: Danisman ilerler
    ContactAttempted --> Contacted
    Contacted --> AppointmentScheduled
    AppointmentScheduled --> Preparing
    Preparing --> Reviewing: Danisman OnayaGonder
    Reviewing --> Published: Admin ilani onaylar
    Pending --> Cancelled: Uye iptal
    Reviewing --> Rejected: Admin reddeder
```

**Önemli tasarım kararı:** Taslak ilan kaydedilince otomatik `Reviewing` olmaz. Danışman önce iletişim aşamalarını işler, `Preparing` durumuna geçer, ardından **ayrı "Onaya gönder"** adımıyla `Reviewing`'e alınır. API: `SubmitForApprovalAsync` — [`PropertyRequestRepository.cs`](RealEstate_Dapper_Api/Repositories/PropertyRequestRepository/PropertyRequestRepository.cs)

### 3. İlan yönetimi

- Admin/danışman ilan CRUD, onay (`IsApproved`), günün fırsatı (`DealOfTheDay`)
- Danışman kendi ilanları: `Areas/EstateAgent/MyAdverts`
- Fiyat düşüşü ve yeniden atama bildirimleri

### 4. CMS / site içeriği

Admin panelinden yönetilen alanlar: kategori, hizmetler, BottomGrid, popüler lokasyonlar, referanslar, hakkımızda, iletişim mesajları.

### 5. Kimlik doğrulama

- JWT Bearer; cookie'de token taşınır (UI)
- BCrypt parola, login lockout, `AuthVersion` ile token invalidation
- Danışman davet akışı: admin oluşturur → davet linki → parola belirleme

---

## Proje yapısı

```
Real_Estate-main/
├── RealEstate_Dapper_Api/     # REST API (~18 controller)
├── RealEstate_Dapper_UI/      # MVC arayüz (public + admin + EstateAgent area)
├── RealEstate_Dapper_Api.Tests/  # xUnit + Playwright
├── migrations/001-012.sql     # Canlı DB evrimi
├── scripts/
│   ├── 000_baseline_schema.sql
│   ├── test-db/seed.sql       # Minimal test verisi
│   ├── test-db/seed-demo.sql  # Docker demo (12 ilan + CMS)
│   └── docker/init-db.sh
├── docker-compose.yml
├── docs/architecture.md
└── README.md
```

---

## Çalıştırma (önerilen yol)

1. Zip aç veya repo klonla — bkz. [`README.md`](README.md) "Zip'ten açma"
2. `docker compose up --build`
3. UI: **http://localhost:5109** | API Swagger: **http://localhost:5108/swagger**
4. İlk açılışta şema + demo veri otomatik yüklenir (`db-init` → `seed.sql` + `seed-demo.sql`)

Manuel kurulum (Docker yok): SQL Express + `setup-test-database.ps1` — **demo veri yok**, yalnızca minimal test seed.

---

## Test ve CI

- **~94 test** — sözleşme, yetki, SQL concurrency, Playwright E2E
- CI: [`.github/workflows/ci.yml`](.github/workflows/ci.yml) — build + contract testler + SQL/Playwright job
- Test DB güvenlik kuralı: yalnızca `*Tests` ile biten veritabanı adlarında yazma testleri çalışır

---

## Son dönemde yapılan önemli geliştirmeler

- Docker Compose ile tek komutta demo ortamı
- İlan talebi: otomatik onaya gönderme kaldırıldı → explicit **Onaya gönder**
- Admin/danışman bildirimleri (`PropertyRequestReadyForApproval`)
- BottomGrid ana sayfada Owl carousel
- Demo seed: 12 ilan, CMS, 2 bekleyen talep, favoriler
- CI testleri yeni akışa göre güncellendi

---

## Senior mühendise notlar

- `agacyapisi.txt` eski referans dump'ıdır; **çalıştırılmaz**
- `scripts/legacy/` altındaki SQL dosyaları **çalıştırılmaz**
- Canlı eski DB güncellemesi için `migrations/001`–`012` sırayla uygulanır
- UI Bootstrap 4 (public) + Bootstrap 5 (panel) — bilinçli ayrım
- Tema dosyası (`style-starter.css`) değiştirilmez; override katmanı kullanılır
