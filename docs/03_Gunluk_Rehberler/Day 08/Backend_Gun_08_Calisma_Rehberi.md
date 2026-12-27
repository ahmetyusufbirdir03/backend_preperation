# 8. Gün (2. Hafta, 3. Gün) — Dependency Injection, servis ve yapılandırma

9 Aralık 2026, Çarşamba · C# / .NET 10 · 5 sa 20 dk net çalışma · 25 dk 37 sn video.

Controller’dan iş kurallarını ayır; servis ömürlerini, ortak store ve yapılandırmayı yönet.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve hazırlık |
| 09.00–09.40 | Dependency Injection ve IoC |
| 09.40–10.00 | Servis sözleşmesini tasarla |
| 10.00–10.20 | Mola |
| 10.20–11.00 | Transient, Scoped ve Singleton |
| 11.00–12.00 | Kalıcı olmayan ortak store ve servis |
| 12.00–13.00 | Öğle arası |
| 13.00–13.50 | Configuration ve ortam ayarları |
| 13.50–15.00 | Servis testleri ve regresyon |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Video aralıkları yayımlanmış bölüm listelerinden hesaplanmıştır (1× hız; reklam ve duraklatma hariç). Yazılı kaynak süreleri çalışma bütçesidir. Bro Code’da bu konuları doğrudan kapsayan uygun ders doğrulanamadı; alternatif İngilizce kaynaklar kullanıldı. Video oynatımı ve C# örneklerinin derlenmesi doğrulanmadı. Julio Casal bölümleri: [yayımlanan zaman listesi](https://natokhd.com/video/aspnet-core-tutorial-for-beginners-net-7/bKCzoR01lpE).

## Dependency Injection ve IoC

**09.00–09.40 · Öğrenme · G01**

> **Kritik — 7. günün projesi gerekli**
>
> Shop/Api projesini ve requests.http dosyasını kullan. 7. günün CRUD ve DTO kontrolleri çalışıyor olmalı. Önceki davranışları bozmadan refactoring yapacağız. Git'te çalışan sürümü sakla; yeni branch üzerinde ilerle.

### Çalışma sırası
- 09.00–09.10: Dünkü GET ve POST isteklerini tekrar çalıştır; mevcut controller'ın veri ve HTTP sorumluluklarını belirle.
- 09.10–09.20: Video 7:25, kalan 2:35 kısa not.
- 09.20–09.30: Yazılı kaynak.
- 09.30–09.40: Öğretici örnek.

> **Video · Microsoft / Safia Abdalla · EN**
>
> [Dependency injection for .NET APIs](https://learn.microsoft.com/en-us/shows/back-end-web-development-with-dotnet-for-beginners/dependency-injection-for-dotnet-apis-backend-web-development-with-dotnet-for-beginners) — 00:00–07:25 · **7:25**. Video Minimal API ile anlatıyor; DI mantığı controller için de geçerli.

> **Yazılı kaynak · EN**
>
> [Microsoft — DI in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0) — giriş ve constructor injection.

### Temel kavramlar
IoC (Inversion of Control), nesne oluşturma ve bağımlılık bağlama kontrolünün framework tarafından yönetilmesidir. DIP, üst düzey iş kurallarının altyapı detaylarına doğrudan bağlanmamasını hedefleyen tasarım ilkesidir. DI, bağımlılığın dışarıdan verilmesini sağlayan tekniktir.

### Öğretici örnek — bildirim servisi
```csharp
public interface IMessageService
{
    string GetMessage();
}

public class HelloService : IMessageService
{
    public string GetMessage() => "Hello";
}
```
Program.cs'de `builder.Build()` öncesi kayıt örneği:
```csharp
builder.Services.AddScoped<IMessageService, HelloService>();
```
Bir controller'ın constructor'ı `IMessageService` parametresi alırsa container uygun HelloService nesnesini verir. Controller içinde `new HelloService()` yazılması gerekmez. Bu örnek yalnız mekanizmayı öğretir; ana projeye eklemek zorunda değilsin.

## Servis sözleşmesini tasarla

**09.40–10.00 · Uygulama · G02**

### Görev tanımı
ProductsController'ın içinde hem HTTP yanıtı hazırlama hem ürün verisini değiştirme kodu var. Ürün işlemlerini bir servise taşıyacağımız için önce sınırlarını belirle.

| Dosya | Sorumluluk |
|---|---|
| Services/IProductService.cs | Ürün işlemlerinin sözleşmesi |
| Services/ProductService.cs | İş kuralları, DTO'ları model ve sonuçlarla eşleme |
| Stores/InMemoryProductStore.cs | Ürün koleksiyonunu ve ID sayacını saklama |
| Controllers/ProductsController.cs | HTTP girdisini alır, servisi çağırır, uygun status döndürür |

### Metot sözleşmesi
| Metot | Dönüş ve anlamı |
|---|---|
| GetAll() | IReadOnlyList<ProductResponse>; boşsa boş liste |
| GetById(int id) | ProductResponse?; yoksa null |
| Create(CreateProductRequest request) | ProductResponse; geçersiz iş girdisinde ArgumentException |
| Update(int id, UpdateProductRequest request) | bool; bulunmazsa false, geçersiz girdide ArgumentException |
| Delete(int id) | bool; bulunmazsa false |

DTO alanları dünküyle aynı kalsın. HTTP sınıfları (IActionResult, ControllerBase) servis sözleşmesinde bulunmasın. Beklenen geçersiz girdiler için servis validasyonunu yap; controller'da kontrollü ArgumentException'ı 400 ValidationProblem/Problem sonucuna çevir. 9. gün hata biçimini ortaklaştıracağız.

İlk 10 dakika tasarım, son 10 dakika interface'i ve dosyaları oluştur. Uygulama kodunu G04'te dolduracaksın.

## Transient, Scoped ve Singleton

**10.20–11.00 · Öğrenme ve uygulama · G03**

> **Video · Julio Casal · EN**
>
> [ASP.NET Core Tutorial — Understanding Service Lifetimes](https://www.youtube.com/watch?v=bKCzoR01lpE&t=7717s) — 02:08:37–02:12:35 · **3:58**. .NET 7 videosu; lifetime kavramları aynı.

> **Yazılı kaynak · EN**
>
> [Microsoft — Service lifetimes](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes) — üç lifetime ve scope sınırı (10 dk). [Microsoft — DI sample](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0) — Service lifetimes örneği.

| Lifetime | Nesne ne zaman değişir? | Bugünkü kullanım |
|---|---|---|
| Transient | Her çözümleme sırasında yeni nesne | Bağımsız hafif nesneler |
| Scoped | Aynı request scope içinde aynı nesne | ProductService |
| Singleton | Container ömrü boyunca aynı nesne | InMemoryProductStore |

### Öğretici örnek
```csharp
public class RequestMarker
{
    public Guid Id { get; } = Guid.NewGuid();
}
```
Guid, örneği ayırt etmeye yardım eder. Aynı nesne aynı ID'yi verir. Tek request içinde bir servisi iki kez resolve etmek ile farklı HTTP isteklerinde resolve etmek aynı deney değildir.

### G03 — Lifetime deneyi
- Üç marker türü oluştur: TransientMarker, ScopedMarker, SingletonMarker; her birinde Guid Id olsun.
- Program.cs'de uygun AddTransient, AddScoped ve AddSingleton kayıtlarını oluştur.
- `LifetimeController` içinde her marker türünü iki constructor parametresiyle al. GET `/api/lifetimes` yanıtında her türün iki Id değerini göster.
- Aynı GET'i iki kez gönder ve sonuçları aşağıdaki tabloyla karşılaştır. Bu controller yalnız yerel eğitim içindir; gözlemden sonra kaldır.

| Tür | Aynı istek içindeki iki değer | İki ayrı istek |
|---|---|---|
| Transient | Farklı | Farklı |
| Scoped | Aynı | Farklı |
| Singleton | Aynı | Aynı |

3:58 video + 10 dk okuma + 20 dk kod + 6:02 gözlem = 40 dk. Singleton bir sınıf scoped servisi constructor ile tutmamalı; aksi halde captive dependency problemi veya scope validation hatası oluşabilir.

## Kalıcı olmayan ortak store ve servis

**11.00–12.00 · Ana proje · G04**

> **Kritik — 9. günün temeli**
>
> G02'deki servis sözleşmesini tamamla ve 7. günün API davranışlarını koru. Store request'ler arasında ortak olmalı. Yeni bir API projesi açma.

### Görev tanımı
Mağaza çalışanı bir ürünü ekledikten sonra farklı bir HTTP isteğiyle aynı ürünü görebilmelidir. Controller'dan ayrılan servis her istek için farklı nesne olsa da katalog aynı uygulama süreci içinde korunmalıdır.

### Store gereksinimleri (25 dk)
- InMemoryProductStore içinde ilk üç ürünü bir kez oluştur (101 Mouse 250 Electronics, 102 Keyboard 500 Electronics, 103 Notebook 80 Office). İlk yeni ID 104.
- Koleksiyon ve ID sayacı store'a ait olsun. GET, ekleme, güncelleme ve silme işlemlerini store metotları üzerinden sun. Yeni ID üretimi ile eklemeyi aynı korunan işlemde yap.
- Eşzamanlı erişimde koleksiyonun değişmesi ve aynı ID'nin iki kez üretilmesi riski vardır. Bugünkü basit çözümde tek `lock` nesnesiyle okuma/yazma ve kopya alma işlemlerini koruyabilirsin. Değiştirilebilir Product referanslarını kilit dışına sızdırma; kopya/snapshot döndür. Lock içinde await kullanma.
- Süre yetmezse tek istemcili yerel kullanım sınırlamasını README'de açıkça belirt; paralel istek güvenliğini garanti etme.

### Servis gereksinimleri (20 dk)
- ProductService constructor üzerinden InMemoryProductStore alsın. G02 metotlarını gerçekleştir.
- Name ve Category boş olamaz; Price zorunlu ve negatif olamaz. Doğrulama başarısızsa store'u değiştirme. Update için ID yoksa false dön. Ekleme ve güncelleme sırasında DTO'nun Id belirlemesine izin verme.
- Service, API DTO sonuçlarını üretir; HTTP status kodunu belirlemez. Liste ve model referanslarını doğrudan dışarı verme.

### Controller ve kayıt (15 dk)
Program.cs'deki builder bölümünde store'u singleton, service'i scoped kaydet. ProductsController constructor üzerinden IProductService alsın. Statik listeyi ve iş kuralı kodunu controller'dan kaldır. Controller 201/204/404 ve kontrollü 400 yanıtlarını önceki sözleşmeye uygun üretmeye devam etsin. GET işlemleri senkron kalsın.

| Kabul testi | Beklenen |
|---|---|
| POST geçerli ürün; yeni GET | 201 ardından 200; aynı ürün bulunur |
| PUT ve sonraki GET | Yeni değerler görünür |
| DELETE ve sonraki GET | 204 ardından 404 |
| Sunucu restart | Başlangıç verisi geri gelir; kalıcı veritabanı değil |
| Geçersiz fiyat | 400; liste değişmez |

> **Yazılı kaynak · EN**
>
> [Microsoft — DI in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0) — service registration ve constructor injection. [Microsoft — lock statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock) — kısa kritik bölge.

## Configuration ve ortam ayarları

**13.00–13.50 · Öğrenme · G05**

> **Video · Julio Casal · EN**
>
> [ASP.NET Core Tutorial — Configuration and local secrets](https://www.youtube.com/watch?v=bKCzoR01lpE&t=10481s) — 02:54:41–03:08:55 · **14:14**. Konu appsettings ve Secret Manager; videodaki SQL bağlantısını kurma.

> **Yazılı kaynak · EN**
>
> [Microsoft — Configuration in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0) — default configuration, appsettings ve environment variables. [Microsoft — Safe storage of app secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0) — Secret Manager. 15 dk.

### Öğretici örnek
```json
{
  "Shop": {
    "DisplayName": "Demo Shop"
  }
}
```
Bu bölüm appsettings.json'daki mevcut Logging gibi alanlara eklenir; dosyanın tamamını değiştirme. IConfiguration içinden `configuration["Shop:DisplayName"]` ile değer okunabilir. İç içe anahtar için environment variable biçimi `Shop__DisplayName` olur.

### G05 — Yapılandırmadan mağaza adını oku
- `appsettings.json` içine Shop:DisplayName değerini `Demo Shop`, `appsettings.Development.json` içine `Dev Shop` olarak ekle.
- `InfoController` sınıfı constructor üzerinden IConfiguration alsın. GET `/api/info` yalnızca displayName alanını döndürsün; yapılandırmanın tamamını döndürme.
- Terminalde sunucuyu durdur. Api klasöründe aşağıdaki komutları kullanarak önce Development ortamında başlat. Ardından ikinci denemede environment variable tanımla.
```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --no-launch-profile --urls http://localhost:5077
```
```powershell
# Sunucuyu durdurduktan sonra aynı terminalde:
$env:Shop__DisplayName = 'Override Shop'
dotnet run --no-launch-profile --urls http://localhost:5077
```
- İstekleri ikinci terminalde gönder. İkinci denemeden sonra sunucuyu durdur ve `Remove-Item Env:Shop__DisplayName` ile override'ı temizle. Production ortamı ile tekrar başlatıp Demo Shop değerini doğrula.

| Ortam | Beklenen displayName |
|---|---|
| Development | Dev Shop |
| Development + env override | Override Shop |
| Production, override yok | Demo Shop |

Video 14:14 + okuma 15:00 + ortam deneyi 10:46 + sır yönetimi 10:00 = 50 dk.

### Sır yönetimi (son 10 dk)
Api proje klasöründe `dotnet user-secrets init` ve `dotnet user-secrets set "Demo:Token" "training-placeholder"` komutlarıyla yalnız sahte değer kullan. User Secrets Development için yerel dosyada tutulur, şifrelenmiş bir kasa değildir. Değeri HTTP yanıtına, loga veya Git'e koyma. Deneme bitince `dotnet user-secrets remove "Demo:Token"` ile kaldır. Gerçek üretim sırları ayrı güvenli mekanizma gerektirir.

## Servis testleri ve regresyon

**13.50–15.00 · Uygulama · G06**

> **Yazılı kaynak · EN**
>
> [Microsoft — Unit testing C# with xUnit](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit) — test projesi, proje referansı, Fact ve Assert; 5 dk.

### Kurulum (10 dk)
Shop kökünde çalış:
```powershell
dotnet new xunit -n Shop.Tests -o Tests -f net10.0
dotnet sln add Tests/Shop.Tests.csproj
dotnet add Tests/Shop.Tests.csproj reference Api/Shop.Api.csproj
dotnet test
```
Varsayılan boş testi kaldır. `Tests/ProductServiceTests.cs` içinde gerçek service nesnesini yeni store ile oluştur. Her test kendi store'unu kullanmalı; DI container'a veya canlı HTTP sunucusuna gerek yok.

### Görev tanımı (40 dk)
| Test | Başlangıç ve işlem | Beklenen |
|---|---|---|
| GetAll | Yeni store | 3 ürün |
| GetById | ID 999 | null |
| Create | Cable, 150, Electronics | ID 104; GetById ile bulunur |
| Invalid create | Negatif fiyat | ArgumentException (veya alt türü); sayı 3 kalır |
| Update | 101, Mouse Pro, 300, Electronics | true; ID değişmez, fiyat 300 |
| Delete | 103'ü iki kez sil | true sonra false; ürün yok |

Her test Arrange–Act–Assert düzenini kullansın. İstisna türü `ArgumentOutOfRangeException` ise Assert.Throws tam tür bekler; sözleşmede alt tür de geçerliyse Assert.ThrowsAny<ArgumentException> kullan. Testler C# model davranışını ölçer; otomatik HTTP 400 davranışını bu unit testler tek başına kanıtlamaz.

### Regresyon (15 dk)
- `dotnet test` çalıştır. Ardından API'yi başlat ve 7. günkü requests.http içindeki POST, GET, hatalı POST, PUT ve DELETE senaryolarını tekrar dene.
- Store verisinin farklı istekler arasında kaldığını doğrula. Sonuçları docs/day08-results.md'ye kaydet.
- Servis testlerinde yeni store oluşturmayı unutma; aksi halde testler birbirini etkileyebilir.

> **Uyarı — Atlanabilir ileri çalışma**
>
> Options Pattern veya yoğun paralel istek testi zaman kalırsa araştırılabilir. Temel DI, store ve altı unit test önceliklidir.

## Git ve teslim

**15.20–15.30 · Teslim**

Shop kökünde dotnet test ve git diff çalıştır. `docs/day08-results.md` içinde lifetime deneyini ve store'un güvenlik sınırlamasını yaz. Sırları, geçici dosyaları veya bin/obj klasörlerini commit etme. Başka günün staged değişikliklerini ayır.
```powershell
git status
git add -- Shop
git diff --cached
git commit -m "Separate product service and register dependencies"
```
Komutlar Git kökünden, Shop alt klasörü varsayımıyla verilmiştir. 9. gün için çalışan Shop solution, store, service, DTO ve testleri sakla.

## Gün sonu sınavı

**15.30–16.00 · Bağımsız değerlendirme**

10 dk teori, 15 dk uygulama, 5 dk kayıt. Kaynak kullanma.
### Teori — 50 puan
1. DIP ile DI arasındaki fark nedir?
2. Scoped ve Singleton nesneleri iki ayrı HTTP isteğinde nasıl davranır?
3. Singleton store neden eşzamanlı erişimde risklidir?
4. IConfiguration aynı anahtarı JSON ve environment variable'da bulursa normalde hangisini kullanır?
5. Servis neden IActionResult döndürmemelidir?
### Uygulama — 50 puan
Bir kargo bilgisi sağlayan `IShippingMessage` interface'i ve `StandardShippingMessage` sınıfı oluştur. GetMessage metodu `Standard shipping` döndürsün. `ShippingExamController` constructor ile interface'i alsın. GET `/api/exam-shipping` 200 ve message JSON alanını döndürsün. Scoped olarak kaydet. Interface ve implementasyon (15), DI kaydı (10), constructor injection (15), endpoint ve başarılı istek (10). Sınav çözümünü sakla.

## Kavram sözlüğü

**Başvuru · İsteğe bağlı**

| Terim | Anlamı |
|---|---|
| DI / IoC | Bağımlılıkların dışarıdan verilmesi / kontrolün framework'e devri |
| Container | Kayıtlı servisleri oluşturup sağlayan yapı |
| Lifetime | Servis nesnesinin kullanım ömrü |
| Scope | İlişkili çözümlemelerin sınırı; web'de genellikle request |
| Captive dependency | Uzun ömürlü servisin kısa ömürlü bağımlılığı uygunsuz biçimde tutması |
| Store | Verileri saklayan bileşen |
| Snapshot | O anki durumun bağımsız kopyası |
| Configuration provider | Ayarların geldiği kaynak |
| User Secrets | Yerel geliştirme sırları için araç; şifreli kasa değil |

## Sık yapılan hatalar

**Başvuru · İsteğe bağlı**

| Hata | Doğru yaklaşım |
|---|---|
| Scoped service içinde yeni liste | Ortak store'u singleton olarak ayrı kaydet |
| Interface kaydı eksik | AddScoped ile interface ve uygulama eşleştir |
| Singleton scoped servisi tutuyor | Ömürleri uyumlu tasarla |
| List'i olduğu gibi döndürmek | Snapshot ve değiştirilemez veri/kopya kullan |
| Testler aynı store'u paylaşıyor | Her test yeni store kullansın |
| appsettings içine gerçek parola | Yerel User Secrets veya güvenli üretim sağlayıcısı |
| Ayarı değiştirip aynı çalışan process'te env beklemek | Yeni process başlat ve override'ı temizle |

## LeetCode 383 — Ransom Note

**İsteğe bağlı · Algoritma · Easy · C#**

> **İsteğe bağlı**
>
> [LeetCode — Ransom Note](https://leetcode.com/problems/ransom-note/) · C# dilini seç.

Bir metindeki karakterleri, ikinci metinde bulunan karakterleri en fazla mevcut sayıları kadar kullanarak oluşturup oluşturamayacağını belirle. Örneğin `aa` ve `ab` için false; `aa` ve `aab` için true. Frekans sayımı, tekrar eden kaynakları doğru yönetme ve sınır durumlarını düşünme becerisi kazandırır. Zorunlu çalışma süresine dahil değildir; hazır çözüm yok.
