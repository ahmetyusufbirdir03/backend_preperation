# 23. Gün (5. Hafta, 3. Gün) — JWT, Claims ve Bearer Authentication

**Planlı tarih:** 30 Aralık 2026, Çarşamba · C# / .NET 10 · 5 sa 20 dk net çalışma · Video: 5 dk 5 sn.

**Günün hedefi:** Kimlik doğrulama sonucu ile imzalı access token arasındaki ilişkiyi öğrenmek; geçerli token ile API çağırabilmek, geçersiz token'ları reddetmek ve 24. gün sahiplik/rol kontrollerine hazırlanmak.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve kişisel hazırlık |
| 09.00–10.00 | Token yapısı, Claims ve güvenlik sınırı |
| 10.00–10.20 | Mola |
| 10.20–11.10 | G01 — JWT ayarları ve imza bileşeni |
| 11.10–12.00 | G02 — Başarılı giriş ve token response |
| 12.00–13.00 | Öğle molası |
| 13.00–14.00 | G03 — Bearer doğrulama ve middleware |
| 14.00–15.00 | G04 — Token ve HTTP testleri |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Net: 60 + 50 + 50 + 60 + 60 + 10 + 30 = **320 dk**. Video süresi yayımlanan chapter aralığından; oynatım doğrulanmadı. Bro Code ve Microsoft video alternatiflerinde bugünün Claims pratiğine uygun, sınırları doğrulanmış bölüm seçilemedi; CodAffection'dan yalnız Claims bölümü, teknik uygulama için resmi .NET 10 belgeleri kullanılacak.

## Token yapısı, Claims ve güvenlik sınırı

**09.00–10.00 · Öğrenme**

**Çalışma sırası:** 6 dk video ve duraklatma (gerçek izleme 5:05), 14 dk okuma, 30 dk teknik kavramlar ve örnek, 10 dk güvenilir/doğrulanmamış claim ayrımı.

> **Video · CodAffection · EN**
>
> [ASP.NET Core API with JWT - Authentication & Authorization](https://www.youtube.com/watch?v=1OymLsIC3ms&t=7620s) — 02:07:00–02:12:05 · **5:05**. Yalnız giriş yapan hesabın claims verisine erişme bölümü. 2025 tarihli, SQL Server kullanılan örnek; .NET 10 / PostgreSQL ve bu rehberin explicit claim mapping tercihleri geçerli. Videonun token üretim veya DB kurulum kodunu kopyalama.

> **Yazılı kaynak · EN · 14 dk**
>
> [Microsoft — Configure JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0) (Token types, recommended approaches, token validation); [Microsoft — Use Identity to secure a Web API backend](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-api-authorization?view=aspnetcore-10.0) (Use token-based authentication).

### Konu anlatımı

Bir JWT (JSON Web Token), bu haftaki imzalı JWS biçiminde üç Base64Url parçadan oluşur: header.payload.signature. Header algoritma gibi bilgileri içerir, payload claims taşır, signature değişiklik yapılmadığını ve uygun anahtarla imzalandığını doğrulamaya yardım eder. Base64Url şifreleme değildir. Doğrulanmadan okunan payload güvenilir değildir.

```text
HEADER                 PAYLOAD                    SIGNATURE
alg, typ               sub, iss, aud, exp...      imza
Base64Url              Base64Url                  Base64Url
```

| Claim | Anlamı / örnek |
|---|---|
| sub | Identity kullanıcısının değişmeyen string ID'si |
| iss | Token'ı üreten güvenilen issuer |
| aud | Token'ın hedeflediği API |
| exp | Sona erme zamanı (UTC NumericDate) |
| iat | Üretildiği zaman |
| jti | Token'a özgü ID |
| role | Sunucunun Identity rol üyeliğinden gelen Customer veya Admin |

Bearer token'a sahip olmak onu kullanmaya yeterli olabilir. Token çalınırsa süresi dolana kadar risk oluşur. Access token API erişimi için, ID token istemciye kimlik doğrulama sonucunu bildirmek içindir; ID token'ı API access token yerine kullanma. Refresh token uzun oturum devamı sağlar; şimdilik yeniden giriş yapılacak. Roller ve hesap durumu değişse bile önceden verilmiş self-contained JWT anında iptal edilmez. Kısa ömür riski azaltır, kapsamlı iptal mekanizmasının yerine geçmez.

Identity'nin MapIdentityApi ile gelen kendi bearer formatı standart JWT değildir. Bu haftada JWT formatını, imzalama/doğrulama işini öğrenebilmek için ayrı lab uygulaması kuracağız. Production için güvenilir OAuth 2.0/OIDC sağlayıcısı, asimetrik imzalar, key rotation, güvenli oturum akışı ve gerçek güvenlik değerlendirmesi gerekir.

> **Kritik — Yalnız Development ve kontrollü test ortamı**
>
> Microsoft gerçek üretim sistemlerinde kullanıcı adı/parola isteğinden özel access token üretmeyi tavsiye etmez. Buradaki kısa ömürlü token üretimi sadece kendi bilgisayarındaki kapalı eğitim/test senaryosu içindir. Development HTTPS loopback profili kullan. Production ortamında lab auth/seeding açma; üretim sağlayıcısı yapılandırılmadıkça uygulamayı güvenli biçimde başlatma/yayınlama. Eğitim JWT'sini gerçek hizmetlerde kullanma. Gerçek veri/kimlik bilgisi kullanma, JWT'yi online decoder'a yapıştırma.

### Öğretici örnek — etkinlik sistemi

Bir test biletinde yalnız subject, yetki ve süre gibi gerekli bilgiler bulunur. Biletin gözle okunabilir olması geçerli imzaya sahip olduğu anlamına gelmez. Sunucu kendi beklediği etkinlik (audience), düzenleyici (issuer) ve süre ile uyuşmayı ayrıca doğrular. Shop token'ında da müşteri ID'sini istemcinin belirlediği ayrı bir claim olarak güvenme; sub'dan DB'deki ilişkili Customer çözülür.

## G01 — JWT ayarları ve imza bileşeni

**10.20–11.10 · Kodlama · 50 dk**

**Çalışma sırası:** 10 dk resmi okuma, 15 dk secret/options, 25 dk token service tasarımı ve kodlama.

> **Yazılı kaynak · EN · 10 dk**
>
> [Microsoft — Configure JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0) (validation ve production recommendations); [Microsoft — Safe storage of app secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0).

### Görev tanımı

Mevcut Api projesine Microsoft.AspNetCore.Authentication.JwtBearer'ın .NET 10 uyumlu patch sürümünü ekle. Kullandığın JWT kütüphanesi JwtSecurityToken/JwtSecurityTokenHandler veya JsonWebTokenHandler gibi standart bir .NET bileşeni olsun. Gerekirse System.IdentityModel.Tokens.Jwt paket uyumluluğunu kontrol et; elle imza, salt, Base64Url implementasyonu yazma.

JWT issuer, audience ve 15 dakikalık ömrü açık konfigürasyonda tut; signing key yalnız User Secrets içinde Base64 kodlanmış rastgele en az 32 bayt olsun (HS256 sadece kapalı lab). Issuer/Audience sabit uygulama tanımı olabilir: ShopLabIssuer, ShopLabApi. Bunlar üretim OAuth issuer discovery URL'si değildir. Secret anahtarı güvenli üret ve Visual Studio Manage User Secrets'a yerleştir. Terminal/video/loga key yazdırma. Örneğin yerel PowerShell'de değişken içinde üret:

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
$key = [Convert]::ToBase64String($bytes)
# Api klasöründe: key'i ekrana dökmeden yerel User Secrets'a yaz.
dotnet user-secrets set "Jwt:SigningKey" $key
Remove-Variable key,bytes
```

Komut argümanı yerel process incelemesinde görülebilir; komut satırı ve makineyi paylaşma. User Secrets şifreli değildir. Repo'ya değer kopyalanmamalı. Secret yok, Base64 geçersiz veya byte uzunluğu yetersizse Development uygulaması başlangıçta güvenli hata ile durmalı; varsayılan zayıf key kullanma. Test hostu farklı rastgele anahtarla RAM'de yapılandırılır.

Token service'i (ör. ITokenService) scoped kaydet. Girdi olarak yalnız sunucuda doğrulanmış ApplicationUser ve Identity'den elde edilmiş roller kabul et. Üretim zamanını ve exp'yi UTC hesapla; 15 dk geçerlilik. sub, iss, aud, iat, exp, jti ve role claim'lerini ekle; parola, hash, kişisel e-posta, müşteri adı, connection string veya security stamp ekleme. ID/rol istemci DTO'sundan alınmaz.

### Kabul

- Key olmadan veya hatalı key ile başlangıç başarısız, key hata metninde görünmüyor.
- Token header alg HS256; imza standard kütüphane ile; exp - iat = 900 saniye.
- sub, rol ve issuer/audience tutarlı; rol bilgisi sadece DB'den.
- Token service'in görevi token inşa etmek; kullanıcı parola doğrulama AuthService'de kalır.

## G02 — Başarılı giriş ve token response

**11.10–12.00 · Kodlama · 50 dk**

**Çalışma sırası:** 10 dk service imzası/response, 30 dk HTTP akışı, 10 dk yerel kabul testleri.

### Görev tanımı

Dünkü LoginRequestDto ve AuthService doğrulamasını kullan. POST /api/auth/login yalnız Development lab ve kontrollü test hostunda erişilebilir. Geçerli girişten sonra TokenService ile JWT üret. CheckPasswordSignInAsync'nin başarısız/locked out/not allowed sonucunda token üretme. RoleManager/ UserManager'dan gelen gerçek rol üyeliklerini kullan. Lab hesaplarında yalnız Customer veya Admin rolü geçerli; bozuk/rolesiz veya hem Customer hem Admin hesabında giriş reddedilir. Customer ise ilişkili Customer kaydı bulunmalı. Admin için müşteri kaydı gerekmez.

```http
POST https://localhost:<HTTPS_PORT>/api/auth/login
Content-Type: application/json

{
  "email": "ayse@example.test",
  "password": "<yerel-test-parolasi>"
}
```

```json
{
  "accessToken": "<imzali-test-jwt>",
  "tokenType": "Bearer",
  "expiresIn": 900
}
```

Başarılı 200. Hatalı kimlik bilgileri veya kilitli hesaplar 401 ve aynı genel ProblemDetails/mesaj; geçersiz biçimli DTO 400. Cache-Control: no-store ile hassas token response'unu saklatma. RefreshToken alanı yok; token biterse yeniden güvenli giriş yap. İstemciye rol seçtirme. Token yalnız istemcinin geçici belleğinde veya yerel güvenli test aracı oturumunda tutulmalı; .http dosyası ve Git'e token girmesin.

### Kabul kriterleri

| Senaryo | Beklenen |
|---|---|
| Doğru kayıt + parola | 200, Bearer token, 900 sn |
| Yanlış parola veya email | 401, token yok ve genel hata |
| Kilitli hesap | 401; doğru parola da token üretmez |
| Customer eşlemesi yok / geçersiz rol | 401; token üretilmez |
| Token response | Sadece gerekli alanlar, no-store, parola/hash yok |

## G03 — Bearer doğrulama ve middleware

**13.00–14.00 · Kodlama · 60 dk**

**Çalışma sırası:** 12 dk kaynak, 35 dk yapılandırma, 13 dk ilk HTTP koruma kontrolü.

> **Yazılı kaynak · EN · 12 dk**
>
> [Microsoft — JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0) (Implementing JWT bearer token authentication); [Microsoft — Authentication overview](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0) (default scheme).

Program.cs'de AddAuthentication(JwtBearerDefaults.AuthenticationScheme) ve AddJwtBearer yapılandır. TokenValidationParameters ile aşağıdaki doğrulamalar etkin olmalı. Issuer ve audience üretimdeki sabitlerle bire bir; signing key Base64'ten decode edilmiş aynı bytes. ValidateIssuerSigningKey, ValidateIssuer, ValidateAudience, ValidateLifetime ve RequireExpirationTime true; RequireSignedTokens true; ValidAlgorithms yalnız HS256 (lab anahtarıyla uyumlu); ClockSkew = TimeSpan.Zero eğitimde kesin 15 dakika ölçümü için. Üretimde zaman senkronizasyonu ve tolerans ayrıca değerlendirilir.

Claim mapping'i açık seç: JwtBearerOptions.MapInboundClaims = false, TokenValidationParameters.NameClaimType = "sub", RoleClaimType = "role". Uygulama sub üzerinden kimlik alır; ClaimTypes.NameIdentifier çevirisine körü körüne güvenme. sub claim boş veya bulunmuyorsa token kabul edilmemeli (OnTokenValidated içinde güvenli doğrulama). Rol claim'i yalnız doğrulanan token'dan. OnTokenValidated ile beklenen rol değerlerinin tutarlılığını da sınayabilirsin; authorization eksikliğini dayatma yoluyla çözme.

```csharp
// Öğretici middleware sırası; bütün Program.cs çözümü değildir.
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
```

Bu aşamada yalnız [Authorize] koymak Customer'a başka müşterinin siparişini okuma hakkı verebilir. Gün 24'te sahiplik ve rol matrisi tamamlanana kadar **bütün sipariş ve ürün yazma uçlarını geçici olarak erişime kapat** (ör. development geçişinde tüm bu uçlar için deny-all policy; 24. gün gerçek named policy ile değiştir). Geçersiz token 401 gözlemi için yeni endpoint ekleme; deny-all korumalı mevcut uç ile 401/403 davranışını doğrula. Böylece geçerli token'ın principal ürettiğini güvenli testte gör; gerçek sipariş erişimini henüz açma. Register/login ve ürün GET açık. Fallback policy authenticated user, açık uçlarda [AllowAnonymous] kullan; bu, 24. günü kolaylaştırır. Fallback tek başına rol/sahiplik garantisi değildir.

### HTTP örneği

```http
GET https://localhost:<HTTPS_PORT>/api/orders
Authorization: Bearer <yerel-test-jwt>
```

Bugün geçerli token + geçici deny-all policy → 403; tokensız veya sahte token → 401. Yarın geçerli Customer token kendi siparişlerini alır. Bu ara durum planlı; kalıcı çözüm değildir.

## G04 — Token ve HTTP testleri

**14.00–15.00 · Test/Debugging · 60 dk**

**Çalışma sırası:** 25 dk güvenlik HTTP kontrolleri, 25 dk otomatik test başlangıcı, 10 dk sonuç ve Bug Fix.

### Test altyapısı

Shop.Tests'e .NET 10 uyumlu Microsoft.AspNetCore.Mvc.Testing paketi ekle. WebApplicationFactory<Program> ile HTTP pipeline'ı test etme yaklaşımını kullan; top-level Program için gerekirse Api projesi sonuna public partial class Program {} ekle. Test factory yalnız SHOP_TEST_CONNECTION_STRING'den shop_test bağlantısını okur, NpgsqlConnectionStringBuilder ile doğrular, ardından host'a ConnectionStrings:Shop ve ayrı test signing key, issuer/audience ve seed ayarlarını in-memory config olarak verir. Lab girişini ve seed işlemini yalnız Development veya ayrı Testing environment + explicit test opt-in birlikte sağlandığında aç; Production ortamında opt-in işaretli olsa bile açılmamalı. Test host in-memory HTTPS base address (ör. https://localhost) kullanabilir; fiziksel TLS'yi kanıtlamaz. Gerçek HTTPS ayrıca manuel Development ile doğrulanır.

DB'nin doğru olduğuna host başlamadan önce ve host içindeki AppDbContext üzerinden emin ol. Startup demo kablosu/seed yan etkilerini testte kapat veya idempotent fixture'a ayır. Migration ve role hazırlığı tamamlandıktan sonra host başlat. Testler otomatik shop_main fallback yapmamalı. Test fixture benzersiz kullanıcılara sahip olsun; mevcut stok testleriyle paralel çakışmasın.

> **Yazılı kaynak · EN · uygulama içinde başvuru**
>
> [Microsoft — Integration tests in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0) — Test app prerequisites, WebApplicationFactory ve Customize WebApplicationFactory. Controller projesine uyarlarken fake scheme kullanma; tam Bearer doğrulaması hedef.

| Test tokenı | Korunan uçta beklenen |
|---|---|
| Eksik Authorization | 401, WWW-Authenticate Bearer |
| Bozuk format veya değiştirilmiş imza | 401 |
| Yanlış signing key | 401 |
| Geçerli imza ama yanlış issuer | 401 |
| Geçerli imza ama yanlış audience | 401 |
| Geçerli imza ama exp geçmiş | 401 |
| İmzalı ama sub eksik | 401 |
| Geçerli girişten token | 403 (bugünkü deny-all uç), yarın izinli uçta 200/201 |

Süresi geçmiş token'ı gerçek 15 dakika beklemeden test-only utility ile aynı test key ve geçmiş exp ile üret; yanlış issuer/audience tokenlarını da sadece test fixture'da üret. Saldırı aracı veya canlı sistem değil, kendi test API'sinde negatif kontrol. Test kodunda doğrulamaları devre dışı bırakma. En az eksik/geçerli/geçersiz imza için xUnit HTTP testi yaz, diğer varyasyonları Data/InlineData ile genişletmeye hazırlan; kalanları 25. gün kabul listesine taşı. Her durumda service'in veri değiştirmediğini kontrol et (ret isteğinde).

### Bug Fix — Claim mapping veya middleware

Geçerli token gönderildiği halde 401 veya 403 alırsan port/HTTPS, issuer/audience/key, exp ve sub/role mapping'i birbirinden ayır. Middleware sırası, DefaultAuthenticateScheme ve DefaultChallengeScheme tutarlı mı? Hatayı tek doğrulamayı kapatarak çözme. Gerçek token veya header dump yerine güvenli test sonucu not et.

## Git ve teslim

**15.20–15.30 · 10 dk**

day23-results.md: gerçek tarih, login/validation test sonucu, JWT claim adları ve süre (değerlerin kendisi değil), açık/protected geçiş uçları, test DB ve kalan testler. git diff/status'ta signing key, access token, credential, bağlantı dizesi veya response dump bulunmadığını kontrol et. Örnek commit: Add development-only JWT validation and token tests.

## Gün sonu sınavı

**15.30–16.00 · 30 dk** — 10 dk teori, 15 dk uygulama, 5 dk kayıt. Not, AI ve kaynak yok.

### Teori — 50 puan

1. JWT'nin üç bölümü ne sağlar? Base64Url neden şifreleme değildir?
2. İmza doğru olsa bile issuer/audience/expiration neden kontrol edilmeli?
3. Access token, ID token ve refresh token arasındaki fark nedir?
4. Identity ile token üretim servisi hangi ayrı görevleri üstlenir? Neden production için güvenilir OIDC akışı tercih edilir?
5. MapInboundClaims ve RoleClaimType uyumsuzluğu nasıl bir davranışa yol açabilir?

### Uygulama — 50 puan

Bir belge API'si için 10 dakikalık test JWT sözleşmesi ve validation planı yaz. Zorunlu claims ve güvenilir üretim kaynağı (15), dört doğrulama koşulu ve UTC ömür (15), üç negatif test ve 401 beklentisi (15), secret/taşıma güvenliği (5). Hazır JWT kodu yok; tasarımını kendin anlat.

## Kavram sözlüğü

| Terim | Anlamı |
|---|---|
| JWS | İmzalı veri yapısı |
| JWT | Claims taşıyan token formatı |
| Bearer | Token'ı taşıyan istemcinin kullandığı erişim biçimi |
| Issuer / Audience | Üreten otorite / hedef API |
| Clock skew | Saat farkı için token doğrulama toleransı |
| Claims mapping | Token claim adlarını principal'a eşleme politikası |
| Key rotation | İmzalama anahtarının kontrollü yenilenmesi |

## Sık yapılan hatalar

| Hata | Doğru yaklaşım |
|---|---|
| Payload decode edildi, o halde güvenilir | İmza ve diğer validation zorunlu |
| Secret appsettings'e veya .http'a yazmak | User Secrets / test RAM key |
| Yanlış issuer sebebiyle validation kapatmak | Konfigürasyonu düzelt |
| Identity bearer token'ını JWT sanmak | Formatlar farklı |
| Geçerli token'ın tüm kaynakları açması | Rol ve sahiplik kontrolü ayrı |
| Prod'da eğitim issuer'ını yayınlamak | Güvenilir OAuth/OIDC, lab kapalı |

## LeetCode 290 — Word Pattern

> **İsteğe bağlı · Easy · C#**
>
> [LeetCode — Word Pattern](https://leetcode.com/problems/word-pattern/) — Bir desen ile kelime dizisinin tutarlı eşleşmesini kontrol et. Doğru kimlik/claim eşlemesinin önemine benzer bir düşünme egzersizidir; günlük sürenin dışında, çözümsüz.
