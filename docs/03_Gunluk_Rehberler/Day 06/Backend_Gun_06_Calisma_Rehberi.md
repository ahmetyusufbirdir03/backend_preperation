# 6. Gün (2. Hafta, 1. Gün) — HTTP ve REST API Tasarımı

7 Aralık 2026, Pazartesi · C# / .NET 10 · 5 sa 20 dk net çalışma · 21 dk 02 sn video.

## Günlük program

| Saat | Çalışma |
|---|---|
| 08.00–09.00 | Uyanış, kahvaltı ve hazırlık |
| 09.00–09.35 | HTTP ve istemci–sunucu iletişimi |
| 09.35–10.00 | Gerçek HTTP isteklerini incele |
| 10.00–10.20 | Mola |
| 10.20–11.00 | HTTP metotları ve idempotency |
| 11.00–12.00 | HTTP durum kodları ve JSON |
| 12.00–13.00 | Öğle arası |
| 13.00–13.35 | REST ve kaynak odaklı tasarım |
| 13.35–14.30 | Ana proje — Products API sözleşmesi |
| 14.30–15.00 | Sipariş oluşturma sözleşmesi |
| 15.00–15.20 | Mola |
| 15.20–15.30 | Sözleşmeyi kaydet ve Git commit |
| 15.30–16.00 | Gün sonu sınavı |
| 16.00 sonrası | Paydos |

Video süreleri 1× hızda, yayımlanan bölüm işaretlerinden hesaplandı. Traversy Media zaman listesi [buradan](https://www.piratekingdom.com/curriculum/web-development/http) kontrol edilebilir. Oynatım ve canlı HTTP denemeleri bu ortamda doğrulanmadı. Bro Code yerine konuya uygun Microsoft, Traversy Media ve freeCodeCamp kullanıldı.

## HTTP ve istemci–sunucu iletişimi

**09.00–09.35 · Öğrenme**

Bugün sunucu kodu yazmadan önce bir web API ile nasıl iletişim kurulduğunu öğreneceksin. Yarın ASP.NET Core ile bu sözleşmeyi çalışan bir uygulamaya dönüştüreceksin.

### Çalışma sırası
- 09.00–09.05: `Task`, `await` ve JSON hakkında bildiklerini hatırla. Ağdan veri beklemenin neden asenkron olabileceğini düşün.
- 09.05–09.15: Aşağıdaki üç video bölümünü izle (7 dk 57 sn); kalan 2 dk 3 sn içinde kısa not al.
- 09.15–09.25: Yazılı kaynakları belirtilen bölümlerden oku.
- 09.25–09.35: Örnek HTTP mesajını incele ve kendi cümlenle açıkla.

### Kaynaklar
> **Video · Microsoft / Safia Abdalla · EN**
>
> [Introduction to APIs with .NET](https://learn.microsoft.com/en-us/shows/back-end-web-development-with-dotnet-for-beginners/introduction-to-apis-with-dotnet-backend-web-development-with-dotnet-for-beginners) — 00:26–02:06 · **1:40**. Web API ve ASP.NET Core tanımı. Sayfada 00:26 bölümünü seç.

> **Video · Traversy Media · EN**
>
> [HTTP Crash Course — HTTP, stateless, HTTPS](https://www.youtube.com/watch?v=iYM2zFP3Zn0&t=85s) — 01:25–03:38 · **2:13**.

> **Video · Traversy Media · EN**
>
> [HTTP Header Fields](https://www.youtube.com/watch?v=iYM2zFP3Zn0&t=311s) — 05:11–09:15 · **4:04**.

> **Yazılı kaynak · EN**
>
> [MDN — Overview of HTTP](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Overview) — Client-server model ve HTTP messages; [MDN — A typical HTTP session](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Session) — request/response yapısı. Toplam okuma bütçesi 10 dk.

### Temel kavramlar
- Client (istemci): Bir kaynağı isteyen uygulamadır. Tarayıcı, mobil uygulama veya C# programı olabilir.
- Server (sunucu): İsteği karşılar, iş kurallarını uygular ve bir yanıt döndürür.
- HTTP: İsteklerin ve yanıtların anlamını tanımlayan iletişim protokolüdür. HTTPS, HTTP iletişimini TLS ile korur.
- URL: Kaynağın adresidir. `https://shop.example/api/products?category=Office` örneğinde `https` şema, `shop.example` host, `/api/products` path, `category=Office` query string'dir. Bu adres örnek amaçlıdır, çalıştırılmaz.
- Header: Mesajın içeriği veya işlenmesi hakkında bilgi taşır. `Accept` istenen yanıt biçimini, `Content-Type` gönderilen içeriğin türünü bildirir.
- Body: Mesajın veri bölümüdür. JSON, bu bölümde kullanılabilen bir veri biçimidir; HTTP yalnızca JSON ile çalışmaz.

### Öğretici örnek — HTTP/1.1 biçiminde mesajlar
```http
GET /api/products/101 HTTP/1.1
Host: shop.example
Accept: application/json
```
```http
HTTP/1.1 200 OK
Content-Type: application/json

{"id":101,"name":"Mouse","price":250,"category":"Electronics"}
```
İstek bir ürünü okumak istiyor; yanıt başarılı ve bir JSON nesnesi içeriyor. HTTP/2 ve HTTP/3'te kablo üzerindeki gösterim farklıdır; aynı temel HTTP anlamları korunur. Örnek mesajlarda gerekli olmayan taşıma başlıkları gösterilmedi.

## Gerçek HTTP isteklerini incele

**09.35–10.00 · Uygulama · G01**

### Kaynaklar
> **Video · Traversy Media · EN**
>
> [Example of an actual website](https://www.youtube.com/watch?v=iYM2zFP3Zn0&t=777s) — 12:57–16:23 · **3:26**. Tarayıcı ağ panelindeki istek ve yanıtları incele.

> **Yazılı kaynak · EN**
>
> [httpbin — HTTP client testing service](https://httpbin.org/legacy) — GET ve status uçları; [curl — HTTP scripting](https://curl.se/docs/httpscripting.html) — Fetch a page bölümü. Okuma bütçesi 4 dk.

### G01 — İstek gözlem raporu
Bir backend geliştiricisi olarak müşterinin gönderdiği isteği ve sunucunun yanıtını okuyabilmen gerekir. Bugün gerçek bir test servisine bağlanarak bu bilgileri ayırt edeceksin.

**Ortam:** Visual Studio içindeki PowerShell terminali veya Windows Terminal. `curl.exe` kullan; böylece Windows PowerShell'deki `curl` takma adıyla karışmaz.

İlk örneği çalıştır:
```powershell
curl.exe -i --max-time 15 "https://httpbin.org/get?category=Office"
```
`-i` yanıt başlıklarını gösterir. `--max-time 15` toplam beklemeyi sınırlar. JSON içindeki `args` alanı test servisinin aldığı query parametrelerini yansıtır.

**Yapılacaklar**
- Aynı isteği `category=Electronics` ile gönder. Hangi alanın değiştiğini not et.
- `curl.exe -i --max-time 15 https://httpbin.org/status/404` komutunu çalıştır. İlk HTTP durum satırını bul.
- Firefox'ta `F12` → Network (Ağ) panelini aç; ilk GET adresine git. İstek seçiliyken method, URL ve response headers alanlarını incele.
- Ana proje klasöründe `Day06/docs` oluştur. `http-observations.md` dosyasına her deneme için method, URL, status, Content-Type (varsa) ve body hakkında kısa gözlemini yaz.

**Kabul kriterleri**
- İki başarılı GET isteğinin query değerleri birbirinden farklıdır; normalde 200 döner.
- 404 denemesinin durum kodu doğru kaydedilmiştir; gövde boş olabilir.
- İstek ve yanıt başlıkları birbirine karıştırılmamıştır. Kişisel/IP bilgilerini not dosyasına ekleme.

> **Uyarı — Atlanabilir dış servis denemesi**
>
> Ağ veya test servisi çalışmazsa en fazla birkaç dakika uğraş. HTTP örneklerini ve beklenen durumları kullanarak gözlem dosyasını hazırla, canlı denemeyi yapamadığını belirt. Tarayıcıdaki ikinci doğrulama da zaman kalmazsa atlanabilir.

Video 3:26 + okuma 4:00 + uygulama 17:34 = 25 dk.

## HTTP metotları ve idempotency

**10.20–11.00 · Öğrenme · G02**

### Kaynaklar
> **Video · Traversy Media · EN**
>
> [HTTP Methods](https://www.youtube.com/watch?v=iYM2zFP3Zn0&t=218s) — 03:38–05:11 · **1:33**. GET, POST, PUT ve DELETE.

> **Yazılı kaynak · EN**
>
> [MDN — HTTP request methods](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Methods) — GET, POST, PUT, PATCH, DELETE, Safe ve Idempotent sütunları. 10 dk okuma.

### Hangi metot ne zaman kullanılır?
| Metot | Amaç | Safe | Idempotent (standart semantik) |
|---|---|---|---|
| GET | Kaynağı okumak | Evet | Evet |
| POST | Yeni kaynak oluşturmak veya işlem başlatmak | Hayır | Hayır |
| PUT | Belirtilen kaynağın temsiliyle değiştirmek | Hayır | Evet |
| PATCH | Kaynağa kısmi değişiklik uygulamak | Hayır | Garanti değil |
| DELETE | Kaynağı kaldırmak | Hayır | Evet |

Safe, istemcinin kaynak durumunda değişiklik istememesi demektir. Idempotent, aynı isteğin tekrarının amaçlanan sunucu etkisini değiştirmemesidir; her yanıtın aynı olması gerekmez. Örneğin ilk DELETE 204, ikinci DELETE 404 olabilir, ancak kaynak yine yoktur. POST için özel idempotency mekanizması tasarlanabilir; bugün kapsam dışıdır.

### G02 — Operasyona doğru HTTP metodunu seç
**Görev tanımı:** Bir e-ticaret uygulamasının iş ihtiyaçları için uygun HTTP metotlarını belirle. `Day06/docs/http-observations.md` dosyasına yeni bir başlık aç ve aşağıdaki her senaryo için method, örnek kaynak URL'si, safe/idempotent durumu ve bir cümle gerekçe yaz.

| Senaryo | Senin belirleyeceğin |
|---|---|
| Bütün ürünleri görüntüleme | Method, URL, gerekçe |
| 101 numaralı ürünü görüntüleme | Method, URL, gerekçe |
| Yeni bir ürün ekleme | Method, URL, gerekçe |
| 101 numaralı ürünün bütün düzenlenebilir alanlarını değiştirme | Method, URL, gerekçe |
| Yalnızca 101 numaralı ürünün fiyatını değiştirme | Method, URL, gerekçe |
| 101 numaralı ürünü kaldırma | Method, URL, gerekçe |

**Kabul kriterleri:** Altı senaryonun tamamı karşılanır. Tam güncelleme ile kısmi güncelleme ayrı değerlendirilir. Bir POST isteğinin tekrar gönderilmesiyle yinelenen kayıt oluşabileceği açıklanır. İki DELETE yanıtı farklı olsa da idempotency bozulmayabilir.

Video 1:33 + okuma 10:00 + konu inceleme 8:27 + görev 20:00 = 40 dk.

## HTTP durum kodları ve JSON

**11.00–12.00 · Öğrenme · G03**

### Kaynaklar
> **Video · Traversy Media · EN**
>
> [HTTP Status Codes](https://www.youtube.com/watch?v=iYM2zFP3Zn0&t=555s) — 09:15–11:36 · **2:21**.

> **Yazılı kaynak · EN**
>
> [MDN — HTTP response status codes](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status) — aşağıdaki kodların açıklamaları; [MDN — A typical HTTP session](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Session) — yanıt bölümü. Okuma bütçesi 12 dk.

| Kod | Bu eğitimde kullanım örneği |
|---|---|
| 200 OK | Başarılı okuma veya gövdeli güncelleme |
| 201 Created | Yeni ürün oluşturuldu; Location yeni kaynağı gösterir |
| 204 No Content | Başarılı silme; yanıt gövdesi yok |
| 400 Bad Request | Geçersiz veri veya biçim |
| 401 Unauthorized | Geçerli kimlik doğrulama bilgisi yok |
| 403 Forbidden | Erişim izni yok |
| 404 Not Found | İstenen kaynak bulunamadı |
| 409 Conflict | İstek mevcut kaynak durumuyla çatışıyor |
| 500 Internal Server Error | Beklenmeyen sunucu hatası |

### Öğretici örnek — Yeni müşteri oluşturma
```http
POST /api/customers HTTP/1.1
Host: shop.example
Content-Type: application/json
Accept: application/json

{"name":"Ayse"}
```
```http
HTTP/1.1 201 Created
Location: /api/customers/42
Content-Type: application/json

{"id":42,"name":"Ayse"}
```
Sunucu kimliği kendisi üretir. Location ile istemci yeni kaynağı bulabilir. `Content-Type` ve `Accept` aynı kavram değildir. Örnekte taşıma başlıkları gösterilmedi.

### G03 — Yanıtları yorumla ve JSON gönder
**Görev tanımı:** API çağrılarının sonucunu okuyarak bir hata raporu oluştur.

1. `Day06/docs` içinde `sample-request.json` oluştur. İki alanı olsun: `name` (string) ve `price` (number). Örneğin Cable ve 150 değerlerini kullan.
2. Terminali bu dosyanın bulunduğu klasörde aç. Aşağıdaki örnekle bir POST isteği gönder:
```powershell
curl.exe -i --max-time 15 -X POST -H "Content-Type: application/json" --data-binary "@sample-request.json" https://httpbin.org/post
```
3. JSON yanıtındaki `json` alanında gönderdiğin veriyi bul. httpbin bir yankı servisidir; ürün kaydetmez. Gerçek bir oluşturma endpoint'i olmadığı için 200 dönmesi normaldir.
4. `http-observations.md` dosyasına aşağıdaki senaryolar için durum kodu ve kısa gerekçe yaz. Gövdenin boş olması gereken senaryoyu işaretle.

| Senaryo | Yanıtı sen belirle |
|---|---|
| Ürün başarıyla oluşturuldu | Kod + varsa Location |
| Fiyat negatif | Kod + gerekçe |
| Kimlik doğrulama yok | Kod + gerekçe |
| Kimliği doğrulandı fakat yetkisi yok | Kod + gerekçe |
| ID bulunamadı | Kod + gerekçe |
| Aynı benzersiz ürün kodu ikinci kez kullanılıyor | Kod + gerekçe |
| Silme başarılı | Kod + body durumu |
| Beklenmeyen sunucu hatası | Kod + gerekçe |

**Kabul kriterleri:** JSON geçerli olmalı, fiyat tırnak içinde olmamalı. Canlı POST yapılabiliyorsa gönderilen alanları yanıttan doğrula. Sekiz senaryoyu tamamla. Özellikle 401/403 ve 201/204 ayrımını gerekçelendir.

> **Uyarı — Dış servis**
>
> POST denemesi ağ hatası nedeniyle yapılamazsa JSON dosyasını sakla ve durum kodu çalışmasına devam et. Kendi API'ni henüz çalıştırmadığın için örnek URL'ler canlı ürün kaydı oluşturmaz.

Video 2:21 + okuma 12:00 + öğretici örnek 10:39 + görev 35:00 = 60 dk.

## REST ve kaynak odaklı tasarım

**13.00–13.35 · Öğrenme · G04**

### Kaynaklar
> **Video · freeCodeCamp / Craig Dennis · EN**
>
> [RESTful API Constraint Scavenger Hunt](https://www.youtube.com/watch?v=WXsD0ZgxjRw&t=1401s) — 23:21–29:06 · **5:45**. REST kısıtları.

> **Yazılı kaynak · EN**
>
> [Microsoft — Web API design best practices](https://learn.microsoft.com/en-us/azure/architecture/best-practices/api-design) — RESTful design, resource URI ve HTTP methods bölümleri. 12 dk.

### Temel yaklaşım
REST bir mimari üsluptur; HTTP ise protokoldür. REST'te kaynaklar adreslerle tanımlanır; standart metotlar kaynak üzerinde ne yapılacağını ifade eder. JSON yaygın bir temsil biçimidir fakat zorunlu değildir.

- Resource: Ürün, müşteri, sipariş gibi tanımlanabilir bir varlık.
- Stateless: Her istek, sunucunun isteği anlaması için gerekli bağlamı taşır. Bu, sunucuda veritabanı veya sipariş durumunun tutulamayacağı anlamına gelmez.
- Uniform interface: İstemcinin tutarlı metot, adres, yanıt ve temsil biçimleri üzerinden iletişim kurmasıdır.
- REST'in başka kısıtları da vardır: cacheability, client-server ayrımı, layered system ve isteğe bağlı code-on-demand. Bugün kaynak tasarımı ve stateless davranışa odaklan.

### G04 — URL tasarımını düzelt
**Görev:** `Day06/docs/http-observations.md` dosyasına aşağıdaki eski adreslerin yerine kaynak odaklı URL ve HTTP metodu öner. Ürün, müşteri ve siparişler için tutarlı çoğul İngilizce isimler kullan.

| Eski adres | İstenen davranış |
|---|---|
| `/getAllProducts` | Ürünleri listele |
| `/createCustomer` | Müşteri oluştur |
| `/updateProductPrice?id=101` | Ürünün yalnızca fiyatını güncelle |
| `/deleteOrder/5` | 5 numaralı siparişi sil (yalnız tasarım alıştırması) |

**Kabul kriterleri:** Dört adresin tamamı method ile birlikte yeniden tasarlanır. URL'lerde işlem fiili yerine kaynak adı kullanılır. Query ile path'in hangi amaçla kullanıldığını açıkla. Bu alıştırma sipariş silme özelliğinin ana projeye eklenmesi anlamına gelmez.

Video 5:45 + okuma 12:00 + kavram inceleme 7:15 + görev 10:00 = 35 dk.

## Ana proje — Products API sözleşmesi

**13.35–14.30 · Uygulama · G05**

> **Kritik — Sonraki çalışma gününün girdisi**
>
> Bu görevin çıktısı bir sonraki gün geliştireceğin ASP.NET Core ProductsController için temel gereksinim dokümanıdır. `Day06/docs/api-contract.md` dosyasını tamamlayıp sakla. Bugün çalışan bir sunucu yazman gerekmiyor.

### Görev tanımı
Mağazanın mevcut ürün kataloğunu bir mobil veya web istemcisine açacağız. İstemcinin ürünleri listelemesi, tek bir ürünü görmesi, yeni ürün eklemesi, mevcut ürünü güncellemesi ve silmesi gerekiyor. İşe başlamadan önce istemci ile sunucunun nasıl anlaşacağını belirleyen API sözleşmesini yaz.

### Başlangıç verileri
| Id | Name | Price (TL) | Category |
|---|---|---|---|
| 101 | Mouse | 250 | Electronics |
| 102 | Keyboard | 500 | Electronics |
| 103 | Notebook | 80 | Office |

### İş kuralları
- Id pozitif, sunucu tarafından üretilen ve benzersiz bir tamsayıdır. Yeni ürün gövdesinde Id gönderilmez.
- Name ve Category boş veya yalnızca boşluk olamaz. Price sıfır veya daha büyük bir sayıdır. Ürün adı benzersiz olmak zorunda değildir.
- Güncellemede istemci tüm düzenlenebilir alanları gönderir; kimlik URL'den alınır ve değişmez. Bulunmayan ürün için yeni ürün yaratılmaz.
- Başarılı silmede yanıt gövdesi bulunmaz. Silinen ürün artık sorgulanamaz. Boş ürün listesi başarılı bir sorgu olup `[]` döndürür.
- Hatalı istekte ürün verisi değişmez. Bugün veritabanı, kimlik doğrulama, stok ve ödeme entegrasyonu tasarlamıyoruz.

### Sözleşmede bulunması gerekenler
`api-contract.md` dosyasında her operasyon için aşağıdaki şablonu doldur. Burada amaç kod yazmadan API davranışını açıklamaktır.
```text
Operasyon adı:
HTTP method:
Path:
Request headers / body (gerekiyorsa):
Başarılı response: durum kodu, header, body
Hatalı response: durum kodu, örnek hata body
İş kuralları:
```

| Operasyon | Sözleşmede açıklanacak davranış |
|---|---|
| Ürün listeleme | Bütün ürünler ve boş liste |
| ID ile ürün arama | 101 ve var olmayan 999 |
| Yeni ürün ekleme | Cable / 150 / Electronics; geçersiz fiyat |
| Ürün güncelleme | 101'in adı, fiyatı, kategorisi; var olmayan ID |
| Ürün silme | Var olan ID, ardından aynı ID'nin yeniden sorgulanması |

**Hata sözleşmesi:** Hatalarda JSON `status`, `title` ve gerektiğinde alan bazlı `errors` bilgilerini içeren bir örnek tasarla. Yarın ASP.NET Core'un ProblemDetails/validation yanıtlarıyla uyumunu kontrol edeceğiz; bugünkü örnekler framework çıktısı olduğunu iddia etmemeli.

### Kabul kriterleri
- Beş operasyonun method ve URL bilgileri eksiksizdir; örnek JSON'lar geçerlidir.
- Geçerli oluşturma yanıtı 201 ve Location içerir. Geçersiz fiyat 400; eksik ID 404; silme 204 ile açıklanır.
- Request JSON ile response JSON arasındaki Id farkı belirtilmiştir. Body gerekmeyen işlemlerde body yoktur.
- Fiyatın ve adın doğrulaması tanımlanmıştır; geçersiz istek listeyi değiştirmez.

**Zaman bütçesi:** 10 dk iş kuralları ve taslak, 35 dk beş operasyonu yazma, 10 dk tutarlılık incelemesi.

> **Yazılı kaynak · EN**
>
> [Microsoft — Web API design best practices](https://learn.microsoft.com/en-us/azure/architecture/best-practices/api-design) — HTTP methods, resource URI, POST ve DELETE örnekleri. Gerektikçe görev süresi içinde başvur.

## Sipariş oluşturma sözleşmesi

**14.30–15.00 · Uygulama · G06**

### Görev tanımı
G05'teki `api-contract.md` dosyasına bir sipariş oluşturma operasyonu ekle. İstemci hangi müşterinin hangi ürünlerden kaç adet istediğini bildirir; sipariş toplamını sunucu ürün fiyatlarına göre hesaplar. Bu yalnızca bir tasarım taslağıdır; sipariş endpoint'i bugün kodlanmaz.

### Başlangıç verileri
Müşteri: Id 1, Ayşe. Ürünler: G05 listesindeki Mouse (250 TL) ve Keyboard (500 TL). İstenen miktarlar sırasıyla 2 ve 1.

### Gereksinimler
- Sipariş oluşturma isteği müşteri kimliği ve en az bir ürün satırı içerir. Her satırda productId ve quantity bulunur. Quantity pozitif olmalıdır.
- İstemci fiyat veya toplam belirlemez. Sunucu katalogdan satış anındaki fiyatı alır. Başarılı yanıt üretilen sipariş kimliğini, satırları ve toplamı içerir.
- Boş satır listesi veya sıfır adet geçersiz veridir. Bilinmeyen müşteri/ürün referansını bu eğitim sözleşmesinde 400 olarak tanımla; nedeni hata gövdesinde açıkla.
- Başarılı istek 201 ve Location başlığı içerir. Ürün ve müşteri kaynakları için hangi adreslerin kullanılacağını birer satırda belirt.

### Kabul kriterleri
| Senaryo | Beklenen davranış |
|---|---|
| Mouse × 2, Keyboard × 1 | 201; toplam 1000 TL; 2 satır |
| Boş ürün listesi | 400; sipariş oluşmaz |
| Adet 0 | 400; sipariş oluşmaz |
| Bilinmeyen ürün veya müşteri | 400; sipariş oluşmaz |

**Teslim:** Method, URL, request JSON, response JSON, Location ve bir hata yanıtı örneği. G05 ürün sözleşmesini bozma. İlk 20 dakika tasarla; son 10 dakikada her alanın neyi ifade ettiğini kontrol et.

> **İsteğe bağlı**
>
> Pagination, filtreleme ve sorting için ürün listesinde nasıl query parametreleri kullanılabileceğini düşünebilirsin. Günün zorunlu çıktısı değildir; sonraki haftalarda genişletilecek.

## Sözleşmeyi kaydet ve Git commit

**15.20–15.30 · Teslim**

- `Day06/docs/api-contract.md` ve `http-observations.md` dosyalarını kontrol et. Örnek JSON dosyası kişisel veya gizli veri içermemeli.
- Ana çalışma repository'sinde `git status` çalıştır. Başka güne ait staged değişiklik varsa commit öncesinde ayır. Mevcut repository yoksa, yalnızca doğru proje kökünde `git init` çalıştır; iç içe repository oluşturma.
- Repository kökünden aşağıdaki komutları kullan. Kendi klasör yapın farklıysa yolu uyarlamalısın.
```powershell
git status
git add -- Day06/docs
git diff --cached
git commit -m "Document HTTP and REST API contracts"
```

> **Yazılı kaynak · EN**
>
> [Pro Git — Recording changes](https://git-scm.com/book/en/v2/Git-Basics-Recording-Changes-to-the-Repository) — Staging ve committing bölümleri.

Günün sonunda çalışır sunucu yerine API sözleşmesi ve HTTP gözlem raporu teslim ediyorsun. Bir sonraki gün ürün API'sini bu sözleşmeye göre uygulayacağız.

## Gün sonu sınavı

**15.30–16.00 · Bağımsız değerlendirme**

15.30–15.40 teori, 15.40–15.55 uygulama, 15.55–16.00 cevaplarını kaydet. Not, video, dokümantasyon ve yapay zekâ kullanmadan çöz. Cevap anahtarı bulunmuyor.

### Teorik bölüm — 50 puan (5 × 10)
1. Bir HTTP isteği ve yanıtının temel bölümleri nelerdir? Header ve body farkını anlat.
2. PUT ile PATCH arasındaki farkı ve idempotency kavramını örnekle açıkla.
3. 401 ile 403 hangi farklı durumlarda kullanılır?
4. Stateless bir API sunucuda sipariş verisi tutabilir mi? Neden?
5. Yeni bir kaynağı oluşturduğunda hangi durum kodu ve hangi header istemcinin o kaynağı bulmasına yardım eder?

### Uygulama — 50 puan
**Görev:** Bir kütüphane API'si için iki operasyon tasarla: yeni kitap oluşturma ve ID ile kitap sorgulama. Kitapta Id, Title ve PageCount alanları bulunur. Id sunucu tarafından üretilir; başlık boş olamaz; sayfa sayısı pozitif olmalıdır.

- Her operasyon için HTTP method, path, gereken request JSON ve başarılı response JSON yaz (20 puan).
- Oluşturma yanıtında uygun durum kodu ve yeni kaynağın adresini belirten header olsun (10 puan).
- Boş başlık ve var olmayan kitap ID'si için uygun durum kodları ve hata JSON örneği ver (15 puan).
- Alanlar ve adresler tutarlı olsun (5 puan).

Cevaplarını `Day06/docs/day06-exam.md` içinde sakla. Bu bağımsız tasarım görevi, bugün öğrendiğin HTTP/REST bilgisini yeni bir probleme aktarabilmeni ölçer. Sunucu kodu istenmez.

**Değerlendirme:** 85–100 güçlü; 70–84 hedefli tekrar; 70 altı temel HTTP/REST konularını pekiştir. Puanı daha sonra cevaplarının değerlendirilmesiyle belirle.

## Kavram sözlüğü

**Başvuru · İsteğe bağlı**

> **İsteğe bağlı**
>
> Bu sayfayı yalnızca ihtiyaç duyduğunda kullan.

| Terim | Açıklama |
|---|---|
| Client / Server | İstek yapan / isteği işleyen taraf |
| HTTP / HTTPS | Web iletişim protokolü / TLS ile korunan HTTP |
| URI / URL | Kaynak tanımlayıcı / kaynağın konumunu da ifade eden adres |
| Endpoint | Bir API'de erişilebilen belirli işlem; method ve adres birlikte düşünülür |
| Header / Body | Mesaj bilgisi / mesajın veri içeriği |
| JSON | Metin tabanlı veri gösterim biçimi |
| CRUD | Create, Read, Update, Delete |
| REST | Kaynak ve standart arayüz odaklı mimari üslup |
| Idempotency | Tekrarlanan aynı isteğin amaçlanan etkisinin değişmemesi |
| Stateless | İstek için gereken bağlamın her istekte taşınması |
| API contract | İstek, yanıt ve iş kurallarının ortak tanımı |
| Content negotiation | İstemci ve sunucunun temsil biçimini seçmesi |

## Sık yapılan hatalar

**Başvuru · İsteğe bağlı**

| Hata | Doğru yaklaşım |
|---|---|
| Her işlem için POST kullanmak | Metotları kaynak davranışına göre seç. |
| 200 ile tüm hataları bildirmek | Başarı ve hata durumlarını uygun HTTP kodlarıyla ayır. |
| 204 ile JSON döndürmek | 204 yanıtında body bulunmaz. |
| 401 ve 403'ü karıştırmak | Kimlik doğrulama bilgisi ile erişim yetkisini ayrı düşün. |
| Idempotent = her seferinde aynı status | Sunucudaki amaçlanan etkiye bak. |
| Stateless = veri saklanmaz | Kaynak durumu kalıcı olabilir; istek bağlamı ayrı konudur. |
| HTTPS varsa erişim denetimi gerekmez | TLS taşıma güvenliği sağlar; yetkilendirme farklı bir sorumluluktur. |
| İstemcinin fiyat ve toplamını güvenilir saymak | İş kurallarını sunucuda doğrula ve hesapla. |
| httpbin'deki POST ile gerçek ürün oluşturulduğunu düşünmek | Yankı servisi yalnızca isteği gösterir. |

> **Yazılı kaynak · EN**
>
> [MDN — HTTP reference](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference) — Method, headers ve status başlıkları.

## LeetCode 1672 — Richest Customer Wealth

**İsteğe bağlı · Algoritma · Easy · C#**

> **İsteğe bağlı**
>
> Bu çalışma 09.00–16.00 programına veya sınav puanına dahil değildir.

> **Problem · EN**
>
> [LeetCode — Richest Customer Wealth](https://leetcode.com/problems/richest-customer-wealth/). C# dilini seç.

Bir müşterinin serveti, tüm hesaplarındaki paraların toplamıdır. Her satırı bir müşterinin hesaplarını temsil eden iki boyutlu veri ile en yüksek müşteri toplamını bul.

| Girdi | Beklenen |
|---|---|
| `[[1,2,3],[3,2,1]]` | 6 |
| `[[1,5],[7,3],[3,5]]` | 10 |

**Neden bu problem?** Bugünkü sipariş toplamı tasarımıyla benzer biçimde birden fazla veri grubunu toplaman ve en büyük sonucu bulman gerekiyor. C# koleksiyonları, iç içe döngüler ve toplam hesaplama becerini geliştirir. Hazır çözüm yok.
