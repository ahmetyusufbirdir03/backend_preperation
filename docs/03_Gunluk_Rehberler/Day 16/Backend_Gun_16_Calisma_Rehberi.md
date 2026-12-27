# 16. Gün (4. Hafta, 1. Gün) — EF Core, Npgsql ve Migration

21 Aralık 2026, Pazartesi · C# / .NET 10 · 5 sa 20 dk net çalışma · 1 sa 16 dk 41 sn video.

Mevcut Shop API ile PostgreSQL arasında kalıcı veri bağlantısı kur; model, migration ve gerçek veritabanında kalıcılık deneyini tamamla.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve hazırlık |
| 09.00–09.30 | ORM, DbContext ve DbSet |
| 09.30–10.00 | Npgsql, paketler ve bağlantı |
| 10.00–10.20 | Mola |
| 10.20–11.10 | Entity modeli ve Fluent API |
| 11.10–12.00 | İlk migration ve şema kontrolü |
| 12.00–13.00 | Öğle arası |
| 13.00–14.00 | Başlangıç verileri ve model değişikliği |
| 14.00–15.00 | EF ile kalıcılık deneyi |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Videoların bölüm aralıkları yayımlanmış zaman listelerinden seçildi (1× hız). Yazılı kaynaklar isteğe bağlıdır ve net çalışma süresine eklenmemiştir. Bro Code'da doğrudan uygun EF Core dersleri doğrulanamadığı için alternatif kaynaklar seçildi. Video oynatımı ve C# örneklerinin derlenmesi doğrulanmadı.

## ORM, DbContext ve DbSet

**09.00–09.30 · Öğrenme · G01**

> **Kritik — Mevcut proje**
>
> 7–9. günlerde geliştirdiğin Shop API, DTO'lar, servis/store sözleşmeleri, logging ve ProblemDetails davranışını kullan. 15. günün SQL şeması model tasarımına rehber olacak; SQL projesinin veritabanı shop_sql_project ayrı kalacak. Yeni bir Shop API yazma. Bugün eski ürün CRUD davranışı çalışmaya devam edecek, asıl servis geçişi yarın yapılacak.

> **Video · Microsoft / Let's Learn .NET · EN**
>
> [Let's Learn .NET: Data — Introduction to Entity Framework Core](https://learn.microsoft.com/en-us/shows/lets-learn-dotnet/lets-learn-dotnet-data) — 02:40–20:55 · **18:15**. Sayfadaki 02:40 bölümünü seç; ORM, model ve EF Core'un çalışma biçimini öğren. 2022 örneklerini .NET 10 ve PostgreSQL ile uyarlayacağız.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — EF Core overview](https://learn.microsoft.com/en-us/ef/core/) — The model, querying ve saving data; 5 dk.

### Çalışma sırası
- 18 dk 15 sn: Video.
- 6 dk 45 sn: ORM kavramlarını 3. hafta SQL bilgilerinle karşılaştır.
- 5 dk: Mevcut Shop solution'ında model, service/store ve DTO dosyalarını bul.

### Konu anlatımı
ORM (Object-Relational Mapper), C# nesneleri ile veritabanı tabloları arasındaki eşleştirmeyi yönetir. EF Core, LINQ sorgusunun çevrilebilir bölümünü sağlayıcı üzerinden SQL'e çevirir. SQL bilgisi hâlâ gereklidir; veri türü, constraint, indeks ve transaction kararları veritabanında etkili olur.

| Kavram | Sorumluluk |
|---|---|
| Entity | Kalıcı modeldeki bir kaydı temsil eder. |
| DbSet | Belirli entity tipi için sorgulama ve değişiklik giriş noktasıdır. |
| DbContext | Model, bağlantı yapılandırması, değişiklik takibi ve iş birimini yönetir. |
| Npgsql provider | EF Core'un PostgreSQL ile çalışmasını sağlar. |
| Migration | Modelin şema değişikliklerini sürümlendirir. |

### G01 — Proje keşfi
Mevcut API'de ürünün nereden okunduğunu ve POST/PUT/DELETE işlemlerinin nereye yazdığını takip et. `docs/day16-setup.md` içine mevcut service/store lifetime'larını, hedef veritabanını ve bugün korunacak endpoint'leri yaz. DbContext'in neden istek başına scoped olması gerektiğini kendi cümlelerinle açıkla.

## Npgsql, paketler ve bağlantı

**09.30–10.00 · Öğrenme ve kurulum · G02**

> **Video · freeCodeCamp / Alan Omary · EN**
>
> [Build REST APIs in .NET 9 — Database connection](https://www.youtube.com/watch?v=38GNKtclDdE&t=2069s) — 34:29–44:19 · **9:50**. DbContext, DbSet ve DI bağlantısını izle. Videodaki SQL Server, UseSqlServer ve .NET 9 adımlarını kopyalama; PostgreSQL, UseNpgsql, .NET 10 ve User Secrets kullan.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Npgsql — EF Core provider](https://www.npgsql.org/efcore/) ve [10.0 release notes](https://www.npgsql.org/efcore/release-notes/10.0.html) — Kurulum; 5 dk.
>
> [Microsoft — EF CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) — installation, update; 5 dk.

### Kurulum
Videodan sonra 20 dk 10 sn içinde Visual Studio ve NuGet üzerinden uyumlu sürümleri kontrol et, paketleri ekle ve veritabanını hazırla. Ön sürüm kullanma. Proje kökündeki PowerShell'de:

```powershell
dotnet --list-sdks
dotnet tool list -g
dotnet ef --version
dotnet list Api/Shop.Api.csproj package
```

.NET 10 SDK, EF Core 10.x, Microsoft.EntityFrameworkCore.Design 10.x, Npgsql.EntityFrameworkCore.PostgreSQL 10.x ve dotnet-ef 10.x uyumlu olmalı. Visual Studio NuGet Package Manager'da kararlı paket sürümlerini ve Npgsql'ın EF Core bağımlılık aralığını kontrol et. Aynı EF Core paketlerinin uyumlu patch sürümlerini seç. Aşağıdaki yer tutucuları gerçek kararlı sürüm numaralarıyla değiştir; proje yolun farklıysa uyumla.

```powershell
cd Api
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version <Npgsql-10.x>
dotnet add package Microsoft.EntityFrameworkCore.Design --version <EF-10.x>
# Araç yoksa:
dotnet tool install --global dotnet-ef --version <EF-10.x>
# Zaten varsa install yerine tool update kullan.
dotnet user-secrets init
```

DBeaver'da PostgreSQL sunucuna bağlan. Yetkili eğitim kullanıcısıyla yalnız shop_ef_lab adlı yeni veritabanını oluştur; SQL projesini değiştirme. Aşağıdaki SQL'i mevcut yönetim DB'sinde, açık transaction dışında yalnız bir kez çalıştır.

```sql
CREATE DATABASE shop_ef_lab;
```

Gerçek bağlantıyı User Secrets'a ekle. Örnek yer tutucular gerçek değer değildir. Parolanı kaynak koda, appsettings.json'a, ekran görüntüsüne, commit'e veya rapora koyma. User Secrets geliştirme amaçlıdır, şifreli üretim kasası değildir.

```powershell
dotnet user-secrets set "ConnectionStrings:Shop" "Host=localhost;Port=5432;Database=shop_ef_lab;Username=<user>;Password=<password>"
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

### G02 — Bağlantı hazırlığı
- Uyumlu paket/araç sürümlerini bağlantı bilgisi olmadan raporla.
- DBeaver'da shop_ef_lab bağlantısını aç; `SELECT current_database();` sonucunu doğrula.
- `dotnet build` çalıştır. Bağımlılık hatası varsa model yazmaya geçmeden sürüm çakışmasını gider.

## Entity modeli ve Fluent API

**10.20–11.10 · Öğrenme ve uygulama · G03**

> **Video · Trevoir Williams · EN**
>
> [.NET Entity Framework Core Full Tutorial — Defining Data Models](https://www.youtube.com/watch?v=GDkA28nu9SM&t=617s) — 10:17–18:28 · **8:11**. Entity ve model eşleme; EF Core 6'daki SQL Server paketlerini değil, kurduğun 10.x PostgreSQL ortamını kullan.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — DbContext lifetime and configuration](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/) — AddDbContext, constructor; 7 dk.
>
> [Microsoft — One-to-many relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-many) — Required one-to-many; 5 dk.

### Öğretici örnek — farklı iş alanı
Kütüphane modelinde fiyatın hassasiyeti ve DbSet eşlemesi:

```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
}

public class LibraryContext(DbContextOptions<LibraryContext> options)
    : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Book>().Property(b => b.Title)
            .IsRequired().HasMaxLength(150);
        builder.Entity<Book>().Property(b => b.Price)
            .HasPrecision(12, 2);
    }
}
```

EF Core paketiyle Microsoft.EntityFrameworkCore namespace'ini ekle. HasPrecision(12, 2) PostgreSQL'de numeric(12,2) üretir; en fazla 10 tam ve 2 ondalık basamak saklanır. Bu özellik negatif fiyatı tek başına engellemez; check constraint ayrıca gerekir. Fluent API, model eşlemesini merkezi olarak tanımlar.

### G03 — Model oluştur
35 dk uygulama, kalan 6 dk 49 sn model kontrolü.
- Mevcut Product modelinin DTO sözleşmesini değiştirmeden kalıcı Product ve Category entity'lerini belirle.
- Product: sunucunun ürettiği pozitif ID, zorunlu ad, decimal fiyat ve zorunlu CategoryId FK. Category: ID ve benzersiz, boş olmayan ad.
- Ürün adının benzersiz olması gerekmez. Fiyat 0 olabilir, negatif olamaz. Açık precision/scale seç (örneğin 12,2); mevcut DTO uzunluk kurallarını koru. DB constraint ile uygulama doğrulamasını ayrı değerlendir.
- ShopDbContext'e Product ve Category için DbSet ekle. Model mapping'ini Fluent API ile tanımla. Category 1 → N Product; kategori silinince ürünlerin kendiliğinden silinmesine izin verme.
- Program.cs'de bağlantı ayarını yapılandırmadan al ve AddDbContext ile UseNpgsql kullan. Varsayılan lifetime scoped'dur. Eski singleton store'a DbContext bağlama.

| Kontrol | Beklenen |
|---|---|
| Fiyat | numeric seçilen precision/scale, NOT NULL, CHECK price >= 0 |
| CategoryId | FK ve NOT NULL |
| Kategori adı | UNIQUE, zorunlu |
| DI | ShopDbContext scoped olarak çözülür; eski API çalışır |

## İlk migration ve şema kontrolü

**11.10–12.00 · Öğrenme ve uygulama · G04**

> **Video · Trevoir Williams · EN**
>
> [.NET Entity Framework Core Full Tutorial — Migrations and Database Schema Management](https://www.youtube.com/watch?v=GDkA28nu9SM&t=1665s) — 27:45–44:31 · **16:46**. Migration oluşturma, inceleme ve uygulama; SQL Server yerine Npgsql kullan. EF Core 10 CLI komutlarını aşağıdaki gibi çalıştır.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Migrations overview](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/) — first migration, updating the database; 5 dk.

### Konu anlatımı
Migration, mevcut model ile son snapshot arasındaki şema farkını tarif eder. Up ileri değişikliği, Down geri alma değişikliğini, ModelSnapshot ise son EF şema görünümünü taşır. Uygulama kaydı eklemek migration değildir. Migration dosyasını okumadan veritabanına uygulamak, yanlış şema veya veri kaybı oluşturabilir.

### G04 — İlk şemayı kur
33 dk 14 sn uygulama ve SQL kontrolü. API projesinin içinde ve Development ortamında:

```powershell
dotnet ef migrations add InitialCatalog --context ShopDbContext
dotnet ef migrations script --context ShopDbContext
dotnet ef database update --context ShopDbContext
dotnet ef migrations list --context ShopDbContext
```

- Önce üretilen Up/Down, snapshot ve SQL'i incele. `current_database()` ile hedefi kontrol et. InitialCatalog yalnız shop_ef_lab'a uygulanmalı.
- DBeaver'da yeni bağlantıyı refresh et; tablo, FK, identity, unique constraint, check constraint ve fiyat türlerini incele.
- DBeaver'ın şema görünümündeki migration geçmişi tablosunda InitialCatalog kaydını bul. SQL projesinin tabloları olduğu gibi kalmalı.

```sql
SELECT table_name, column_name, data_type, is_nullable,
       numeric_precision, numeric_scale
FROM information_schema.columns
WHERE table_schema = 'public'
ORDER BY table_name, ordinal_position;
```

### Kabul kriterleri
Migration kaynak kodda mevcut, şema doğru eğitim DB'sinde oluşmuş ve geçmiş tablosunda uygulanmış olarak görülmüş olmalıdır. Çıktıyı day16-setup.md'ye kaydet.

## Başlangıç verileri ve model değişikliği

**13.00–14.00 · Öğrenme ve uygulama · G05**

> **Video · freeCodeCamp / Alan Omary · EN**
>
> [Build REST APIs in .NET 9 — Seeding data](https://www.youtube.com/watch?v=38GNKtclDdE&t=2659s) — 44:19–47:28 · **3:09**. Seed ve model değişikliği; SQL Server/PMC yerine PostgreSQL ve dotnet ef kullan.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Data Seeding](https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding) — UseSeeding/UseAsyncSeeding ve model managed data; 8 dk.

### Görev tanımı
Yarın in-memory store'dan EF Core'a geçerken aynı örnek katalog kullanılabilmeli. Aşağıdaki seed verilerini kendi mevcut sözleşmenle karşılaştır ve DB'de oluştur.

| Ürün | Örnek ID | Fiyat | Kategori |
|---|---:|---:|---|
| Mouse | 101 | 250 | Electronics |
| Keyboard | 102 | 500 | Electronics |
| Notebook | 103 | 80 | Office |

- Bir seed yaklaşımı seç: EF Core 10 UseSeeding/UseAsyncSeeding veya kontrollü yerel seed adımı. Tekrar çalıştırıldığında aynı başlangıç ürünlerini yeniden oluşturmamalı. Sabit model seed kullanıyorsan HasData'nın migration ile yönetildiğini bil.
- Identity ID'lerini DB üretsin ve gerçek ID'leri kaydet. 101–103'ü korumayı seçersen sonraki identity değerinin bu ID'lerle çakışmadığını ayrıca doğrula.
- Category kaydının tekil olduğunu ve ürünlerin doğru FK ile bağlandığını kontrol et.
- Ardından Product modeline yarınki stok gereksinimi için negatif olmayan integer Stock alanını ekle. Mevcut satırlara mantıklı başlangıç değeri ver; yarın baz verilerle düzenlenecek. Yeni `AddProductStock` migration'ı üret, SQL'ini kontrol edip uygula. İlk migration'ı değiştirme.
- Yeni migration sonrası ürün sayısı, fiyat ve kategorilerin değişmediğini doğrula.

Kalan 56 dk 51 sn: 26 dk seed, 20 dk model değişikliği/migration, 10 dk 51 sn doğrulama.

## EF ile kalıcılık deneyi

**14.00–15.00 · Uygulama · G06**

> **Video · Microsoft / Let's Learn .NET · EN**
>
> [Let's Learn .NET: Data — Interacting with Data in EF Core](https://learn.microsoft.com/en-us/shows/lets-learn-dotnet/lets-learn-dotnet-data) — 01:31:30–01:52:00 · **20:30**. Sayfadaki 1:31:30 bölümüne git; veri okuma/yazma akışını izle. 2022 örneklerindeki sağlayıcıyı değil Npgsql'ı kullan.

> **Yazılı kaynak · EN · İsteğe bağlı**
>
> [Microsoft — Saving data](https://learn.microsoft.com/en-us/ef/core/saving/) — basic SaveChanges; 5 dk.

### Öğretici örnek
Aşağıdaki küçük örnek kütüphane context'inin bir scope içinde çalıştığını varsayar. Add değişikliği takip etmeye başlar, SaveChangesAsync kaydı kalıcı yapar; ikinci okuma yeni context ile ispatlanmalıdır.

```csharp
library.Books.Add(new Book { Title = "SQL", Price = 42.50m });
await library.SaveChangesAsync(ct);
var saved = await library.Books
    .AsNoTracking()
    .FirstOrDefaultAsync(b => b.Title == "SQL", ct);
```

### G06 — Kalıcılığı kanıtla
39 dk 30 sn: 20 dk yerel deneme kodu, 15 dk restart ve DBeaver, 4 dk 30 sn kayıt.
- ShopDbContext'i bir yerel deneme scope'unda çöz. Public endpoint'lerin mevcut store davranışını değiştirme. Geçici deneme girişini sadece Development'ta kullan; tamamlandığında kaldır.
- `EF Demo Cable` adlı 150 TL fiyatlı bir Electronics ürünü EF üzerinden kaydet, ID'yi al; mevcut category FK'sini kullan.
- Yeni scope/context ile ID üzerinden sorgula. DBeaver'da aynı ID'nin varlığını doğrula. Tablo adların büyük harf içeriyorsa PostgreSQL'de çift tırnak kullan.
- API'yi kapatıp yeniden aç; eski context'e ihtiyaç olmadan aynı DB kaydını oku. Deneme kaydını yalnız doğru DB'den kaldırabilirsin; seed kayıtlarını koru.

| Senaryo | Beklenen |
|---|---|
| EF kaydı | Üretilmiş ID, 150 TL, doğru kategori |
| Yeni context ve SQL | Aynı kayıt |
| Uygulama restart | Kayıt kaybolmaz |
| Mevcut in-memory API | Beş uç önceki davranışını korur |
| Migration tekrar listeleme | InitialCatalog ve AddProductStock görünür |

Sonuçları `docs/day16-results.md` dosyasına gerçek ID, DB adı, gözlenen değer ve restart sonucu ile yaz.

## Git ve teslim

**15.20–15.30 · Teslim**

- Build al; migration, snapshot, model, DbContext ve dokümanları kontrol et. Geçici deneme kodunu, parola ve bağlantı değerlerini stage etme.
- README'ye .NET 10/Npgsql sürümleri, shop_ef_lab ayrımı, secrets yapılandırma anahtarı ve migration adımlarını yaz.

```powershell
git status
git add -- Api docs README.md
git diff --cached
git commit -m "Configure EF Core PostgreSQL catalog migrations"
```

> **Kritik — Yarın kullanılacak girdiler**
>
> ShopDbContext, Product/Category modelleri, migration'lar ve seed sonuçları 17. günün girdisidir. Mevcut ProductService, DTO ve requests.http dosyalarını koru.

## Gün sonu sınavı

**15.30–16.00 · Bağımsız değerlendirme**

10 dk teori, 15 dk uygulama, 5 dk cevaplarını kaydetme. Not ve kaynak kullanmadan çöz; ana projeyi değiştirme.

### Teori — 50 puan
1. ORM SQL'in yerine geçer mi? Neden?
2. DbSet ile DbContext arasındaki sorumluluk farkını açıkla.
3. Scoped DbContext neden singleton store içinde tutulmamalı?
4. Migration ve SaveChanges hangi farklı değişiklikleri yapar?
5. Model snapshot ne işe yarar? Connection string'i neden Git'e eklememelisin?

### Uygulama — 50 puan
Ayrı bir taslakta bir Course entity'si (ID, zorunlu Title, sıfır veya daha büyük Fee, decimal(10,2)) ve CourseContext mapping'i tasarla. İlk migration'ı oluşturma/inceleme/uygulama komutlarını yaz; hangi yerel DB'nin hedef olduğunu belirt. Entity (10), DbContext/DbSet (10), mapping ve constraint (15), migration sırası (10), güvenli bağlantı (5). Sınav kodunu sakla; cevap anahtarı yok.

## Kavram sözlüğü

**Başvuru · İsteğe bağlı**

| Terim | Anlamı |
|---|---|
| ORM | Nesne ve ilişkisel model arasında eşleme aracı |
| Provider | EF ile belirli veritabanı motorunu bağlayan sağlayıcı |
| Migration / Snapshot | Şema değişikliği / son model durumu |
| Scoped | Bir istek veya DI scope'unda aynı instance |
| Identity | DB tarafından üretilen kimlik |
| Seed | Kontrollü başlangıç verisi |
| Precision / Scale | Toplam basamak / ondalık basamak |

## Sık yapılan hatalar

**Başvuru · İsteğe bağlı**

| Hata | Doğru yaklaşım |
|---|---|
| SQL lab'a migration | Ayrı shop_ef_lab kullan |
| Yanlış provider sürümü | Uyumlu kararlı 10.x paketleri seç |
| Add sonrası veri yok | SaveChangesAsync ve yeni context ile kontrol et |
| EnsureCreated ile migrations karışması | Migration kullanılan DB'de EnsureCreated kullanma |
| Seed ID çakışması | DB ID üretimi veya doğru sequence |
| Secrets değerini commit etmek | Yalnız yapılandırma anahtarını belgelemek |

## LeetCode 169 — Majority Element

**İsteğe bağlı · Algoritma · Easy · C#**

> **İsteğe bağlı**
>
> [LeetCode — Majority Element](https://leetcode.com/problems/majority-element/) · Günlük süreye dahil değil.

Bir tamsayı dizisinde eleman sayısının yarısından fazla tekrar eden değeri bul. Örnek: [3,2,3] → 3. Bellekte veri modelini ve tekrar eden değerleri inceleme becerisini pekiştirir; SQL GROUP BY ile karıştırmadan C# çözümünü bağımsız geliştir.
