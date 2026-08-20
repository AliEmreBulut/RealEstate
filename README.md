# Real Estate

.NET 8, Dapper ve SQL Server tabanlı emlak yönetim uygulaması.

## Yerel güvenlik yapılandırması

JWT imzalama anahtarı kaynak kodda tutulmaz. API'yi ilk kez çalıştırmadan önce en az 32 baytlık rastgele bir değer tanımlayın:

```powershell
dotnet user-secrets set "JwtSettings:Key" "<en-az-32-bayt-rastgele-deger>" --project .\RealEstate_Dapper_Api
```

Production ortamında aynı değer `JwtSettings__Key` ortam değişkeni veya bir secret store üzerinden verilmelidir. UI için API adresini `ApiSettings__BaseUrl` ortam değişkeniyle tanımlayın.

## Repository ve Dapper kuralları

- Veri erişimi yalnızca `Repositories/` altındaki repository sınıflarında yapılır; controller'lar `Context` ile doğrudan sorgu çalıştırmaz. Kimlik doğrulama ve kayıt akışı `IAuthRepository` üzerinden gider.
- Repository'ler ve `Context` DI'da `Scoped` olarak kaydedilir. Bir repository başka bir repository'ye ihtiyaç duyuyorsa arayüzünü constructor'dan alır; `new` ile örneklenmez.
- Dapper parametreleri için tek standart: **parametre seti sabitse anonim nesne**, **koşullu/dinamik `WHERE` üretiliyorsa `DynamicParameters`** kullanılır. Sabit sorgularda satır satır `parameters.Add` yazılmaz.
- SQL metinleri `const string` olarak tanımlanır; çok satırlı sorgular raw string literal (`"""`) ile yazılır.
- Ürün yanıtları üç role indirgenmiştir: liste (`ResultProductDto`), kart (`ResultProductListWithCategoryDto`), detay (`GetByIdProductDto` / UI'da `ResultProductSingleDto`). API ve UI kopyaları alan alan aynı kalmalıdır; `ProductDtoContractTests` bu kaymayı yakalar.
- Route ve veritabanı kolon adları sözleşmedir; yazım hatası içerseler bile korunur (örn. `Statistics/DefferentCityCount` route'u kalır, iç metot adı `DifferentCityCount`'tur).

## Veritabanı migration sırası

### Production ve geliştirme veritabanları

Mevcut bir `RealEstate` veritabanını güncellerken migration dosyalarını **veritabanı yedeği aldıktan sonra** sırasıyla çalıştırın:

1. `migrations/001_unify_appuser.sql`
2. `migrations/002_add_product_detail_columns.sql`
3. `migrations/003_add_constraints_and_indexes.sql`
4. `migrations/004_normalize_product_details.sql`
5. `migrations/005_employee_offboarding.sql`
6. `migrations/006_property_request_workflow.sql`
7. `migrations/007_property_request_idempotency.sql`
8. `migrations/008_concurrency_integrity.sql`
9. `migrations/009_secure_employee_invitations.sql`
10. `migrations/010_in_app_notifications.sql`
11. `migrations/011_normalize_product_type.sql`
12. `migrations/012_add_favorites_and_notification_indexes.sql`

Üçüncü migration, UNIQUE constraint oluşturmadan önce yinelenen `ProductDetails.ProductID` ve aktif kullanıcı adı kayıtlarını kontrol eder; veri çakışması varsa hiçbir değişiklik yapmadan hata verir.
Dördüncü migration, `LivingRoomCount` verisini doğrulayarak `ProductDetails` tablosuna taşır ve eski `Product` kolonunu kaldırır. Script idempotenttir.
Beşinci migration, personel pasifleştirme ve portföy devri için oturum sürümü, ilk danışman ve denetim geçmişi tablolarını ekler.
Altıncı migration, ilan taleplerine danışman atama, taslak ilana dönüştürme ve müşteri zaman çizelgesi altyapısını ekler.
Yedinci migration, aynı ilan talebi formunun tekrar gönderilmesini `SubmissionKey` ile engeller.
Sekizinci migration, eşzamanlı favori ve kullanıcı kayıtlarında benzersizliği veritabanı seviyesinde korur.
Dokuzuncu migration, Danışman hesapları için hashlenmiş, süreli ve tek kullanımlık güvenli şifre daveti alanlarını ekler.
Onuncu migration, uygulama içi bildirim tablosunu, `Product.LastPublishedPrice` alanını ve bildirim listeleme indekslerini ekler.
On birinci migration, `Product.Type` değerlerindeki aksansız eski yazımları (`Satilik`/`Kiralik`) kanonik Türkçe karşılıklarına taşır.
On ikinci migration, fiyat düşüşü bildirimi ve ürün silme için `Favorites(ProductId)` ile bildirim saklama/temizlik için filtrelenmiş `Notification` indekslerini ekler.

### Test veritabanı (baseline)

Otomatik testler mevcut production şemasını migration zinciriyle kurmaz. Bunun yerine [000_baseline_schema.sql](scripts/000_baseline_schema.sql) dosyası **001–012 migration'larının birleşik, idempotent olmayan anlık görüntüsüdür**; yalnızca `*Tests` adlı izole veritabanları için kullanılır (`scripts/setup-test-database.ps1`). Yeni bir migration eklendiğinde baseline dosyası da güncellenmelidir.

`scripts/legacy/` altındaki eski SQL dosyaları tarihsel referans içindir; **çalıştırmayın** (bkz. [scripts/legacy/README.md](scripts/legacy/README.md)).

Katman sınırları, HTTP ve Dapper kuralları için [docs/architecture.md](docs/architecture.md) dosyasına bakın.

## Otomatik testler

Hızlı sözleşme ve yetki testleri:

```powershell
dotnet test .\RealEstate_Dapper_Api.Tests\RealEstate_Dapper_Api.Tests.csproj
```

Gerçek SQL concurrency testleri için yerel bir kaynak veritabanına bağlı olmadan, bağımsız baseline şemasından izole `RealEstateTests` veritabanını oluşturun:

```powershell
.\scripts\setup-test-database.ps1
.\scripts\run-database-tests.ps1
```

Kurulum [000_baseline_schema.sql](scripts/000_baseline_schema.sql) dosyasını kullanır ve yalnızca adı `Tests` ile biten hedef veritabanını `-Recreate` seçeneğiyle yeniden oluşturabilir. Test kullanıcıları ve rol bazlı Playwright komutları için [test README dosyasına](RealEstate_Dapper_Api.Tests/README.md) bakın.

GitHub Actions iki kapı çalıştırır: warning-as-error Release build ile hızlı sözleşme/yetki testleri ve SQL Server 2022 service container üzerinde baseline, concurrency ve rol bazlı Playwright testlerinin tamamı.
