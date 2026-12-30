# Backend Gelişim Programı — Teknik Kararlar

Sürüm: 1.1 | Son güncelleme: 2026-12-30

Bu kayıt gelecekteki eğitimi etkileyen teknik seçimleri içerir. Bir göreve özgü gereksinim, evrensel mimari kuralı değildir. Öneri ile onaylı kararı karıştırma.

## Onaylı program tercihleri

Kaynak: Kurallar ve Çalışma Standartları §5 ve §5.2; 3–4. hafta onaylı müfredat.

| ID | Karar | Gerekçe | Kapsam |
|---|---|---|---|
| TK-001 | C#, .NET 10 LTS, controller tabanlı ASP.NET Core Web API | Tutarlı dil/framework öğrenimi | Program |
| TK-002 | PostgreSQL ve EF Core; SQL'den ORM'ye geçiş | SQL temellerini ve kalıcılığı ayrı öğrenmek | Program |
| TK-003 | Visual Studio, Windows/PowerShell, Git/GitHub | Kullanıcının çalışma ortamı ve sürüm kontrolü | Program |
| TK-004 | xUnit; test, debugging ve okunabilirlik boyunca devam | Gerçek kod davranışını doğrulamak | Program |
| TK-005 | Shop API devamlılığı ve uygun bağımsız projeler | Öğrenilen bilgiyi hem sürdürmek hem yeni problemlere taşımak | Program |
| TK-006 | SQL laboratuvarı ve EF migration DB ayrı; EF test DB ayrıca izole | Şema/migration ve testlerin geliştirme verisini bozmaması | 3–4. hafta |
| TK-007 | Entity yerine API request/response DTO kullanımı, controller ve service sorumluluk ayrımı | Sözleşme ve iç modelin ayrılması | Shop API |
| TK-008 | EF DbContext scoped; async veri erişimi ve CancellationToken aktarımı | İstek kapsamı ve I/O kontrolü | Shop API 17–20. gün |
| TK-009 | Katalog ve sipariş verisi sunucuda yönetilir; UnitPrice satış anında saklanır | Fiyat değişse de geçmiş sipariş tutarı korunur | 17–20. gün |
| TK-010 | Gerçek PostgreSQL ile FK/transaction/concurrency testi; EF InMemory bunların kanıtı değil | Gerçek sağlayıcı davranışını sınamak | 19–20. gün |
| TK-011 | Güvenli hata eşlemesi (bilinen çatışmalar 409, beklenmeyen hata güvenli 500) | HTTP sözleşmesi ve veri güvenliği | Shop API |
| TK-012 | Önceki çalışan sözleşmeleri refactoring sırasında koru; öğrenilmemiş mimariyi zorunlu kılma | Kapsam kontrolü | Program |
| TK-013 | 13 hafta / 65 planlı iş günü; 1–25. günleri değiştirme, 6–7. haftayı mimari/desenlere ayır, eski 7–12. haftaları 8–13. haftaya kaydır; gerektiğinde kullanıcı onayıyla tekrar genişlet | Yeterlilik ve derin öğrenme, sabit bitiş tarihinden öncelikli | Program, 30.12.2026 |
| TK-014 | 6. haftada Shop'u Clean Architecture yönünde aşamalı refactor et; Layered/Onion/Clean karşılaştırması, Domain/Application/Infrastructure/API/Contracts, Repository/UoW, DI, DTO ve mapping konularını öğren | Sorumluluk ve bağımlılık ayrımı; mevcut API, veri ve yetkilendirme davranışlarının korunması | Gün 26–30, 30.12.2026 |
| TK-015 | 7. haftada FluentValidation, Generic Result, Response Wrapper, Global Exception Handling, ProblemDetails, Domain Exceptions, DDD/CQRS ve uygun tasarım desenlerini öğren; StockAccount ResponseDto deneyimini referans al | Tekrarlanan kodu azaltmak, iş kurallarını doğru modellemek ve API sözleşmesini güvenli tutmak | Gün 31–35, 30.12.2026 |
| TK-016 | Desenleri gereksinime göre seç; Generic Repository/ek Unit of Work, AutoMapper, Specification, Strategy, Factory ve MediatR gibi yapıların tamamı zorunlu uygulama değildir | EF Core'un mevcut özelliklerini değerlendirmek, overengineering'den kaçınmak | 6–7. hafta ve sonraki refactor, 30.12.2026 |
| TK-017 | Result/Response tasarımında Application sonucu ve HTTP eşlemesini ayırmayı öğret; gerçek HTTP status code, 201 + Location, gövdesiz 204; beklenen iş hatalarını ve beklenmeyen güvenli 500 davranışını ayır | Body içindeki durum kodunun gerçek HTTP kodunun yerine geçmesini ve gizli hata ayrıntılarının sızmasını önlemek | 7. hafta, 30.12.2026 |

TK-013–017 kaynak/onay: 30 Aralık 2026 tarihli kullanıcı sohbetinde mimari/ileri desen kapsamı ve 13 haftaya genişleme onayı, ardından yönetim belgelerinin güncellenmesine izin. Bu kayıtlar gelecek eğitim planıdır; uygulamanın tamamlandığı, kesin kütüphane seçildiği veya her desenin zorunlu olduğu anlamına gelmez. Günlük konu dağılımı Ana_Mufredat.md'de; kesin proje bağımlılıkları, paket sürümleri, response şeması ve kabul kriterleri ilgili günlerde belirlenir.

## Göreve özgü onaylı gereksinimler

| ID | Karar | Kaynak |
|---|---|---|
| GK-018-01 | GET /api/products üzerinde isteğe bağlı category, minPrice, maxPrice, page, pageSize; aynı ProductResponse dizisi; boş sonuç 200 + [] | 18. gün G04/G05 |
| GK-018-02 | DB tarafında filtre ve sıralama; fiyat ve ID ile kararlı sıra; page/pageSize birlikte pozitif, pageSize en fazla 100, offset taşma kontrolü | 18. gün G04/G05 |
| GK-018-03 | Parametre yoksa eski liste sözleşmesi korunur; bu eğitim örneğinde zorunlu varsayılan pagination yok | 18. gün |
| GK-019-01 | Guid uygulama yönetimli concurrency token, ayrı context deneyi, atomik stok yazma, bilinen çatışmada 409 | 19. gün G02/G04/G05 |
| GK-020-01 | Sipariş POST/GET; istemci fiyat/toplam belirlemez; pozitif adet, geçerli referans, tekrarlanan productId geçersiz; yetersiz stokta 409; kısmi kayıt yok | 20. gün |
| GK-020-02 | Sipariş geçmişini koru, ilişkili ürün silme güvenli 409; başarı 201 + Location ve GET detayı | 20. gün |

## Öğrencinin seçtiği / paylaştığı uygulamalar

Bunlar gerçek sohbet örnekleridir; tüm proje için yeni norm veya doğrulanmış çalışma sonucu değildir.

- 18. gün: filtreleri [FromQuery] ProductFilterRequestDto ile karşılama; ayrı parametre yaklaşımı da geçerlidir.
- DTO üzerinde Data Annotations ve IValidatableObject ile çapraz doğrulama. Kullanıcı long ile offset kontrolünü eklediğini bildirdi; final DTO ayrıca görülmeli.
- 18. gün son service örneği: dinamik IQueryable, Where, OrderBy/ThenBy, Skip/Take, projection ve ToListAsync(ct), AsNoTracking. Scalar projection zaten entity tracking yapmadığından AsNoTracking burada zorunlu değildir.
- Kategori isimlendirme politikası 17. günde belirlenmelidir; final trim/büyük-küçük harf kararının gerçek uygulaması doğrulanmadı. ASCII regex veya 10.000 üst fiyat sınırı program genelinde onaylı kural sayılmaz.

## Henüz onaylı zorunlu karar olmayan öneriler

- Üretim API'sinde maksimum/varsayılan pagination, metadata/sarmalayıcı, uygun index, keyset pagination: ihtiyaç ve ölçüme göre.
- 6–7. haftada öğrenilecek Clean Architecture, Repository/Specification Pattern ve DDD/CQRS kapsamı onaylandı (TK-014–016); kesin proje bağımlılıkları, hangi desenlerin gerçekten uygulanacağı ve araç/paket seçimi henüz zorunlu karar değil. Mevcut gün 1–25'e geriye dönük eklenmez.
- 19–20. gün test gereksiniminin netleştirilmesi: gerçek sipariş concurrency çatışması ve rollback kanıtı. Önceki inceleme önerisi, henüz müfredat değişikliği değil.
- Identity/JWT ayrıntıları, Redis, Docker, CI/CD, RabbitMQ ve observability araçlarının uygulama kararları ilgili haftalarda belirlenir.

## Yeni karar kaydı şablonu

| Alan | İçerik |
|---|---|
| ID | TK-### (tekrar etmesin) |
| Tarih / durum | Öneri / Onaylı / Yerine yeni karar geldi |
| Karar | Somut seçim |
| Gerekçe | Neden, alternatifler ve ödünler |
| Kapsam | Program / hafta / görev / proje |
| Kanıt/onay | Kaynak belge, kullanıcı onayı veya ilgili çalışma |
| Etki | Etkilenen rehberler, kod veya değerlendirmeler |

Günlük mikro tercihleri burada biriktirme; yeni kayıt mevcut kuralı değiştiriyorsa kullanıcı onayı olmadan yürürlüğe alma.
