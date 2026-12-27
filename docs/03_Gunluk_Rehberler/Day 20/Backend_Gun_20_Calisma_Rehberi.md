# 20. Gün (4. Hafta, 5. Gün) — Haftalık proje: Order Management REST API

25 Aralık 2026, Cuma · C# / .NET 10 · 4 sa 20 dk net çalışma · Video yok.

Mevcut Shop API'ye sipariş oluşturma ve görüntüleme yeteneği ekle. İlişkiler, asenkron CRUD, LINQ, transaction ve concurrency tekniklerini gerçek PostgreSQL üzerinde birleştir.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve hazırlık |
| 09.00–10.00 | Bölüm A — API sözleşmesi ve tasarım |
| 10.00–10.20 | Mola |
| 10.20–12.00 | Bölüm B — Sipariş ve veri bütünlüğü |
| 12.00–14.00 | Cuma arası |
| 14.00–15.00 | Bölüm C — Kabul testleri ve hata akışı |
| 15.00–15.20 | Mola |
| 15.20–16.00 | Bölüm D — Teslim ve yeniden başlatma testi |
| 16.00 sonrası | Paydos |

Cuma günü yeni konu anlatımı, öğretici video ve ayrı günlük sınav yoktur. Proje, haftanın mevcut çalışmalarını birleştirir. 260 dakika net çalışmanın dışında zorunlu görev bulunmaz.

## Bölüm A — API sözleşmesi ve tasarım

**09.00–10.00 · Proje geliştirme · G01**

> **Kritik — Önceki çalışmalar gerekli**
>
> 16–19. günlerin Shop solution'ı, EF migration'ları, ShopDbContext, ProductService, scoped DI, Category/Customer/Order/OrderItem ilişkileri, Product.Stock ve Guid concurrency token ile devam et. 6. günün sipariş sözleşmesi, 7–9. günlerin DTO, Validation, Logging ve ProblemDetails davranışları korunmalıdır. Yeni bir Shop API oluşturma. 15. günün SQL projesindeki sipariş tablosunu doğrudan kullanma; ayrı shop_ef_lab ve shop_ef_test DB'leri kullan.

### Başlangıç durumu
Aşağıdaki seed verileri kabul testleri öncesinde development/test DB'sinde kontrollü olarak hazır olsun. ID'ler örnektir; gerçek ID'leri seed sonuçlarından ve HTTP response'lardan al.

| Ürün | Örnek ID | Fiyat (TL) | Kategori | Stok |
|---|---:|---:|---|---:|
| Mouse | 101 | 250 | Electronics | 10 |
| Keyboard | 102 | 500 | Electronics | 8 |
| Notebook | 103 | 80 | Office | 20 |

Müşteri: Ayşe, örnek ID 1. Ayrıca önceki gün oluşturulan Deniz kaydını koruyabilirsin. Test başlangıcında sipariş sayısını kaydet; her test bağımsız başlangıç durumunda çalışmalı. 16. günün kalıcılık deneyinde eklenen geçici kayıtları fixture'dan ayır.

### İş ihtiyacı
Bir mağaza, müşterinin istediği ürünlerle sipariş oluşturabilmesini ve oluşan siparişin detayını okuyabilmesini istiyor. Stok yetersizse veya eşzamanlı güncelleme çatışırsa siparişin hiçbir parçası kalıcı olmamalı. Satış anında hesaplanan tutar, katalog fiyatı daha sonra değişse de korunmalı.

### Zorunlu gereksinimler
- POST /api/orders: customerId ve items (productId, quantity) alır. İstemci sipariş ID, fiyat veya toplam belirlemez.
- GET /api/orders/{id}: müşteri, satırlar, satış anındaki unitPrice, toplam, oluşturulma tarihi ve sipariş ID'sini döndürür.
- OrderService ve controller sorumlulukları ayrı olmalı; scoped DbContext kullan. Entity grafiğini doğrudan serialize etme, request/response DTO'ları kullan.
- Boş satır listesi, eksik/mantıksız customerId, productId, quantity ve aynı siparişte yinelenen productId için 400 dön. Pozitif quantity zorunlu; bilinmeyen müşteri veya ürün de 400 üretir.
- Her satırın fiyatı DB'deki Product.Price'dan belirlenmeli. Fiyat/Tutar için decimal kullan. Satış zamanı UTC saklanıp JSON'da tarih sözleşmesi korunmalı.

### Örnek istek
```http
POST http://localhost:5077/api/orders
Content-Type: application/json

{
  "customerId": 1,
  "items": [
    { "productId": 101, "quantity": 2 },
    { "productId": 102, "quantity": 1 }
  ]
}
```

Beklenen başarılı cevap: 201 Created; Location /api/orders/{üretilenId}. Örnek yanıt biçimi (ID ve tarih örnektir; kendi sözleşmendeki adları koru):

```json
{
  "id": 501,
  "customerId": 1,
  "customerName": "Ayşe",
  "createdAt": "2026-12-25T07:15:00Z",
  "items": [
    {"productId": 101, "quantity": 2, "unitPrice": 250},
    {"productId": 102, "quantity": 1, "unitPrice": 500}
  ],
  "total": 1000
}
```

### Çalışma sırası
- 09.00–09.15: Mevcut model ve seed'i kontrol et, DB ayrımını doğrula.
- 09.15–09.35: İstek/yanıt sözleşmesini ve tüm status code senaryolarını yaz.
- 09.35–10.00: OrderService, controller, DTO ve DI iskeletini oluştur. Kodun mimari kararlarını kısa not et.

### Kabul kriterleri
G01 sonunda endpoint sözleşmesi, gereksinim listesi, DTO ve service/controller iskeleti mevcut olmalı. Henüz hazır sipariş çözümü beklenmez.

## Bölüm B — Sipariş ve veri bütünlüğü

**10.20–12.00 · Proje geliştirme · G02**

### Görev tanımı
G01'in sözleşmesini gerçek PostgreSQL verisiyle çalışan uçtan uca bir özelliğe dönüştür. Başlangıç verileri ve iş kuralları değişmeden korunmalıdır.

### Fonksiyonel gereksinimler
- POST isteğindeki müşteri ve ürünleri DB'den async sorgula; her miktarın doğruluğunu ve stok yeterliliğini denetle.
- Başlık, satırlar ve stok azaltımlarını aynı çalışma biriminde işle. Sipariş toplamını satış anında saklanan UnitPrice × Quantity değerlerinin toplamından hesapla.
- Tek SaveChangesAsync ile tüm değişiklikler atomik kaydediliyorsa gerekçeni belirt; birden fazla yazma adımı varsa aynı explicit transaction içine al. Başarısız işlemde başlık, satır, stok değişikliği veya yeni token kalmamalı.
- Her değişen Product için uygulama tarafından yönetilen token yenilensin. İki context'in eski token ile yazma girişiminde çakışma DB tarafından algılanmalı.
- Yetersiz stok veya concurrency çatışması → 409 ProblemDetails. Geçersiz müşteri/ürün/satır/adet → 400; bulunamayan sipariş → 404. Bilinmeyen DB hatalarını mevcut merkezi hata yönetimiyle güvenli 500 olarak ele al.
- Başarıda 201, oluşturulan ID ve GET endpoint'ini gösteren Location dön. GET 200 ile tarihsel UnitPrice üzerinden hesaplanan aynı toplamı göstermeli.
- Katalog fiyat değişikliği geçmiş sipariş toplamını değiştirmemeli. Geçmiş sipariş satırına bağlı Product silme işlemi 409 ile reddedilmeli; geçmiş kayıt korunmalı.

### Çalışma sırası

| Saat | Aşama |
|---|---|
| 10.20–10.40 | Request doğrulama, müşteri/ürün kontrolü |
| 10.40–11.20 | Sipariş satırları, fiyat, stok, transaction ve concurrency |
| 11.20–11.40 | GET detay projection, 201 Location ve hata eşlemesi |
| 11.40–12.00 | Başarılı ve kontrollü başarısız yerel deneme |

### Doğrulama

| Senaryo | Beklenen veri durumu |
|---|---|
| Ayşe: Mouse × 2, Keyboard × 1 | Toplam 1000 TL; Mouse 8, Keyboard 7 |
| Mouse × 2, Notebook × 21 | 409; başlık/satır eklenmez, Mouse 10, Notebook 20 |
| Aynı productId iki kez | 400; hiçbir değişiklik yok |
| Bilinmeyen müşteri veya ürün | 400; hiçbir değişiklik yok |
| Sonradan Mouse fiyatı 300 TL | Önceki sipariş toplamı 1000 TL olarak kalır |

12.00–14.00 arası tamamen boş; ders, test veya görev yok.

## Bölüm C — Kabul testleri ve hata akışı

**14.00–15.00 · Proje geliştirme ve test · G03**

### Görev tanımı
Sipariş API'sinin yalnız mutlu yolunu değil, veri bütünlüğünü ve önceki ürün API davranışını da doğrula. Testler ayrı gerçek PostgreSQL DB'sinde ve birbirinden bağımsız veri setlerinde çalışmalı.

### HTTP senaryoları
Her istek için Api/requests.http dosyasında ayrı bölüm oluştur. Örnek ID'leri gerçek DB ID'si ile değiştir. Kabul tablosundaki tüm zorunlu senaryoları çalıştır ve status/body/Location/DB durumunu kaydet.

| No | Senaryo | Beklenen |
|---|---|---|
| 1 | Ayşe; Mouse × 2, Keyboard × 1 | 201; toplam 1000; stoklar 8 ve 7; Location geçerli |
| 2 | GET oluşturulan ID | 200; aynı iki satır, fiyatlar ve toplam |
| 3 | Boş satır listesi | 400, veri değişmez |
| 4 | Adet 0 veya yinelenen ürün | 400, veri değişmez |
| 5 | Bilinmeyen müşteri/ürün | 400, sipariş yok |
| 6 | Mouse geçerli, Notebook stoktan fazla | 409, sipariş ve stoklar değişmez |
| 7 | GET bilinmeyen sipariş ID | 404 |
| 8 | Siparişten sonra katalog fiyatını değiştir | GET tarihsel toplamı korur |
| 9 | Siparişte kullanılan ürünü sil | 409; ürün ve geçmiş korunur |
| 10 | Mevcut GET ürün filtre/sayfalama, CRUD | 200/201/204/400/404 davranışları korunur |

### Otomatik testler
En az iki yeni xUnit veri erişim/servis testi yaz. Ayrı test DB bağlantısı, migration, scope ve kontrollü seed ile gerçek PostgreSQL'i kullan. EF InMemory SQL davranışının kanıtı değildir.

| Test | Gereksinim |
|---|---|
| Başarılı sipariş | Yeni scope ile başlık, iki satır, toplam 1000, stok 8/7 |
| Başarısız sipariş | Bir ürün yeterli, diğer yetersiz; sipariş/satır sayıları ve bütün stoklar aynı |
| 19. gün concurrency testi | Eski token'lı ikinci context başarısız, kısmi sipariş/yazma yok |

Üçüncü test 19. günden yeniden çalıştırılmalı; gerekiyorsa sipariş iş biriminin atomik davranışını da doğrulayacak şekilde genişlet. Gerçek başlık/satır ve stok değerlerini yeni context ile kontrol et. Test ortamını sıradüzen, paylaşılan sabit ID veya önceki test sonucuna bağımlı hale getirme. Geçerli test bağlantısı yanlışsa güvenli şekilde başarısız olmalı; development DB'ye düşmemeli.

### Bug Fix ve regresyon
Bir testte sipariş başlığı kaydediliyor ancak ikinci ürün stokta yok; ilk ürünün stoku değişmiş. Böyle bir hatayı kendi akışında tespit edersen önce tekrar üret, transaction sınırını incele, düzelt ve aynı testle kanıtla. Hata yoksa başarısız sipariş testinin bu kusuru yakalayabildiğini değerlendir. Hataların yanıtında DB bağlantısı, SQL ayrıntısı veya istek gövdesi bulunmamalı.

### Çalışma sırası
- 14.00–14.20: Geçerli/başarısız HTTP istekleri.
- 14.20–14.45: En az iki yeni gerçek DB testi ve 19. gün concurrency testi.
- 14.45–15.00: Fiyat değişimi, ürün silme, filtre/sayfalama ve hata yönetimi regresyonu. Başarısız senaryoları 15.20'de önceliklendir.

## Bölüm D — Teslim ve yeniden başlatma testi

**15.20–16.00 · Proje değerlendirme ve teslim · G04**

### Kalıcılık ve teslim
- 15.20–15.30: Başarılı sipariş oluştur; ID, stok ve toplamı kaydet. API'yi kapatıp yeniden aç, yeni GET isteğiyle aynı siparişi ve SQL ile stokları doğrula.
- 15.30–15.45: Build ve testleri çalıştır; kırılan testleri veya eksik senaryoları dürüstçe kaydet. En önemli hatayı düzelt ve tekrar çalıştır.
- 15.45–16.00: README, requests.http, test sonuçları ve migration'ları gözden geçir; Git commit'i oluştur. Gerçek bağlantı/parolayı stage etme.

```powershell
dotnet build
dotnet test
git status
git diff
git add -- Api docs README.md
# Test projesini de kendi klasör adıyla ayrıca stage et.
git diff --cached
git commit -m "Implement persistent order management API"
```

### Teslim edilecekler
- Mevcut Shop solution ve API: OrderService, controller, DTO'lar, EF entity mapping ve migration'lar.
- Gerçek PostgreSQL servis/veri erişim testleri ve test altyapısı.
- Api/requests.http dosyası; 7–9 ve 16–19. günlerin çalışan isteklerini koru.
- docs/day20-results.md: bağımsız test senaryosu, gerçek ID, status/body/Location, işlem öncesi/sonrası stok ve sipariş sayısı, concurrency sonucu, restart sonucu, build/test çıktısı ve tamamlanamayan gereksinimler.
- README: .NET 10 ve gerekli uyumlu paketler, User Secrets anahtarları (değerler değil), yerel migration adımları, DB ayrımı, test çalıştırma komutları, kategori yazım kuralı.

### Proje değerlendirme ölçütleri (100 puan)

| Ölçüt | Puan | Kanıt |
|---|---:|---|
| EF model, migration ve kalıcılık | 20 | FK/kısıtlar, PostgreSQL şeması ve restart testi |
| API sözleşmesi, DTO ve doğru HTTP yanıtları | 20 | POST/GET, status/Location, ürün API regresyonu |
| Sipariş iş kuralları ve ilişkiler | 20 | Girdi doğrulaması, sunucu fiyatı, tarihsel toplam |
| Transaction, concurrency ve veri bütünlüğü | 20 | Rollback, token, kısmi kayıt olmaması |
| Otomatik test, regresyon, Git ve README | 20 | İzole gerçek DB testleri, build/test ve teslim |
| **Toplam** | **100** | Sonuçlar görülmeden puan verilmez |

Bu dağılım 3–4. hafta onaylı ana müfredatındaki 20. gün proje ölçütleridir. Öğrenilen konular, bağımsız yapılabilenler, test sonuçları ve eksikler haftalık gelişim raporuna gerçek kanıtlarla aktarılabilir. Rapor veya code review, sonuçların paylaşılmasından sonra yapılır.

### Bonus — isteğe bağlı
Zorunlu kabul kriterleri bittiyse, testlerde ek bir eşzamanlı sipariş denemesi veya sınır durumları eklenebilir. Tamamlanmaması temel puanı düşürmez. 16.00 sonrası çalışma zorunlu değildir; kullanıcı dilerse 17.00'ye kadar eksik düzeltmeleri tamamlayabilir. Authentication, Redis, gerçek ödeme entegrasyonu ve mikroservis bu projenin kapsamı dışındadır.

## Kavram sözlüğü

**Başvuru · İsteğe bağlı**

| Terim | Projede karşılığı |
|---|---|
| OrderService | Sipariş iş kuralları ve veri erişimi |
| OrderItem | Satış anındaki ürün miktarı ve birim fiyat |
| 201 Created | Oluşturma başarısı ve Location |
| ProblemDetails | Güvenli standart hata yanıtı |
| Atomicity | Sipariş, satırlar ve stokların birlikte yazılması |
| Concurrency conflict | Eski token'a sahip yazma isteğinin reddi |
| Regression | Var olan ürün davranışının bozulmadığını kanıtlama |

## Sık yapılan hatalar

**Başvuru · İsteğe bağlı**

| Hata | Doğru yaklaşım |
|---|---|
| Toplamı istemciden almak | Sunucuda güncel katalog satış fiyatıyla hesapla |
| Sipariş GET'te güncel Product.Price kullanmak | OrderItem.UnitPrice üzerinden hesapla |
| Stok hatasına rağmen ilk satırı saklamak | Atomik işlem ve yeni context doğrulaması |
| Bağlı ürün silinince sipariş geçmişi kaybı | FK koruması ve 409 |
| Test senaryolarını aynı değiştirilmiş stokla çalıştırmak | İzole seed/scope |
| DB exception'ını istemciye göstermek | Bilinen çatışmaları 409, diğerlerini güvenli handler |

## LeetCode 387 — First Unique Character in a String

**İsteğe bağlı · Algoritma · Easy · C#**

> **İsteğe bağlı**
>
> [LeetCode — First Unique Character in a String](https://leetcode.com/problems/first-unique-character-in-a-string/) · Günlük çalışma süresinin dışında.

Bir string içinde yalnız bir kez geçen ilk karakterin indeksini bul; hiç yoksa -1 dön. Örnek: "leetcode" → 0, "aabb" → -1. Siparişte benzersizlik ve tekrarlanan değerleri tespit etme becerisini farklı bir problemle pekiştirir; çözümü kendin geliştir.
