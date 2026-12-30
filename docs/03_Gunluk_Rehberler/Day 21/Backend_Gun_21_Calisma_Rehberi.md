# 21. Gün (5. Hafta, 1. Gün) — Authentication, Authorization ve güvenli API temelleri

**Planlı tarih:** 28 Aralık 2026, Pazartesi · C# / .NET 10 · 5 sa 20 dk net çalışma · Video: doğrulanmış bölüm bulunamadı (0 dk).

**Günün hedefi:** Kimliğin istek boyunca nasıl doğrulandığını ve yetkinin nasıl değerlendirildiğini açıklayabilmek; mevcut Shop API'nin güvenlik sınırlarını tasarlamak, HTTPS ve sipariş veri bütünlüğünü Identity entegrasyonuna hazırlamak. Gerçek çalışma tarihini teslim notuna ayrıca yaz.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve kişisel hazırlık |
| 09.00–10.00 | Kimlik doğrulama ve yetkilendirme |
| 10.00–10.20 | Mola |
| 10.20–11.10 | ASP.NET Core istek akışı ve endpoint matrisi |
| 11.10–12.00 | HTTPS ve gizli yapılandırma |
| 12.00–13.00 | Öğle molası |
| 13.00–14.00 | G01 — Shop API başlangıç kontrolü |
| 14.00–15.00 | G02 — Sipariş iş kurallarını güvenceye al |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Net süre: 60 + 50 + 50 + 60 + 60 + 10 + 30 = **320 dk**. Ders olmayan hazırlık ve molalar dahil değildir. Bro Code ve nitelikli video alternatifleri araştırıldı; bugün için doğrulanabilir, uygun başlangıç/bitiş aralığı seçilemedi. Yazılı kaynakları ilgili çalışma bloğunda kullan.

## Kimlik doğrulama ve yetkilendirme

**09.00–10.00 · Öğrenme ve tasarım**

**Çalışma sırası:** 15 dk resmi okuma, 30 dk kavramları ve örnekleri çalışma, 15 dk güvenlik senaryolarını açıklama.

> **Yazılı kaynak · EN · 15 dk**
>
> [Microsoft — Overview of ASP.NET Core Authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0) (Authentication concepts, authentication scheme); [Microsoft — Introduction to authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/introduction?view=aspnetcore-10.0) (authorization types). .NET 10 sürümlerini esas al.

### Konu anlatımı

Authentication, isteğin hangi kimlik adına yapıldığını doğrular. Authorization, doğrulanmış kimliğin istediği işlemi yapmasına izin verilip verilmediğini belirler. Bir kişinin mağazada hesabı olması, diğer müşterilerin siparişlerine erişebileceği anlamına gelmez. Kimlik doğrulama başarılı olsa bile yetki reddedilebilir.

| Kavram | Shop API karşılığı |
|---|---|
| Credential | Kullanıcının kimliğini kanıtlamaya yarayan parola veya başka kanıt |
| Identity | Kimliği doğrulanan hesap |
| Claims | Doğrulanmış kimlik hakkındaki iddialar, örneğin hesap ID'si ve rol |
| Principal | Sunucunun istek kapsamında kullandığı kimlik nesnesi |
| Authentication scheme | Belirli kimlik doğrulama yönteminin seçimi ve işlenmesi |
| Authorization policy | Hangi koşullarda erişim sağlanacağını tanımlayan kural |
| Resource ownership | Siparişin gerçekten istek yapan müşteriye ait olma koşulu |

### Yöntemlerin karşılaştırılması

- Cookie tabanlı oturumda tarayıcı, uygun cookie ayarlarıyla kimlik bilgisini otomatik gönderir. Web uygulamalarında HttpOnly, Secure, SameSite ve CSRF korumaları önemlidir.
- Bearer access token, HTTP Authorization başlığında gönderilir. Token'ı ele geçiren kişi geçerli olduğu süre içinde kullanabileceğinden HTTPS gereklidir. JWT, bearer token biçimlerinden yalnızca biridir.
- OAuth 2.0 erişim yetkisi devretme protokolüdür; OpenID Connect kimlik doğrulama katmanı ekler. Üretim ortamında standart akışlar ve güvenilir kimlik sağlayıcısı tercih edilir.
- ASP.NET Core Identity hesap, parola hash'i, roller ve kullanıcı yaşam döngüsünü yönetir. Tek başına standart bir JWT/OIDC sunucusu değildir.

### Öğretici senaryo — kütüphane

Bir üye kendi ödünç aldığı kitapları okuyabilir. Kütüphane görevlisi kitap kataloğunu düzenleyebilir. Üye A'nın üye B'nin ödünç kaydını araması, A'nın şifresinin doğru olmasıyla meşru hale gelmez. Her işlemde yetkinin ve gerektiğinde kaynağın sahibi olduğunun kanıtı aranır. Bu senaryoyu Shop'taki ürün ve sipariş uçlarına eşleştir; hazır kod yazma.

| HTTP sonucu | Ne zaman? |
|---|---|
| 401 Unauthorized | Korunan uç için geçerli kimlik yok; Bearer challenge |
| 403 Forbidden | Kimlik var, işlem için gerekli yetki yok |
| 404 Not Found | Kaynak yok veya varlığını yabancı bir müşteriye açıklamak istemiyoruz |
| 400 Bad Request | Yetkilendirmeden sonra geçersiz girdi |
| 409 Conflict | İşlemin mevcut veri durumu ile çatışması |

## ASP.NET Core istek akışı ve endpoint matrisi

**10.20–11.10 · Öğrenme ve mimari tasarım**

**Çalışma sırası:** 15 dk okuma, 15 dk pipeline incelemesi, 20 dk onaylı matrisi proje endpoint'leriyle eşleştirme.

> **Yazılı kaynak · EN · 15 dk**
>
> [Microsoft — Authentication overview](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0) (authentication handlers ve schemes); [Microsoft — Authorization introduction](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/introduction?view=aspnetcore-10.0) (fallback authorization).

İstek Kestrel'e ulaştıktan sonra endpoint seçimi, kimlik doğrulama, yetkilendirme, controller ve service sırasıyla ilerler. Authentication middleware, geçerli kanıttan HttpContext.User üretir; authorization middleware endpoint metadata'sını okuyarak devam edip etmeyeceğine karar verir. Yetkilendirme reddedilen isteğin iş mantığı çalışmamalı.

```text
HTTPS → Routing → Authentication → Authorization → Controller
                                              ↓
                                        Scoped Service → EF Core → PostgreSQL
```

Program.cs'de servislerin kaydı builder.Build() öncesinde yapılır. Middleware sırası daha sonra, routing sonrasında authentication ve authorization olacak biçimde kurulur. Henüz scheme ve token doğrulaması kurulu değilken korunan action'lar eklemek çalışma zamanı hatasına yol açabilir. 23. günde gerçek scheme ile koruma etkinleştirilecektir.

### Onaylı kapsam — K01–K05

- K01: ApplicationUser : IdentityUser (string anahtar), mevcut Customer (int anahtar) ayrı modeller. AppDbContext, IdentityDbContext<ApplicationUser> üzerinden devam eder; Customer üzerinde benzersiz, nullable ApplicationUserId ilişkisi önerilen uygulama biçimidir. Eski müşterilerin kaydı korunur.
- K02: Customer ve Admin rolleri. Public registration yalnızca Customer üretir; Admin sadece kontrollü development hazırlığında, secret ile oluşturulur.
- K03: Endpoint matrisi aşağıdaki gibidir. İzin verilmeyen davranışlara geçerli tokensız istek 401, yanlış rollü geçerli token 403 döner.
- K04: Sipariş POST gövdesinde CustomerId kabul edilmez; güvenilir kullanıcı ID'sinden müşteri çözülür. Yabancı sipariş detayı 404.
- K05: Development ile sınırlı kısa ömürlü JWT (15 dk), tam doğrulama, HTTPS ve User Secrets; refresh token zorunlu değil.

| Endpoint | Anonim | Customer | Admin |
|---|---|---|---|
| POST /api/auth/register | İzinli | İzinli | İzinli |
| POST /api/auth/login | İzinli | İzinli | İzinli |
| GET /api/products | İzinli | İzinli | İzinli |
| GET /api/products/{id} | İzinli | İzinli | İzinli |
| POST /api/products/AddProduct | 401 | 403 | İzinli |
| PUT /api/products/{id} | 401 | 403 | İzinli |
| DELETE /api/products/{id} | 401 | 403 | İzinli |
| POST /api/orders | 401 | Kendi adına | 403 |
| GET /api/orders | 401 | Kendi kayıtları | Tüm kayıtlar |
| GET /api/orders/{id} | 401 | Kendi kaydı, aksi 404 | Her kayıt |

İzinli olmak her isteğin 200 olacağı anlamına gelmez; validation, not found, concurrency ve iş kuralları bundan sonra uygulanır. Admin ve Customer hesaplarını ayrı tut; public register kullanıcının rolünü veya müşteri kimliğini değiştiremez. Yönetim/health/debug uçları eklendiğinde ayrıca yetkilendirme kararı gerekir.

> **Kritik — Eğitim sınırı**
>
> 21–22. günler tamamlanmamış güvenlik geçişidir. Uygulamayı yalnızca kendi bilgisayarında, loopback üzerinden ve test verileriyle çalıştır. Eski sipariş uçları ve müşteri ID'si 24. güne kadar güvenli kabul edilmez. Ağda yayınlama, gerçek hesap kullanma. Nihai güvenlik testi 25. gün yapılacak.

## HTTPS ve gizli yapılandırma

**11.10–12.00 · Öğrenme ve uygulama**

**Çalışma sırası:** 12 dk okuma, 28 dk Visual Studio/HTTPS profilini hazırla, 10 dk gizli yapılandırma kontrolü.

> **Yazılı kaynak · EN · 12 dk**
>
> [Microsoft — Enforce HTTPS](https://learn.microsoft.com/en-us/aspnet/core/security/enforcing-ssl?tabs=visual-studio%2Clinux-sles&view=aspnetcore-10.0) (API options ve development certificates); [Microsoft — Safe storage of app secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0) (Secret Manager).

TLS, aktarım sırasında okuma ve değiştirmeyi önlemek için kullanılır; yanlış yetkilendirme veya güvensiz parola saklamayı çözmez. HTTP'den HTTPS'ye yönlendirme, ilk HTTP isteğinde gönderilmiş bir parolayı geriye dönük korumaz. Bu yüzden geliştirme sırasında baştan HTTPS URL kullan.

### Geliştirme ortamını hazırla

Shop/Api klasöründe Visual Studio'dan HTTPS launch profile seç. Profil yoksa yalnız localhost için HTTPS dinleme adresi ekle; portu launchSettings.json ve gerçek Now listening satırından al. Sertifikayı kontrol et:

```powershell
dotnet dev-certs https --check
dotnet dev-certs https --trust
```

Tarayıcı veya istemci sertifikaya güvenmiyorsa hatanın nedenini çöz; HTTP'ye dönme, curl -k veya sertifika kontrolünü kapatma. Development yalnız HTTPS dinlemesi ve güvenilir dev sertifikasıyla çalıştır; HTTP profili gerekiyorsa kişisel olmayan eski baseline denemelerini bitirince kapat. Production için geçerli TLS sertifikası, güvenli secret store ve gerçek kimlik sağlayıcısı gerekir.

Program.cs mevcut ConnectionStrings:Shop kaydını Configuration üzerinden okumalı. Shop.Api.csproj'de UserSecretsId zaten var. Yeni secret init gerekmez; Visual Studio Manage User Secrets ile değerleri yerel olarak kontrol et. User Secrets düz metin yerel geliştirme deposudur, şifreli üretim kasası değildir. appsettings ve Git'e parola, connection string, JWT key veya kişisel token yazma.

Gizli değerleri ekrana döken dotnet user-secrets list komutunun çıktısını paylaşma. Test veritabanı için yalnız SHOP_TEST_CONNECTION_STRING ortam değişkeni kullan; ana uygulama shop_main, test shop_test. Hatalı veya boş test DB hedefinde test hemen durmalıdır.

## G01 — Shop API başlangıç kontrolü

**13.00–14.00 · Gerçek proje hazırlığı · 60 dk**

**Çalışma sırası:** 15 dk kod keşfi, 25 dk build ve seçili regresyonlar, 20 dk sonuç/gap değerlendirmesi.

> **Kritik — Mevcut proje esas alınır**
>
> WorkDays/Work_Day_07/Shop/ solution'ı kullan. GitHub master statik incelemesinde ProductService, OrderService, ProductsController ve OrdersController mevcut; ancak build ve HTTP sonuçlarının tamamı doğrulanmış değildir. 19. gün concurrency testi başarılı olarak bildirildi. 20. gün bütün sonuçları bilinmiyor. Yeni Shop projesi oluşturma.

### Görev tanımı

Önce güvenlik değişikliklerini uygulayacağın gerçek başlangıç noktasını kaydet. AppDbContext, ProductEntityConfiguration, CustomerConfiguration, OrderConfiguration, OrderItemConfiguration, son migration ve snapshot, CatalogSeeder, DTO, controller/service, Program.cs ve ProductConcurrencyTests.cs dosyalarını kontrol et.

| Eski belge / risk | Güncel durumda korunacak davranış |
|---|---|
| ShopDbContext / shop_ef_lab / Guid token | AppDbContext, shop_main/shop_test; shadow uint Version IsRowVersion() → xmin |
| Explicit transaction her yazmada | Sipariş, satırlar ve stok tek SaveChangesAsync ile atomik; birden fazla save gerekirse sınır değerlendir |
| ProductId ile order item response | ProductName, Quantity ve satış anındaki UnitPrice korunur |
| Açık order sorgusu ve CustomerId input | Geçici eski davranış; gün 24'te kaldırılacak |
| Yetersiz stok ArgumentOutOfRangeException | İş çatışması 409 olmalı; 400'dan ayrılmalı |
| Stok seed'i | Mouse vb. ürünlerin 0 stok olabileceğini unutma, yalnız shop_test fixture'da kontrollü stok ayarla |

```powershell
# Shop klasöründen; uygulama çalışmıyorsa hatayı kaydet
dotnet build Shop.slnx
dotnet test Tests/Shop.Tests.csproj
```

Testi yalnız shop_test bağlantı doğrulamasından sonra çalıştır. İlk migration'ları silme veya DB resetleme. Test tabloları hazır değilse güncel migration'ları ayrı test bağlantısı ile kontrollü uygula; bağlantı değerini komuta, günlük dosyasına veya Git'e yazma. Gerçek kullanıcıya ait veri kullanma.

### Kabul kriterleri

- Derleme ve concurrency testinin gerçek sonucu (başarılı/başarısız/doğrulanamadı) kaydedildi.
- GET /api/products, fiyat/ID sıralaması, page/pageSize ve GET by ID için birkaç temsilî HTTP kontrolü yapıldı; filtre yokken eski liste sözleşmesi korundu.
- Order POST/GET test verisiyle çalıştırılabiliyorsa response, Location ve stok sonucu kaydedildi; eski açığın varlığı üretim güvenliği olarak raporlanmadı.
- Başarısızlık varsa neden, etki ve gereken küçük düzeltme not edildi. Büyük geçmiş eksikleri çözmek için 5. haftayı baştan yazma; kritik blokajı mentorla netleştir.

## G02 — Sipariş iş kurallarını güvenceye al

**14.00–15.00 · Kodlama ve regresyon · 60 dk**

**Çalışma sırası:** 10 dk mevcut DTO/exception akışını izle, 30 dk düzelt, 20 dk hedefli HTTP ve veri kontrolü.

### Görev tanımı

Kimlik doğrulamasından bağımsız olarak siparişin geçersiz satırlarla veya yetersiz stokla kaydedilmesini engelle. CreateOrderItemRequestDto, CreateOrderRequestDto, OrderService ve OrdersController'da çalış. Yeni DTO/exception isimlendirmesini kendin seç; beklenen HTTP sözleşmesini bozmadan ayrı iş çatışması sonucu üret.

### Gereksinimler

- Boş/null satır listesi, pozitif olmayan ProductId veya Quantity, yinelenen ürün ve bulunmayan ürün 400 üretir. Özellikle negatif adet stok artırmamalı. Model validation ve service katmanı kendi sınırına uygun koruma sağlamalı.
- Yetersiz stok 409; bilinen concurrency 409; mevcut ürün silme FK 409 korunur. Tüm DbUpdateException türlerini otomatik 409'a çevirme. Beklenmeyen hata güvenli 500; ayrıntı, SQL ve stack trace istemciye gitmez.
- Satış fiyatı DB'den alınacak ve OrderItem.UnitPrice korunacak. Order ve satırlar/Stock tek SaveChangesAsync(ct), xmin manuel değiştirilmez.
- Şimdilik eski müşteri sözleşmesi yalnız localhost baseline olarak kalır. Gün 24'te CustomerId request'ten çıkarılacak. Bugün yeni kimlik modeli yazma.

| Test | Beklenen HTTP ve veri |
|---|---|
| Quantity = 0 veya -1 | 400; sipariş/satır sayısı ve stok değişmez |
| Aynı ürün iki kez | 400; değişiklik yok |
| Stok 2, istek 3 | 409; stok yine 2, yeni sipariş yok |
| Geçerli sipariş, stok 5, adet 2 | 201 + Location; stok 3, UnitPrice DB fiyatı |
| Eşzamanlı test | Önceki xUnit concurrency kanıtı korunur; sonuç kaydedilir |

### Bug Fix — Hata türü ve sınır değer

Bir geliştirici stok kontrolünde yalnız product.Stock ile quantity karşılaştırarak negatif quantity'yi gözden kaçırmış. Bir de yetersiz stok hatası ArgumentException yakalayıcısına düşüyor. Hatayı test DB'de yeniden üret, temel sebebi yaz, düzelt ve en az bir olumsuz regresyon kanıtı ekle. DB CHECK constraint son savunma hattıdır; API doğrulamasının yerine geçmez.

## Git ve teslim

**15.20–15.30 · 10 dk**

- Kısa day21-results.md notu: gerçek tarih, build/test, mevcut rotalar, HTTPS portu (secret değil), tespit ve düzeltmeler, başarısız veya doğrulanmamış alanlar.
- Değişiklikleri git diff ve git status ile incele. Secret, token, .env, gerçek .http credential, test çıktısına sızmış bilgi ve bin/obj ekleme.
- Yalnız ilgili değişiklikleri stage et; örnek commit mesajı: Prepare Shop API for secure authentication. Push işlemini kendi çalışma düzenine göre yap.

## Gün sonu sınavı

**15.30–16.00 · 30 dk** — Kaynak, not ve AI kullanmadan: 10 dk teori, 15 dk bağımsız uygulama, 5 dk sonuçlarını saklama. Cevap anahtarı yok.

### Teori — 5 × 10 = 50 puan

1. Authentication ile authorization'ı bir mağaza senaryosu üzerinden ayır.
2. Bir istek hangi aşamada ClaimsPrincipal kazanır ve yanlış middleware sırası neye yol açabilir?
3. 401, 403 ve yabancı siparişte 404 neden farklıdır?
4. Identity ile JWT'nin görevleri niçin aynı değildir?
5. HTTPS ile User Secrets hangi farklı riskleri azaltır, hangi riskleri çözmez?

### Uygulama — 50 puan

Bir etkinlik rezervasyon API'si için GET /events, POST /events, POST /reservations ve GET /reservations/{id} tasarla. Anonymous, Member ve Organizer rolleri olsun. Etkinlik görüntüleme herkese açık; etkinlik ekleme yalnız Organizer; rezervasyon açma yalnız Member; üye sadece kendi rezervasyonunu okuyabilsin. Endpoint matrisi (20), kimlikten sahiplik çözümü (15), dört olumsuz HTTP sonucu ve değişiklik yapılmaması (15). Kod zorunlu değil, bağımsız teknik tasarım beklenir.

## Kavram sözlüğü

| Terim | Anlamı |
|---|---|
| Principal | İstek adına hareket eden doğrulanmış kimlik |
| Scheme | Kimlik doğrulama yönteminin sunucudaki adı |
| Challenge / Forbid | Kimlik gerekir / yetki yok |
| TLS | Aktarım güvenliği |
| Secret Manager | Yerel geliştirmede projeden ayrı konfigürasyon |
| BOLA | Nesne düzeyinde bozuk yetki kontrolü |

## Sık yapılan hatalar

| Hata | Doğru yaklaşım |
|---|---|
| Kimliği olan herkes bütün kaynakları okuyabilir | İşlem ve kaynak sahipliğini ayrı denetle |
| Authentication kaydı tek başına endpoint korur | Authorization metadata/policy gerekir |
| HTTP redirect parolayı korur | İstemci ilk istekte HTTPS kullanmalı |
| 409 yerine bütün hatalar 400/500 | Bilinen hata sınıfını doğru ayır |
| Eski güvenlik açığını geçici de olsa ağda açmak | Loopback ve test verisi, gün 24–25'e kadar dışarı açma |

## LeetCode 205 — Isomorphic Strings

> **İsteğe bağlı · Easy · C#**
>
> [LeetCode — Isomorphic Strings](https://leetcode.com/problems/isomorphic-strings/) — İki dizgenin karakter eşlemelerinin tutarlı olup olmadığını değerlendir. Kimlikler arası eşlemenin bire bir olması fikrini pekiştirir. Günlük zorunlu süreden bağımsızdır; çözüm veya ipucu verilmez.
