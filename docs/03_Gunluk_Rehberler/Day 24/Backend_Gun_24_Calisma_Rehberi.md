# 24. Gün (5. Hafta, 4. Gün) — Role/Policy-Based Authorization, sipariş sahipliği ve API Security

**Planlı tarih:** 31 Aralık 2026, Perşembe · C# / .NET 10 · 5 sa 20 dk net çalışma · Video: 13 dk 13 sn.

**Günün hedefi:** Geçerli token'ı sadece kullanıcının yetkisine ve ait olduğu kaynağa erişimi sağlayacak biçimde kullanmak; mevcut sipariş servisinde istemci tarafından belirlenen CustomerId açığını kaldırmak, rol ve kaynak sahipliği testleriyle bunu kanıtlamak.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve kişisel hazırlık |
| 09.00–10.00 | Roller, policy ve kaynak sahipliği |
| 10.00–10.20 | Mola |
| 10.20–11.10 | G01 — Endpoint yetkilendirmesi |
| 11.10–12.00 | G02 — Sipariş oluşturma sahipliği |
| 12.00–13.00 | Öğle molası |
| 13.00–14.00 | G03 — Güvenli sipariş listeleme ve detay |
| 14.00–15.00 | G04 — Güvenlik, test ve hata düzeltme |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Net: 60 + 50 + 50 + 60 + 60 + 10 + 30 = **320 dk**. Video süresi yayımlanan bölüm sınırlarından hesaplandı; oynatım doğrulanmadı. Bro Code ve resmi .NET video kaynaklarında aynı bölüm ayrıntısıyla uygun aralık seçilemedi; kısa sınırlı video ve güncel resmi yazılı belgeler birlikte kullanılacak.

## Roller, policy ve kaynak sahipliği

**09.00–10.00 · Öğrenme**

**Çalışma sırası:** 14 dk video/duraklatma (gerçek izleme 13:13), 16 dk resmi okuma, 25 dk kavram ve öğretici örnek, 5 dk endpoint kararlarını tekrar et.

> **Video · CodAffection · EN**
>
> [ASP.NET Core API with JWT - Authentication & Authorization](https://www.youtube.com/watch?v=1OymLsIC3ms&t=6827s) — 01:53:47–02:07:00 · **13:13**. Basics of Authorization ve Authorize Attribute bölümleri (01:53:47–02:03:14 = 9:27, 02:03:14–02:07:00 = 3:46). 2025 örneği SQL Server ve önceki .NET kullanımı içerebilir; mevcut .NET 10 claim mapping ve PostgreSQL kuralları esas. Videodan sonra DB veya token altyapısını yeniden kurma.

> **Yazılı kaynak · EN · 16 dk**
>
> [Microsoft — Role-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles?view=aspnetcore-10.0) (role checks); [Microsoft — Policy-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/policies?view=aspnetcore-10.0) (policy registration, fallback); [Microsoft — Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resource-based?view=aspnetcore-10.0) (resource authorization).

### Konu anlatımı

Role-based authorization, kimliğin hangi rol üyeliklerine sahip olduğunu kontrol eder. Policy-based authorization ise bir veya birden fazla yetki koşulunu isimlendirerek endpoint'in niyetini açıkça ifade eder. Örneğin bir politika authentication ve belirli bir claim şartını birlikte içerebilir. Aynı policy içindeki gereksinimler birlikte karşılanmalıdır; bir RequireRole çağrısında birden çok rol seçenek olabilir.

Endpoint seviyesindeki policy "kimler sipariş okuyabilir?" sorusunu çözer. Kaynak seviyesinde "bu kullanıcı bu siparişi okuyabilir mi?" ayrıca cevaplanmalıdır. Yalnız [Authorize(Roles = "Customer")] koymak bütün müşteri siparişlerinin gizliliğini sağlamaz.

### Öğretici örnek — farklı iş alanı

```csharp
// Kurs API'si için örnek; Shop görevlerinin çözümü değil.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PublishCourse", policy =>
        policy.RequireAuthenticatedUser().RequireRole("Instructor"));
});
```

Bir kursu yayınlama policy'sini action attribute ile seçebilirsin. Fakat eğitmen yalnız kendi kursunu düzenleyebiliyorsa kaynak kaydını güvenilir eğitmen kimliğine bağlayacak ek kontrol gerekir. ASP.NET Core IAuthorizationService ile requirement/handler yazmak, karmaşık kurallar için alternatif olabilir. Bu haftada gerçek sorgunun müşteri ID'si ile kısıtlanması yeterli ve daha öğreticidir; özel handler şart değil.

| Yaklaşım | Kullanım yeri |
|---|---|
| [Authorize] | Geçerli kimlik gerektiren uç |
| [AllowAnonymous] | Bilinçli olarak public yapılan action |
| [Authorize(Roles = "Admin")] | Yalnız yönetici işlemi |
| [Authorize(Policy = "...")] | Merkezi, isimlendirilmiş iş yetkisi |
| Scoped service ile sahiplik | Liste/detay/sipariş oluşturma; gerçek DB verisiyle sınır |
| Fallback policy | Yeni endpoint'te metadata unutulsa da kimlik gereksinimi |

Broken Object Level Authorization (BOLA), istemcinin bir ID'yi değiştirerek sahip olmadığı kaynağa erişebilmesidir. Broken Function Level Authorization, müşterinin admin endpoint'ini çağırabilmesidir. Bunlar sırf UI'da buton gizleyerek çözülemez; API her istekte denetlemelidir.

## G01 — Endpoint yetkilendirmesi

**10.20–11.10 · Kodlama ve ilk test · 50 dk**

**Çalışma sırası:** 10 dk matrisi kodla eşleştir, 30 dk policy/attribute, 10 dk ürün yönetimi HTTP kontrolü.

> **Kritik — 23. gün gereklidir**
>
> Bearer validation, sub/role claim mapping ve login hazır olmalı. Product ve Order yazma uçlarını korumasız bırakma. Dünkü deny-all geçiş kuralını sadece ilgili nihai koruma tamamlandıkça kaldır.

### Görev tanımı

Program.cs'deki authorization ayarlarını düzenle. AuthController register/login ve ProductsController GET action'ları [AllowAnonymous]; admin ürün yazmaları role-based. POST orders için Customer rolü gerektiren named policy (öneri: CreateOwnOrder), GET orders için Customer veya Admin rolü gerektiren named policy (öneri: ReadOrders). Fallback authenticated user korunur. Her action'da gereksinimi kontrol et; [AllowAnonymous] yanlışlıkla bütün controller üzerinde admin korumasını ezmemeli.

| Uç | Anonim | Customer | Admin |
|---|---|---|---|
| POST /api/auth/register | İzinli | İzinli | İzinli |
| POST /api/auth/login | İzinli | İzinli | İzinli |
| GET /api/products | İzinli | İzinli | İzinli |
| GET /api/products/{id} | İzinli | İzinli | İzinli |
| POST /api/products/AddProduct | 401 | 403 | İzinli |
| PUT /api/products/{id} | 401 | 403 | İzinli |
| DELETE /api/products/{id} | 401 | 403 | İzinli |
| POST /api/orders | 401 | Kendi adına | 403 |
| GET /api/orders | 401 | Kendi kayıtları | Tümü |
| GET /api/orders/{id} | 401 | Kendi kaydı, yabancı 404 | Tümü |

Public register çağıran Admin token'ı bile yeni hesabın Admin olmasını sağlamaz. Admin hesabı Customer rolüne sahip değil; sipariş açamaz. CreateOwnOrder policy rolü kontrol eder; Customer eşlemesi service tarafından ayrıca doğrulanır. ReadOrders için rol OR; aynı action'a iki ayrı tek-rol gereksinimi ekleyip istemeden AND şartı oluşturma. Mevcut route'ları değiştirme; AddProduct ayrı rotadır.

### Kabul kriterleri

- Tokensız ürün listeleme ve ürün detayında önceki sözleşme korunur.
- Tokensız ürün POST, PUT ve DELETE 401; Customer token ile 403; DB değişmemeli.
- Admin token ile valid ürün POST 201 + Location, PUT/DELETE mevcut 204/404/409 iş akışını korur. Ürün silme FK ve concurrency 409 halen çalışır.
- Sipariş action'larında policy yerleştirilmiş olmalı; sahiplik kontrolleri bitene dek geçici deny-all ek korumasını kaldırma.

## G02 — Sipariş oluşturma sahipliği

**11.10–12.00 · Kodlama · 50 dk**

**Çalışma sırası:** 10 dk güvenli sözleşme/actor, 30 dk application/service değişikliği, 10 dk kritik olumsuz test.

### Görev tanımı

CreateOrderRequestDto'dan CustomerId kaldır. OrderService.CreateOrderAsync artık CustomerId'yi request'ten değil doğrulanmış principal'dan elde edilen, güvenli bir uygulama içi kimlik bilgisiyle çözmeli. Controller, doğrulanmış sub ve rol bilgisini ClaimsPrincipal'dan alır; gerekirse scoped CurrentUserContext benzeri küçük bileşen seç. Sipariş business logic service'de kalır. Servise güvenilir actor bilgisi geçir; client DTO'sundan actor parametresi bind etme, query/header üzerinden kullanıcı seçtirme. IsAdmin gibi çözülmüş rol bilgisi de yalnız principal'dan gelir.

Service, ApplicationUserId == doğrulanmış sub koşuluyla Customer kaydını DB'de bulur. Eksik/bozuk sub authentication aşamasında 401 olmalı; geçerli Customer token ancak artık ilişki yoksa 403, kayıt yok diye istemcinin sağladığı müşteri ID'sine fallback yapma. Admin POST zaten 403. İlişkinin unique DB kısıtı korunur.

### Yeni sözleşme

```http
POST https://localhost:<HTTPS_PORT>/api/orders
Authorization: Bearer <ayse-tokeni>
Content-Type: application/json

{
  "orderItems": [
    { "productId": 5, "quantity": 2 }
  ]
}
```

Ürün ID'si örnektir; gerçek ID'yi ürün GET sonucundan al. Fiyatı örnekteki istemci belirlemez; ürünün DB fiyatı 250 ve miktar 2 ise beklenen örnek response:

```json
{
  "id": 42,
  "total": 500,
  "createdAt": "2026-12-31T10:00:00Z",
  "customerId": 7,
  "customerName": "Ayşe Deneme",
  "orderItems": [
    { "productName": "Mouse", "quantity": 2, "unitPrice": 250 }
  ]
}
```

201 Created ve Location mevcut GET /api/orders/{id} adresine. Response alanlarını mevcut sözleşmeyle uyumlu tut, istemcinin ihtiyacı olmayan yeni alan ekleme, IdentityId/email/hash/token içerme. CustomerId response'ta sadece yetkili kayıt için mevcut sözleşme olarak kalabilir; oluşturma gövdesinde kabul edilmez. Eski request sözleşmesinin bu alanı kaldırması bilinçli güvenlik değişikliğidir.

### İş kuralları

- Sipariş request DTO'su ve satır DTO'sunda JsonUnmappedMemberHandling.Disallow ile CustomerId, UnitPrice, Total, Role gibi sözleşme dışı alanlar 400 olsun; uygulama genelindeki diğer DTO davranışlarını rastgele değiştirme.
- Boş liste, tekrarlı/eksik/pozitif olmayan productId veya quantity, bilinmeyen ürün 400. Yetersiz stok ve concurrency 409.
- UnitPrice DB'den snapshot, stock yalnız DB verisiyle değiştirilir. Tek SaveChangesAsync(ct); xmin elle yenilenmez. İlişki çözümü ve sipariş stok işlemleri scoped context'te.
- Servis sonucunu null/uygun domain veya application result ile ayır; expected authorization failure'ı 500 olarak döndürme. Hata ayrıntısı diğer müşterinin verisini içermesin.

| Kabul | Beklenen |
|---|---|
| A geçerli kendi tokenı ile POST | 201; Order.CustomerId == A'nın DB Customer.Id |
| A request'e B.CustomerId koyar | 400; sipariş ve stok değişmez |
| A satıra unitPrice veya total ekler | 400; veri değişmez |
| Admin POST | 403; sipariş yok |
| Eşlemesi artık olmayan Customer | 403; sipariş yok |
| Stok yetersiz | 409, hiçbir kısmi yazma yok |

## G03 — Güvenli sipariş listeleme ve detay

**13.00–14.00 · Kodlama ve iki hesap kontrolü · 60 dk**

**Çalışma sırası:** 10 dk data scope tasarımı, 30 dk service/controller, 20 dk iki müşteri ve Admin HTTP testi.

### Görev tanımı

Mevcut IOrderService, OrderService.GetOrdersAsync ve GetOrderByIdAsync imzalarını, güvenilir kullanıcı bağlamını taşıyacak biçimde güncelle. ReadOrders policy'den geçen Admin tüm siparişleri görebilir. Customer yalnız kendi siparişlerini görebilir. Sahiplik kontrolünü mümkünse SQL sorgusunun parçası olarak uygula: Customer kimliğine göre scope, id'ye göre detail filtrelemesi, daha sonra projection. A'nın siparişini almak için B'ye ait kaydı getirip response'ta gizleme; zaten sorguya sokma.

```text
Principal (sub, role) → müşteri eşlemesi (DB) veya admin scope
                     → izinli IQueryable → id/diğer filtreler → DTO → response
```

Bu taslak akıştır, sorgu kodunu bağımsız yaz. Scoped service'de tekrar eden aktör çözümünü küçük bir private yardımcı yöntem veya ayrı sınıfla paylaşabilirsin. Role claim haritalamasını doğru test et. AsNoTracking, projection ve CancellationToken'ları koru. Response mevcut CreatedAt, Total, CustomerName ve OrderItemResponseDto ProductName/Quantity/UnitPrice sözleşmesini koruyacak; stok ve fiyat bağımsızlığını bozmamalı.

### Test verileri ve örnekler

- A ve B'yi register ile oluştur, gerçek müşteri ve kullanıcı ID'lerini test fixture'dan doğrula. Farklı siparişler oluştur, sipariş ID'lerini 201 response ve Location'dan al. Örnek ID 42 ve 43, gerçek ID olmayabilir.
- Admin hesabı kontrollü seed ile hazır; Admin B'nin siparişi dahil tüm kayıtları okuyabilir.
- Eski linklenmemiş seed müşteri siparişleri Admin tarafından görülebilir; yeni public register e-posta benzerliğinden onları devralamaz.

| HTTP senaryo | Beklenen |
|---|---|
| A GET /api/orders | 200; yalnız A'nın siparişleri |
| A GET /api/orders/42 (A'nın) | 200; doğru detay |
| A GET /api/orders/43 (B'nin) | 404; B'nin adı/ID/tutarı görünmez |
| A GET /api/orders/{olmayanId} | 404; yabancı kayıttan ayırt edici hata yok |
| B GET A'nın siparişi | 404 |
| Yeni Customer hiç sipariş yok | 200 + [] |
| Admin GET liste ve B detayı | 200; tüm siparişler / yetkili detay |
| Tokensız veya geçersiz token | 401; sorgu/response ile veri sızıntısı yok |

Kritik: GetOrderByIdAsync'de yalnız id ile sorguyu bırakırsan liste filtrelense bile BOLA devam eder. İki uç aynı yetki sınırını kullanmalı. G02 ve G03 tamamlandığında sipariş uçlarındaki geçici deny-all policy'yi kaldırıp onaylı policy ve sahiplik ile değiştir; testsiz "güvenli" olarak işaretleme.

## G04 — Güvenlik, test ve hata düzeltme

**14.00–15.00 · Uygulama ve regresyon · 60 dk**

**Çalışma sırası:** 15 dk güvenlik incelemesi, 30 dk HTTP/xUnit kritik testleri, 15 dk bug fix ve karşılaştırma.

### Güvenlik kontrolü

- Authentication ve authorization middleware doğru sırada. Dev lab endpoint/seed production'da kapalı; HTTPS ilk çağrıda kullanılır. Swagger/Scalar sadece development; gerçek credential örneği dokümana konmaz.
- Request/response loglarının password, Authorization header, JWT, hash, connection string ve stack trace taşımadığına bak. Yalnız teknik olay türü ve correlation ID gibi hassas olmayan veriler. Exception handler güvenli ProblemDetails üretsin.
- Bir kullanıcı ya da admin hesabı silindiğinde/değiştiğinde önceden verilmiş token süre sonuna dek geçerli olabilir. Customer sahiplik çözümü DB mapping'i kontrol eder; Admin rolü token'da eski kalabileceğinden gerçek production'da revocation/role değişimi yaklaşımı gerekir. Lab'da gerçek hesap ve veri kullanma.
- İstemciden gelen rol/body/query/Cookie başlığına güvenme. CORS, erişim kontrolünün yerine geçmez. CSRF ve browser token saklama, istemci mimarisine bağlı; bu hafta tarayıcı uygulaması ekleme.

### Otomatik testleri büyüt

D23 WebApplicationFactory gerçek Bearer validation ve shop_test bağlantısını kullan. Test fixture: A ve B Customer, bir kontrollü Admin; benzersiz ürünler, belirli stok/fiyat; test DB üretiminin yerine geçmez. Her test kendi sipariş/ürün verisine sahip veya sıralı fixture kullansın; önceki Mouse concurrency testini bağımsız tut. Secret'ları in-memory config, test credential yalnız fixture scope. Gerçek tokenları loglama. Factory HTTPS BaseAddress kullanır, fiziksel TLS testi ayrıca yapılır.

| Öncelikli test | Beklenen |
|---|---|
| Tokensız Orders GET | 401 |
| Customer ürün yazma | 403; ürün değişmedi |
| A'nın POST'u + B.CustomerId alanı | 400; stok/sipariş değişmedi |
| A GET B order | 404; response'ta veri yok |
| A GET own order ve liste | 200, sadece A |
| Admin GET B order | 200 |
| Admin order POST | 403 |
| Yetersiz stok | 409, önceki stok ve sipariş sayısı aynı |

Günlük minimum: en az iki HTTP integration testini otomatikleştir (A/B sahiplik ve müşteri/admin rol farkı) ve kalanlarını manuel kabul tablosunda belge; ertesi gün gerekli otomatik testleri tamamla. Testlerde status code yanında veri/müşteri ayrımını ve ret işleminde değişiklik olmadığını assert et.

### Bug Fix — Yalnız listeyi filtrelemek

Bir ekip GET /api/orders listesini müşteri bazında daraltmış, fakat GET /api/orders/{id} için aynı service'in eski kodunu kullanmış. Kendi shop_test verilerinde iki kullanıcıyla hatanın tekrar üretilebileceği senaryoyu yaz. Eğer bug kodunda yoksa olumsuz regresyon testiyle kanıtla; bilerek gerçek uygulamayı güvensiz hale getirme. Yabancı kaydın 404 ve gövdenin güvenli olduğunu göster. Hata varsa düzelt ve sonucu kaydet.

## Git ve teslim

**15.20–15.30 · 10 dk**

day24-results.md: gerçek tarih, güvenlik matrisi gerçek HTTP sonuçları, A/B/Admin sahiplik kanıtı, yapılan DTO sözleşme değişikliği, kalan integration testleri. Yabancı müşteri verisi ya da bearer token paylaşma; anonimleştirilmiş durum kodu ve ID eşitlik kontrolleri yeterli. git status/diff ile yalnız Api/Tests ve notları stage et. Örnek commit: Enforce role policies and order ownership.

## Gün sonu sınavı

**15.30–16.00 · 30 dk** — 10 dk teori, 15 dk bağımsız tasarım/kodlama, 5 dk kayıt. Kaynak/AI/not yok.

### Teori — 50 puan

1. Role-based ve policy-based authorization ne zaman tercih edilir?
2. Neden bir Customer rolü sipariş detayı için yeterli değildir?
3. Bir kullanıcı başka müşterinin id'sini denediğinde neden 404 verebilirsin?
4. Neden sorguya sahiplik filtresi projection ve materialization öncesinde eklenmeli?
5. DTO bilinmeyen alanları reddetmek ile güvenilir actor bilgisini sunucudan almak hangi farklı sorunları çözer?

### Uygulama — 50 puan

Bir otel API'sinde Member ve Staff rolleri var. Member yalnız kendi rezervasyonlarını okuyabilir/oluşturabilir; Staff tüm rezervasyonları okuyabilir fakat yeni rezervasyon açamaz. Route policy tasarımı (15), güvenilir kimlikten sahiplik ve scoped sorgu taslağı (20), 401/403/404 ve ret işleminde değişmeme testleri (15). Shop kodunu kopyalamadan çöz.

## Kavram sözlüğü

| Terim | Anlamı |
|---|---|
| RBAC | Rol tabanlı erişim kontrolü |
| Policy | İsimli authorization gereksinimi/kümesi |
| Resource authorization | Belirli nesne için yetkinin doğrulanması |
| BOLA | Kaynak ID'siyle yetki dışı veri erişimi |
| Over-posting | İstemci DTO'su dışında değiştirilmemesi gereken alan göndermek |
| Fallback policy | Explicit metadata olmayan endpoint için varsayılan güvenlik kuralı |

## Sık yapılan hatalar

| Hata | Doğru yaklaşım |
|---|---|
| UI'da admin butonunu gizlemek | Sunucu endpoint'inde rol kontrolü |
| Body CustomerId'ye güvenmek | Doğrulanmış sub ile DB eşlemesi |
| Sadece listeyi scope etmek | Detay ve POST da aynı sahiplik sınırına tabi |
| AllowAnonymous tüm controller'da | Yalnız onaylı public action'larda |
| Foreign request 403 ile kayıt varlığını açıklamak | Bu sözleşmede yabancı ve olmayan order 404 |
| Testi fake kimlikle geçmek | Gerçek Bearer ve PostgreSQL pipeline testi |

## LeetCode 49 — Group Anagrams

> **İsteğe bağlı · Medium · C#**
>
> [LeetCode — Group Anagrams](https://leetcode.com/problems/group-anagrams/) — Verilen metinleri eşdeğer karakter bileşimine göre grupla. Gruplama ve doğru scope oluşturma becerisi için uygun bir alıştırma; güvenlik kontrolü algoritması değildir. Günlük süre dışında, çözüm yok.
