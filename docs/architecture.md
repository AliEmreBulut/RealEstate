# Mimari

Real Estate uygulaması iki .NET 8 projesinden oluşur:

| Proje | Rol |
|-------|-----|
| `RealEstate_Dapper_Api` | REST API, Dapper ile SQL Server erişimi, JWT kimlik doğrulama |
| `RealEstate_Dapper_UI` | MVC arayüz; tüm backend verisi API üzerinden alınır |

Veritabanı şeması `migrations/` altındaki numaralı SQL dosyalarıyla evrilir. Testler için birleşik anlık görüntü `scripts/000_baseline_schema.sql` dosyasındadır.

## Katman sınırları

### API (`RealEstate_Dapper_Api`)

```
HTTP Request
    → Controller (yönlendirme, yetki, DTO eşleme)
        → Repository (Dapper sorguları, transaction)
            → SQL Server
```

- Controller'lar **doğrudan `Context` kullanmaz**; veri erişimi yalnızca `Repositories/` altındaki sınıflardadır.
- Kimlik doğrulama ve kayıt akışı `IAuthRepository` üzerinden gider.
- Repository'ler DI'da **Scoped** kayıtlıdır. Bir repository başka bir repository'ye ihtiyaç duyuyorsa arayüzünü constructor'dan alır; `new` ile örneklenmez.
- İş kuralları repository veya controller'da toplanabilir; yeni karmaşık akışlar tercihen repository + transaction içinde kalır.

### UI (`RealEstate_Dapper_UI`)

```
HTTP Request
    → Controller / ViewComponent (view model hazırlama)
        → IApiService (HTTP + JSON)
            → API
```

- UI'dan API'ye erişim **yalnızca `IApiService` üzerinden** yapılır. Controller ve ViewComponent'ler ham `HttpClient` oluşturmaz.
- `ApiService` GET istekleri için `ApiClientResilient`, yazma istekleri için retry'sız `ApiClientResilientWrite` named client'ını kullanır (timeout + circuit breaker).
- Controller'da iş mantığı minimumda tutulur; dosya yükleme `IImageStorageService`, ilan özellik listesi `IPropertyFeatureBuilder` gibi servislere taşınmıştır.
- `ViewBag` yerine strongly-typed view model tercih edilir; yeni sayfalar bu kurala uymalıdır.
- Boş `catch (Exception)` blokları bırakılmaz; hata yutulacaksa `_logger.LogWarning` / `LogError` ile loglanır.

## DTO ve sözleşme kuralları

- Ürün yanıtları üç role indirgenmiştir:
  - **Liste:** `ResultProductDto`
  - **Kart (kategori/danışman bilgili):** `ResultProductListWithCategoryDto`
  - **Detay:** `GetByIdProductDto` (API) / `ResultProductSingleDto` (UI)
- API ve UI DTO kopyaları alan alan aynı kalmalıdır; `ProductDtoContractTests` kaymayı yakalar.
- **Route ve veritabanı kolon adları sözleşmedir**; yazım hatası içerseler bile dışarıya dönük isimler korunur (ör. `Statistics/DefferentCityCount` route'u kalır; iç metot adı `DifferentCityCount` olabilir).

## Dapper stil standardı

| Durum | Parametre tipi |
|-------|----------------|
| Sabit parametre seti | Anonim nesne (`new { id, name }`) |
| Koşullu / dinamik `WHERE` | `DynamicParameters` |

- SQL metinleri `const string` olarak tanımlanır; çok satırlı sorgular raw string literal (`"""`) ile yazılır.
- Sabit sorgularda satır satır `parameters.Add` yazılmaz.

## CSS ve istemci tarafı kuralları

- Görsel tema `wwwroot/starter/assets/css/style-starter.css` (satıcı dosyası) üzerine `wwwroot/css/client-override.css` katmanıyla inşa edilir. **Tema dosyasına dokunulmaz**; düzeltmeler override katmanında yapılır.
- `!important` toplu kaldırılmaz; belirli çakışma kümeleri tek tek ele alınır ve görsel regresyon kontrol edilir.
- Ortak JavaScript (`wwwroot/js/auth.js`, `client-shell.js`, `product-form.js`) tekrar eden view içi script'lerin yerini alır.
- İstemci tarafı Bootstrap 4, admin paneli Bootstrap 5 kullanır; sürüm birleştirme ayrı bir iş kalemi olarak değerlendirilir.

## Veritabanı

| Ortam | Kaynak |
|-------|--------|
| Production / geliştirme DB güncelleme | `migrations/001` … en son numara, sırayla |
| Otomatik test DB | `scripts/000_baseline_schema.sql` + `scripts/test-db/seed.sql` |

- Migration dosyaları idempotent olmalıdır (`IF NOT EXISTS`, transaction, `THROW` ile geri alma).
- Yeni migration eklendiğinde test baseline'ı da güncellenmelidir.
- `scripts/legacy/` altındaki dosyalar **çalıştırılmaz**; eski şemaya aittir.

## Test beklentileri

```powershell
dotnet build -warnaserror
dotnet test .\RealEstate_Dapper_Api.Tests\RealEstate_Dapper_Api.Tests.csproj
```

- Ortam değişkeni olmadan ~26 sözleşme/yetki testi çalışır.
- SQL Server gerektiren testler için `scripts/setup-test-database.ps1` ile izole `*Tests` veritabanı kurulur.
- Refactor sırasında bu testlerin yeşil kalması beklenir.

## Görsel regresyon

Faz 0'da alınan ekran görüntüleri `docs/visual-baseline/` altındadır. CSS veya layout değişikliklerinden sonra bu görsellerle karşılaştırma yapılır; piksel birebir eşleşme hedeflenir.
