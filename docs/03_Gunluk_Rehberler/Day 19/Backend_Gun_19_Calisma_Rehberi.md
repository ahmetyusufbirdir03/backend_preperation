# 19. Gün (4. Hafta, 4. Gün) — Transaction, concurrency ve veri bütünlüğü

24 Aralık 2026, Perşembe · C# / .NET 10 · 5 sa 20 dk net çalışma · 24 dk 16 sn video.

Birden çok veritabanı değişikliğini atomik yönet; eşzamanlı stok yazmalarındaki çatışmayı gözle ve cuma sipariş projesi için güvenli hata akışı hazırla.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve hazırlık |
| 09.00–10.00 | Change Tracking ve transaction |
| 10.00–10.20 | Mola |
| 10.20–11.10 | Atomik stok yazma ve rollback |
| 11.10–12.00 | CancellationToken ve hata deneyi |
| 12.00–13.00 | Öğle arası |
| 13.00–14.00 | Optimistic concurrency token |
| 14.00–15.00 | İki context testi, 409 ve regresyon |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Video süreleri yayımlanmış bölüm listelerinden hesaplandı. Yazılı kaynaklar isteğe bağlıdır ve net süreye dahil değildir. Bro Code'da doğrudan uygun EF Core dersi doğrulanamadı. Video oynatımı ve C# derleme testi doğrulanmadı.

## Change Tracking ve transaction

**09.00–10.00 · Öğrenme ve deneme · G01**

> **Kritik — Mevcut proje ve test DB**
>
> 16–18. günlerin ShopDbContext, migration'ları, Product.Stock alanı, OrderItem FK'si ve scoped servisleri kullanılacak. Denemeleri shop_ef_test adlı ayrı test DB'sinde yap; geliştirme verilerini değiştirme. 14–15. günün SQL transaction deneyini hatırla.

> **Video · Milan Jovanović · EN**
>
> [Working With Database Transactions In EF Core](https://www.youtube.com/watch?v=25H84BXcr9M) — 00:00–07:57 · **7:57**. Varsayılan transaction, birden fazla SaveChanges ve explicit transaction. 2023 örneğindeki sağlayıcı yerine Npgsql 10.x ve async metotlar kullan.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Using transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions) — Default transaction behavior ve Controlling transactions; 8 dk.

### Konu anlatımı
Tek bir SaveChangesAsync çağrısındaki takip edilen yazmalar, PostgreSQL gibi transaction destekleyen ilişkisel sağlayıcıda birlikte kaydedilir. Ardışık iki SaveChangesAsync çağrısı normalde ayrı transaction'larda gerçekleşebilir. İş kuralı her ikisinin de başarılı olmasını gerektiriyorsa tek transaction sınırı belirle. Commit tamamlanan işlemi kalıcılaştırır; rollback commit edilmemiş değişiklikleri geri alır.

| Kavram | Ne sağlar? |
|---|---|
| Change Tracker | Değişen entity'leri ve orijinal değerleri izler |
| Implicit transaction | Tek SaveChanges içindeki yazmaların atomikliği |
| Explicit transaction | Birden fazla yazma adımını aynı sınırda tutma |
| Commit / Rollback | Birlikte kalıcılaştırma / geri alma |

### Öğretici örnek — kütüphane
Örnek: bir kitap başlığı ve ödünç kayıt durumunu birlikte değiştir. library, book, loan ve ct mevcut scope'tan sağlanıyor kabul edilir.

```csharp
await using var tx = await library.Database.BeginTransactionAsync(ct);
book.Title = "New title";
await library.SaveChangesAsync(ct);

loan.Status = "Returned";
await library.SaveChangesAsync(ct);
await tx.CommitAsync(ct);
```

Commit etmeden transaction dispose edilirse değişiklikler geri alınır. Hata sonrası aynı context'teki takip edilen nesneler güncel DB durumunu kanıtlamaz; yeni context ile kontrol et. Uzun harici I/O veya kullanıcı girdisini transaction içinde bekleme.

### G01 — İş birimi tasarımı
7:57 video, 12:03 SQL rollback tekrar, 40 dk taslak ve küçük deney.
- İki stok kaydını birlikte değiştiren bir yerel senaryonun adımlarını çiz.
- Tek SaveChanges ve iki SaveChanges gerektiren örnek akışlar arasında transaction sınırını belirle.
- Başlangıç stoklarını DBeaver ile kaydet. Önce yalnız bir basit başarılı değişikliği test DB'de gerçekleştir, sonra seed'i eski değerine döndür.
- Hata durumunda nasıl yeni scope açıp gerçek DB durumunu doğrulayacağını not et.

## Atomik stok yazma ve rollback

**10.20–11.10 · Öğrenme ve uygulama · G02**

> **Video · Milan Jovanović · EN**
>
> [Working With Database Transactions In EF Core — How transactions work in practice](https://www.youtube.com/watch?v=25H84BXcr9M&t=477s) — 07:57–12:53 · **4:56**. Çok adımlı kayıt akışını gözlemle; 2023 örneğini .NET 10 PostgreSQL ve async ile uygula.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions) — Controlling transactions, savepoints; 5 dk.

### Görev tanımı
Yerel denemede iki stok güncellemesi aynı iş ihtiyacını temsil ediyor. Sipariş endpoint'i bugün yazılmayacak. Birinci ürün azaltıldıktan sonra ikinci ürünün stok kontrolü başarısız olursa ilk değişiklik DB'de kalmamalı.

| Ürün | Başlangıç stok | Başarılı istek | Hatalı istek |
|---|---:|---:|---:|
| Mouse | 10 | 2 | 2 |
| Notebook | 20 | 1 | 21 |

- İlk denemede ikisini birlikte azalt. Sonuç 8 ve 19 olmalı. İkinci denemeye başlangıç stoklarını yeniden hazırlayarak başla.
- Bilinçli olarak birinci yazmayı SaveChangesAsync ile DB'ye gönder; ikinci miktarın geçersiz olduğunu tespit et. İki yazma açık transaction içindeyse rollback/dispose et, commit yapma.
- Sonucu yeni DbContext ile yeniden sorgula. Hatalı işlemin ardından Mouse=10, Notebook=20 olmalı. İlk kayıt değişmişse atomiklik sağlanmamıştır.
- Deneme SQL komutlarını, başlangıç ve son stokları kaydet. Geçici deney kodunu gerçek ürün endpoint'ine ekleme.

4:56 video, 30:04 uygulama, 15 dk SQL/rollback kontrolü.

## CancellationToken ve hata deneyi

**11.10–12.00 · Öğrenme ve uygulama · G03**

> **Video · Jernej Kavka / NDC London · EN**
>
> [Common mistakes in EF Core — Not using cancellation tokens](https://www.youtube.com/watch?v=oE8lEP4mKjk&t=2212s) — 36:52–40:51 · **3:59**. İptal aktarımı; 2024 örneğindeki kodu .NET 10/Npgsql ile uygula.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Asynchronous programming](https://learn.microsoft.com/en-us/ef/core/miscellaneous/async) — Cancellation tokens; 5 dk.

### Konu anlatımı
CancellationToken bir iptal isteğini taşır. Sorgu ve SaveChangesAsync'e iletilmelidir; sağlayıcı iptali desteklediği ölçüde çalışmayı durdurur. İstek iptal edilmiş olsa dahi önceden tamamlanmış commit otomatik geri alınmaz. Commit sırasında bağlantı veya iptal hatası oluştuğunda sonuç belirsiz olabilir; yeni context ile gerçek DB durumunu kontrol et. Başarısız işlemde hassas exception ayrıntısını istemciye veya loglara dökme.

### Bug Fix — Ayrı ayrı kaydetme
```csharp
first.Quantity -= 1;
await db.SaveChangesAsync(ct);
if (second.Quantity < 2)
    throw new InvalidOperationException("Insufficient quantity");
second.Quantity -= 2;
await db.SaveChangesAsync(ct);
```

Bu kod başka bir depo nesnesinde iki stok değerini değiştiriyor. İlk kayıttan sonra ikinci stok yetersizse hatanın nasıl oluştuğunu test DB'de yeniden üret. Doğru akışı bağımsız tasarla ve test et; çözüm verilmez.

### G03 — İptal ve hata kontrolü
3:59 video, 16:01 Bug Fix, 20 dk token denemesi ve 10 dk kayıt.
- Controller → ProductService → EF async çağrılarında token aktarımını gözden geçir. Eksikse uyumlu şekilde tamamla.
- Yerel laboratuvar denemesinde iptal edilmiş CancellationToken ile async sorgu/yazma başlat ve davranışı kaydet. İptalin DB yazısını ne zaman önleyebildiğini, önceden commit sonrası neyi değiştirmediğini açıklayarak yeni context ile doğrula.
- G02 atomiklik deneyindeki hatayı tekrar üret ve düzeltmenin ardından stokların ikisinin de korunmasını doğrula. OperationCanceledException'ı her durumda stok çakışması gibi 409'a dönüştürme.

## Optimistic concurrency token

**13.00–14.00 · Öğrenme ve uygulama · G04**

> **Video · Milan Jovanović · EN**
>
> [Optimistic Locking vs Pessimistic Locking With EF Core](https://www.youtube.com/watch?v=lLDBVMj5He8&t=119s) — 01:59–05:48 · **3:49**. Optimistic locking, token ve migration, eski sürümle çakışma. Örnekteki DB row version yerine PostgreSQL eğitimimizde uygulama tarafından yönetilen Guid kullan.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Handling concurrency conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency) — Optimistic concurrency, application-managed concurrency tokens; 8 dk.

### Konu anlatımı
İki istek aynı başlangıç stokunu okuyabilir. Transaction tek başına eski değeri kullanıp yeni değer üzerine yazmayı her koşulda engellemez. Optimistic concurrency, yazma sırasında orijinal token'ın DB'deki token ile aynı olup olmadığını kontrol eder. Etkilenen satır yoksa EF DbUpdateConcurrencyException üretir.

### Öğretici örnek — farklı bir entity
```csharp
public class Document
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public Guid Version { get; set; }
}

// Model yapılandırmasında:
builder.Entity<Document>()
    .Property(d => d.Version)
    .IsConcurrencyToken();
```

Guid uygulama tarafından yönetildiği için yeni record oluştururken ve her güncellemede yenilenmesini sağlamak gerekir. EF eski token'ı karşılaştırır, yeni token'ı kaydeder. Token yalnız entity'de bulunmasıyla yenilenmez.

### G04 — Product token ve migration
3:49 video, 36:11 model/servis düzenleme, 20 dk migration ve doğrulama.
- Product üzerinde Guid concurrency token ekle ve Fluent API ile concurrency token olarak işaretle. Mevcut satırlara geçerli başlangıç değeri verip gelecekte boş Guid bırakmamak için oluşturma/güncelleme akışını düzenle.
- POST ve PUT ile token üretimini/yeni değer atamasını, stok güncellemesi ile token değişimini tutarlı kıl. DELETE için eski token kontrolünden yararlan. DTO sözleşmesine token zorunluluğu ekleme.
- AddProductConcurrency migration'ını oluştur, Up/SQL/snapshot incele; eski ürün ve stok değerlerini koruyarak uygula. Test DB'ye de aynı migration'ı uygula.

```powershell
cd Api
dotnet ef migrations add AddProductConcurrency --context ShopDbContext
dotnet ef migrations script --context ShopDbContext
dotnet ef database update --context ShopDbContext
```

| Kontrol | Beklenen |
|---|---|
| DB tipi | UUID, zorunlu token |
| Eski kayıtlar | Korunur, kullanılabilir token |
| Başarılı PUT | Yeni token, doğru ürün değeri |
| Ürün API | Önceki DTO ve status sözleşmesi korunur |

## İki context testi, 409 ve regresyon

**14.00–15.00 · Öğrenme ve uygulama · G05**

> **Video · Microsoft / Phil Japikse · EN**
>
> [Integration Testing with SQL Server and EF Core — Testing concurrency exceptions](https://learn.microsoft.com/en-us/shows/visual-studio-toolbox/integration-testing-with-sql-server-and-ef-core-11-of-12-automated-software-testing) — 13:25–17:00 · **3:35**. İki context ile concurrency exception testini incele. Sayfada 13:25 bölümünü seç. SQL Server yerine gerçek PostgreSQL test DB kullan.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Testing EF Core Applications](https://learn.microsoft.com/en-us/ef/core/testing/) — gerçek sağlayıcı ile test; 5 dk.

### G05 — Çakışma senaryosu
3:35 video, 20:25 iki context deneyi, 25 dk otomatik test ve HTTP hata eşlemesi, 11 dk sonuç kaydı.
- Test DB'de Mouse stok 10, token V1 olsun. Context A ve B, birbirinin değişikliklerini yüklemeden aynı kaydı okusun. A stoktan 3, B stoktan 4 düşmeyi hazırlasın.
- A yeni token ile kaydetsin: stok 7 ve V2. B eski V1 ile SaveChanges yapmayı denesin; beklenen DbUpdateConcurrencyException. B'nin değişikliği kalıcı olmamalı.
- Yeni Context C ile stoku ve token'ı doğrula; stok 7. Aynı scope veya context'i iki istek gibi kullanma.
- En az bir xUnit testi ile gerçek PostgreSQL üzerinde rollback veya concurrency davranışını kanıtla. Ayrı veritabanı, scope ve kontrollü seed kullan. Test başarısızsa hatayı kaydet. EF InMemory sağlayıcısı SQL transaction/FK davranışının kanıtı değildir.

### Hata eşlemesi
| Senaryo | Beklenen |
|---|---|
| Eski token ile yazma | DbUpdateConcurrencyException → ilgili HTTP akışında 409 ProblemDetails |
| Sipariş satırında kullanılan ürünü silme | Bilinen FK ihlali → 409, geçmiş korunur |
| Olmayan ID | 404 |
| Geçersiz DTO | 400 |
| Beklenmeyen DB hatası | Mevcut merkezi handler ile güvenli 500 |

Npgsql'da FK ihlali PostgreSQL SQLSTATE 23503 olarak tanınabilir; her DbUpdateException'ı 409 yapma. Bilinen constraint ve işlem bağlamını ayırt et. Stok çakışması ve bağlı ürün silme senaryosunu test et; OrderItem fixture'ını test DB'de hazırla, gerçek sipariş endpoint'i yarın gelecek.

## Git ve teslim

**15.20–15.30 · Teslim**

- docs/day19-results.md içine başarılı ve başarısız transaction öncesi/sonrası stoklar, A/B/C token ve stok gözlemleri, test DB bilgisi (parolasız) ve HTTP hata sonucu yaz.
- Build ve mevcut testleri çalıştır; sonuçlarını kaydet. Migration, testler ve ProductService güncellemelerini commit et.

```powershell
dotnet build
dotnet test
git status
git add -- Api docs README.md
# Test projesini kendi klasör adıyla ayrıca stage et.
git diff --cached
git commit -m "Verify atomic stock updates and concurrency"
```

> **Kritik — Cuma projesinin girdisi**
>
> Product.Stock ve Guid token, AddProductConcurrency migration, iki context deneyi, gerçek DB test altyapısı ve 409 hata eşlemesi yarın kullanılacak. 18. günün filtre/sayfalama davranışını koru.

## Gün sonu sınavı

**15.30–16.00 · Bağımsız değerlendirme**

10 dk teori, 15 dk tasarım/kodlama, 5 dk sonuç kaydı. Kaynak kullanma.

### Teori — 50 puan
1. Tek SaveChanges içinde transaction ne sağlar?
2. Birden çok SaveChanges çağrısında explicit transaction neden gerekebilir?
3. Optimistic concurrency hangi problemi çözer? Transaction'dan farkı nedir?
4. Guid token neden her güncellemede yenilenmeli?
5. CancellationToken iptal edilirse commit edilmiş veri otomatik geri alınır mı?

### Uygulama — 50 puan
Ayrı bir Equipment entity'sinde AvailableCount=5 durumunda iki context aynı anda 4 ve 3 birim ayırmayı deniyor. Entity ve token konfigürasyonunu tasarla; iki context ve yeni doğrulama context'iyle test akışını yaz. İlk yazma başarılı, ikincisi eski token nedeniyle başarısız olmalı. Token (10), iki bağımsız context (15), hata yakalama (10), son stok ve kayıt kontrolü (15). Cevap anahtarı yok.

## Kavram sözlüğü

**Başvuru · İsteğe bağlı**

| Terim | Anlamı |
|---|---|
| Atomicity | Bir işlemin tüm adımlarının birlikte uygulanması veya geri alınması |
| Rollback | Commit edilmemiş DB değişikliklerini geri alma |
| Optimistic concurrency | Yazarken orijinal token ile çatışmayı kontrol etme |
| Concurrency token | Kaydın beklenen sürümünü temsil eden değer |
| DbUpdateConcurrencyException | EF'nin beklenen kaydı güncelleyemediğinde ürettiği hata |
| SQLSTATE | PostgreSQL hata sınıflandırma kodu |
| Test isolation | Testlerin birbirinin kalıcı durumundan etkilenmemesi |

## Sık yapılan hatalar

**Başvuru · İsteğe bağlı**

| Hata | Doğru yaklaşım |
|---|---|
| İki ayrı SaveChanges ile kısmi kayıt | Uygun transaction sınırı |
| Rollback sonrası eski tracked nesneyi kanıt sanmak | Yeni context ile DB'yi oku |
| Guid token sabit kalması | Her ilgili ürün yazmasında yenile |
| İki istek için aynı DbContext | Ayrı scope/context |
| Tüm DB hatalarına 409 | Yalnız bilinen çatışma durumlarını eşle |
| EF InMemory ile SQL atomikliği ispatı | Gerçek PostgreSQL test DB |

## LeetCode 121 — Best Time to Buy and Sell Stock

**İsteğe bağlı · Algoritma · Easy · C#**

> **İsteğe bağlı**
>
> [LeetCode — Best Time to Buy and Sell Stock](https://leetcode.com/problems/best-time-to-buy-and-sell-stock/) · Günlük süreye dahil değil.

Bir sayı dizisinde daha erken bir konumdan daha sonraki bir konuma geçerken elde edilebilecek en büyük pozitif farkı bul; yoksa 0 döndür. Örnek: [7,1,5,3,6,4] → 5. Sıralı durum değişimleri ve sınır koşullarını inceleyen bir algoritma alıştırmasıdır; gerçek yatırım işlemi değildir.
