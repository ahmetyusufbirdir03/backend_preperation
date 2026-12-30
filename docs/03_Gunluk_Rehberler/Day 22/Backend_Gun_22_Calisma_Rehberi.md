# 22. Gün (5. Hafta, 2. Gün) — ASP.NET Core Identity, kayıt ve parola güvenliği

**Planlı tarih:** 29 Aralık 2026, Salı · C# / .NET 10 · 5 sa 20 dk net çalışma · Video: 5 dk.

**Günün hedefi:** Shop API'ye güvenli kullanıcı yönetimi, müşteri-hesap eşlemesi ve kayıt/giriş doğrulama servisleri eklemek. Kullanıcı ve ticari müşteri kayıtlarının birbirinden ayrı sorumluluklara sahip olduğunu, Identity'nin hash ve lockout işlevlerini neden kullanacağımızı öğrenmek.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve kişisel hazırlık |
| 09.00–10.00 | Identity ve parola güvenliği |
| 10.00–10.20 | Mola |
| 10.20–11.10 | G01 — Identity modeli ve Customer ilişkisi |
| 11.10–12.00 | G02 — Migration, roller ve hesap hazırlığı |
| 12.00–13.00 | Öğle molası |
| 13.00–14.00 | G03 — Güvenli müşteri kaydı |
| 14.00–15.00 | G04 — Giriş doğrulaması ve testler |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Git ve teslim |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Net: 60 + 50 + 50 + 60 + 60 + 10 + 30 = **320 dk**. Video başlangıç/bitiş zamanı yayıncı bölüm listesinden alındı; oynatım doğrulanmadı. Videosu seçilmeyen bloklar yazılı kaynak ve gerçek uygulama içerir.

## Identity ve parola güvenliği

**09.00–10.00 · Öğrenme**

**Çalışma sırası:** 5 dk video, 15 dk resmi okuma, 30 dk kavram anlatımı, 10 dk model/kayıt akışı taslağı.

> **Video · Microsoft Learn / Let's Learn .NET · EN**
>
> [Let's Learn .NET: Auth and Identity](https://learn.microsoft.com/en-us/shows/lets-learn-dotnet/lets-learn-dotnet-auth-and-identity) — 02:50–07:50 · **5:00**. ASP.NET Identity overview. Yayıncı chapter listesindeki kesintisiz aralığı izle. 2022 tarihli kavramsal tanıtım; MAUI/UI atölyelerini izleme. .NET 10 API uygulaması için aşağıdaki belgeler esas.

> **Yazılı kaynak · EN · 15 dk**
>
> [Microsoft — Introduction to Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0) (Identity nedir); [Microsoft — Configure Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0) (password, user ve lockout). Bro Code'da bu günlük kapsam için doğrulanmış zaman aralığı bulunamadı; Microsoft kaynağı seçildi.

### Konu anlatımı

Identity, kullanıcıları kayıt altına alır, normalize edilmiş kullanıcı adını arar, parola hash'ini üretir ve doğrular, rol üyeliklerini yönetir, hatalı girişleri takip eder. ASP.NET Core Identity'nin EF Core store'u bu kayıtları PostgreSQL'e yazar.

| Bileşen | Sorumluluk |
|---|---|
| IdentityUser | Hesap ID, UserName, normalized username, e-posta, hash ve durum alanları |
| UserManager | Kullanıcı oluşturma, parola doğrulama/kuralları, rol üyeliği yönetimi |
| SignInManager | Girişe uygunluk ve parola kontrolü, lockout ve giriş sonucunun yönetimi |
| RoleManager | Rol tanımları ve rollerin varlığını kontrol |
| IdentityDbContext | Kullanıcı, rol ve ilişki tablolarının EF modeli |
| AuthService | Shop'un kayıt/giriş iş akışı, DTO sonuçları, hata sınırları |

### Neden parola hash'i?

Şifreleme geri çözülebilen bir işlemdir; parola saklamak için geri çözülebilir biçim istemeyiz. Parola hash'leme, salt ve hesaplama maliyetiyle çevrimdışı parola tahminlerinin maliyetini artırır. Identity'nin kendi PasswordHasher uygulamasını kullan; SHA256, MD5, kendi salt algoritman veya düz metin parola saklama çözümü değildir. Salt gizli anahtar değildir; aynı parolalı farklı hesapların hash'leri farklı olabilir.

Identity'de password policy girişte değil kayıt/parola değişiminde kontrol edilir. Bu projede eğitim için minimum 12 karakter, Identity'nin standart çeşitlilik kuralları ve benzersiz e-posta/username kullan. Gerçek sistemlerde parola sızıntısı kontrolü, MFA, email verification, oran sınırlaması, parola sıfırlama ve hesap kurtarma tasarlanır. Bunlar bu haftanın zorunlu kapsamı değil.

### Öğretici örnek — farklı bağlam

Bir kurs kayıt sisteminde Student ve LoginAccount ayrı kavramlardır. Bir kişi öğrenim kaydına sahip olsa da hesabı olmayabilir; giriş hesabı açmak yeni öğrenci ilişkisi gerektirebilir. Hesabın başka öğrencinin kaydına sadece e-posta benzerliğiyle bağlanması güvenli değildir. Bu modellemeyi Shop'taki Customer ile karşılaştır.

## G01 — Identity modeli ve Customer ilişkisi

**10.20–11.10 · Tasarım ve kodlama · 50 dk**

**Çalışma sırası:** 10 dk okuma, 30 dk model/DI, 10 dk derleme ve ilişki taslak kontrolü.

> **Yazılı kaynak · EN · 10 dk**
>
> [Microsoft — Identity model customization](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/customize-identity-model?view=aspnetcore-10.0) — Customize the model ve Model generic types. Örneklerdeki SQL Server yerine mevcut Npgsql kullan.

> **Kritik — Ön koşul**
>
> Dünkü AppDbContext, Customer ve mevcut migrations ile devam et. Customer.Id int olarak kalır; Order.CustomerId FK'si değişmez. Mevcut Customer verisini ve siparişleri silme.

### Görev tanımı

ApplicationUser sınıfını IdentityUser'dan türet. CustomerConfiguration içinde hesap-müşteri ilişkisini oluştur. Eski müşteri kayıtlarında hesap bulunmayabileceği için Customer tarafında nullable string ApplicationUserId, unique index ve Identity hesabına FK kullan. Bir Identity kullanıcısı en çok bir Customer ile ilişkilenecek. Silme davranışında mevcut sipariş geçmişini koruyacak Restrict tercih et. Admin hesabına Customer gerekmez. Bu ders kapsamında mevcut müşterilere kendiliğinden hesap bağlanmaz.

### Teknik gereksinimler

- Shop.Api.csproj'a Microsoft.AspNetCore.Identity.EntityFrameworkCore paketinin kurulu .NET 10 / EF Core 10 patch düzeyiyle uyumlu sürümünü ekle. Statik repo incelemesinde EF Core 10.0.15 ve Npgsql provider 10.0.4 görünüyordu; önce yerel csproj doğrula. Preview veya rastgele major yükseltme yapma.
- AppDbContext artık IdentityDbContext<ApplicationUser> tabanından türesin. DbSet'ler korunmalı; OnModelCreating'de önce base.OnModelCreating(modelBuilder), sonra mevcut ApplyConfigurationsFromAssembly çağrısı.
- Program.cs'de AddIdentityCore<ApplicationUser>, AddRoles<IdentityRole>, AddSignInManager ve AddEntityFrameworkStores<AppDbContext> yöntemlerini değerlendir. AddIdentityCore cookie UI'ı dayatmadan kullanıcı yönetimini kurmaya uygundur; JWT scheme yarın yapılandırılacak.
- AuthService ve IAuthService için scoped DI kullan; controller yalnız HTTP akışı ve durum kodu yönetmeli. RoleManager/UserManager tarafından aynı scoped AppDbContext kullanıldığından emin ol.
- E-posta username olarak da kullanılmalı; Identity normalization ile DB'deki unique normalized username index'i aynı hesabın yarış koşulunda iki kez açılmasını önlemeye yardım eder. RequireUniqueEmail etkin olsun.

### Model kabul kriterleri

| Kontrol | Beklenen |
|---|---|
| AppDbContext model | Mevcut 5 DbSet ve Identity tabloları birlikte |
| Customer ilişkisi | Nullable hesap FK; dolu değer benzersiz; mevcut seed müşterileri ilişkisiz kalabilir |
| Order ilişkisi | int CustomerId ve eski siparişler değişmez |
| Concurrency | Product Version / xmin eşlemesi korunur |
| Sürüm | .NET 10 uyumlu bağımlılıklar, build sonucu kayıtlı |

## G02 — Migration, roller ve hesap hazırlığı

**11.10–12.00 · Uygulama · 50 dk**

**Çalışma sırası:** 25 dk migration ve şema kontrolü, 20 dk rol ve kontrollü Admin hazırlığı, 5 dk tekrar başlatma kontrolü.

### Migration

Shop/Api dizininde, development bağlantısının shop_main olduğundan emin olduktan sonra:

```powershell
dotnet ef migrations add AddIdentityAccounts
dotnet ef migrations script
# Üretilen şema değişikliklerini incele; doğru DB hedefini doğrula.
dotnet ef database update
```

Shop_test için ana connection string'i değiştirme. Yalnız test ortam değişkeninden alınan ve NpgsqlConnectionStringBuilder ile Database == "shop_test" kontrolü yapılmış ayrı DbContext üzerinde migration uygula. Bu işlem için test setup'ında MigrateAsync(ct) kullanılabilir; yıkıcı EnsureDeleted çağrısı ekleme. Her testin bağımsız verileri olsun. CLI çıktısında parola/bağlantı bilgisini paylaşma.

Yeni migration Identity tablolarını, Customer'ın nullable FK ve unique index'ini eklemeli; mevcut Customers, Orders, OrderItems, Products tablolarını yeniden oluşturmamalı, xmin kaldırmamalı. Önceden kalıcı verinin kaybolmayacağını script ve şema üzerinden kontrol et. CatalogSeeder'ın eski hesaplara kimlik atamaması gerekir.

### Roller ve kontrollü Admin

Development'da ayrı bir scoped hazırlık akışı oluştur. CatalogSeeder katalog/müşteri verisi içindir; parola içeren Entity.HasData kullanma. RoleManager ile Customer ve Admin rollerini yoksa oluştur. Admin hesabı yalnız explicit development seed seçeneği ve User Secrets'taki Admin e-posta/parolası varsa oluşturulsun. Var olan rastgele bir kullanıcıyı e-posta eşleşmesiyle Admin'e yükseltme: seeder mevcut rolü doğrular, beklenmeyen hesap/rol durumunda durup hata bildirir. İlk admin kurulumunu güvenilir yerel kullanıcı yapar; aynı hesap sonraki açılışlarda ikinci kez oluşturulmaz; parolası yeniden atanmaz.

RoleManager ve UserManager işlemlerinin IdentityResult sonucunu kontrol et. Rol ataması başarısız olursa yetkisiz ya da eksik hesap bırakma. Çok yazmalı Admin ilk oluşturma süreci transaction ile tutarlı olmalı. Development kapalıysa özel Admin hazırlığı ve eğitim auth API'si çalışmamalı. Test hostu da kendi test rolleri/hesaplarıyla hazırlanacak (23. gün).

| Kabul | Beklenen |
|---|---|
| İlk migration | Eski satırlar, Order FK ve xmin korunur |
| Rol tablosu | Customer ve Admin birer kez |
| Admin | Secret'tan kontrollü oluşturulur; plaintext parola kayıt/çıktıda bulunmaz |
| Tekrar çalıştırma | Duplicate rol/hesap yok; mevcut hesap yükseltilmez |
| Production | Dev seed ve lab giriş akışı açılmaz |

## G03 — Güvenli müşteri kaydı

**13.00–14.00 · Kodlama · 60 dk**

**Çalışma sırası:** 10 dk DTO ve servis sözleşmesi, 35 dk uygulama, 15 dk kabul denemeleri.

### Görev tanımı

AuthController içinde POST /api/auth/register endpoint'i ekle, kayıt iş mantığını scoped AuthService'e taşı. Yalnız Development ortamında test et. Yeni hesapla yeni Customer ilişkilendirilir. Eski seed müşteri ID'sini, rolü, IsAdmin veya PasswordHash'i istemciden kabul etme.

### Örnek istek ve yanıt

Aşağıdaki parola yer tutucudur; gerçek yerel parolayı .http dosyasına veya commit'e ekleme.

```http
POST https://localhost:<HTTPS_PORT>/api/auth/register
Content-Type: application/json

{
  "name": "Ayşe Deneme",
  "email": "ayse@example.test",
  "password": "<yerel-test-parolasi>"
}
```

```json
{
  "message": "Registration successful"
}
```

Başarılı HTTP 201. Bu eğitim endpoint'i kullanıcı detay URI'si sunmadığından sahte Location üretme. Response DTO'sunda parola, hash, security stamp, rol atama ayrıntısı, e-posta doğrulama tokenı veya müşteri ID'sine ihtiyaç yok. Email alanı 100 karakteri aşmamalı (Customer.Email sınırı), name trim sonrası boş olmamalı ve en çok 100 karakter, email geçerli biçimde, password gerekli ve güvenli policy'ye uygun. Public request'te role, CustomerId ve diğer ayrıcalık alanlarını kullanma; bilinmeyen alanları bu auth DTO'da reddetme yaklaşımı seç (System.Text.Json UnmappedMemberHandling.Disallow).

### Atomik akış — tamamını kendin kodla

UserManager.CreateAsync(user, password), yeni Customer kaydı, UserManager.AddToRoleAsync(user, "Customer") işlemleri birden çok yazma yapabilir. Tek SaveChangesAsync varsayımı burada yeterli değildir. Aynı scoped AppDbContext üzerinde explicit EF transaction başlat, tüm IdentityResult'ları ve DB yazma sonuçlarını kontrol et. Bütün işlemler başarılıysa commit; bir adım başarısızsa rollback. Rol önceden hazırlanmış olmalı. Rollback sonrası takip edilen değişiklikleri kullanmaya devam etme; request scope sona ersin. Bilinen duplicate normalized username yarışını kontrollü 409'a çevir, beklenmeyen hatada güvenli 500. Constraint adı/SQL ve exception mesajını response'a koyma.

```text
Validation → kullanıcı oluşturma → Customer bağlantısı → Customer rolü
                 (aynı transaction, bütün adımlar başarılı → commit)
```

Bu bölüm, bir önceki haftada öğrendiğin transaction'ın gerçek bir gerekçesidir. Identity metotları her zaman CancellationToken parametresi almaz; mevcut imza ile çağır, olmayan parametreyi uydurma. EF sorgularına, BeginTransactionAsync, SaveChangesAsync ve CommitAsync'e ct aktar; Identity çağrılarından önce ve aralarda iptali kontrol et. Başarısız kayıt sonrası rollback için iptal edilmiş istek token'ına körü körüne güvenme; dispose/temizlik ile güvenli sonlandır.

### Kabul kriterleri

| Senaryo | Beklenen |
|---|---|
| Yeni email + geçerli parola | 201; bir kullanıcı, bir müşteri ve yalnız Customer rolü |
| Geçersiz parola/ad/e-posta | 400; hiçbir parça kalıcı değil |
| Aynı email, farklı büyük/küçük harf | 409; ikinci müşteri yok |
| İstekte role = Admin veya customerId | 400; hiçbir rol yükseltme yok |
| Son adım başarısızlığını kontrollü test etme | Rollback; yarım kullanıcı, müşteri veya rol üyeliği yok |
| Yeniden başlatma | Hesap kalıcı, eski müşteriler bağlanmamış |

Duplicate 409 eğitim sözleşmesidir ve hesap varlığına dair bilgi verebilir. Gerçek halka açık sistem için hesap enumeration riskini azaltan uniform yanıt ve doğrulanmış e-posta akışı planlanmalı.

## G04 — Giriş doğrulaması ve testler

**14.00–15.00 · Kodlama ve güvenlik testi · 60 dk**

**Çalışma sırası:** 10 dk kaynak, 25 dk giriş service'i, 25 dk xUnit + PostgreSQL kontrolü.

> **Yazılı kaynak · EN · 10 dk**
>
> [Microsoft — CheckPasswordSignInAsync](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.identity.signinmanager-1.checkpasswordsigninasync?view=aspnetcore-10.0) — metot imzası ve sonuç; [Microsoft — Configure Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0) — Lockout.

### İş ihtiyacı

Yarın JWT üretmeden önce güvenilir bir giriş doğrulama metodu hazırla. LoginRequestDto yalnız email ve password alır; AuthService'de normalize edilmiş hesap araması ve SignInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true) değerlendirmesi yap. Dönen sonucu kontrol et; yanlış parola, bulunmayan hesap, locked out veya not allowed için aynı genel başarısızlık kategorisini kullan. Bu metot cookie oluşturmaz ve henüz JWT döndürmez. Login HTTP endpoint'ini yarın token ile birlikte aç; geçici sahte token veya "başarılı" kimlik ucu oluşturma.

IdentityOptions lockout: eğitim için 5 başarısız deneme ve 5 dk kilit; yeni hesaplar lockout etkin. Başarılı girişte hash yeniden doğrulaması ve durum yönetimi Identity'ye aittir. API gerçek sistemde ayrıca rate limiting, MFA ve verification gerektirir. Gerçek parola veya kullanıcı varlığı bilgisini loglama; genel hata metni kullan.

### Testler

Shop.Tests içinde mevcut PostgreSQL test bağlantısı korumasını kullan. UserManager/SignInManager'ı çalıştıran scoped DI test düzeni veya bir sonraki gün kullanılacak test host hazırlığı yeterli; fake parola kontrolü yazma. Test verisi ayrı, gerçek kişiye ait değil; fixture'ları benzersiz email ile üret ve yalnız kendi kayıtlarını temizle. Test ortamı bazlı DI konfigürasyonu:

- Bağlantı yalnız SHOP_TEST_CONNECTION_STRING; Database tam shop_test olmalı. Test environment'ı ana User Secrets veya shop_main bağlantısına düşmemeli.
- Identity migration'ı uygulanmış olsun; xUnit'te her test ayrı scope ve benzersiz hesap. Eski ProductConcurrencyTests Mouse fixture'ıyla aynı anda stok yazma yapma.
- En az iki otomatik test: geçerli kullanıcı + doğru parola başarılı; aynı hesap + yanlış parola başarısız. Güvenlik notunda duplicate/rollback ve lockout kontrolünü ayrıca kaydet; HTTP kapsamı 23–25. günler tamamlanacak.

| Kanıt | Beklenen |
|---|---|
| Aynı parolaya sahip iki test hesabı | DB'de plaintext yok, hash değerleri farklı |
| Doğru parola | Başarılı Identity doğrulaması |
| Yanlış veya bulunmayan hesap | Genel başarısızlık, secret yok |
| 5 başarısız giriş | Hesap geçici kilitli; doğru parola o süre içinde de başarılı değil |
| Transaction/rol hatası | Kısmi kayıt yok; test sonucu gerçek çıktıyla belgelenmiş |

## Git ve teslim

**15.20–15.30 · 10 dk**

day22-results.md: migration adı ve şema farkı, eski satırların korunması, register senaryoları, rol seeding, lockout ve test sonucu, gerçek çalışma tarihi. Hash/token/secret dökümü değil yalnız bulgu kaydet. git diff/status ile migration ve değişiklikleri kontrol et. Örnek commit: Add Identity account model and customer registration.

## Gün sonu sınavı

**15.30–16.00 · 30 dk** — 10 dk teori, 15 dk bağımsız uygulama, 5 dk kayıt; AI/not/dokümantasyon yok.

### Teori — 50 puan

1. Identity'nin UserManager, SignInManager ve RoleManager ayrımı nedir?
2. Parola hash'i neden şifrelemeden farklıdır, salt niçin kullanılır?
3. Customer.Id ile Identity User.Id neden ayrı kalmalı? Unique nullable FK ne sağlar?
4. UserManager.CreateAsync ve AddToRoleAsync ayrı save yaptığında tek SaveChanges garantisi niçin yetmez?
5. Hatalı girişler, lockout ve kullanıcı enumeration riski nasıl ilişkilidir?

### Uygulama — 50 puan

Yeni bir eğitim API'sinde InstructorProfile ve Identity hesabının oluşturulma iş akışını tasarla. Her yeni kayıt yalnız Learner rolü alabilsin, eski profiller otomatik bağlanmasın. Instructor rolü sadece kontrollü yönetim işlemiyle verilsin. DTO ve güvenli eşleme (15), çok yazmalı işlem sınırı (15), üç ret/hata senaryosu (15), güvenli hata/secret yaklaşımı (5). Kesin çözüm kodu beklenmiyor.

## Kavram sözlüğü

| Terim | Anlamı |
|---|---|
| PasswordHasher | Identity'nin güvenli hash üretim/doğrulama altyapısı |
| Salt | Parola hash'inde hesaba özgü rastgelelik |
| IdentityResult | Kimlik yönetimi işleminin başarı ve hata bilgileri |
| Lockout | Başarısız denemeler sonucu geçici giriş engeli |
| Normalization | Kullanıcı adlarını karşılaştırılabilir biçime dönüştürme |
| Security stamp | Identity hesabındaki güvenlikle ilgili değişiklikleri takip eden değer |

## Sık yapılan hatalar

| Hata | Doğru yaklaşım |
|---|---|
| Customer tablosuna Password eklemek | Identity ayrı model, hash framework tarafından |
| Email eşitse eski müşteri benimdir | Doğrulanmış sahiplik olmadan bağlama yok |
| Rol atamasını istemciden almak | Sunucu sabit Customer atar |
| IdentityResult dikkate almamak | Her başarısız adım transaction rollback gerektirir |
| UserSecrets üretimde güvenli kasa sanmak | Yalnız yerel geliştirme için |

## LeetCode 242 — Valid Anagram

> **İsteğe bağlı · Easy · C#**
>
> [LeetCode — Valid Anagram](https://leetcode.com/problems/valid-anagram/) — İki metnin aynı karakter bileşimine sahip olup olmadığını belirle. Girdi doğrulama ve eşdeğerlik mantığına dair pratik; parola hashing algoritması değildir. Günlük sürenin dışında, çözümsüz.
