# 7. Gün (2. Hafta, 2. Gün) — ASP.NET Core Web API, DTO ve Validation

8 Aralık 2026, Salı · C# / .NET 10 · 5 sa 20 dk net çalışma · 52 dk 24 sn video.

İlk controller tabanlı ürün API’sini oluştur; DTO ve doğrulama ile HTTP sözleşmesini uygula.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve hazırlık |
| 09.00–09.35 | ASP.NET Core ve proje kurulumu |
| 09.35–10.00 | Routing, OpenAPI ve ilk HTTP isteği |
| 10.00–10.20 | Mola |
| 10.20–11.00 | Ürün modeli ve GET uçları |
| 11.00–12.00 | POST, PUT ve DELETE |
| 12.00–13.00 | Öğle arası |
| 13.00–14.00 | DTO, model binding ve doğrulama |
| 14.00–15.00 | API istekleri ve kabul testi |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Video aralıkları yayımlanmış bölüm listelerinden hesaplanmıştır (1× hız; reklam ve duraklatma hariç). Yazılı kaynak süreleri çalışma bütçesidir. Bro Code’da bu konuları doğrudan kapsayan uygun ders doğrulanamadı; alternatif İngilizce kaynaklar kullanıldı. Video oynatımı ve C# örneklerinin derlenmesi doğrulanmadı. Bölüm listeleri: [freeCodeCamp zaman listesi](https://www.classcentral.com/course/freecodecamp-build-rest-apis-in-net-9-full-course-for-beginners-455823), [Frank Liu zaman listesi](https://www.clipzui.cc/?q=%23ASPNETCOREWEBAPI).

## ASP.NET Core ve proje kurulumu

**09.00–09.35 · Öğrenme · G01**

Bugün Day06'da tasarladığın ürün sözleşmesini gerçek HTTP isteklerine cevap veren bir uygulamaya dönüştüreceksin. Visual Studio ve .NET 10 kullanacağız. Veritabanı kurulmayacak.

> **Kritik — Önceki günün girdisi**
>
> Day06/docs/api-contract.md dosyasını aç. Ürünlerin beş operasyonunu ve doğrulama kurallarını bu projede koruyacaksın. 8. ve 9. gün aynı API üzerinde ilerleyecek.

### Çalışma sırası
- 09.00–09.05: GET, POST, PUT, DELETE ve 201/204/404 kodlarını hatırla.
- 09.05–09.13: Video bölümü (5:15), ardından kısa not.
- 09.13–09.23: Yazılı kaynağı oku.
- 09.23–09.35: Projeyi oluştur ve çalıştır.

> **Video · freeCodeCamp / Code A Future · EN**
>
> [Build REST APIs in .NET 9 — Getting started](https://www.youtube.com/watch?v=38GNKtclDdE&t=122s) — 02:02–07:17 · **5:15**. Proje şablonu ve dosyalar. Videoda .NET 9 var; sen .NET 10 kullan, SQL bölümüne geçme.

> **Yazılı kaynak · EN**
>
> [Microsoft — Create a controller-based web API](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?view=aspnetcore-10.0) — proje oluşturma ve controller bölümleri. EF Core adımlarını bugün yapma.

### Kurulum
Ana çalışma klasöründe PowerShell aç. Projeyi tek kök altında tut; ileride test projesi de eklenecek.

```powershell
dotnet new sln -n Shop -o Shop
cd Shop
dotnet new webapi --use-controllers -n Shop.Api -o Api -f net10.0
dotnet sln add Api/Shop.Api.csproj
dotnet run --project Api/Shop.Api.csproj --no-launch-profile --urls http://localhost:5077
```

Shop.slnx dosyasını Visual Studio'da aç. Terminalde Now listening on satırını bul. Örnekleri yerel HTTP portu 5077 ile çalıştıracağız; yalnız localhost üzerinde. Şablonda UseHttpsRedirection varsa bu HTTP eğitim ortamı için geçici olarak kaldır veya HTTPS profilini kullanıp bütün adresleri ona göre değiştir. Gerçek üretimde HTTPS gereklidir.

| Dosya | Sorumluluk |
|---|---|
| Program.cs | Servisleri kaydeder ve HTTP pipeline'ını kurar. |
| Controllers/ | HTTP isteklerine karşılık gelen action metotlarını içerir. |
| appsettings.json | Uygulama ayarlarını tutar. |
| Properties/launchSettings.json | Yerel çalıştırma profillerini içerir. |
| Shop.Api.csproj | SDK, hedef framework ve paket referansları. |

`AddControllers()` controller altyapısını kaydeder; `MapControllers()` attribute routing ile tanımlanan uçları bağlar. Minimal API ise MapGet gibi metotlarla doğrudan endpoint tanımlar.

## Routing, OpenAPI ve ilk HTTP isteği

**09.35–10.00 · Öğrenme · G02**

> **Video · Microsoft / Safia Abdalla · EN**
>
> [Testing .NET Web APIs with .http files](https://learn.microsoft.com/en-us/shows/back-end-web-development-with-dotnet-for-beginners/testing-dotnet-web-apis-with-http-files-backend-web-development-with-dotnet-for-beginners) — 00:29–05:23 · **4:54**. Sayfada 00:29 bölümünü seç. Video VS Code kullanıyor; Visual Studio'da .http dosyasındaki Send Request bağlantısını kullanabilirsin.

> **Yazılı kaynak · EN**
>
> [Microsoft — Create web APIs](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0) — ControllerBase, ApiController ve attribute routing. 5 dk.

### Öğretici örnek — farklı bir kaynak
Aşağıdaki örnek ürün görevinin çözümü değildir. Controller içindeki route ile HTTP metodunun nasıl birleştiğini görmek için kullan.

```csharp
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/ping")]
public class PingController : ControllerBase
{
    [HttpGet("{name}")]
    public IActionResult Get(string name)
    {
        return Ok(new { message = $"Hello {name}" });
    }
}
```

Controllers/PingController.cs dosyasına ekle. Sunucuyu yeniden başlat ve ikinci terminalden çalıştır:

```powershell
curl.exe -i http://localhost:5077/api/ping/Ayse
```

Beklenen: 200 ve `{"message":"Hello Ayse"}`. `Route` ortak adresi, `HttpGet` metodun adres ekini belirler. `[ApiController]` API'ye özgü davranışları etkinleştirir.

### G02 — İstek dosyasını hazırla
- Api klasöründe `requests.http` oluştur. İlk satırda `@baseUrl = http://localhost:5077` yaz. Altında `GET {{baseUrl}}/api/ping/Ayse` isteği ve `###` ayıracı olsun.
- Development ortamında şablondaki AddOpenApi / MapOpenApi mevcutsa `/openapi/v1.json` adresine istek gönder. `paths` altında ping adresini ara. Ortam Production ise OpenAPI'nin görünmemesi normaldir; sadece yerel deneme için Development profiliyle başlat.
- Ping örneğini doğruladıktan sonra ürün görevine geç. İstersen PingController'ı kaldır.

> **Uyarı — Atlanabilir deneme**
>
> OpenAPI belgesi veya Visual Studio .http gönderimi sorun çıkarırsa curl.exe ile ilerle. Swagger UI kurulumu bugün gerekli değildir.

## Ürün modeli ve GET uçları

**10.20–11.00 · Uygulama · G03**

> **Video · freeCodeCamp / Code A Future · EN**
>
> [Models, controller, in-memory list](https://www.youtube.com/watch?v=38GNKtclDdE&t=437s) — 07:17–12:40 · **5:23**. Model ve liste oluşturma. 5 dk yazılı kaynak, kalan 29:37 uygulama.

> **Yazılı kaynak · EN**
>
> [Microsoft Learn — Controller-based API training](https://learn.microsoft.com/en-us/training/modules/build-web-api-aspnet-core/) — Add a controller, read operations.

### Görev tanımı
Bir mağaza, ürün kataloğunu mobil uygulamaya açmak istiyor. İlk olarak istemci bütün ürünleri veya belirli ID'ye sahip bir ürünü okuyabilmelidir.

| Id | Name | Price (TL) | Category |
|---|---|---|---|
| 101 | Mouse | 250 | Electronics |
| 102 | Keyboard | 500 | Electronics |
| 103 | Notebook | 80 | Office |

### Dosyalar
- `Models/Product.cs`: Id (int), Name (string), Price (decimal), Category (string) özellikleri. Bu aşamada basit public get/set kullanabilirsin.
- `Controllers/ProductsController.cs`: `[ApiController]`, `[Route("api/products")]`, ControllerBase. Geçici olarak `private static` bir liste ve sonraki ID için sayaç kullan. Controller örneği her istekte yeniden oluşturulabildiği için listeyi instance alanı yapma.

### Gereksinimler ve kabul kriterleri
| İşlem | Beklenen |
|---|---|
| GET /api/products | 200; başlangıçtaki üç ürün JSON dizisi |
| GET /api/products/101 | 200; Mouse nesnesi |
| GET /api/products/999 | 404 |
| Liste boşsa | 200 ve [] |

`GetById(int id)` için `HttpGet("{id:int}")` kullan. ID eşleşmesini LINQ ile yapabilirsin. Tüm okuma metotları senkron kalmalı; bellekteki liste işlemi I/O değildir.

> **Kritik — Günün ana projesi**
>
> G03'teki model ve controller'ı sakla. G04 ve G05 bunları genişletecek; 8. gün listeyi store sınıfına taşıyacağız. Bugünkü statik liste yalnızca yerel, sıralı istek denemeleri içindir; thread-safe veya kalıcı değildir.

## POST, PUT ve DELETE

**11.00–12.00 · Uygulama · G04**

> **Video · freeCodeCamp / Code A Future · EN**
>
> [HTTP Methods — controller CRUD](https://www.youtube.com/watch?v=38GNKtclDdE&t=760s) — 12:40–32:42 · **20:02**. Yalnız bu aralık; SQL Server kurulumu bölümüne geçme.

> **Yazılı kaynak · EN**
>
> [Microsoft — Controller action return types](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types?view=aspnetcore-10.0) — IActionResult, ActionResult<T>, CreatedAtAction. 5 dk; kalan 34:58 kodlama.

### Görev tanımı
G03'te oluşturduğun ProductsController'a ürün ekleme, tam güncelleme ve silme özelliklerini kazandır. İstemci ürün ID'sini belirleyemez. DTO ayrımını öğleden sonra yapacağız; geçici olarak Product gövdesi kabul edilebilir ancak POST sırasında gelen Id'yi yok say.

### İş kuralları
- POST: Name ve Category boş/boşluk olamaz; Price negatif olamaz. Geçersiz istekte liste değişmesin. Sunucu ID üretir (ilk yeni ID 104); silinen ID yeniden kullanılmaz. Geçerli ürünü ekle ve GetById action'ına yönlendiren 201 CreatedAtAction sonucu üret.
- PUT: URL'deki id ile ürünü bul. Bulunamazsa 404; bulunursa yalnız Name, Price ve Category değerlerini değiştir. ID değişmemeli. Geçersiz alanlarda 400 dön ve eski değerleri koru. Başarılı güncellemede 204 dön.
- DELETE: ID mevcutsa sil ve 204 dön; değilse 404. Silme cevabında JSON gövdesi olmamalı.

### Kabul kriterleri
| İstek | Sonuç |
|---|---|
| POST Cable / 150 / Electronics | 201, Location yeni ürün adresi |
| PUT 101 / Mouse Pro / 300 / Electronics | 204; GET 101 yeni değerleri verir |
| PUT 999 / geçerli body | 404; yeni ürün oluşmaz |
| DELETE 103 | 204; sonra GET 103 → 404 |
| POST negatif fiyat | 400; liste sayısı değişmez |

İstekleri birer birer çalıştır. Yeni ürünün ID'sini response'dan al, elle varsayma. Sunucuyu yeniden başlatırsan bellek içi veri başlangıca döner.

## DTO, model binding ve doğrulama

**13.00–14.00 · Öğrenme ve uygulama · G05**

> **Video · Frank Liu · EN**
>
> [Web API Development — Model Binding and Data Annotations](https://www.youtube.com/watch?v=SsnpkRNhpmk&t=3077s) — 00:51:17–01:08:07 · **16:50**. Video .NET 8; controller model binding ve doğrulama kavramlarını izle, şablonu değiştirme.

> **Yazılı kaynak · EN**
>
> [Microsoft — Controller API tutorial](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?view=aspnetcore-10.0) — Prevent over-posting (DTO) bölümü; [Microsoft — Model validation](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-10.0) — Validation attributes ve API controller davranışı. 15 dk.

### Kavramlar
- DTO (Data Transfer Object), istemciye sunulan veri sözleşmesidir. Domain modeli ile aynı olmak zorunda değildir.
- Model binding, route/query/body verilerini C# parametrelerine ve nesnelerine dönüştürür. JSON serialization ise C# nesnesinin JSON biçimine çevrilmesidir.
- `[ApiController]`, geçersiz model state durumunda action çalışmadan 400 ValidationProblemDetails üretebilir. `[Required]` ve `[Range]` gibi öznitelikler doğrulama kurallarını tanımlar.

### Öğretici örnek — müşteri kaydı
```csharp
using System.ComponentModel.DataAnnotations;

public class RegisterCustomerRequest
{
    [Required]
    public string? Name { get; set; }

    [Required]
    [Range(1, 120)]
    public int? Age { get; set; }
}
```
Nullable `int?` ile alanın gönderilmemesi, sıfır gönderilmesinden ayrılır. `[Required]` eksik değeri reddeder. Bu sınıf ürün projesine eklenmek zorunda değildir.

### G05 — Ürün sözleşmesini ayır
İstemcinin gönderdiği JSON ile sunucunun sakladığı Product modelini ayır. 8. gün aynı DTO'lar kullanılacak.

| Dosya | İçerik |
|---|---|
| Dtos/CreateProductRequest.cs | Name, Price, Category; Id yok |
| Dtos/UpdateProductRequest.cs | Aynı üç düzenlenebilir alan; Id yok |
| Dtos/ProductResponse.cs | Id, Name, Price, Category |

- Request alanları zorunlu olmalı; Name ve Category boşluk dahil boş değerleri reddetsin. Price için `decimal?`, Required ve decimal Range veya açık model doğrulaması kullan. Fiyatın 0 olması geçerlidir, alanın hiç gönderilmemesi geçersizdir.
- POST ve PUT action'larının parametrelerini ilgili request DTO'suna değiştir. Geçerli DTO'yu Product nesnesine eşle. GET ve başarılı POST yanıtlarında ProductResponse kullan.
- Alan doğrulaması başarısızken listeye yazma. Yanıt JSON'unda camelCase alan adlarını kontrol et. Bilinmeyen JSON alanları varsayılan olarak yok sayılabilir; istemci id gönderse dahi yeni kimliği sunucu üretmelidir.

### Kabul kriterleri
| JSON örneği | Beklenen POST |
|---|---|
| {"name":"Cable","price":150,"category":"Electronics"} | 201 |
| {"name":"Cable","price":0,"category":"Electronics"} | 201 |
| {"name":"Cable","category":"Electronics"} | 400 |
| {"name":" ","price":10,"category":"Office"} | 400 |
| {"name":"Pen","price":-1,"category":"Office"} | 400 |

Video 16:50 ve okuma 15:00 sonrasında kalan 28:10 içinde DTO'ları oluştur, metotları düzenle ve geçerli/hatalı POST ile kontrol et.

## API istekleri ve kabul testi

**14.00–15.00 · Uygulama · G06**

> **Yazılı kaynak · EN**
>
> [Microsoft — Use .http files in Visual Studio](https://learn.microsoft.com/en-us/aspnet/core/test/http-files?view=aspnetcore-10.0) — Request syntax ve variables; 5 dk.

### İstek örneği
```http
@baseUrl = http://localhost:5077

GET {{baseUrl}}/api/products
Accept: application/json

###
```

### Görev tanımı
API'yi dışarıdan kullanan bir istemci gibi test et. Tüm isteklerini `Api/requests.http` içinde ayrı `###` bölümlerinde sakla. Sonuçları `Shop/docs/day07-http-results.md` dosyasına status, body ve gerektiğinde Location bilgisiyle yaz.

| Sıra | Senaryo | Beklenen |
|---|---|---|
| 1 | GET tüm ürünler | 200, 3 başlangıç kaydı |
| 2 | POST Cable, 150, Electronics | 201, ID ve Location |
| 3 | GET Location adresi | 200, aynı ürün |
| 4 | POST fiyat -1 | 400; errors alanı |
| 5 | POST price yok | 400 |
| 6 | PUT yeni ürünün fiyatını 175 yap (tüm alanlarla) | 204; sonraki GET 175 |
| 7 | DELETE yeni ürün | 204, gövde yok |
| 8 | GET silinen ID | 404 |
| 9 | PUT bulunmayan ID | 404; yeni kayıt yok |

Başlangıç verilerini sıfırlamak için sunucuyu bir kere yeniden başlat. Sonra sıralı istekler boyunca açık tut. En az beş kayıtlı deneme zorunlu; hedef dokuz senaryonun tamamıdır. 5 dk hazırlık, 40 dk deneme ve hata düzeltme, 10 dk kayıt (okuma dahil toplam 60 dk).

> **Uyarı — Ek deneme**
>
> Zaman kalırsa bütün ürünleri silip boş listeyi test et. Swagger UI ve PATCH sonraya bırakılabilir; bugünkü beş temel endpoint'i tamamlamaya öncelik ver.

## Git ve teslim

**15.20–15.30 · Teslim**

- Shop kökünde `dotnet build` çalıştır. README'ye çalıştırma komutunu, portu, bellek içi verinin sıfırlanacağını ve tek istemcili eğitim sınırlamasını yaz.
- Git kökünden Shop kaynaklarını stage et; bin/obj ve IDE geçici dosyaları için .gitignore kullan. Başka günlerin staged değişikliklerini karıştırma.
```powershell
git status
git add -- Shop
git diff --cached
git commit -m "Implement product CRUD API with DTO validation"
```
> **Kritik — Sonraki günün girdisi**
>
> Shop.Api, DTO'lar, requests.http ve deneme sonuçlarını sakla. 8. gün controller'daki iş mantığını servise taşıyacağız; yeni API yazmayacağız.

## Gün sonu sınavı

**15.30–16.00 · Bağımsız değerlendirme**

10 dk teori, 15 dk kodlama, 5 dk cevaplarını saklama. Kaynak veya yapay zekâ kullanmadan çöz. Cevap anahtarı yok.

### Teori — 50 puan
1. AddControllers ile MapControllers arasındaki fark nedir?
2. ControllerBase ve `[ApiController]` hangi amaçla kullanılır?
3. Neden POST request DTO'sunda Id bulunmaz?
4. Model binding ve serialization farkını açıkla.
5. CreatedAtAction ve NoContent hangi HTTP davranışlarını sağlar?

### Uygulama — 50 puan
Ayrı bir `BooksExamController` ile iki kitap okuma ucu oluştur. Sabit veriler: 1/DDD/300 sayfa, 2/SQL/180 sayfa. GET `/api/exam-books` bütün kitapları, GET `/api/exam-books/{id}` tek kitabı dönsün. Bilinmeyen ID için 404 ver. Controller ve routing (15), JSON liste (10), tek kayıt (15), 404 (10). Sınav kodunu sakla, ana Products API davranışını değiştirme.

## Kavram sözlüğü

**Başvuru · İsteğe bağlı**

| Terim | Anlamı |
|---|---|
| Hosting / Kestrel | Uygulamanın çalışması ve HTTP isteklerini dinleyen sunucu |
| Controller / Action | HTTP davranışlarını gruplayan sınıf / istek işleyen metot |
| Attribute routing | Özniteliklerle HTTP adresi tanımlama |
| DTO | Katmanlar arası veri taşıyan sözleşme nesnesi |
| Model binding | İstek verilerini C# parametrelerine dönüştürme |
| Validation | Girdinin kuralları karşılayıp karşılamadığını kontrol etme |
| OpenAPI | API uçlarını makine tarafından okunabilir biçimde açıklayan standart |
| Over-posting | İstemcinin değiştirmemesi gereken alanları da göndermesi |

## Sık yapılan hatalar

**Başvuru · İsteğe bağlı**

| Hata | Doğru yaklaşım |
|---|---|
| List instance alanında | Geçici statik liste veya sonraki gün singleton store |
| POST'ta istemci Id'sini kullanmak | Sunucu üretmeli |
| CreatedAtAction yanlış route parametresi | GetById imzası ve route value adı eşleşmeli |
| Price eksik olunca 0 kabul etmek | Nullable değer ve Required kullan |
| 204 ile gövde dönmek | NoContent kullan |
| Port yanlış veya HTTPS redirect | Terminalde listening adresini ve profili kontrol et |
| Her action'a async eklemek | Gerçek I/O yoksa senkron bırak |

## LeetCode 27 — Remove Element

**İsteğe bağlı · Algoritma · Easy · C#**

> **İsteğe bağlı**
>
> [LeetCode — Remove Element](https://leetcode.com/problems/remove-element/) · Günlük çalışma ve sınav süresine dahil değil.

Bir tamsayı dizisinden belirtilen değere eşit bütün elemanları kaldıracak bir algoritma geliştir. Platform dizinin ilk k elemanını kontrol eder; k kalan eleman sayısıdır. Örneğin `[3,2,2,3]`, val=3 için k=2 ve ilk iki eleman 2,2 olmalı. Bu problem ürün silme davranışından farklı olarak bir diziyi yerinde değiştirme becerisini geliştirir. C# dilini seç, hazır çözüm kullanma.
