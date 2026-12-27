# Backend Academy — Gün 05

---

*HAFTA 01 / GÜN 05 · 4 ARALIK 2026 CUMA*

## Async/await ve haftalık değerlendirme

Asenkron I/O, bağımsız işlemler, iptal yönetimi ve ilk haftanın uygulama sınavı.

- **ÇALIŞMA:** 09.00–16.00
- **NET SÜRE:** 5 sa 20 dk
- **VİDEO:** 27 dk 56 sn

### Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Hazırlık |
| 09.00–09.15 | Haftanın kısa tekrarı · Tekrar |
| 09.15–10.00 | Task, async ve await · Öğrenme · G01 |
| 10.00–10.20 | Mola |
| 10.20–10.55 | Asenkron dosya okuma ve yazma · Öğrenme · G02 |
| 10.55–11.25 | Task.WhenAll ve eş zamanlı işlemler · Öğrenme · G03 |
| 11.25–12.00 | İptal ve istisna yönetimi · Öğrenme · G04 |
| 12.00–13.00 | Öğle arası |
| 13.00–14.00 | Sipariş raporunu dışa aktar · Ana proje · G05 |
| 14.00–14.40 | Bağımsız yeterlilik sınavı · Haftalık sınav |
| 14.40–15.00 | Debugger ve test sonuçları · İnceleme |
| 15.00–15.20 | Mola |
| 15.20–15.40 | Çalışan sürümü kaydet · Git |
| 15.40–16.00 | Haftanın kapanışı · Değerlendirme |
| 16.00 sonrası | Paydos |

Video süreleri 1× hızda, yayınlanan bölüm süreleri ve zaman işaretlerine göre hesaplanmıştır; reklamlar ve duraklatmalar dahil değildir. Yazılı kaynak süreleri çalışma bütçesidir. Bro Code’da uygun bir async dersi doğrulanamadığı için alternatif İngilizce kaynaklar seçildi.

---

*09.00–09.15 · Tekrar*

## Haftanın kısa tekrarı

Önceki dört günde öğrendiğin C# ve tasarım bilgilerini hatırla; yeni konuya geçmeden önce çalışma ortamını hazırla.

### İlk 8 dakika

- Notlarına bakmadan List, Dictionary ve HashSet arasındaki farkları birer örnekle açıkla.
- Order ve OrderItem sınıflarının sorumluluklarını anlat. Order.Pay metodunun neden IPaymentMethod aldığını hatırla.
- Bir xUnit testinde Arrange, Act ve Assert aşamalarının neyi ifade ettiğini düşün.

### Son 7 dakika

Visual Studio terminalinde ana çalışma klasörüne geç. Bugünkü küçük denemeler için ayrı bir konsol projesi oluştur. Öğleden sonraki ana proje ve sınav için Day04 çözümünü de erişilebilir tut.

**PowerShell**

```powershell
cd D:\Programlar\Projects\custom_projects\backend_preperation
dotnet new console -n Day05.Labs -f net10.0
cd Day05.Labs
dotnet run
```

Day04 solution dosyasını aç ve mevcut testlerin durumunu `dotnet test` ile kontrol et. Başarısız test varsa not al; yeni özellik yüzünden oluşmuş gibi değerlendirme. Uzun süren eski hataları bu kısa tekrar bloğunda çözmeye çalışma.

---

*09.15–10.00 · Öğrenme · G01*

## Task, async ve await

Bir işlemin bitmesini beklerken çağıran thread’i gereksiz yere bloke etmeden program akışını yönetmeyi öğren.

### Kaynakları sırayla çalış

Video 9 dk 21 sn · Okuma 10 dk · Örnek ve görev 25 dk 39 sn

**Video:** [Microsoft — Introduction to Async, Await, and Tasks](https://learn.microsoft.com/en-us/shows/c-advanced/introduction-to-async-await-and-tasks--c-advanced-5-of-8)

00:00–03:45 · tamamı · 3 dk 45 sn · EN

**Video:** [Microsoft — Distinguish Asynchronous and Multi-Threading](https://learn.microsoft.com/en-us/shows/c-advanced/distinguish-asynchronous-and-multi-threading--c-advanced-8-of-8)

00:00–05:36 · tamamı · 5 dk 36 sn · EN

**Yazılı kaynak:** [Microsoft Learn — Asynchronous programming](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)

“Don’t block, await instead” bölümünü oku.

**Yazılı kaynak:** [Microsoft Learn — Asynchronous programming scenarios](https://learn.microsoft.com/en-us/dotnet/standard/async-in-depth)

I/O-bound ve CPU-bound işlemleri karşılaştır.

### Temel kavramlar

| Kavram | Ne anlama gelir? |
| --- | --- |
| Task | Bir işlemin tamamlanmasını ve durumunu temsil eder. Değer döndürmesi gerekmez. |
| Task<T> | Tamamlandığında T türünde sonuç sağlayabilen işlemdir. |
| async | Metotta await kullanılabilmesini sağlar. Tek başına yeni thread başlatmaz. |
| await | İşlem tamamlanmadıysa metodu askıya alır; beklerken thread’i bloke etmez. İşlem tamamlanınca devam eder. |
| I/O-bound | Dosya, ağ veya veritabanı yanıtı bekleyen işlemler. |
| CPU-bound | Hesaplama gücü gerektiren işlemler. |

### Öğretici örnek

**C#**

```csharp
Task<string> pending = PrepareMessageAsync();
Console.WriteLine("Başka bir işlem yapılıyor.");
string message = await pending;
Console.WriteLine(message);

async Task<string> PrepareMessageAsync()
{
    await Task.Delay(1000);
    return "Mesaj hazır.";
}
```

Metot ilk tamamlanmamış await noktasına kadar çalışır. Çağıran kod bu sırada başka bir iş yapabilir. Task.Delay yalnızca beklemeyi simüle eder; gerçek bir ağ veya dosya işlemi değildir.

### G01 · Asenkron ürün sorgusu

Bir mağaza uygulamasında ürün bilgisi harici bir servis tarafından sağlanıyor. Servis henüz mevcut olmadığı için yanıt süresini iki saniyelik gecikmeyle simüle eden bir metot geliştir.

- `GetProductAsync(int productId)` adlı, `Task<string>` döndüren bir metot yaz.
- 101 için Mouse, 102 için Keyboard, diğer ID’ler için Product not found döndür.
- Metodu çağırdıktan sonra, await etmeden önce konsola “Sorgu devam ediyor” yaz. Sonucu await ile al ve konsola yazdır.
- Her çağrı için Task.Delay(2000) kullan; Thread.Sleep, .Result ve .Wait() kullanma.

| Girdi | Beklenen sonuç |
| --- | --- |
| 101 | Mouse |
| 102 | Keyboard |
| 999 | Product not found |

**Örnek çıktı**

```text
Sorgu devam ediyor
Ürün: Mouse
```

---

*10.20–10.55 · Öğrenme · G02*

## Asenkron dosya okuma ve yazma

Simülasyondan gerçek I/O işlemine geç: bir metni diske yaz ve içeriğini yeniden oku.

### Kaynakları sırayla çalış

Video 4 dk 43 sn · Okuma 8 dk · Örnek ve görev 22 dk 17 sn

**Video:** [Code A Future — File I/O (yazma)](https://www.youtube.com/watch?v=y6U9odOdPII&t=45s)

00:45–04:30 · 3 dk 45 sn · EN. Bu bölüm senkron API’yi gösterir; yalnız dosya yazma mantığını öğren.

**Video:** [Code A Future — File I/O (okuma)](https://www.youtube.com/watch?v=y6U9odOdPII&t=410s)

06:50–07:48 · 58 sn · EN. Senkron okuma örneği.

**Yazılı kaynak:** [Microsoft Learn — Asynchronous file access](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/using-async-for-file-access)

“Write text” ve “Read text” altındaki Simple example bölümlerini oku; gerçek async karşılıklarına odaklan.

### Öğretici örnek

**C#**

```csharp
string path = Path.Combine(Path.GetTempPath(), "day05-demo.txt");
await File.WriteAllTextAsync(path, "Hello backend");
string content = await File.ReadAllTextAsync(path);
Console.WriteLine(content);
```

WriteAllTextAsync hedef dosya yoksa oluşturur; varsa içeriğini değiştirir. ReadAllTextAsync tüm metni okur. Bu metotlar doğal olarak Task döndürür; Task.Run ile sarmalamaya gerek yoktur.

### G02 · Ürün raporunu dosyada sakla

Bir ürün yöneticisi iki ürünün fiyatını içeren kısa bir raporu dosyadan okuyabilmek istiyor. Aşağıdaki verilerle bir metin dosyası üret ve içeriğini konsolda göster.

- Day05.Labs içinde `SaveCatalogAsync(string path, string content)` ve `ReadCatalogAsync(string path)` metotlarını yaz. İlk metot Task, ikincisi Task<string> döndürmeli.
- Dosya yolunu `Path.Combine(Directory.GetCurrentDirectory(), "catalog.txt")` ile oluştur.
- Yazma işlemini await ile tamamlamadan okumaya başlama. Dosya yolunu ve okunan içeriği ekrana yazdır.
- İkinci çalıştırmada fiyatı değiştirerek dosyanın güncellendiğini doğrula.

**Başlangıç dosya içeriği**

```text
101 | Mouse | 250 TL
102 | Keyboard | 500 TL
```

| Senaryo | Beklenen |
| --- | --- |
| İlk çalıştırma | catalog.txt oluşur; iki satır okunur. |
| Mouse fiyatı 300 TL yapılır | Dosya yeni fiyatı içerir; eski 250 TL satırı kalmaz. |

**UYARI:** Gerçek dosya işlemi için async API kullan. Relative path kullanırsan çalışma klasörü IDE ayarlarına göre değişebilir; bu nedenle oluşturulan tam yolu konsolda göster.

---

*10.55–11.25 · Öğrenme · G03*

## Task.WhenAll ve eş zamanlı işlemler

Birbirinden bağımsız beklemeleri peş peşe değil, örtüşecek şekilde başlatmayı öğren.

### Kaynaklar

Video 3 dk 47 sn · Okuma 6 dk · Örnek ve görev 20 dk 13 sn

**Video:** [Microsoft — Asynchronous Task Composition](https://learn.microsoft.com/en-us/shows/c-advanced/asynchronous-task-composition--c-advanced-6-of-8)

00:00–03:47 · tamamı · 3 dk 47 sn · EN

**Yazılı kaynak:** [Microsoft Learn — Task composition](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)

“Start tasks concurrently” ve “Apply await expressions to tasks efficiently” bölümleri.

### Öğretici örnek

**C#**

```csharp
Task first = Task.Delay(1000);
Task second = Task.Delay(1500);
await Task.WhenAll(first, second);
Console.WriteLine("İki işlem de tamamlandı.");
```

WhenAll kendisine verilen işlemlerin tamamlanmasını bekleyen bir Task üretir. İşlemleri kendisi başlatmaz. Burada beklemeler birbirinden bağımsız olduğu için süre yaklaşık 1,5 saniyedir; 2,5 saniye olması gerekmez. Bu yaklaşım paralel CPU çalışması garantisi vermez.

### G03 · İki bağımsız servis çağrısı

Ürün fiyatı ve stok bilgisi farklı servislerden geliyor. Yanıt süreleri birbirinden bağımsız. İki uygulama biçimini karşılaştırarak hangisinin daha kısa sürdüğünü ölç.

- Fiyatı getiren `GetPriceAsync()` metodu 2 saniye bekleyip 250m döndürmeli. Stok getiren `GetStockAsync()` metodu 3 saniye bekleyip 5 döndürmeli.
- Önce fiyat işlemini await et, ardından stok işlemini başlatıp await et.
- İkinci denemede iki Task’ı önce oluştur; ardından Task.WhenAll ile ikisini bekle. Sonuçları ayrı await ifadeleriyle al.
- Her denemede Stopwatch kullanarak geçen süreyi ölç. Stopwatch için `using System.Diagnostics;` ekle. Her ölçümü yeni bir çalıştırma veya Restart ile başlat.

| Yaklaşım | Beklenen sonuç |
| --- | --- |
| Sıralı | Fiyat 250, stok 5; yaklaşık 5 saniye. |
| Örtüşen beklemeler | Fiyat 250, stok 5; yaklaşık 3 saniye. |

**UYARI:** Süreler ideal gecikmeler üzerinden yaklaşık değerlerdir. İşletim sistemi ve debugger nedeniyle küçük sapmalar normaldir.

---

*11.25–12.00 · Öğrenme · G04*

## İptal ve istisna yönetimi

Uzun süren işlemin iptal edilebilmesini sağla ve başarısız bir Task’ın hatasını doğru yerde yönet.

### Kaynaklar

Video 10 dk 05 sn · Okuma 8 dk · Örnek ve görev 16 dk 55 sn

**Video:** [Microsoft — Handling Asynchronous Exceptions](https://learn.microsoft.com/en-us/shows/c-advanced/handling-asynchronous-exceptions--c-advanced-7-of-8)

00:00–04:31 · tamamı · 4 dk 31 sn · EN

**Video:** [Nick Chapsas — Avoid .Result and .Wait](https://www.youtube.com/watch?v=lQu-eBIIh-w&t=480s)

08:00–09:37 · 1 dk 37 sn · EN

**Video:** [Nick Chapsas — Always pass the CancellationToken](https://www.youtube.com/watch?v=lQu-eBIIh-w&t=679s)

11:19–15:16 · 3 dk 57 sn · EN

**Yazılı kaynak:** [Microsoft Learn — Cancel async tasks after a period of time](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/cancel-async-tasks-after-a-period-of-time)

CancelAfter ve OperationCanceledException örneğini incele.

**Yazılı kaynak:** [Microsoft Learn — Cancellation in managed threads](https://learn.microsoft.com/en-us/dotnet/standard/threading/cancellation-in-managed-threads)

Cooperative cancellation kavramını oku.

### Öğretici örnek

**C#**

```csharp
using var source = new CancellationTokenSource();
source.CancelAfter(500);
try
{
    await Task.Delay(2000, source.Token);
    Console.WriteLine("Tamamlandı.");
}
catch (OperationCanceledException)
{
    Console.WriteLine("İptal edildi.");
}
```

CancellationTokenSource iptal sinyalini oluşturur. Token ise işlemin bu sinyali izlemesini sağlar. İptal iş birliğine dayanır; token’ı kabul eden metoda iletmek gerekir. İptal bir geri alma (rollback) mekanizması değildir.

### G04 · Süre sınırı olan sorgu

Bir stok sorgusu en fazla bir saniye beklenebilen bir işlem olarak tasarlansın. Süre aşıldığında kullanıcıya işlem iptal edildi mesajı göster.

- `CheckStockAsync(int delayMs, CancellationToken token)` metodu Task<int> döndürmeli ve verilen süreyi Task.Delay ile beklemeli. Başarılı olursa 5 döndürmeli.
- Çağıran kodda her deneme için yeni CancellationTokenSource oluştur ve CancelAfter(1000) kullan.
- İptal istisnasını çağıran kodda yakala. İptal edilmiş işlem için stok sonucu yazdırma.

| Gecikme | Beklenen |
| --- | --- |
| 300 ms | Stok: 5 |
| 3000 ms | Sorgu iptal edildi. |
| Önceden iptal edilmiş token | Sorgu iptal edildi. |

---

*13.00–14.00 · Ana proje · G05*

## Sipariş raporunu dışa aktar

Dün geliştirdiğin sipariş uygulamasına gerçek asenkron dosya çıktısı ekle. İş kurallarını dosya işlemlerinden ayrı tut.

**Çok önemli:** Bu ana görev, 03 ve 04 numaralı bölümlerdeki örneklere dayanır. Asenkron dosya işlemleri ve Task.WhenAll mantığını anlamadan bu bölüme geçme.

### Proje ve başlangıç durumu

Day04 solution’ını kullan. Order, Customer, Product ve OrderSummaryFormatter sınıfları bu görev için gereklidir. Day04 kodun farklı namespace kullanıyorsa yeni sınıfları mevcut namespace düzenine uygun oluştur. Yeni bir Git branch üzerinde ilerle; başlangıç branch’inin adını not et.

**PowerShell**

```powershell
git status
git branch --show-current
git switch -c day05-async
```

Başka günlere ait kaydedilmemiş değişiklikler varsa branch oluşturmadan önce ayrı şekilde güvenceye al. Aynı branch adı mevcutsa yeni isim seç.

### Görev tanımı

Mağaza çalışanı mevcut siparişin özetini bir metin dosyasına kaydedip yeniden okuyabilmek istiyor. Bu işlem siparişin ödeme durumunu veya toplamını değiştirmemeli. Dosya kaydı başarısız olursa kullanıcı anlaşılır bir mesaj görmeli.

### Oluşturulacak dosyalar ve sorumluluklar

| Dosya | Sorumluluk |
| --- | --- |
| App/OrderReportExporter.cs | Sipariş özetini verilen dosya yoluna asenkron kaydeder; aynı dosyayı asenkron okur. |
| App/Program.cs | Örnek siparişi hazırlar, exporter’ı çağırır, sonuç veya hata mesajını gösterir. |

### Teknik ve fonksiyonel gereksinimler

- `ExportAsync(Order order, string path, CancellationToken token)` Task döndürmeli. OrderSummaryFormatter.Format(order) ile mevcut özet metnini üretip File.WriteAllTextAsync ile yazmalı. Null siparişi reddet.
- `ReadAsync(string path, CancellationToken token)` Task<string> döndürmeli ve File.ReadAllTextAsync kullanmalı. Her iki metot da token’ı dosya API’sine iletmeli.
- İptal talebi zaten verilmişse yazma veya okumaya başlamadan reddet. Token.ThrowIfCancellationRequested metodunu kullanabilirsin.
- Program.cs içinde örnek sipariş oluştur, geçerli hedefi Path.Combine ile seç ve yazma tamamlandıktan sonra oku. Dosya içeriğini ve tam yolu yazdır.
- Çağıran kodda OperationCanceledException ve IOException (DirectoryNotFoundException dahil) ile UnauthorizedAccessException için anlaşılır mesaj göster. Hata olduğunda başarılı kayıt mesajı yazma.
- Order.Total, Order.Pay ve mevcut ödeme sınıflarına dokunma. Dosya yazma sırasında hata veya iptal olursa kısmi dosya kalabileceğini unutma; bu alıştırmada atomik kayıt istenmiyor.

### Başlangıç verileri

| Alan | Değer |
| --- | --- |
| Sipariş ID | 1 |
| Müşteri | Ayşe (ID 1) |
| Ürünler | Mouse: 250 TL × 2; Keyboard: 500 TL × 1 |
| Dosya | order-1.txt (yalnızca bu alıştırmaya ait dosya) |

**Beklenen dosya içeriği**

```text
Sipariş 1: 2 satır, 1000 TL
```

### Kabul testleri

| Test | Beklenen |
| --- | --- |
| Geçerli dosya yolu | Dosya oluşur, okunan özet beklenen metindir. |
| Var olmayan alt klasöre yaz | Hata mesajı; program kontrolsüz kapanmaz. |
| Önceden iptal edilmiş token; yeni hedef dosya | İptal mesajı; yeni dosya oluşmaz. |
| Başarılı kayıt sonrası | Sipariş toplamı 1000 TL; ödeme durumu ve satır sayısı değişmez. |
| dotnet test | Önceki çalışan testler geçmeye devam eder. |

### Çalışma sırası

- İlk 10 dk: branch, dosya ve başlangıç verisi.
- Sonraki 25 dk: exporter metotları ve konsol akışı.
- Son 25 dk: kabul testleri, hata ve iptal senaryoları.

**Yazılı kaynak:** [Microsoft Learn — Asynchronous file access](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/using-async-for-file-access)

File.WriteAllTextAsync ve File.ReadAllTextAsync.

**Yazılı kaynak:** [Microsoft Learn — ReadAllTextAsync](https://learn.microsoft.com/en-us/dotnet/api/system.io.file.readalltextasync)

CancellationToken parametresinin kullanımını incele.

---

*14.00–14.40 · Haftalık sınav*

## Bağımsız yeterlilik sınavı

40 dakika · 100 puan. Notlara, hazır çözümlere veya yapay zekâya bakmadan çöz.

**Uyarı:** Bugün süre daralırsa uygulamalı sınavı tam bitiremesen bile teorik soruları çöz ve eksik kalan noktaları not al.

### 14.00–14.10 · Teori (40 puan)

1. List ve Dictionary hangi problemlerde birbirinden daha uygun olabilir? Birer örnek ver. (8)
2. Bir OrderItem neden ürün fiyatını oluşturulduğu anda saklamalıdır? Kapsülleme burada neyi sağlar? (8)
3. Yeni ödeme türü eklerken Order.Pay metoduna dokunmamak hangi SOLID ilkesini gösterir? IPaymentMethod kullanmanın test yazmaya katkısı nedir? (8)
4. Task ve Task<T> arasındaki fark nedir? await ile .Result arasındaki farkı açıkla. (8)
5. CancellationToken hangi amaçla kullanılır? Task.WhenAll kendisine verilen işlemleri başlatır mı? (8)

### 14.10–14.40 · Uygulama (60 puan)

Mağaza, 1000 TL ve üzerindeki siparişlere %10 indirim uygulanmasını istiyor. Yeni bir indirim hesaplayıcısı yaz; mevcut Order.Total ve ödeme kurallarını değiştirme. Bu özellik yalnızca indirimli tutarı hesaplar, ödeme yapmaz.

- App/OrderDiscountCalculator.cs dosyasında `Calculate(decimal subtotal)` adlı decimal döndüren bir metot geliştir. Negatif tutar ArgumentOutOfRangeException ile reddedilmeli. (20 puan)
- İndirim eşiği ve oranı doğru uygulanmalı. 1000 TL’nin altındaki tutarlar olduğu gibi dönmeli. (15 puan)
- Tests/OrderDiscountCalculatorTests.cs dosyasında xUnit ile en az üç geçerli tutar ve bir negatif tutar senaryosunu test et. (20 puan)
- Mevcut sipariş davranışı korunmalı ve önceki testler çalışmalı. (5 puan)

| Girdi | Beklenen sonuç |
| --- | --- |
| 0 TL | 0 TL |
| 999 TL | 999 TL |
| 1000 TL | 900 TL |
| 1500 TL | 1350 TL |
| -1 TL | ArgumentOutOfRangeException |

**UYARI:** Bu sınavda kodun nasıl yazılacağı veya teorik soruların cevapları verilmez. Örnek sonuçlar yalnızca kabul kriterleridir. Süre bitince kodu olduğu haliyle sakla; değerlendirmede kullanacaksın.

---

*14.40–15.00 · İnceleme*

## Debugger ve test sonuçları

Sınavda yazdığın kodu değiştirmeden önce gerçek davranışını incele.

### 14.40–14.50 · Debugging

- Calculate metodunun karar satırına breakpoint koy (F9). Testi Visual Studio Test Explorer üzerinden Debug ile çalıştır.
- 999 ve 1000 girdilerinde hangi koşulun çalıştığını ve dönen değeri Locals penceresinde incele.
- Sınav kodunu tamamlayamadıysan bunun yerine G05 exporter çağrısında breakpoint kullanarak await sonrasında metin içeriğini incele.

### 14.50–15.00 · Test ve kod incelemesi

- Solution klasöründe dotnet test çalıştır. Başarısız testlerin adını, beklenen sonucu ve gerçek sonucu not et.
- G05 kodunda dosya işleminin await edilip edilmediğine, token aktarımına ve hataların başarı gibi raporlanmadığına bak.
- Sınavı bitirdikten sonra yapacağın düzeltmeleri sınav sırasında yazdığın ilk çözümden ayrı tut. Puanlamayı ilk çözüm üzerinden yap.

**Yazılı kaynak:** [Microsoft Learn — Use breakpoints](https://learn.microsoft.com/en-us/visualstudio/debugger/using-breakpoints)

Breakpoint ve koşullu inceleme.

**Yazılı kaynak:** [Microsoft Learn — Unit testing with xUnit](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit)

Testleri çalıştırma ve çıktılarını yorumlama.

---

*15.20–15.40 · Git*

## Çalışan sürümü kaydet

Gün içindeki değişiklikleri incele, anlamlı bir commit oluştur ve uygunsa başlangıç branch’ine birleştir.

### 15.20–15.30 · İncele ve kaydet

Day04 solution klasöründe çalış. Önce testleri çalıştır ve Git’in hangi dosyaları değiştirilmiş olarak gösterdiğini kontrol et. Sadece bugünkü kaynak kodu ve test dosyalarını stage et; geçici rapor, bin ve obj dosyalarını ekleme.

**PowerShell**

```powershell
dotnet test
git status
git diff
git add -- App Tests
git diff --cached
git commit -m "Add async order report and discount exercise"
```

App/Tests klasörlerin farklıysa kendi yollarını kullan. Stage edilmiş geçici dosya görürsen commit öncesi `git restore --staged -- dosya-yolu` ile yalnızca stage alanından çıkar. Başarısız testler varsa durumu not et; çalışan sürüm gibi birleştirme.

### 15.30–15.40 · Merge

Testler başarılıysa sabah not ettiğin başlangıç branch’ine dön. Aşağıdaki main örneğini kendi branch adına göre değiştir.

**PowerShell**

```powershell
git switch main
git merge day05-async
dotnet test
git log --oneline -5
```

Çakışma oluşursa git status ile incele. Bu kısa sürede çözemiyorsan ve merge devam ediyorsa git merge --abort ile birleştirmeyi iptal et; çalışma branch’in kaybolmaz.

**Yazılı kaynak:** [Pro Git — Basic Branching and Merging](https://git-scm.com/book/en/v2/Git-Branching-Basic-Branching-and-Merging)

Basic Merging ve Basic Merge Conflicts.

---

*15.40–16.00 · Değerlendirme*

## Haftanın kapanışı

İlk haftadaki bağımsız uygulama becerilerini değerlendir; ikinci haftaya taşınacak eksikleri belirle.

### 15.40–15.50 · Sonuçları kaydet

- Teorik cevaplarını ve uygulama sınavının ilk halini sakla. Puanlamayı sınavın 100 puanlık dağılımıyla daha sonra yap.
- Test komutunun sonucunu ve G05’in üç dosya senaryosunun gerçek sonuçlarını README’ye kısa biçimde yaz.
- Bugün hangi işlemleri yardım almadan yapabildiğini, hangi konularda kaynak gerektiğini belirt.

### 15.50–16.00 · İkinci haftaya hazırlık

- En çok zorlandığın iki konuyu belirle. Örneğin Task.WhenAll, interface veya xUnit.
- Her eksik için tek bir somut tekrar hedefi yaz. Örneğin “İki bağımsız Task başlatıp süre ölçümünü yeniden yapacağım.”
- Saat 16.00’da çalışmayı bitir; eksik konuları hafta sonuna zorunlu ödev olarak taşıma.

### Gelecek hafta

HTTP, REST API ve ASP.NET Core’a geçeceksin. Asenkron dosya işlemlerinde öğrendiğin bekleme ve iptal mantığı daha sonra ağ ve veritabanı işlemlerinde de karşına çıkacak.

---

*Başvuru · Kavram sözlüğü*

## Teknik kavram sözlüğü

Gün içinde ihtiyaç duyduğunda kullan; ayrı bir çalışma süresi yok.

**İsteğe bağlı:** Kavram sözlüğünü gün içinde ihtiyaç duyduğunda aç. Baştan sona ezberlemen gerekmiyor.

| Terim | Kısa açıklama |
| --- | --- |
| Synchronous | Çağıran kod işlem bitene kadar akışına devam etmez. |
| Asynchronous | Bekleme sırasında çağıran akış başka iş yapabilir; sonuç daha sonra alınır. |
| Blocking | Thread’in bekleme nedeniyle başka iş yapamaması. |
| Task / Task<T> | Bir işlemi / sonuç sağlayan bir işlemi temsil eden türler. |
| Concurrency | İşlerin zaman içinde örtüşmesi. |
| Parallelism | İşlerin fiziksel olarak aynı anda yürütülmesi. |
| I/O | Dosya, ağ veya cihazlarla veri alışverişi. |
| CancellationToken | İptal isteğini taşıyan değer. |
| CancellationTokenSource | İptal isteğini oluşturan kaynak. |
| Faulted task | Bir istisnayla başarısız tamamlanan Task. |
| Refactoring | Gözlemlenebilir davranışı değiştirmeden kodu iyileştirme. |
| Regression test | Önceden çalışan davranışın değişiklik sonrası bozulmadığını sınayan test. |

---

*Başvuru · Sık yapılan hatalar*

## Async kodda sık yapılan hatalar

Hata aldığında veya beklenmedik bir sonuç gördüğünde bu sayfayı kullan.

| Hata | Doğru yaklaşım |
| --- | --- |
| async ekleyince yeni thread açıldığını düşünmek | async/await bir bekleme ve devam mekanizmasıdır. Her async işlem yeni thread gerektirmez. |
| Task.Delay yerine Thread.Sleep kullanmak | Asenkron bekleme denemesinde Task.Delay kullan ve await et. |
| Task sonucunu .Result veya .Wait ile almak | await kullan; senkron bekleme thread’i bloke eder ve bazı ortamlarda deadlock riski doğurur. |
| Her metodu async yapmak | Bellek içi basit hesaplamaları senkron tut. I/O API zaten asenkron ise Task.Run ile sarmalama. |
| Her Task’ı oluşturur oluşturmaz await etmek | Bağımsız işlemleri önce başlat; gerekiyorsa WhenAll ile tamamlanmalarını bekle. |
| Token parametresini iç metoda aktarmamak | Token’ı destekleyen I/O ve bekleme metotlarına ilet. |
| İptalin dosyayı otomatik geri aldığını düşünmek | İptal rollback değildir; kısmi yazım olabilir. |
| await etmeden başarı mesajı göstermek | İşlem başarıyla tamamlandıktan sonra mesaj ver. |
| async void kullanmak | Normal asenkron metotlarda Task veya Task<T> tercih et; async void genellikle event handler içindir. |

**Yazılı kaynak:** [Microsoft Learn — Common async/await bugs](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/common-async-bugs)

Hata örneklerini karşılaştır.

---

*İsteğe bağlı · Algoritma*

## LeetCode 20 — Valid Parentheses

Easy · C# · String, Stack. Günlük çalışma saatlerine ve sınav puanına dahil değildir.

**İsteğe bağlı:** Bu problem tamamen isteğe bağlıdır. Günün zorunlu programını bitirdikten sonra çözmeni öneririm.

Bir metinde açılan ve kapanan parantezlerin doğru biçimde eşleşip eşleşmediğini kontrol et. Parantez türleri birbirleriyle uyumlu olmalı ve kapanış sırası doğru olmalıdır.

### Örnekler

| Girdi | Beklenen |
| --- | --- |
| `()[]{}` | true |
| `(]` | false |
| `([])` | true |
| `([)]` | false |

### Neden bu problem?

Bugünkü async konusu doğrudan bir algoritma problemiyle eşleşmediği için daha önce çalıştığın koleksiyon bilgisini genişleten bir problem seçtim. Stack veri yapısının son giren ilk çıkar davranışını öğrenebilir ve iç içe geçmiş yapıları kontrol etmeyi deneyebilirsin. Hazır çözüm verilmez.

**Problem:** [LeetCode — Valid Parentheses](https://leetcode.com/problems/valid-parentheses/)

C# dilini seç ve platformdaki metot imzasını koru.

**Yazılı kaynak:** [Microsoft Learn — Stack<T>](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.stack-1)

Gerekirse Push, Pop ve Peek metotlarına göz at.
