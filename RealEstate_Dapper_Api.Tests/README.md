# Testleri çalıştırma

Hızlı API sözleşme ve yetki testleri:

```powershell
dotnet test RealEstate_Dapper_Api.Tests\RealEstate_Dapper_Api.Tests.csproj
```

Gerçek SQL Server concurrency testleri için bağımsız `scripts/000_baseline_schema.sql` dosyasından izole `RealEstateTests` veritabanını oluşturun. Yerel `RealEstate` veritabanı gerekmez. `-Recreate` yalnızca adı `Tests` ile biten hedefi kaldırıp yeniden kurabilir:

```powershell
.\scripts\setup-test-database.ps1
.\scripts\run-database-tests.ps1
```

Seed hesapları `admin.test`, `agent.test`, `member.test`; ortak yerel test parolası `Test123!` değeridir. Veri yazan testler bağlantı dizesindeki veritabanı adı `Tests` ile bitmiyorsa otomatik atlanır.

UI smoke testleri için API ve UI'ı çalıştırın, Playwright tarayıcısını bir kez kurun ve test hesaplarını tanımlayın:

```powershell
pwsh RealEstate_Dapper_Api.Tests\bin\Debug\net8.0\playwright.ps1 install chromium
$env:REAL_ESTATE_UI_BASE_URL = "https://localhost:7153"
$env:REAL_ESTATE_ADMIN_USERNAME = "..."
$env:REAL_ESTATE_ADMIN_PASSWORD = "..."
$env:REAL_ESTATE_AGENT_USERNAME = "..."
$env:REAL_ESTATE_AGENT_PASSWORD = "..."
$env:REAL_ESTATE_MEMBER_USERNAME = "..."
$env:REAL_ESTATE_MEMBER_PASSWORD = "..."
$env:REAL_ESTATE_TEST_CONNECTION_STRING = "Server=...;Database=RealEstateTests;..."
dotnet test RealEstate_Dapper_Api.Tests\RealEstate_Dapper_Api.Tests.csproj --filter "FullyQualifiedName~Ui"
```

`REAL_ESTATE_TEST_CONNECTION_STRING` ayrıca favori ekle/kalıcılaştır/sil testini ve Member → Admin → Agent ilan talebi workflow testini etkinleştirir. Veritabanı kullanan test sınıfları olası veri çakışmalarını önlemek için paralel çalıştırılmaz. Ortam değişkeni sağlanmayan gerçek DB ve UI testleri otomatik olarak `Skipped` görünür; route ve yetki sözleşme testleri her zaman çalışır.
