# Backend Gelişim Programı — Güncel Eğitim Durumu

Sürüm: 1.0 | Son güncelleme: 2026-12-27
Kapsam: Son bilinen sohbet ve proje kaynaklarına dayalı devir kaydı. Tam repo, canlı DB, sınav ve test sonuçları incelenmedi.

## Hızlı durum

- Son bilinen çalışma: 4. hafta, 18. gün — LINQ sorguları ve performans.
- Son incelenen görev: G05, ürün sıralama ve pagination.
- Ana uygulama: Shop API (.NET / ASP.NET Core / EF Core / PostgreSQL).
- Sonraki adım: Önce 18. gün sonuçlarının durumunu doğrula; tamamlandıysa 19. gün transaction ve concurrency çalışmasına geç. 19–20. günlerin tamamlandığını veya başlanmadığını varsayma.
- Yerel repo kullanıcı bağlamı: `D:\Dev\custom_projects\backend_preperation`, IDE Visual Studio. Bu kayıt canlı erişim veya branch doğrulaması değildir.

## Durum etiketleri

- **Kod incelendi:** Paylaşılan kod parçası statik olarak değerlendirilmiştir; derleme/çalışma garantisi yok.
- **Kullanıcı bildirdi:** Öğrenci sonucu veya değişikliği ifade etmiştir; bağımsız test kanıtı olmayabilir.
- **Kanıtla doğrulandı:** İlgili kod/test/çıktı gerçekten incelenmiş ve kriterler sağlanmıştır.
- **Doğrulanmadı:** Sonuç paylaşılmamış veya yeterli kanıt yok. Eksik ya da başarısız anlamına gelmez.
- **Planlı:** Rehberde bulunan görev, çalışma durumunu belirtmez.

## Eğitim geçmişi

| Dönem | Bilinen çalışma | Durum |
|---|---|---|
| 1. hafta | Konsol kataloğu, koleksiyonlar, OOP sipariş modeli, ödeme simülasyonu ve xUnit örnekleri | Önceki sohbetlerde kod ve test çalışmaları paylaşıldı; haftalık puan doğrulanmadı |
| 2. hafta | HTTP ve REST, Shop API, ürün CRUD, DTO/validation, DI ve middleware | Çalışmalar konuşuldu; tüm kabul kriterleri doğrulanmadı |
| 3. hafta | SQL/PostgreSQL, ilişkisel model, JOIN, transaction | Müfredat ve sonraki EF Core çalışmaları mevcut; bütün SQL görevlerinin sonuçları doğrulanmadı |
| 4. hafta / 16–17 | DbContext, migration, entity ilişkileri, async CRUD | 18. gün mevcut ProductEntity/Category bağlamını kullandı; önceki tüm test/migration sonuçları doğrulanmadı |
| 4. hafta / 18 | G04/G05 için ürün filtreleme, fiyat/ID sıralama ve offset pagination | G04 kullanıcı tarafından bitirildiği bildirildi; G05 son service kodu statik incelemede olumlu, çalışma zamanı kanıtı yok |
| 4. hafta / 19–20 | Transaction, concurrency ve sipariş projesi | Rehberler mevcut; gerçek tamamlanma durumu doğrulanmadı |

## 18. gün ayrıntısı

| Görev | Son bilinen durum |
|---|---|
| G01 | IQueryable/IEnumerable ve tracking farkı konuşuldu; SQL ve tracker deney çıktıları doğrulanmadı |
| G02 | Include, projection ve loading amaçları konuşuldu; uygulama sonucu doğrulanmadı |
| G03 | N+1 ve erken materialization görevi planlı; deney raporu doğrulanmadı |
| G04 | Kullanıcı son düzeltmeleri yaptığını ve görevi bitirdiğini bildirdi, service kodu incelendi |
| G05 | Kullanıcı son GetAllAsync metodunu paylaştı, statik olarak sorgu sırası ve temel uygulama doğru bulundu |
| Git/teslim, sınav | Commit, docs/day18-results.md, sınav ve test sonuçları doğrulanmadı |

### Paylaşılan son GetAllAsync uygulaması (özet)

`Task<IReadOnlyList<ProductResponseDto>> GetAllAsync(ProductFilterRequestDto? filterDto, CancellationToken ct)`

- `_context.Products.AsNoTracking()` üzerinden `IQueryable<ProductEntity>`.
- Dolu Category/MinPrice/MaxPrice filtrelerine ayrı Where koşulları; Category.Name üzerinden karşılaştırma.
- Her zaman OrderBy(Price), ThenBy(Id); her iki sayfalama alanı varsa Skip((Page - 1) * PageSize).Take(PageSize).
- Select ile Id/Name/Price/Category.Name projection, ardından ToListAsync(ct).
- Controller [FromQuery] DTO ve CancellationToken kullanıyor.
- Kullanıcı pagination overflow doğrulamasını request validation'a eklediğini bildirdi. Son DTO'nun bütün kodu görülmedi. IValidatableObject, min/max ilişkisi, page/pageSize birlikte gönderilmesi, PageSize üst sınırı, boş kategori davranışı ve doğru kategori politikası final testlerde kontrol edilmeli.

### Öğrenme ve destek notları

Öğrenci IQueryable ile IEnumerable farkını senkron/asenkron ayrımıyla karıştırmıştı; sonra SQL tarafında Where/OrderBy/Skip/Take/Select oluşturmayı uyguladı. FromQuery/FromBody, nullable filtreler, IValidatableObject, pagination offset ve long ile overflow kontrolü üzerinde çalıştı. LINQ işlem sırasının nedenini sorarak teknik tasarım mantığını öğrenmek istedi. Bunlar konuşulmuş ve kısmen kodda uygulanmış konulardır; bağımsız sınav yeterliliği kanıtlanmış değildir.

Öğrenci gerekçeleri, alternatifleri ve sektör kullanımını açıklayan, kendi kodunu yazmasına alan bırakan mentorluğu tercih ediyor.

### Bekleyen doğrulamalar

- G01–G03 deneyleri, SQL logları ve G05 sorgusunun ToQueryString çıktısı.
- Filtreler, boş sonuç (200 + []), hatalı input (400), page/pageSize eşleşmesi, büyük offset, kararlı sıralama ve sayfa çakışmaması; CRUD regresyonları.
- G04/G05 DTO'nun son sürümü: mevcut ürün kuralları ile uyum ve görevde olmayan üst fiyat sınırlarının bulunup bulunmadığı.
- docs/day18-results.md, requests.http, build, test ve commit.
- 18. gün teorik/uygulamalı sınavı; puan yok.
- Kullanıcıdan yeni ilerleme varsa bu kaydı güncelle; takvimden tamamlanma çıkarma.

## Rehber incelemesinde kaydedilen riskler (kural değişikliği değil)

19. gün G05 zamanı sıkı; otomatik rollback **veya** concurrency testi ifadesi ile 20. günün mevcut concurrency testini tekrar çalıştırma beklentisi arasında tutarsızlık var. 20. gün 260 dakikada kapsam yoğun; stok yetersizliği testi tek başına yazma sonrası rollback ispatı olmayabilir. Doğrudan sipariş concurrency çatışması testi ve token aktarımı önerildi. Bunlar önceki incelemede öneri olarak bildirildi; rehberler değiştirilmedi, ek zorunlu görev onaylanmadı.

## Güncelleme kaydı

| Tarih | Değişiklik | Kaynak |
|---|---|---|
| 2026-12-27 | İlk devir kaydı oluşturuldu | Mevcut rehberler, 18. gün sohbetinde paylaşılan kod ve kullanıcı beyanları |

Yeni kayıtlar: tarih, gün/görev, durum, kanıt, eksikler ve sonraki adım. Eski durumları sessizce başarıya dönüştürme; gerçek sonuçları haftalık rapora taşı.
