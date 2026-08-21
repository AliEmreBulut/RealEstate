# Real Estate

.NET 8, Dapper ve SQL Server tabanlı emlak yönetim uygulaması.

**Proje özeti:** Emlak vitrini + yönetim paneli; roller (Admin, Member, Agent), iş akışları, mimari ve dev handoff notları için bkz. [HANDOFF.md](HANDOFF.md).

---

## Zip'ten açma

Projeyi zip olarak aldıysanız `git clone` gerekmez.

1. Zip dosyasını açın (ör. `Real_Estate-main` klasörü oluşur).
2. PowerShell veya Terminal'de proje köküne gidin:

```powershell
cd C:\Users\...\Real_Estate-main
```

3. Aşağıdaki **Docker** adımlarını uygulayın (`docker compose up --build`).

> Zip içinde `bin/`, `obj/` veya `.vs/` klasörleri varsa sorun değil; Docker yine de projeyi sıfırdan derler. Mümkünse zip'e eklemeden önce bu klasörleri çıkarın — arşiv daha küçük olur.

---

## En hızlı yol (Docker — önerilen)

Gereksinim: [Docker Desktop](https://www.docker.com/products/docker-desktop/) kurulu olmalı.

Proje klasöründe (git clone veya zip'ten açtıktan sonra):

```powershell
docker compose up --build
```

Git ile alıyorsanız:

```powershell
git clone <repo-url>
cd RealEstate
docker compose up --build
```

İlk çalıştırma 2–3 dakika sürebilir (SQL Server + derleme). Hazır olunca:

| Adres | Ne var? |
|-------|---------|
| **http://localhost:5109** | Web arayüzü |
| http://localhost:5108/swagger | API (Swagger) |

**Giriş:** `admin.test` / `Test123!` (danışman: `agent.test`, üye: `member.test`)

Durdurmak için `Ctrl+C`, tamamen silmek için `docker compose down -v`.

> Migration dosyalarına gerek yok — Docker SQL Server'ı kurar, şemayı ve demo veriyi otomatik yükler.

---

## Manuel kurulum (Docker yoksa)

| Proje | Rol | Varsayılan adres |
|-------|-----|------------------|
| `RealEstate_Dapper_Api` | REST API + JWT | `https://localhost:44310` |
| `RealEstate_Dapper_UI` | MVC arayüz | `http://localhost:5101` |

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Express yeterli; varsayılan: `.\SQLEXPRESS`)
- `sqlcmd`

### Adımlar

Zip veya git ile aldıktan sonra proje klasöründe:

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

Tarayıcı: `http://localhost:5101` → `admin.test` / `Test123!`

---

## Migration dosyalarına ne zaman ihtiyaç var?

| Senaryo | Ne yapmalı? |
|---------|-------------|
| **Docker ile açıyorum** | Hiçbir şey — `docker compose up` halleder |
| **Projeyi sıfırdan açıyorum (manuel)** | Migration yok → `setup-test-database.ps1` yeterli |
| **Canlıdaki eski `RealEstate` DB'sini güncelliyorum** | `migrations/001`–`012` sırayla, yedek aldıktan sonra |

`scripts/legacy/` altındaki eski SQL dosyalarını **çalıştırmayın** ([scripts/legacy/README.md](scripts/legacy/README.md)).

---

## Production ortamı

- JWT: `JwtSettings__Key`
- UI → API: `ApiSettings__BaseUrl`
- Veritabanı: `ConnectionStrings__connection`
- CORS: `Cors__AllowedOrigins__0`, …

---

## Otomatik testler

```powershell
dotnet test .\RealEstate_Dapper_Api.Tests\RealEstate_Dapper_Api.Tests.csproj
```

SQL + Playwright testleri: [RealEstate_Dapper_Api.Tests/README.md](RealEstate_Dapper_Api.Tests/README.md)

---

## Mimari

Katman sınırları ve Dapper kuralları: [docs/architecture.md](docs/architecture.md)
