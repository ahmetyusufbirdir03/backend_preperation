# 25. Gün (5. Hafta, 5. Gün) — Haftalık proje: Secure Shop API

**Planlı tarih:** 1 Ocak 2027, Cuma · C# / .NET 10 · 4 sa 20 dk net çalışma · Video yok.

**Proje hedefi:** 21–24. günlerde geliştirilen kimlik doğrulama, yetkilendirme ve sipariş sahipliği özelliklerini mevcut Shop API üzerinde birleştir; veri bütünlüğünü ve önceki ürün/sipariş işlevlerini koru; güvenlik davranışını gerçek HTTP ve PostgreSQL testleriyle kanıtla. Günün amacı yeniden Identity/JWT geliştirmek değil, haftanın çalışmalarını teslim edilebilir bir bütün olarak tamamlamak.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve kişisel hazırlık |
| 09.00–10.00 | Bölüm A — Birleştirme ve güvenli ortam |
| 10.00–10.20 | Mola |
| 10.20–12.00 | Bölüm B — Secure Shop API kabul senaryoları |
| 12.00–14.00 | Cuma arası — tamamen boş |
| 14.00–15.00 | Bölüm C — Integration test, Bug Fix ve regresyon |
| 15.00–15.20 | Mola |
| 15.20–16.00 | Bölüm D — Değerlendirme ve Git teslimi |
| 16.00 sonrası | Paydos |

Net süre: 60 + 100 + 60 + 40 = **260 dk**. Haftalık toplam: 4 × 320 + 260 = 1.540 dk = **25 saat 40 dakika**. Cuma yeni konu/video ve ayrı teorik sınav yok. Planlı tarih gerçek çalışmanın kanıtı değildir; 1 Ocak resmi tatil nedeniyle fiili çalışma değişirse gerçek tarihi ayrıca yaz. Çalışma saatleri program standardı olarak tutulmuştur.

## Bölüm A — Birleştirme ve güvenli ortam

**09.00–10.00 · Proje geliştirme · 60 dk**

**Çalışma sırası:** 15 dk ön koşul ve branch kontrolü, 20 dk build/migration/fixture, 25 dk güvenlik sözleşmesi ve kritik eksikleri kapatma.

> **Kritik — Başlangıç koşulları**
>
> 21. gün HTTPS ve eski sipariş veri bütünlüğü; 22. gün AppDbContext Identity migration, kayıt, müşteri ilişkisi, roller; 23. gün Development JWT login ve gerçek Bearer validation; 24. gün role/policy ve kaynak sahipliği kodları hazır olmalı. Önceden tamamlanmayan büyük bir görev varsa yeni bir proje ile başlamaya çalışma: blokajı ve gerçek durumu kaydet, çekirdek güvenlik eksiklerini önce çöz. 260 dk planı bu altyapı hazır olduğunda gerçekçidir; eksik altyapı varsa bugünkü kapsamın tamamı doğrulanmamış kalabilir.

### İş ihtiyacı

Bir mağaza ürün kataloğunu herkese açarken, ürün yönetimini yöneticilere ve sipariş işlemlerini müşterilere sınırlamak istiyor. Her müşteri yalnız kendi hesabı adına sipariş açabilmeli ve sadece kendi siparişlerini görebilmeli. Yönetici tüm siparişleri inceleyebilmeli, fakat müşteri adına sipariş verememeli. Ürün fiyatı ve stok gerçek veritabanından belirlenmeli. Tek bir uygunsuz istek ne veri sızdırmalı ne de kısmi kayıt yaratmalı.

### Başlangıç ve veriler

WorkDays/Work_Day_07/Shop/ içindeki mevcut Shop.slnx'i kullan. .NET 10, EF Core/PostgreSQL, controller/service, DTO, AppDbContext ve xUnit korunur. Ana uygulama shop_main, test ve kabul senaryoları shop_test. shop_main'deki gelişim verilerini silme, test için resetleme. Ana connection User Secrets, test için SHOP_TEST_CONNECTION_STRING (DB adı tam shop_test) doğrulaması. Test hostu ayrı key ve credential üretir.

| Test hesabı | Rol | Müşteri ilişkisi |
|---|---|---|
| Ayşe / a@example.test | Customer | Register ile yeni Customer A |
| Deniz / b@example.test | Customer | Register ile yeni Customer B |
| Yeni kullanıcı / empty@example.test | Customer | Siparişi yok |
| Kontrollü yönetici | Admin | Customer ilişkisi yok |

Bunlar örnek test verileridir; benzersiz email ve yalnız yerel test parolası kullan. Testte gerçek ID'leri register/fixture ve ürün/sipariş response'larından al. Ürünleri fixture ile oluştur, shop_main seed kayıtlarına bağımlı kalma. Örnek ürün Mouse QA: fiyat 250, stok 10; ikinci ürün Keyboard QA: fiyat 500, stok 8. Her test kendi başlangıç durumunu belirler. Testler arasında ortak stok veya hesap lockout durumu yüzünden bağımlılık oluşmasın.

### Zorunlu gereksinimler

- ApplicationUser ve Customer ilişkisi ayrı; public register Customer rolü, bir hesap bir müşteri. Eski Customer verileri korunur, e-posta ile otomatik devralma yok. Kayıt çok yazmalı transaction; yarım kullanıcı/rol/profil yok.
- Login Identity parola doğrulaması, lockout ve 15 dk lab JWT; issuer/audience/expiration/signature/alg/sub kontrolü. JWT'nin rol kaynağı Identity DB. Development HTTPS loopback, production özel JWT üretimi ve seeder yok. Refresh token kapsam dışı.
- Anonymous ürün GET; Admin ürün CRUD; Customer kendi order POST/GET; Admin read-only bütün siparişler. CustomerId order body'de kabul edilmez, güvenilir sub üzerinden çözülür. Başka müşterinin detail isteğine 404.
- 400/401/403/404/409 status ayrımı; bilinen FK ve concurrency 409. Hassas bilgi response/log/Git'te bulunmaz.
- Admin ürün CRUD, filtreleme/pagination, sipariş satır fiyat snapshot'ı, stock, Order/OrderItem DTO'ları eski davranışı korur; xmin ve tek SaveChangesAsync atomikliği korunur. Request ct EF I/O'ya aktarılmalı.
- Önceki testleri silme veya validation kapatma; yeni testler gerçek Bearer + shop_test PostgreSQL ile çalışır.

```powershell
# Shop klasöründen
dotnet build Shop.slnx
dotnet test Tests/Shop.Tests.csproj
```

Test bağlantısını doğrulamadan komutu çalıştırma. Yeni migration varsa şema farkını, Customer FK unique/null davranışını ve xmin mapping'i incele; önceki migration'lar durur. Uygulamanın başlangıçta development demo kayıtları oluşturmasını test fixture'ından ayır. Başarısız başlangıç veya migration varsa not et ve kritik küçük düzeltmeyi uygula; veri kaybetme.

## Bölüm B — Secure Shop API kabul senaryoları

**10.20–12.00 · Gerçek proje bütünleştirme ve HTTP kabul testi · 100 dk**

**Çalışma sırası:** 25 dk kayıt/login/invalid token, 25 dk ürün endpoint matrisi, 35 dk sipariş sahipliği + stok, 15 dk güvenli response/log kontrolleri ve varsa küçük düzeltme.

### A — Kayıt ve giriş kabulü

| ID | Senaryo | HTTP / beklenen sonuç |
|---|---|---|
| A01 | Yeni geçerli Customer kaydı | 201, bir kullanıcı + müşteri + Customer rolü |
| A02 | Geçersiz field/parola | 400, yazma yok |
| A03 | Aynı normalize email tekrar | 409, ikinci Customer yok |
| A04 | role: Admin veya customerId içeren register | 400, rol yükseltme/yazma yok |
| A05 | Doğru login | 200, accessToken, Bearer, expiresIn = 900, no-store |
| A06 | Yanlış parola/bilinmeyen kullanıcı | 401; aynı genel hata, token yok |
| A07 | Lockout ardından doğru parola | 401; süre bitmeden token yok |
| A08 | Üretim environment negatif kontrolü | Lab token ve Admin seed erişilemez; güvenli biçimde kapalı/başlatma reddi |

Kayıt/giriş sırasında plaintext password veya PasswordHash response/log'da değil. Identity ve Customer DB kayıt sayıları/rol üyeliği beklenenle eşleşmeli. Kayıt süreci kontrollü hata testinde yarım kayıt bırakmamalı. Admin seeding idempotent olmalı; e-posta çakışmasında başka hesaba Admin atamamalı.

### B — Authentication/Authorization matrisi

| ID | Endpoint ve kimlik | Beklenen |
|---|---|---|
| B01 | GET /api/products, anonim | 200 + liste; eski filtreleme/pagination |
| B02 | GET /api/products/{id}, anonim | 200 veya olmayan ID 404 |
| B03 | POST /api/products/AddProduct, tokensız | 401; DB değişmez |
| B04 | POST /api/products/AddProduct, Customer | 403; DB değişmez |
| B05 | PUT veya DELETE /api/products/{id}, Customer | 403; veri değişmez |
| B06 | Admin ile AddProduct/Update/Delete | 201 + Location / 204 / 204; olmayan 404 |
| B07 | GET /api/orders, tokensız | 401 + Bearer challenge |
| B08 | Orders GET, sahte/değişmiş imza | 401 |
| B09 | Orders GET, yanlış issuer / audience | İkisi de 401 |
| B10 | Orders GET, geçmiş exp / eksik sub | İkisi de 401 |
| B11 | POST /api/orders, Admin | 403, DB değişmez |
| B12 | Orders GET, geçerli token | Role ve sahiplik kuralları uygulanır |

Tüm olumsuz tokenlar yalnız kendi test fixture'ında üretilecek; gerçek tokenlar .http dosyalarında, Git'te veya raporda bulunmasın. Manuel HTTP için Visual Studio HTTPS gerçek portunu kullan, test tokenını yerel aracın geçici oturumunda tut. Test-only helper ile geçen exp oluştur; 15 dakika bekleme. Test tokenlarının hiçbirini canlı hizmetlerde kullanma.

### C — Sipariş güvenliği, stok ve fiyat

Örnek gerçek iş akışı: A'nın Mouse QA ürünü için 2 adet siparişi (250 × 2 = 500), stok 10 iken 8'e iner. B ayrı sipariş açar. Admin ürün fiyatını sonra 300 yaparsa A'nın eski order Total = 500, UnitPrice = 250 kalır. ProductName ürünün güncel adından gösterilebilir; fiyat snapshot zorunlu, ad snapshot zorunlu değil.

```http
POST https://localhost:<HTTPS_PORT>/api/orders
Authorization: Bearer <local-A-token>
Content-Type: application/json

{
  "orderItems": [
    { "productId": 5, "quantity": 2 }
  ]
}
```

Bu payload'da 5 örnek ID; fixture'ın gerçek ID'sini kullan. Response 201 + Location; OrderResponse mevcut id/total/createdAt/customerId/customerName/orderItems alanları, ayrı OrderItemResponseDto productName/quantity/unitPrice. Identity parolası, ID token, security stamp, password hash veya e-posta gibi gereksiz hassas bilgiler eklenmez.

| ID | Senaryo | HTTP / veri sonucu |
|---|---|---|
| C01 | A geçerli POST | 201, Customer A, stok 10 → 8 |
| C02 | A body'de B customerId veya role gönderir | 400; sipariş/satır ve stok aynı |
| C03 | İstemci UnitPrice/Total göndermeye çalışır | 400; server fiyatı değiştirilmez, kayıt yok |
| C04 | A GET list/detail | 200, yalnız A'nın kayıtları |
| C05 | A GET B order; B GET A order | 404; yabancı kayda dair veri yok |
| C06 | Geçerli müşteri, olmayan sipariş | 404; yabancı siparişle aynı güvenli görünüm |
| C07 | Siparişsiz Customer GET liste | 200 + [] |
| C08 | Admin GET bütün siparişler ve B detayı | 200, yetkili liste/detail |
| C09 | Customer eşlemesi yok (kontrollü fixture) | 403; veri yazma/okuma yok |
| C10 | Boş/negatif/tekrarlı satır veya bilinmeyen ürün | 400; stok ve order/satır sayısı aynı |
| C11 | Yetersiz stok | 409; kısmi kayıt veya stok değişimi yok |
| C12 | Fiyatı sonradan güncelle | Katalog fiyatı değişti, eski order UnitPrice/Total aynı |
| C13 | Siparişte kullanılan ürünü Admin siler | 409; FK ve geçmiş kayıt korunur |
| C14 | İki context eşzamanlı stok değişimi | Birincinin yazması kalır; ikincide DbUpdateConcurrencyException; mevcut 409 davranışı korunur |

C14'te önceki ProductConcurrencyTests gerçek PostgreSQL testi çalıştırılır. Bu test iki context davranışını kanıtlar; tek başına HTTP eşzamanlı sipariş sonucunun kanıtı değildir. Gerçek Order POST yarışında 409 ve transaction rollback kanıtı ayrıca yapılabiliyorsa bonus olarak kaydet. C11 yalnız yetersiz stok öncesi ret kanıtı; kayıt sonrası rollback'i tek başına ispat etmez.

## Bölüm C — Integration test, Bug Fix ve regresyon

**14.00–15.00 · Test ve düzeltme · 60 dk**

**Çalışma sırası:** 35 dk otomatik kritik senaryoları tamamla, 15 dk Bug Fix/regresyon, 10 dk build/test ve sonuçları kaydet.

### Otomatik test zorunlu kapsam

21–24. günlerden gelen test düzenini tekrar kurma, genişlet. WebApplicationFactory gerçek authentication/authorization pipeline'ı, gerçek PostgreSQL shop_test ve ayrı test signing key kullanır. Test ortamı başlamadan önce ve context açıldıktan sonra DB adı doğrulanmalı. Fake authentication scheme, EF InMemory veya dev doğrulamayı devre dışı bırakan config ile güvenlik testi geçmiş sayılmaz.

| Test grubu | En az beklenen assertion'lar |
|---|---|
| RegistrationTests | Yeni hesabın müşteri/role ile atomik kaydı; tekrar/invalid/rol enjeksiyonu veri değiştirmez; kontrollü son adım hatasında rollback |
| AuthenticationTests | Doğru login, yanlış parola/no token, 401; eksik/yanlış imza, issuer, audience, exp ve sub testleri (parametrelenebilir) |
| AuthorizationTests | Anonymous ürün okuma, Customer ürün yazma 403, Admin başarılı; ret işleminde veri değişmez |
| OrderOwnershipTests | A/B kayıtları, A yalnız kendi listesi ve detail, yabancı 404; Admin B'yi görür; forged CustomerId 400, Admin POST 403 |
| OrderIntegrityTests | D21 satır sınırları ve stok yetersizliği; C01 201, stok ve fiyat snapshot; C13 FK 409; önceki ProductConcurrencyTests geçerli |

Bu grupların isimleri öneridir. Günlük testleri yeniden yazma. Mevcut testlerde eksik assertion'ları ekle; table-driven theory ile token varyasyonlarını tek test gövdesinde kapsayabilirsin. Cuma için zorunlu minimum ek otomasyon: gerçek HTTP ile 401 invalid token varyasyonları (B08–B10, B07), Customer admin yazma engeli (B04/B05), iki müşteri sahipliği ve forged ID (C02/C04/C05), Admin okuma ve POST reddi (C08/B11), stok yetersizliği (C11) ve eski concurrency testinin çalışması. Kayıt/rollback, login, fiyat ve FK senaryoları önceki gün otomatikleştirilmediyse manuel/repo test kanıtı ve durum ayrımıyla kaydet; kritik eksik testler doğrulanmadı olarak işaretlenir. Bunlar tamamen başarı kabul edilmesin. Tamamlanamayan testleri raporla, puan uydurma.

### Bug Fix

İki müşteri arasında veri sızıntısı, yanlış token kabulü, yetersiz stokta 400, hesabın rol ataması sırasında yarım kayıt bırakması veya hassas verinin loga çıkması gibi gerçek bir hata gözlemlediysen önce yeniden üret, root cause kaydet, hedefli düzelt, ilgili regresyon testini yeniden çalıştır. Hata yoksa A-B order 404 testini ve token validation negatif varyantlarını inceleyerek negatif regresyon kanıtı üret. Bilerek güvensiz kodu commit etme.

```powershell
dotnet build Shop.slnx
dotnet test Tests/Shop.Tests.csproj
```

Durum ve sayıları yalnız gerçek terminal sonucundan yaz. Test başarısızsa "doğrulanmadı/başarısız" ayrımı yap. Önceki concurrency, ürün filtreleri, kararlı pagination ve DTO sözleşmeleri için working baseline'ı karşılaştır. PostgreSQL doğrulaması yapılamadıysa testlerin çalıştığını iddia etme.

## Bölüm D — Değerlendirme ve Git teslimi

**15.20–16.00 · 40 dk**

**Çalışma sırası:** 15 dk tekrar başlatma ve son kritik HTTP kontrolü, 10 dk güvenlik code review, 10 dk gelişim raporu/teslim, 5 dk Git.

### Teslim edilecekler

- Çalışır Shop API ve mevcut Shop.Tests testleri; yeni migration ve güncel DTO/service/controller/policy yapılandırmaları.
- docs/day25-results.md (veya çalışma düzeninde kullandığın sonuç klasörü): gerçek çalışma tarihi, A01–C14 kabul sonuçları (başarılı, başarısız, doğrulanmadı), HTTP status code ve gereken veri assertion özeti. Test outcome, rollback/concurrency kanıt düzeyi, kalan sorunlar; gerçek secret veya token yok.
- Haftalık gelişim raporu için gerçek veriler: gün 21–24 sınav/görev sonuçları, bağımsız öğrenilen beceriler, code review bulguları, haftalık proje puanına esas kanıt, sonraki hafta hedefi. Sonuç paylaşılmadıysa Değerlendirilmedi.
- Test DB connections ve JWT secrets için kurulum açıklaması (değer değil, key isimleri); hafta boyunca elde edilen teknik karar değişikliklerini yönetim belgelerine not olarak öner: AppDbContext, xmin, shop_main/shop_test, Identity/Customer, roller, secure DTO. Bu rehber yönetim belgelerini otomatik değiştirmez.
- Git diff ve status: parolalar, anahtarlar, header'lar, .env, .http token, gizli bağlantılar ve build çıktısı stage dışı. Örnek commit: Complete secure Shop API week 5. İlgili değişiklikleri kendin commit et; gerçek sonuçları görmeden başarılı teslim iddiası yok.

Yeniden başlatma: development HTTPS profilinde hazır hesabın login yapabildiğini, önceden oluşan siparişin yetkili müşteri için kalıcı olduğunu, yabancı kullanıcıya kapanmaya devam ettiğini, seeder'ın duplicate veya privilege escalation üretmediğini kontrol et.

### Proje değerlendirme ölçütleri (100 puan)

| Ölçüt | Somut puan kırılımı | Puan |
|---|---|---:|
| Fonksiyonel gereksinimler | Register/Login 10; ürün rol matrisi 10; orders scope ve doğru HTTP sözleşmesi 10 | 30 |
| İş kuralları ve veri bütünlüğü | Identity-Customer ilişki/atomiklik 8; server fiyat ve stock 7; validasyon, FK/concurrency 5 | 20 |
| Kod kalitesi | Okunaklı DTO, isimlendirme ve güvenli hata/log 8; async/ct ve tekrar azaltma 7 | 15 |
| Mimari ve teknik kararlar | Controller/service/scoped bağlam 5; JWT tam validation/HTTPS/secrets/Lab sınırı 7; mevcut ilişkiler/migration 3 | 15 |
| Testler ve hata yönetimi | Gerçek HTTP 401/403/404/forged ID kontrolleri 7; stock/concurrency/rollback ve regresyon 5; fixture izolasyonu 3 | 15 |
| Git ve dokümantasyon | Kanıtlı durum/kullanım notları 3; secret-free Git 2 | 5 |
| Toplam |  | **100** |

Kritik güvenlik hatası (başka müşterinin verisini okuyabilme, Admin oluşturabilme, sahte JWT kabulü, plaintext parola/secret sızıntısı) puanı ne olursa olsun teslimi **güvenli kabul etmeye engeldir**. Code review'da Critical olarak işaretle ve sonraki çalışmadan önce gider. Sonuçları paylaşmadan puan atanmaz. 85–100 güçlü, 70–84 hedefli tekrar, 70 altı temel pekiştirme; değerlendirme kanıta bağlıdır.

### Bonus — isteğe bağlı

Çekirdek gereksinimler ve testler tamamlandıysa, zorunlu süre dışında gerçek sipariş concurrency entegrasyon testi ile iki eşzamanlı POST'un 201/409 ve stok/rollback sonuçlarını kanıtla. Alternatif olarak rol/hesap değişimi sonrası token süresince oluşan riski teknik notla değerlendir. Refresh token, harici kimlik sağlayıcı entegrasyonu, Clean Architecture refactor, Redis/Docker veya yeni teknoloji bonus olarak bile bu haftanın zorunlu teslimine dönüşmez. Bonus yoksa puan kesilmez.

Haftalık teknik mülakat yalnız isteğe bağlı ve çalışma süresi dışında. Değerlendirici soruları gerçek çözümlere göre daha sonra sorabilir; bugün ayrı teorik sınav yok.

## Kavram sözlüğü

| Terim | Hafta içinde başvuru anlamı |
|---|---|
| Identity | Kullanıcı/rol/parola yönetimi (22. gün) |
| Bearer | Token ile kimlik kanıtı (23. gün) |
| Resource scope | İzinli müşteri kayıtları (24. gün) |
| Regression | Önceki çalışan işlevin korunmasını ölçen test |
| Acceptance test | İş gereksiniminin uçtan uca doğrulanması |

## Sık yapılan hatalar

| Kontrol | Haftalık teslimde beklenti |
|---|---|
| Sadece happy path | Role/ownership/invalid token negatif testleri |
| Test shop_main çalıştırır | Yalnız shop_test guard |
| 404 yabancı siparişte kişisel detay döndürür | Aynı güvenli response, hiçbir sızıntı yok |
| Token doğrulama false yapılır | Test geçse dahi Critical |
| Cuma baştan Identity/JWT yazılır | Hazır günlük altyapıda bütünlük, test ve küçük düzeltme |
| Başarı çıktısı olmadan tamamlandı kaydı | Doğrulanmadı olarak raporla |

## LeetCode 347 — Top K Frequent Elements

> **İsteğe bağlı · Medium · C#**
>
> [LeetCode — Top K Frequent Elements](https://leetcode.com/problems/top-k-frequent-elements/) — Bir veri dizisinden en sık görülen k farklı değeri bul. İleride API raporlamasında karşılaşılabilecek frekans analizine dair pratik kazandırır. Cuma projesine veya net süreye dahil değildir; çözümsüz.
