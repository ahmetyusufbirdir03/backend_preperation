# 17. Gün (4. Hafta, 2. Gün) — EF Core ilişkileri, Fluent API ve asenkron CRUD

22 Aralık 2026, Salı · C# / .NET 10 · 5 sa 20 dk net çalışma · 26 dk video.

Mevcut Shop API'nin bellek içi ürün store'unu gerçek PostgreSQL erişimiyle değiştir; ilişkileri ve HTTP sözleşmesini koru.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve hazırlık |
| 09.00–10.00 | Navigation, FK ve join entity |
| 10.00–10.20 | Mola |
| 10.20–11.10 | Fluent API, kısıtlar ve migration |
| 11.10–12.00 | Kategori eşlemesi ve test verisi |
| 12.00–13.00 | Öğle arası |
| 13.00–14.00 | Scoped ProductService ve async okuma |
| 14.00–15.00 | Async yazma, HTTP kabul testi ve Bug Fix |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Video süreleri yayımlanmış bölüm listelerinden seçilmiştir. Yazılı kaynaklar isteğe bağlıdır ve net süreye dahil değildir. Bro Code'da uygun EF Core dersi doğrulanamadığı için alternatif kaynak seçildi. Video oynatımı ve C# derleme testi doğrulanmadı.

## Navigation, FK ve join entity

**09.00–10.00 · Öğrenme ve uygulama · G01**

> **Kritik — Dünkü proje**
>
> ShopDbContext, Product ve Category entity'leri, shop_ef_lab migration'ları ve ProductService/IProductService sözleşmesi bugün gerekli. 15. gün SQL projesindeki customers, orders ve order_items tasarımını model referansı olarak kullan; shop_sql_project DB'sine migration uygulama.

> **Video · Patrick God · EN**
>
> [.NET 6 & EF Core — ALL Relationships (1:1, 1:n, n:n)](https://www.youtube.com/watch?v=FHx6AGVF_IE&t=835s) — 13:55–19:37 · **5:42**. Bir-çok ilişki ve yeni migration. .NET 6/SQL Server değil .NET 10/Npgsql kullan; örnek controller ve oyun modelini projene kopyalama.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships) — navigation, FK ve principal/dependent; 8 dk.
>
> [Microsoft — Many-to-many relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/many-to-many) — join entity; 5 dk.

### Konu anlatımı
Bir FK, ilişkisel tarafı temsil eden scalar değerdir; navigation property, C# tarafındaki ilgili entity veya koleksiyondur. Bir müşteri birden fazla siparişe, bir sipariş birden fazla sipariş satırına sahip olur. Bir ürün birçok sipariş satırında kullanılabilir. OrderItem ayrı entity olmalıdır çünkü ilişki sadece iki ID'den oluşmaz; miktar ve satış anındaki fiyatı da taşır.

| İlişki | Çok tarafındaki FK |
|---|---|
| Category 1 → N Product | Product.CategoryId |
| Customer 1 → N Order | Order.CustomerId |
| Order 1 → N OrderItem | OrderItem.OrderId |
| Product 1 → N OrderItem | OrderItem.ProductId |

### Öğretici örnek — kütüphane
```csharp
public class Shelf
{
    public int Id { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

public class Book
{
    public int Id { get; set; }
    public int ShelfId { get; set; }
    public Shelf Shelf { get; set; } = null!;
}
```

ShelfId zorunlu bir FK olduğundan her Book'un geçerli Shelf kaydı olmalıdır. Navigation otomatik olarak her sorguda yüklenmez; yükleme yöntemleri yarın işlenecek.

### G01 — Sipariş modelini tasarla
5:42 video, 14:18 ilişki taslağı ve 40 dk entity uygulaması.
- Customer: kimlik ve zorunlu müşteri adı. Order: kimlik, CustomerId, oluşturulma tarihi (UTC), müşteri ve satır navigation'ları.
- OrderItem: kimlik veya uygun birleşik anahtar, OrderId, ProductId, pozitif Quantity, decimal UnitPrice ve navigation'lar. Aynı siparişte aynı ürüne iki satır açılmasını DB unique kısıtı ile de koru.
- Product'taki Stock alanını koru; yoksa 16. gün migration'ı üzerinden ekle. Negatif stok veya satış fiyatı geçersizdir. UnitPrice katalog fiyatından bağımsız tarihsel değer olmalıdır.
- API'nin ProductResponse DTO'sunu entity ile değiştirme. Sipariş endpoint'leri bugün yazılmayacak.

## Fluent API, kısıtlar ve migration

**10.20–11.10 · Öğrenme ve uygulama · G02**

> **Video · Trevoir Williams · EN**
>
> [.NET Entity Framework Core Full Tutorial — Validations and Configurations](https://www.youtube.com/watch?v=GDkA28nu9SM&t=16961s) — 04:42:41–04:53:05 · **10:24**. Entity yapılandırması ve doğrulama. EF Core 6/SQL Server örneğini .NET 10/PostgreSQL'e uyumla.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — One-to-many relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-many) — Required one-to-many without cascade delete; 6 dk.

### Öğretici örnek
Kütüphane örneğinde kitap varken rafın silinmesini engelleyen ilişki:

```csharp
builder.Entity<Book>()
    .HasOne(b => b.Shelf)
    .WithMany(s => s.Books)
    .HasForeignKey(b => b.ShelfId)
    .OnDelete(DeleteBehavior.Restrict);
```

Fluent API, kolonların yanında ilişki yönü ve delete behavior'ı kontrol eder. Required FK'nın null olmaması tek başına cascade davranışını belirlemez; tarihi kayıtları korumak için açık tercih yap.

### G02 — Model eşlemesini uygula
10:24 video, 24:36 mapping ve 15 dk migration inceleme.
- Customer, Order ve OrderItem için DbSet ekle ve G01'deki FK'ları Fluent API ile eşle.
- Quantity > 0, UnitPrice >= 0, Stock >= 0 kısıtları ve açık decimal precision/scale tanımla. Veritabanı migration'ındaki CHECK ifadelerinin gerçek kolonlarla eşleşmesini doğrula.
- Product → OrderItem ve Customer → Order ilişkisinde geçmiş kayıtları silmeyecek davranış belirle. OrderItem, Order'a bağlıdır; silme kararını belgeleyerek sipariş geçmişini koru.
- SQL üretimini gözden geçir; ürünleri düşüren veya yeniden oluşturan istemsiz değişiklik olmamalı.

```powershell
cd Api
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef migrations add AddOrderRelationships --context ShopDbContext
dotnet ef migrations script --context ShopDbContext
dotnet ef database update --context ShopDbContext
```

### Kabul kriterleri

| Kontrol | Beklenen |
|---|---|
| Önceki ürünler | ID, ad, fiyat ve kategori hâlâ mevcut |
| Zorunlu FK | Geçersiz CustomerId veya ProductId DB tarafından reddedilir |
| Sipariş satırı | Pozitif miktar ve tarihsel birim fiyat |
| İlişkili ürün | Silme FK constraint ile bloke edilir |
| Yeni migration | Geçmiş ve snapshot güncel |

## Kategori eşlemesi ve test verisi

**11.10–12.00 · Uygulama · G03**

30 dk DTO eşleme ve kategori davranışı tasarımı, 20 dk test verisi ve DBeaver kontrolü.

### Görev tanımı
ProductResponse, mevcut id/name/price/category alanlarını korumalıdır. Category artık ilişkili entity olsa da istemciye iç FK veya Category nesnesi zorla açılmaz.

| Ürün | Fiyat (TL) | Kategori | Stok |
|---|---:|---|---:|
| Mouse | 250 | Electronics | 10 |
| Keyboard | 500 | Electronics | 8 |
| Notebook | 80 | Office | 20 |

Müşteriler: Ayşe ve Deniz. Gerçek ID'leri seed kaydından öğren. Test için shop_ef_test adlı ayrı DB oluştur, aynı migration'ları ona da uygula. Bağlantı anahtarını ayrı tut; testlerin development DB'sine yazmasını engelle. Test bağlantısını User Secrets veya test runner yapılandırması üzerinden ver. Migration uygularken ayrı test bağlantısının seçildiğini ve SELECT current_database() sonucunu kontrol et; sonrasında development bağlantısına geri dön.

### Gereksinimler
- Mevcut kategori metin DTO'sunu koru. Boş/whitespace kategori geçersizdir. Geçerli ad için önce mevcut kategoriyi bul; yoksa güvenli biçimde oluştur.
- Kategori Trim ve büyük/küçük harf standardını açıkça belirle ve belgeleyerek aynı karşılaştırmayı kullan. Benzersizlik DB unique kısıtı ile korunmalı. Eşzamanlı eklemede unique ihlalini fark et; hata güvenli biçimde ele alınmalı.
- Ürünle kategori kaydının birlikte yazılması gerektiğinde tek iş birimi kullan. Ürüne geçersiz kategori FK'si atama.
- Seed tekrarında müşteri ve kategori kopyalanmasın. Teste başlamadan ürünlerin stokları belirtilen değerlerde olmalı. Günlük test denemelerini ayrı fixture veya kontrollü reset ile izole et.

| Senaryo | Beklenen |
|---|---|
| Aynı kategori adı | Var olan CategoryId kullanılır |
| Yeni geçerli kategori | Tek kategori kaydı açılır |
| Boş kategori | 400; değişiklik yok |
| API yanıtı | category alanı string, iç navigation grafiği yok |

## Scoped ProductService ve async okuma

**13.00–14.00 · Öğrenme ve uygulama · G04**

> **Video · freeCodeCamp / Alan Omary · EN**
>
> [Build REST APIs in .NET 9 — Implementing CRUD operations](https://www.youtube.com/watch?v=38GNKtclDdE&t=2848s) — 47:28–57:22 · **9:54**. Async EF okuma/yazma metotları; bitiş aralığı bölüm analizinden doğrulandı. Videoda DbContext doğrudan controller'a giriyor; kendi ProductService yapını koru, Npgsql kullan.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Async programming with EF Core](https://learn.microsoft.com/en-us/ef/core/miscellaneous/async) — async operators, cancellation token; 5 dk.
>
> [Microsoft — Saving data](https://learn.microsoft.com/en-us/ef/core/saving/) — basic saving; 5 dk.

### Konu anlatımı
DbContext thread-safe değildir. Tek context üzerinde aynı anda iki operasyon çalıştırma; her DB I/O çağrısını await et. Add/Remove gibi takip işlemlerinin her biri sorgu değildir. SaveChangesAsync gerçek veritabanı yazmasını başlatır. CancellationToken istemcinin iptal sinyalini async I/O'ya taşır.

### Öğretici örnek — kitap kataloğu
```csharp
public async Task<Book?> FindBookAsync(int id, CancellationToken ct)
{
    return await db.Books
        .FirstOrDefaultAsync(b => b.Id == id, ct);
}
```

Bu örnekte db, servisin scoped context'idir. Controller'dan servis çağrısına token aktarılır. Entity'yi doğrudan API response olarak açmak yerine gereken alanları DTO'ya dönüştür.

### G04 — Bellek içi okumayı taşı
9:54 video, 10:06 servis sözleşmesi, 40 dk uygulama.
- ProductService'in ve interface'inin ilgili metotlarını Task dönecek şekilde güncelle. Program.cs'de singleton InMemoryProductStore kaydını kaldır, ProductService'i scoped tut.
- GET /api/products: EF ile tüm ürünleri ve kategori adını okuyup ProductResponse dizisi döndür. Boş durumda 200 ve [].
- GET /api/products/{id}: gerçek ID'ye göre asenkron sorgu, varsa 200 ve DTO, yoksa 404.
- Controller'ın HTTP sorumluluğu ve logging/ProblemDetails davranışı korunmalı. GET isteklerinde SaveChangesAsync çağırma.
- CancellationToken controller'dan servise, oradan EF sorgusuna ulaşmalı. Çalışan GET'leri requests.http ile test et.

## Async yazma, HTTP kabul testi ve Bug Fix

**14.00–15.00 · Uygulama · G05**

### Görev tanımı
G04'teki service üzerinde 33 dk yazma, 17 dk HTTP kabul testi ve 10 dk Bug Fix/sonuç kaydı.

- POST: DTO doğrulaması çalışsın. Fiyat 0 olabilir; gönderilmeyen veya negatif fiyat 400 üretmeli. Geçerli kategoriyle ürünü ekle; SaveChangesAsync sonrasında DB'nin ürettiği ID ile 201 ve Location dön.
- PUT: var olan ID'nin alanlarını değiştir, kategori eşlemesini yap, asenkron kaydet ve 204 dön. Olmayan ID 404 olmalı; yeni ürün yaratılmamalı.
- DELETE: olmayan ID 404, kullanılmayan ürünün silinmesi 204. Bağlı sipariş satırı varsa FK ürünün silinmesine izin vermemeli; güvenli 409 dönüşü 19–20. gün tamamlanacak.
- JSON'da id/name/price/category sözleşmesi korunmalı. Fiyat ve kategori doğrulaması başarısız olduğunda DB'ye yazılmamalı. Gerçek ID'leri response'dan al.

### HTTP denemesi
```http
@baseUrl = http://localhost:5077

POST {{baseUrl}}/api/products
Content-Type: application/json

{"name":"USB Cable","price":0,"category":"Electronics"}

###
GET {{baseUrl}}/api/products
Accept: application/json
```

| Sıra | Senaryo | Beklenen |
|---|---|---|
| 1 | GET liste ve GET mevcut ID | 200, DTO |
| 2 | POST USB Cable, price 0 | 201, doğru Location |
| 3 | GET Location; uygulamayı yeniden başlat | 200, kayıt kalıcı |
| 4 | POST price eksik / -1 | 400, kayıt yok |
| 5 | PUT yeni ID, price 175 | 204, sonraki GET 175 |
| 6 | PUT olmayan ID | 404, ekleme yok |
| 7 | DELETE kullanılmayan yeni ID | 204; DB'de kayıt yok |
| 8 | DELETE aynı ID tekrar | 404 |

### Bug Fix — Kaydetmeden başarılı dönme
Aşağıdaki bilinçli kusurlu kod bağımsız bir Book örneğidir:

```csharp
public async Task<int> CreateAsync(Book book, CancellationToken ct)
{
    db.Books.Add(book);
    return book.Id;
}
```

ID 0 kalıyor veya kayıt restart sonrası bulunamıyor. Nedenini açıkla, düzelt ve yeni context ile sorgulayarak regresyonu test et. Hazır çözüm yok. Kendi ProductService kodunda aynı davranış olmadığını da kontrol et.

## Git ve teslim

**15.20–15.30 · Teslim**

- Beş CRUD operasyonunun gerçek HTTP denemelerini Api/requests.http içinde kaydet. Sonuçları docs/day17-results.md dosyasına status, ID, Location ve SQL kontrolüyle yaz.
- Eski in-memory testlerin hangi bağımlılığa ihtiyaç duyduğunu tespit et; testleri başarılı görünmesi için silme. README'de category yazım politikasını, test DB ayrımını ve ProductService lifetime'ını belirt.
- Build al, migration'ları ve değişiklikleri kontrol edip commit et.

```powershell
dotnet build
git status
git diff
git add -- Api docs README.md
git diff --cached
git commit -m "Replace in-memory product store with async EF Core CRUD"
```

## Gün sonu sınavı

**15.30–16.00 · Bağımsız değerlendirme**

10 dk teori, 15 dk kodlama, 5 dk kayıt. Not, kaynak veya yapay zekâ kullanma.

### Teori — 50 puan
1. FK ve navigation property farkı nedir?
2. OrderItem neden yalnız iki ID'den oluşan bir ilişki değildir?
3. Scoped ProductService ile scoped DbContext ilişkisi neden uygundur?
4. SaveChangesAsync ne zaman çağrılır? GET'te neden gerekmez?
5. DTO yerine ilişkili entity döndürmenin iki sakıncası nedir?

### Uygulama — 50 puan
Ayrı bir taslakta Department ve Employee entity'leriyle gerekli bire-çok ilişkiyi tanımla. EmployeeService'te ID ile async okuma ve yeni çalışan oluşturma imzalarını ve gövdelerini yaz; CancellationToken aktar ve department geçerliliğini kontrol et. İlişki (15), async okuma (10), yazma ve persistence (15), doğru bulunamama/validation ve token (10). Ana Shop koduna ekleme.

## Kavram sözlüğü

**Başvuru · İsteğe bağlı**

| Terim | Anlamı |
|---|---|
| Principal / Dependent | İlişkide ana kayıt / FK'yi taşıyan bağımlı kayıt |
| Navigation | İlişkili entity'ye C# üzerinden erişim |
| Fluent API | Kod üzerinden model konfigürasyonu |
| Join entity | İki ilişkiyi ve ek alanları taşıyan entity |
| Restrict delete | Bağlı kayıt varken ana kaydın silinmesini engelleme |
| CancellationToken | Async işlem için işbirlikli iptal sinyali |

## Sık yapılan hatalar

**Başvuru · İsteğe bağlı**

| Hata | Doğru yaklaşım |
|---|---|
| Category string'i entity response ile değiştirmek | DTO sözleşmesini koru |
| Context'i singleton serviste tutmak | Scoped servis ve context |
| Async metodu await etmemek | I/O'yu await et ve token aktar |
| Her metotta SaveChanges | Yalnız yazma iş biriminde |
| Yanlış cascade delete | Geçmiş kayıtları koruyan FK politikası |
| Test DB yerine geliştirme DB | Açık bağlantı ve kontrollü seed |

## LeetCode 349 — Intersection of Two Arrays

**İsteğe bağlı · Algoritma · Easy · C#**

> **İsteğe bağlı**
>
> [LeetCode — Intersection of Two Arrays](https://leetcode.com/problems/intersection-of-two-arrays/) · Günlük süreye dahil değil.

İki tamsayı dizisinin ortak değerlerini, her bir değer sonuçta en fazla bir kez bulunacak şekilde döndür. Örnek: [1,2,2,1] ve [2,2] → [2]. İki veri kümesinin ortaklık ilişkisini bağımsız algoritma üzerinden pekiştir.
