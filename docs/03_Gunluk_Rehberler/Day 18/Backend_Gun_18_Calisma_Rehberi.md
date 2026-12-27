# 18. Gün (4. Hafta, 3. Gün) — LINQ to SQL, tracking ve sorgu performansı

23 Aralık 2026, Çarşamba · C# / .NET 10 · 5 sa 20 dk net çalışma · 23 dk 2 sn video.

API'de yalnız ihtiyaç duyulan veriyi PostgreSQL'den çek; LINQ sorgusunun SQL'e dönüşümünü, tracking ve ilişkili veri yükleme davranışını gözlemle; filtreleme ve sayfalama ekle.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve hazırlık |
| 09.00–10.00 | IQueryable, sorgu yürütme ve tracking |
| 10.00–10.20 | Mola |
| 10.20–11.10 | İlişkili veri yükleme ve projection |
| 11.10–12.00 | Sorgu karşılaştırması ve N+1 deneyi |
| 12.00–13.00 | Öğle arası |
| 13.00–14.00 | Ürün filtreleme ve query validation |
| 14.00–15.00 | Sıralama, pagination ve kabul testi |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Video aralıkları yayımlanmış bölüm listelerinden hesaplanmıştır. NDC bölüm listesi: [Confpad — Common mistakes in EF Core](https://confpad.io/conferences/ndc-london-2024/common-mistakes-in-ef-core). Yazılı kaynaklar isteğe bağlı olup net süreye dahil değildir. Bro Code'da uygun EF Core dersi doğrulanamadı; alternatif kaynaklar kullanıldı. Video oynatımı ve C# derleme testi doğrulanmadı.

## IQueryable, sorgu yürütme ve tracking

**09.00–10.00 · Öğrenme ve deneme · G01**

> **Kritik — Önceki günün girdisi**
>
> 17. günün scoped ProductService, ShopDbContext, Product/Category ilişkisi, gerçek PostgreSQL bağlantısı ve ProductResponse DTO'su üzerinde çalış. Beş CRUD endpoint'ini bozma ve test verilerini shop_ef_test içinde kullan.

> **Video · Jernej Kavka / NDC London · EN**
>
> [Common mistakes in EF Core](https://www.youtube.com/watch?v=oE8lEP4mKjk&t=1025s) — 17:05–28:59 · **11:54**. IEnumerable/IQueryable ve AsNoTracking; 2024 benchmark sonuçlarını birebir bekleme, kendi PostgreSQL ortamında davranışı ölç.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Querying data](https://learn.microsoft.com/en-us/ef/core/querying/) — query execution; 5 dk.
>
> [Microsoft — Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking) — Read operations, identity resolution; 7 dk.

### Konu anlatımı
IQueryable, sorguyu ifade ağacı olarak tutar. Where, OrderBy ve Select çağrıları sorguyu kurar; terminal işlem (ToListAsync, FirstOrDefaultAsync, CountAsync, AnyAsync) yürütmeye neden olur. IEnumerable ile belleğe alınmış nesneler üzerinde çalışırsın; veriyi erkenden materialize etmek DB'ye bütün satırları ve kolonları getirtebilir.

| Metot | Tipik kullanım sonucu |
|---|---|
| ToListAsync | İstenen kayıtların listesi |
| FirstOrDefaultAsync | İlk eşleşme veya varsayılan değer |
| AnyAsync | Eşleşme var mı? |
| CountAsync | Eşleşme sayısı |
| ToQueryString | Çevrilen sorgunun teşhis amaçlı SQL gösterimi, sorguyu yürütmez |

Tracking, okunan entity'nin değişikliklerini aynı context'te takip eder. AsNoTracking salt okunur sonuçlarda bu takibi kaldırabilir. State türleri: Added, Unchanged, Modified, Deleted, Detached. DTO projection yalnız scalar alan döndürüyorsa entity takip edilmez.

### Öğretici örnek — kütüphane
```csharp
var query = library.Books
    .AsNoTracking()
    .Where(b => b.Price >= 50m);

Console.WriteLine(query.ToQueryString());
var books = await query.ToListAsync(ct);
var count = await query.CountAsync(ct);
```

ToListAsync ile CountAsync ayrı sorgulardır. ToQueryString her komutun çalışma anındaki kesin SQL'i temsil etmek zorunda değildir; terminal sorgu davranışını yerel loglarla da gözlemle.

### G01 — Sorguyu ve tracker'ı gözlemle
11:54 video, 18:06 konu denemeleri, 30 dk G01.
- Test DB'de Product query'si kur; henüz ToListAsync çağırma. ToQueryString ile fiyat filtresinin SQL WHERE bölümüne dönüştüğünü göster.
- Ayrı ayrı AnyAsync ve CountAsync çalıştır; sonuç ve SQL komut adetlerini kaydet.
- Bir ürünü normal tracking ile oku, adını değiştir ama henüz kaydetme. ChangeTracker.DetectChanges sonrası state'i gözlemle. Test context'ini dispose et; değişikliği saklama.
- Aynı ürünü yeni context'te AsNoTracking ile oku; tracker davranışını karşılaştır. Hassas parametreleri ve bağlantı bilgilerini loglama.

## İlişkili veri yükleme ve projection

**10.20–11.10 · Öğrenme ve uygulama · G02**

> **Video · Milan Jovanović · EN**
>
> [5 EF Performance Tips You NEED to Know + BENCHMARKS](https://www.youtube.com/watch?v=uUWhU8H5uzg&t=118s) — 01:58–08:26 · **6:28**. Gerekli kolonları seçme ve navigation üzerinden veri okuma; eski EF örneklerinde .NET 10/Npgsql kullan, benchmark rakamlarını kendi ölçümünden ayır.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Loading Related Data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/) — eager, explicit, lazy; 7 dk.
>
> [Microsoft — Efficient querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying) — Project only properties you need; 5 dk.

### Konu anlatımı

| Yöntem | Ne zaman? |
|---|---|
| Eager loading | Sorguyla beraber ilişkili entity gerektiğinde Include/ThenInclude |
| Explicit loading | Entity yüklendikten sonra ilişki gerektiğinde ayrıca yükleme |
| Lazy loading | Navigation'a erişince otomatik sorgu; N+1 riski; bu hafta açma |
| Projection | İstemciye gereken alanları Select ile doğrudan şekillendir |

### Öğretici örnek — kütüphane
Book ile Shelf ilişkisi varsa:

```csharp
var loaded = await library.Books
    .Include(b => b.Shelf)
    .ToListAsync(ct);

var summary = await library.Books
    .Select(b => new { b.Title, ShelfName = b.Shelf.Name })
    .ToListAsync(ct);
```

İlk sorgu entity grafiğini yükler; ikincisi yalnız gerekli alanları döndürür (Shelf modelinde Name alanı olduğu varsayılır). Bir siparişin satırları ve ürünleri gerektiğinde Include(o => o.Items).ThenInclude(i => i.Product) gibi zincir kullanılabilir. DTO için Select tercih edilirse aynı amaç için Include çoğu kez gereksizdir.

### G02 — İlişkili katalog
6:28 video, 13:32 üç yükleme türünü karşılaştırma, 30 dk uygulama.
- Product'ları Category ile eager loading kullanarak oku. SQL'i gözlemle.
- Aynı raporu yalnız ürün adı, fiyat ve kategori adı içeren projection ile döndür. SQL SELECT kolonlarını karşılaştır.
- Bir kayıt için explicit loading dene. Lazy loading kurma; bir liste için her kaydın category bilgisini ayrı sorgulamanın kaç sorgu ürettiğini tahmin et.
- İki yaklaşımın sonuç değerlerinin aynı, taşınan veri şeklinin farklı olduğunu docs/day18-results.md'de göster.

## Sorgu karşılaştırması ve N+1 deneyi

**11.10–12.00 · Uygulama · G03**

### Görev tanımı
Test DB'de en az üç farklı ürün ve iki kategori olsun. Aynı raporu iki yöntemle çıkar: 100 TL veya daha pahalı ürünlerin yalnız adı ve kategori adı.

- Yöntem A: Ürünleri gereğinden erken listeye al, filtreyi bellekte uygula. Kategori bilgisini her kayıtta ayrı DB sorgusuyla getirerek N+1 davranışını bilinçli üret.
- Yöntem B: IQueryable üzerinde filtre ve DTO projection ile işi DB'de bırak. Lazy loading açma.
- Her yöntemi yeni scope/context ile ve aynı sabit veri üzerinde çalıştır; loglardan DB komut sayısını, SELECT kolonlarını ve döndürülen satırları kaydet. Süre ölçersen tek çalıştırmanın gürültülü olabileceğini belirt.
- Beklenen sonuç seti aynı olmalı. Gözlenen komut adedi ve veri taşıma farkını kendi sonuçlarınla açıkla; hız oranını tahmin diye yazma.

### Bug Fix — Erken materialization
```csharp
var allBooks = await library.Books.ToListAsync(ct);
var result = allBooks.Where(b => b.Price >= 100m)
    .Select(b => b.Title).ToList();
```

10 dk kusuru yeniden üret, 10 dk nedenini incele, 15 dk düzeltip SQL'i karşılaştır, son 15 dk G03 raporunu kaydet. Beklenen: filtre ve projection veritabanında, aynı sonuç. Hazır çözüm yok.

## Ürün filtreleme ve query validation

**13.00–14.00 · Uygulama · G04**

### Görev tanımı
Mağaza istemcisi, var olan GET /api/products üzerinden kategori ve fiyat aralığına göre ürün arayabilmeli. 10 dk sözleşme, 35 dk gerçekleştirme, 15 dk HTTP testi.

| Parametre | Kurallar |
|---|---|
| category | İsteğe bağlı; boş olmayan geçerli kategori adı, 17. gün yazım politikası |
| minPrice | İsteğe bağlı decimal, 0 veya daha büyük |
| maxPrice | İsteğe bağlı decimal, 0 veya daha büyük |
| page | İsteğe bağlı pozitif int, pageSize ile birlikte |
| pageSize | İsteğe bağlı pozitif int, en fazla 100, page ile birlikte |

- Parametre yoksa eski liste davranışını koru. Dönen tip mevcut ProductResponse JSON dizisi olmalı; yeni bir sarmalayıcı oluşturma.
- Min > max, negatif fiyat, page/pageSize eksik veya geçersizse 400 üret; sorgu hatalarını güvenli biçimde ProblemDetails ile dön. Parse edilemeyen değerleri [ApiController] doğrulaması ile kontrol et.
- ProductService IQueryable sorgusuna yalnız gönderilmiş filtreleri eklesin; Category.Name üzerinden ilişkili filtre uygula. Filtrenin sınır değerleri dahil olmalı.
- Gereksiz erken ToList veya AsEnumerable kullanma; projection ve async yürütme tek akışta tamamlanmalı. Salt okunur sorguda tracking gereksizse devre dışı bırak.

### Örnek çağrılar
```http
GET http://localhost:5077/api/products?category=Electronics&minPrice=200&maxPrice=500

###
GET http://localhost:5077/api/products?minPrice=501&maxPrice=100
```

İlk istek seed'deki Mouse ve Keyboard'u içermeli; ikinci istek 400 dönmeli. Gerçek portu kendi uygulamana göre değiştir.

## Sıralama, pagination ve kabul testi

**14.00–15.00 · Öğrenme ve uygulama · G05**

> **Video · Jernej Kavka / NDC London · EN**
>
> [Common mistakes in EF Core — Ignoring pagination](https://www.youtube.com/watch?v=oE8lEP4mKjk&t=1932s) — 32:12–36:52 · **4:40**. DB seviyesinde sayfalama ve Count. 2024 örneğini .NET 10/Npgsql ile uygula.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination) — offset pagination ve sıralama; 5 dk.

### Konu anlatımı
Bir sayfa için offset (page - 1) × pageSize, limit pageSize'dır. Sıralama yapılmadan sayfalama kararlı değildir. Aynı fiyata sahip ürünler için ID ikinci sıralama anahtarı olmalıdır. Offset hesabında taşma oluşabilecek çok büyük sayfa değerlerine karşı güvenli hesap/kontrol yap.

### G05 — Ürün arama özelliğini bitir
4:40 video, 25:20 uygulama, 30 dk kabul testi.
- Önce filtre, sonra fiyat ve ID ile artan sıralama, sonra Skip/Take; en sonda DTO projection ve async yürütme. Page/pageSize olmadığında sayfalama uygulama.
- Tek sorgunun WHERE, ORDER BY, LIMIT/OFFSET (veya eşdeğer PostgreSQL SQL'i) ürettiğini doğrula. ToQueryString ve yerel command logu kullan.
- Aynı veriyle iki sayfa isteğinde kayıtların çakışmadığını doğrula. Boş liste 200 ve [] olarak kalmalı. Test için Notebook, Mouse, Keyboard seed'ini kullan ve aynı fiyatlı bir ürün ekleyerek tie-breaker'ı sına.

| İstek (seed) | Beklenen |
|---|---|
| GET /api/products | 200, mevcut ürün dizisi |
| ?category=Electronics | Mouse, Keyboard |
| ?minPrice=80&maxPrice=250 | Notebook, Mouse |
| ?minPrice=9999 | 200, [] |
| ?page=1&pageSize=2 | Notebook (80), Mouse (250) |
| ?page=2&pageSize=2 | Keyboard (500) |
| ?page=1 veya ?pageSize=2 | 400 |
| ?page=0&pageSize=101 | 400 |
| ?minPrice=-1 veya ?minPrice=500&maxPrice=100 | 400 |

Her test için sabit seed kullan; eş fiyatlı ek denemeyi diğer sonuçlardan ayır. 17. günün POST/PUT/DELETE senaryolarını en az birer kez regresyon olarak kontrol et.

## Git ve teslim

**15.20–15.30 · Teslim**

- Api/requests.http içinde filtre, geçersiz parametre ve iki sayfa istekleri bulunsun.
- docs/day18-results.md: G01 tracking ve SQL, G02 projection, G03 sorgu sayısı, G05 HTTP status ve gerçek ID/SQL kanıtı.
- Build al. Ürün response sözleşmesi değişmediyse diff'i kontrol ederek commit et.

```powershell
dotnet build
git status
git add -- Api docs
git diff --cached
git commit -m "Add server-side product filtering and pagination"
```

## Gün sonu sınavı

**15.30–16.00 · Bağımsız değerlendirme**

10 dk teori, 15 dk kodlama, 5 dk kayıt. Kaynak kullanmadan çöz.

### Teori — 50 puan
1. IQueryable ve IEnumerable farkını SQL açısından açıkla.
2. ToListAsync ve ToQueryString hangi işi yapar? Hangisi sorguyu yürütür?
3. AsNoTracking neden salt okunur sorguda yararlı olabilir?
4. N+1 problemini bir örnekle tanımla.
5. Sayfalama neden fiyat eşit olduğunda ikinci sıralama anahtarına ihtiyaç duyar?

### Uygulama — 50 puan
Ayrı bir taslakta Book ve Author ilişkisi bulunan context'i varsay. Bir yazar adı ve minimum sayfa sayısı ile filtrelenen, sayfa sayısı ve ID'ye göre sıralanan, 5 kayıtlık sayfalı kitap özet sorgusu tasarla. Özet yalnız title, authorName ve pageCount içersin. DB tarafında filtre (15), sıralama/sayfalama (15), projection (10), async ve no-tracking kararı (10). Çözümü kaydet.

## Kavram sözlüğü

**Başvuru · İsteğe bağlı**

| Terim | Anlamı |
|---|---|
| IQueryable | Sağlayıcının çevirebileceği sorgu ifadesi |
| Materialization | Sorgu sonucunun C# nesnelerine dönüştürülmesi |
| Tracking | Context'in entity state ve değişikliklerini izlemesi |
| Projection | Sorgudan yalnız gerekli alanların seçilmesi |
| N+1 | İlk sorgu ardından her satır için ayrı sorgu |
| Offset pagination | Sıralı sonuçta atlama ve limit |

## Sık yapılan hatalar

**Başvuru · İsteğe bağlı**

| Hata | Doğru yaklaşım |
|---|---|
| ToList önce Where | Filtreyi DB sorgusunda kur |
| Her navigation için loop sorgusu | Projection veya uygun eager loading |
| Include ile bütün grafiği çekmek | Gereken alanları seç |
| OrderBy olmadan Skip/Take | Kararlı fiyat/ID sıralaması |
| Boş listeye 404 | 200 ve boş dizi |
| Güncellemeyi no-tracking entity ile otomatik beklemek | Tracking ve state yönetimini bilinçli kullan |

## LeetCode 88 — Merge Sorted Array

**İsteğe bağlı · Algoritma · Easy · C#**

> **İsteğe bağlı**
>
> [LeetCode — Merge Sorted Array](https://leetcode.com/problems/merge-sorted-array/) · Günlük süreye dahil değil.

Sıralı iki tamsayı dizisini platformun verdiği koşullarda tek sıralı diziye birleştir. Örnek: [1,2,3,0,0,0], m=3 ve [2,5,6], n=3 → [1,2,2,3,5,6]. Sıralama ve veri işleme mantığını pekiştir; hazır çözüm kullanma.
