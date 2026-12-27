# 9. Gün (2. Hafta, 4. Gün) — Middleware, logging ve merkezi hata yönetimi

10 Aralık 2026, Perşembe · C# / .NET 10 · 5 sa 20 dk net çalışma · 8 dk 08 sn video.

İstek akışını gözlemle; güvenli hata yanıtları ve gerçek async I/O ekle.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve hazırlık |
| 09.00–09.40 | Middleware ve request pipeline |
| 09.40–10.00 | Middleware sırası ve short-circuit |
| 10.00–10.20 | Mola |
| 10.20–11.20 | Request logging ve süre ölçümü |
| 11.20–12.00 | ProblemDetails ve merkezi 500 yönetimi |
| 12.00–13.00 | Öğle arası |
| 13.00–14.00 | 400, 404 ve 409 hata sözleşmesi |
| 14.00–15.00 | Gerçek async I/O ve CancellationToken |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Regresyon, Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Video aralıkları yayımlanmış bölüm listelerinden hesaplanmıştır (1× hız; reklam ve duraklatma hariç). Yazılı kaynak süreleri çalışma bütçesidir. Bro Code’da bu konuları doğrudan kapsayan uygun ders doğrulanamadı; alternatif İngilizce kaynaklar kullanıldı. Video oynatımı ve C# örneklerinin derlenmesi doğrulanmadı.

## Middleware ve request pipeline

**09.00–09.40 · Öğrenme · G01**

> **Kritik — 8. günün projesi gerekli**
>
> Shop solution'ını kullan. ProductService, singleton store, ProductsController ve testler çalışıyor olmalı. Bugün API sözleşmesini değiştirmeden ortak HTTP davranışları ekleyeceksin. Önce dünkü testleri çalıştır ve çalışan sürümü sakla.

### Çalışma sırası
- 09.00–09.10: DI ve HTTP durum kodlarını hatırla; `dotnet test` çalıştır.
- 09.10–09.15: Video 2:32 ve not alma 2:28.
- 09.15–09.25: Yazılı kaynak.
- 09.25–09.40: Öğretici örneği dene ve istek akışını çiz.

> **Video · Microsoft / Safia Abdalla · EN**
>
> [.NET API Middleware for common functionality](https://learn.microsoft.com/en-us/shows/back-end-web-development-with-dotnet-for-beginners/dotnet-api-middleware-for-common-functionality-backend-web-development-with-dotnet-for-beginners) — 00:00–02:32 · **2:32**. Middleware tanımı ve ortak davranış.

> **Yazılı kaynak · EN**
>
> [Microsoft — ASP.NET Core middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-10.0) — pipeline, ordering ve short-circuit.

Middleware, HTTP isteği controller'a ulaşmadan önce veya yanıt dönerken çalışan bir bileşendir. Her bileşen sonraki adımı çağırabilir (`await next(...)`) ya da yanıtı kendisi üretip zinciri durdurabilir. Sıralama önemlidir: A → B → controller → B → A.

### Öğretici örnek — Program.cs
`builder.Build()` sonrasında elde edilen app üzerinde, MapControllers/Run öncesinde geçici olarak kullan:
```csharp
app.Use(async (context, next) =>
{
    Console.WriteLine("Before");
    await next(context);
    Console.WriteLine("After");
});
```
GET `/api/products/101` gönder. Konsolda Before ve After satırlarını gör. Bu örnek logging görevinin çözümü değildir. Denemeden sonra geçici middleware'i kaldır.

## Middleware sırası ve short-circuit

**09.40–10.00 · Uygulama · G02**

### Görev tanımı
İki geçici middleware ekleyip işlem sırasının neden önemli olduğunu gözlemle. Program.cs içindeki diğer servis ve controller kayıtlarını koru.

- A bileşeni sonraki adımdan önce `A-start`, dönüşte `A-end` yazsın.
- B bileşeni aynı biçimde `B-start` ve `B-end` yazsın.
- GET `/api/products` gönder ve sıralamayı kaydet.
- B içinde yalnız `/api/lab-stop` isteğinde 403 status ve `Blocked for training` metni döndür; bu dalda next'i çağırma. Diğer tüm adreslerde next çağrılsın. B-end yalnız next'ten dönen normal dalda yazılsın.
- İki middleware'in yerini değiştir; aynı iki isteği yeniden gönder ve farkı docs/day09-results.md'ye yaz.

| Senaryo | Beklenen |
|---|---|
| A, B, normal GET | A-start, B-start, B-end, A-end; 200 |
| A, B, /api/lab-stop | A-start, B-start, A-end; 403 |
| B, A, /api/lab-stop | B-start; 403; A çalışmaz |

Deneme sonunda A/B ve lab-stop dalını kaldır. Bu yalnızca pipeline deneyi; gerçek yetkilendirme mekanizması değildir.

## Request logging ve süre ölçümü

**10.20–11.20 · Öğrenme ve uygulama · G03**

> **Video · Microsoft / Safia Abdalla · EN**
>
> [.NET API Middleware — custom middleware and ordering](https://learn.microsoft.com/en-us/shows/back-end-web-development-with-dotnet-for-beginners/dotnet-api-middleware-for-common-functionality-backend-web-development-with-dotnet-for-beginners) — 07:09–12:45 · **5:36**. Sayfada 07:09 bölümünü seç. Önce custom middleware, sonra sıralama.

> **Yazılı kaynak · EN**
>
> [Microsoft — Write custom middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/write?view=aspnetcore-10.0) — RequestDelegate ve InvokeAsync; [Microsoft — Logging](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/logging/?view=aspnetcore-10.0) — log levels ve message templates. 12 dk.

### Öğretici örnek — structured logging
```csharp
logger.LogInformation("Processed {Count} items", 3);
```
Bu ifade yalnızca metin üretmekle kalmaz; Count alanını ayrı yapılandırılmış değer olarak log sağlayıcısına iletir. String interpolation ile her şeyi tek mesaja birleştirmekten farklıdır. Süre ölçmek için `System.Diagnostics.Stopwatch.StartNew()` kullanabilirsin.

### G03 — RequestTimingMiddleware
| Dosya | Sorumluluk |
|---|---|
| Api/Middleware/RequestTimingMiddleware.cs | Her HTTP isteğinin süresini ve sonucunu loglar |
| Api/Program.cs | Middleware'i pipeline'a ekler |

- Constructor `RequestDelegate next` ve `ILogger<RequestTimingMiddleware>` alsın. `InvokeAsync(HttpContext context)` ile istek işlenebilsin.
- Süreyi next çağrısından önce başlat, next'i await et, ardından süreyi ölç. Structured log alanları: HTTP method, path (query string yok), status, elapsed milliseconds.
- Middleware'i `app.UseMiddleware<RequestTimingMiddleware>()` ile kaydet. G04'te exception handler'ı bu ölçüm middleware'inin içine yerleştireceğiz; böylece normal olarak işlenen 500 de son status ile loglanır.
- Beklenmeyen exception'ı yakalayıp 200'e dönüştürme. Hata merkezi handler'a bırakılmalı. G04 öncesinde logda yalnız normal tamamlanan istekleri kontrol et.

| İstek | Logda bulunması gereken |
|---|---|
| GET /api/products/101 | GET, /api/products/101, 200, süre >= 0 |
| GET /api/products/999 | GET, /api/products/999, 404, süre >= 0 |
| POST geçersiz JSON | POST, /api/products, 400, süre >= 0 |

> **Kritik — Gizli veri güvenliği**
>
> Authorization, Cookie, request/response body, query string ve gerçek sırları loglama. Bugünkü path'ler yalnız kontrollü ürün adresleri. Gerçek üretim uygulamasında path içindeki hassas değerler de maskelenmeli veya route template kullanılmalı.

5:36 video + 12 dk okuma + 7:24 örnek inceleme + 35 dk uygulama = 60 dk.

## ProblemDetails ve merkezi 500 yönetimi

**11.20–12.00 · Öğrenme ve uygulama · G04**

> **Yazılı kaynak · EN**
>
> [Microsoft — Handle errors in ASP.NET Core APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0) — Exception handler, Problem details; [Microsoft — Handle errors in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0) — Production ve Developer Exception Page. 12 dk.

ProblemDetails, HTTP hatalarını status, title, type, gerektiğinde detail ve ek alanlarla tutarlı biçimde ifade eder. ValidationProblemDetails buna alan bazlı `errors` ekler. 500, beklenmeyen sunucu hatasıdır; hata mesajının veya stack trace'in istemciye gönderilmesi gerekmez.

### Öğretici yapılandırma parçaları
```csharp
// builder.Build() öncesinde:
builder.Services.AddProblemDetails();
```
```csharp
// builder.Build() sonrasında, endpoint'lerden önce:
app.UseExceptionHandler();
app.UseStatusCodePages();
```
Bu parçalar framework'ün temel yapılandırmasını gösterir. Sıralamayı kendi Program.cs dosyana uygun kur. RequestTimingMiddleware'i UseExceptionHandler'dan önce ekle; handler controller'da oluşan istisnayı yanıt tamamlanmadan işleyebilsin. UseStatusCodePages gövdesi olmayan hata durumları için devreye girer, mevcut validation body'yi değiştirmemelidir.

### G04 — Beklenmeyen hatayı doğrula
- Yerel eğitim için geçici `LabErrorsController` oluştur. GET `/api/lab-errors/crash` içinde `InvalidOperationException("Training internal error")` fırlat. Bu uç gerçek API'nin parçası değildir.
- Api klasöründen aşağıdaki komutla Production ortamında başlat. Development'taki ayrıntılı hata sayfasının yerel hata ayıklama amaçlı olduğunu bil; üretim yanıtında kullanılmamalı. Aynı terminalde DOTNET_ENVIRONMENT farklı ayarlanmışsa onu da temizle/uyumlu yap.
```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Production'
dotnet run --no-launch-profile --urls http://localhost:5077
```
- Ayrı terminalden `curl.exe -i -H "Accept: application/json" http://localhost:5077/api/lab-errors/crash` gönder. 500, ProblemDetails JSON ve timing logunda son status 500 bekle. Yanıtta Training internal error, stack trace veya dosya yolu bulunmamalı.
- Testi bitirince geçici crash endpoint'ini kaldır. Hata ayrıntılarını yalnız güvenli sunucu loglarında incele.

> **Uyarı — Yerel hata ayıklama**
>
> Development'ta Developer Exception Page kullanımı ayrı bir denemedir; yetişmezse atlanabilir. Production 500 kontrolü zorunlu. Response başladıktan sonra her exception'ın yeni bir ProblemDetails yanıtına çevrilmesi mümkün değildir; bugün henüz yanıt başlamamış örneği test ediyoruz.

## 400, 404 ve 409 hata sözleşmesi

**13.00–14.00 · Ana proje · G05**

> **Kritik — API sözleşmesini koru**
>
> 7. günün DTO'ları ve 8. günün service/store ayrımı üzerinde çalış. 400, 404 ve 500'ü tek bir HTTP 200 içine gizleme. Ürün adının benzersiz olması Day06 sözleşmesinde zorunlu değildir; 409 üretmek için yeni iş kuralı uydurma.

### Görev tanımı
İstemciler hatanın geçersiz girdiden mi, bulunamayan kaynaktan mı yoksa sunucudaki beklenmeyen hatadan mı kaynaklandığını anlayabilmelidir. Mevcut ürün davranışlarına tutarlı hata yanıtları ekle.

### İş kuralları
- Eksik veya geçersiz DTO: `[ApiController]` model validation mekanizmasının 400 yanıtı korunmalı.
- Serviste beklenen geçersiz iş girdisi: yalnız o bilinen validasyon hatasını 400 ProblemDetails/ValidationProblem olarak eşle. Genel tüm exception'ları 400'e dönüştürme.
- Ürün bulunamazsa GetById, Update ve Delete 404 dönmeli. Controller'ın Problem/NotFound davranışları ve AddProblemDetails ile tutarlı JSON yanıtı kontrol et.
- Beklenmeyen exception action içinde genel catch ile gizlenmemeli; G04 merkezi handler 500 üretsin.

### 409 için ayrı tasarım denemesi
409, geçerli bir isteğin kaynağın mevcut durumuyla çakışmasıdır. Örneğin zaten ödenmiş siparişi tekrar ödeme talebi. Bugün sipariş API'si kodlanmayacak. Yerel, geçici `LabConflictController` içinde sabit ödenmiş sipariş senaryosu için POST `/api/lab-conflict/pay` ucu tasarla; `Problem` ile statusCode 409 ve güvenli bir title dönsün. Bir kere dene, ardından bu controller'ı kaldır. Bu deneme ürün kurallarına ek özellik getirmez.

### Kabul kriterleri
| Senaryo | Beklenen |
|---|---|
| POST fiyat -1 / boş ad | 400 ve errors |
| GET ID 999 | 404, JSON problem yanıtı |
| PUT ID 999 geçerli gövde | 404; yeni kayıt oluşmaz |
| DELETE mevcut ürün | 204, gövde yok |
| Yerel lab-conflict | 409 ve problem status 409 |
| Önceki 500 denemesi | 500, iç ayrıntı yok |

İsteklerde Accept: application/json kullan. Hata yanıtındaki status, gerçek HTTP status ile aynı olmalı. Validation errors ile normal ProblemDetails aynı alan setini birebir taşımak zorunda değildir. 10 dk okuma, 35 dk düzenleme ve deneme, 15 dk sonuç kaydı.

> **Yazılı kaynak · EN**
>
> [Microsoft — Create web APIs: problem details](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0) ve [Handle errors in ASP.NET Core APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0).

## Gerçek async I/O ve CancellationToken

**14.00–15.00 · Uygulama · G06**

> **Yazılı kaynak · EN**
>
> [Microsoft — File.ReadAllTextAsync](https://learn.microsoft.com/en-us/dotnet/api/system.io.file.readalltextasync?view=net-10.0) — cancellationToken overload; [Microsoft — HttpContext.RequestAborted](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/use-http-context?view=aspnetcore-10.0) — RequestAborted. 10 dk.

### Öğretici örnek — dosya okuma
```csharp
static async Task<string> ReadMessageAsync(
    string path, CancellationToken token)
{
    return await File.ReadAllTextAsync(path, token);
}
```
Bu gerçek asenkron dosya I/O'sudur. `Task.Run` ile sarmalamaya gerek yoktur. Bellek içi CRUD metotları senkron kalır.

### G06 — Mağaza duyurusu endpoint'i
Katalog istemcisi mağazanın kısa duyurusunu sunucudan almak istiyor. Duyuru sunucuda sabit bir metin dosyasında bulunuyor; dosyayı her istekte asenkron oku. Bu küçük örnek ana ürün API'sini değiştirmez.

| Dosya | Sorumluluk |
|---|---|
| Api/Data/announcement.txt | `Welcome to Demo Shop` metni |
| Api/Controllers/AnnouncementsController.cs | GET /api/announcements/current |

- Controller constructor üzerinden IWebHostEnvironment alabilir. Dosyanın yolunu ContentRootPath + Data + announcement.txt ile oluştur (Path.Combine). İstemciden dosya yolu alma.
- Action `async Task<IActionResult>` dönsün ve CancellationToken parametresi alsın. ASP.NET Core bunu isteğin iptal token'ıyla bağlar. Alternatif olarak HttpContext.RequestAborted kullan.
- File.ReadAllTextAsync çağrısına token'ı geçir. Başarılı durumda 200 ve message alanı dön. Dosya yoksa sunucu yapılandırma hatası kabul edip merkezi 500 yönetimine bırak; gerçek dosya yolu istemciye gösterilmemeli.
- Dosya çok hızlı okunabileceği için gerçek iptali her seferinde gözlemleyemeyebilirsin. Yerel denemede okumadan önce `await Task.Delay(2000, token)` ekleyip isteği erken iptal et; denemeden sonra yapay gecikmeyi kaldır. OperationCanceledException'ı genel 500 olarak bilerek dönüştürme; istemci bağlantısı kapanınca yanıtı teslim etmek zaten mümkün olmayabilir.

```powershell
curl.exe -i http://localhost:5077/api/announcements/current
# Geçici 2 saniye gecikme açıkken:
curl.exe --max-time 1 http://localhost:5077/api/announcements/current
```

| Deneme | Beklenen |
|---|---|
| Dosya mevcut | 200, message doğru |
| Dosyayı geçici yeniden adlandır | 500, güvenli problem yanıtı; sonra dosyayı geri yükle |
| 2 saniye gecikme + istemci 1 saniyede vazgeçer | curl zaman aşımı; token aktarımı kodda görünür |

10 dk okuma + 10 dk örnek + 30 dk uygulama + 10 dk test. Debugger ile iptal akışını incelemek isteğe bağlı; sonuçları gözlemlediğin kadar kaydet.

## Regresyon, Git ve teslim

**15.20–15.30 · Teslim**

- Shop kökünde dotnet test çalıştır. 8. günün altı servis testi başarılı olmalı. 400/404/500 ve süre logu için docs/day09-results.md'ye gerçek gözlemleri yaz. Geçici crash, conflict ve short-circuit endpoint'leri kaldırılmış olmalı; 7. günkü CRUD istekleri çalışmaya devam etmeli.
- README'de middleware sırasını, Production çalıştırma komutunu ve gizli bilgi loglamama kuralını belirt. Day10 integration test çalışması için çalışan Shop solution ve requests.http dosyasını sakla.
```powershell
git status
git add -- Shop
git diff --cached
git commit -m "Add request logging and centralized API errors"
```
Git kökünden çalış; ayrı staged değişiklikleri, gerçek sırları ve geçici logları dahil etme.

## Gün sonu sınavı

**15.30–16.00 · Bağımsız değerlendirme**

10 dk teori, 15 dk uygulama, 5 dk kayıt. Kaynak ve yapay zekâ olmadan çöz.
### Teori — 50 puan
1. Middleware'in next çağrısı ve short-circuit davranışı nedir?
2. Exception handler neden endpoint'ten önce yerleştirilir?
3. 400, 404, 409 ve 500 farkını birer örnekle anlat.
4. Structured logging nedir? Neden Authorization header loglanmamalıdır?
5. RequestAborted token'ını gerçek I/O'ya iletmek ne sağlar?
### Uygulama — 50 puan
Geçici `ExamHeaderMiddleware` yaz. Normal isteklerde sonraki bileşeni çağırmadan önce `X-Training: day09` response header'ını eklesin. `/api/exam-stop` isteğinde 400 ve basit güvenli problem metni/JSON üretip next'i çağırmasın. Normal GET /api/products 200 davranışını korumalı. Middleware sınıfı (15), doğru header (10), next ve short-circuit (15), iki HTTP denemesi (10). Sınav kodunu sakla; geçici middleware'i ana pipeline'dan çıkar. Cevap anahtarı yok.

## Kavram sözlüğü

**Başvuru · İsteğe bağlı**

| Terim | Anlamı |
|---|---|
| Pipeline | İstekten yanıta uzanan middleware zinciri |
| RequestDelegate | Sonraki HTTP işlem adımını temsil eden delegate |
| Short-circuit | Sonraki adımı çağırmadan yanıt üretme |
| Structured logging | Log mesajındaki değerlerin ayrı alanlar olarak saklanması |
| ProblemDetails | HTTP hata ayrıntıları için standart biçim |
| ValidationProblemDetails | Alan bazlı doğrulama hatalarını da içeren biçim |
| Exception handler | Beklenmeyen istisnaları merkezi işleyen bileşen |
| RequestAborted | İstemcinin isteği iptal etmesini bildiren token |

## Sık yapılan hatalar

**Başvuru · İsteğe bağlı**

| Hata | Doğru yaklaşım |
|---|---|
| next'i çağırmayı unutmak | Yalnız bilinçli short-circuit dalında çağırma |
| Exception handler'ı endpoint sonrasına koymak | Handler ilgili endpoint'leri sarmalamalı |
| Tüm exception'ları 400 saymak | Yalnız beklenen iş hatalarını eşle; diğerleri 500 |
| 500'de stack trace dönmek | Production'da güvenli ProblemDetails |
| Header ve body'nin tamamını loglamak | İzinli, sınırlı log alanları |
| Log status'u next'ten önce okumak | Normal/merkezi işlenmiş yanıt sonrasında ölç |
| File.ReadAllText senkron çağırmak | Gerçek async API ve token kullan |
| İptal sonrası başarı yanıtı uydurmak | İptal durumunu gerçek davranışa göre ele al |

## LeetCode 704 — Binary Search

**İsteğe bağlı · Algoritma · Easy · C#**

> **İsteğe bağlı**
>
> [LeetCode — Binary Search](https://leetcode.com/problems/binary-search/) · C# dilini seç.

Artan sıralı, benzersiz tam sayı dizisinde hedef sayının indeksini bul; yoksa -1 döndür. Örneğin `[-1,0,3,5,9,12]`, hedef 9 için 4; hedef 2 için -1. Bu problem sıralı veride doğrusal arama yerine arama aralığını daraltan bir bakış açısı kazandırır. Hedef O(log n) zaman. Günlük süreye dahil değil, çözüm kodu yok.
