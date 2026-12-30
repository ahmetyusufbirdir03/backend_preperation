# Backend Gelişim Programı — Ana Müfredat

Sürüm: 1.1 | Son güncelleme: 2026-12-30

Bu belge 13 haftalık güncel rota ve onaylı konu yönelimi için Markdown yönetim dizinidir; ayrıntılı görev metni değildir. Ayrıntılı müfredatlar ve günlük rehberler ayrıca düzenlenir. Kaynak: Kurallar ve Çalışma Standartları §5, ilk iki hafta PDF ve 3–4. hafta HTML.

- 13 hafta × 5 iş günü = 65 planlı gün; planlı başlangıç 30 Kasım 2026. 30 Aralık 2026 kullanıcı onayıyla 12 haftalık eski rota genişletildi; 13 hafta kesin bitiş sınırı değildir. Öğrenme ihtiyacına göre kullanıcı onayıyla tekrar genişletilebilir.
- Güncel saatler: Pazartesi–Perşembe 5 sa 20 dk; cuma 4 sa 20 dk; hafta 25 sa 40 dk. Takvim, gerçekten tamamlanmışlık kanıtı değildir.

## Genel rota

| Hafta | Günler | Onaylı ana konu | Beklenen yeterlilik (hedef, gerçekleştiği iddiası değil) | Ön koşul |
|---|---|---|---|---|
| 1 | 1–5 | C# temelleri, Collections, LINQ, Exception Handling, OOP, SOLID, Clean Code, Git, xUnit, Async/Await | Koleksiyonlarla, sınıflarla ve testlerle küçük uygulama geliştirme | Temel programlama |
| 2 | 6–10 | HTTP, REST, ASP.NET Core Web API, CRUD, DTO, Validation, DI, Configuration, Middleware, Filters, Logging, hata yönetimi | Controller tabanlı API kurma ve HTTP davranışını açıklama | C# ve OOP |
| 3 | 11–15 | SQL, PostgreSQL, ilişkisel tasarım, sorgular, JOIN, normalization, index, transaction | İlişkisel şema kurma ve bağımsız SQL yazma | Önceki temel beceriler |
| 4 | 16–20 | EF Core, DbContext, migration, ilişkiler, async CRUD, LINQ, tracking, pagination, transaction, concurrency | PostgreSQL üzerinde kalıcı ve tutarlı API geliştirme | SQL, Shop API |
| 5 | 21–25 | Authentication, Authorization, Identity, JWT, API Security | Kimlik doğrulama ve yetkilendirme akışlarını öğrenme | HTTP, API, EF Core |
| 6 | 26–30 | Layered/Onion/Clean Architecture, katmanlar ve bağımlılıklar, Repository, Unit of Work, Service Layer, DTO ve mapping | Shop API'yi aşamalı olarak katmanlara ayırma, mevcut davranışı koruma | OOP, SOLID, çalışan ve güvenli Shop API |
| 7 | 31–35 | FluentValidation, Result Pattern, Response Wrapper, Global Exception Handling, ProblemDetails, DDD/CQRS ve Design Patterns temelleri | İş kurallarını ve uygulama akışlarını bilinçli tasarlama; uygun desenleri uygulama | 6. hafta mimari temelleri |
| 8 | 36–40 | Unit ve Integration Testing, test stratejileri, TDD, test veritabanı | Bağımsız ve anlamlı testler tasarlama | Uygulama ve temel xUnit |
| 9 | 41–45 | Redis, caching, ölçüm, sorgu performansı, concurrency | Ölçüme dayalı performans ve cache kararları | SQL, EF Core, test |
| 10 | 46–50 | Linux, networking, Docker, Docker Compose | Yerel servisleri ve bağımlılıkları çalıştırma | Çalışan backend |
| 11 | 51–55 | CI/CD, deployment, logging, monitoring, observability | Dağıtım ve işletim temelleri | Git, Docker, networking |
| 12 | 56–60 | Background Services, RabbitMQ, servis iletişimi, mikroservis temelleri | Servisler arası iletişim ve arka plan işleri | API, deployment |
| 13 | 61–65 | System Design, bitirme projesi, bağımsız yeterlilik değerlendirmesi, teknik mülakat | Öğrenilenleri tasarlama, uygulama, açıklama | Önceki haftaların yeterlilikleri |

1–25. günlerin mevcut onaylı rehberleri ve görev kapsamları değişmemiştir. 6–7. haftaların genişletilmesi onaylanmıştır; aşağıdaki günlük konu dağılımı rehber hazırlamanın temelidir, ayrıntılı görevler, kesin araç seçimleri ve kabul kriterleri daha sonra hazırlanır. 8–13. haftaların önceki ana konuları yalnız numara bakımından bir hafta kaydırılmıştır; günlük ayrıntılar henüz onaylı değildir. Hedefler tamamlanmışlık iddiası değildir.

## Ayrıntılı gün sırası (1–20)

| Gün | Konu |
|---|---|
| 1 | C# temelleri |
| 2 | Koleksiyonlar, LINQ, hata yönetimi |
| 3 | OOP |
| 4 | SOLID ve Clean Code |
| 5 | C# / OOP haftalık pekiştirme |
| 6 | HTTP ve REST API tasarımı |
| 7 | ASP.NET Core Web API, CRUD/DTO/validation |
| 8 | Dependency Injection, service/store |
| 9 | Middleware, logging, hata yönetimi, async I/O |
| 10 | Filters, bütünleştirme ve değerlendirme (güncel cuma kuralları geçerli) |
| 11 | PostgreSQL, DDL/DML, tipler, constraints |
| 12 | SELECT, filtreleme, sıralama, aggregate, raporlama |
| 13 | Relationships, JOIN, subquery, CTE |
| 14 | Normalization, index, sorgu analizi, transaction, ACID |
| 15 | Cuma projesi: Order & Inventory Database |
| 16 | ORM, EF Core, DbContext, PostgreSQL bağlantısı, migration |
| 17 | Relationships, Fluent API, async CRUD; bellek içi store yerine EF Core |
| 18 | EF Core LINQ sorguları, tracking, loading, projection, filtreleme, pagination |
| 19 | Transaction, concurrency, CancellationToken, stok işlemleri |
| 20 | Cuma projesi: Order Management REST API |

## 6–7. hafta: Gün 26–35 konu dağılımı

30 Aralık 2026 tarihli kullanıcı onayı: önceki 6. haftanın mimari ve tasarım kapsamı iki haftaya genişletilir (toplam 51 saat 20 dakika). Cuma günlerinde yeni ders, video veya ayrı teorik sınav yoktur. Aşağıdaki plan ayrıntılı günlük rehberin yerini almaz.

| Gün | Hafta | Ana konu | Alt konular / uygulama hedefi |
|---|---|---|---|
| 26 | 6 | Yazılım mimarisi | Layered, Onion, Clean Architecture, Separation of Concerns, Coupling, Cohesion, Dependency Inversion ve Dependency Rule; mevcut Shop bağımlılıklarını inceleme ve hedef tasarım |
| 27 | 6 | Katmanların oluşturulması | Domain, Application, Infrastructure, API, Contracts sorumlulukları ve Project References; mevcut Shop'u adım adım ayırma |
| 28 | 6 | Data Access Patterns | Repository, Generic Repository, Unit of Work; DbContext/DbSet'in zaten karşıladığı sorumluluklar, transaction sınırı, hangi soyutlamanın gerekli olduğu |
| 29 | 6 | Application Architecture | Service Layer, DI, DTO organizasyonu, Manual Mapping ve AutoMapper karşılaştırması; mevcut kullanım senaryolarını taşıma |
| 30 | 6 | Cuma projesi | Shop Clean Architecture refactor'ını tamamlama, bağımlılık yönü, çalışan sözleşmeler ve güvenlik/veri bütünlüğü regresyonları, test ve dokümantasyon |
| 31 | 7 | Advanced Validation | FluentValidation, custom/cross-property validators, request validation ile iş kuralı doğrulamasının ayrımı |
| 32 | 7 | Result & Error Management | Generic Result, Response Wrapper, Global Exception Handling, ProblemDetails, Domain Exceptions; StockAccount ResponseDto deneyiminden doğru HTTP sözleşmesiyle yararlanma |
| 33 | 7 | DDD temelleri | Entity, Value Object, Aggregate, Aggregate Root, Rich ve Anemic Domain Model; Shop stok/sipariş iş kurallarını modelleme |
| 34 | 7 | CQRS & Design Patterns | Command, Query, Handler, Mediator, MediatR (ihtiyaca bağlı), Specification, Strategy, Factory; temel kavram, seçme gerekçesi ve uygun Shop senaryoları |
| 35 | 7 | Cuma projesi | Uygun desenleri Shop'a entegre etme, iş kuralları, HTTP cevapları, transaction/concurrency, güvenlik ve regresyon testleri; teknik kararları belgeleme |

### Kapsam ve öncelikler

- 6. hafta öncelikle çalışan Shop'u sürdürülebilir, test edilebilir katmanlara ayırır. Hedef proje sorumlulukları: API (HTTP, composition root, middleware, auth), Application (use case/service, arayüzler), Domain (iş kuralları, entity/value object), Infrastructure (EF Core, PostgreSQL, Identity ve arayüz uygulamaları), Contracts (dış API DTO'ları), Tests. Kesin proje/klasör bağımlılıkları tasarım çalışmasında belirlenir; Domain dış katmanlara bağımlı olmaz.
- 7. hafta öncelikle FluentValidation, Result/Response tasarımı, merkezi hata yönetimi, iş kurallarının modellemesi ve CQRS temellerini kapsar. AutoMapper, Specification, Value Object, Factory ve Strategy ihtiyaca uygun örneklerle; MediatR uygulaması ihtiyaca bağlı ele alınır. Tüm desenlerin Shop'a entegre edilmesi zorunlu değildir.
- Generic Repository veya ek Unit of Work her durumda zorunlu değildir. FluentValidation, AutoMapper veya MediatR için kesin paket/sürüm/entegrasyon yöntemi bu aşamada belirlenmemiştir. CQRS ayrı veritabanı veya mikroservis zorunluluğu anlamına gelmez.
- Application sonucu HTTP'den bağımsız tasarlanabilir; API doğru HTTP durumunu, 201 + Location ve gövdesiz 204 davranışını korumalıdır. Beklenmeyen hatalar güvenli biçimde yönetilir. Response sözleşmesi değişikliği planlı, belgeli ve testli olmalıdır; önceki CRUD/Identity/JWT/authorization/ownership, atomic stock update ve concurrency davranışları korunmalıdır.
- Rehberler bağımsız çözümü öğrenciye bırakmalı; zorunlu uygulama ve bonusları ayırmalı, öğrenilmeyen ileri konuları zorunlu kılmamalıdır. Gereksiz denemeler yerine amaca bağlı uygulama ve anlamlı kabul/regresyon testlerine odaklan.

## Proje sürekliliği

- 1. hafta: konsol sipariş uygulaması ve C# / OOP pekiştirmesi.
- 2. hafta: Shop API, controller, DTO, validation, DI ve hata davranışı.
- 3. hafta: ayrı SQL laboratuvarında sipariş/stok şeması.
- 4. hafta: migration ile ayrı EF DB, ilişkiler, kalıcı ürün CRUD ve sipariş API projesi.
- 5. hafta: mevcut Shop üzerinde kimlik, yetkilendirme ve API güvenliği; mevcut gün 21–25 rehberleri aynen geçerli.
- 6–7. hafta: mevcut Shop'u aşamalı katmanlandırma ve uygun uygulama/desen iyileştirmeleri; önceki işlev, güvenlik ve veri bütünlüğünü koru.
- Sonraki haftalar: mevcut projeye devam veya onaylı bağımsız problem; cuma yeni teori yok.

## Kaynak envanteri (27 Aralık 2026 tarihli proje kaynakları)

- `Backend_Gelisim_Programi_Kurallar_ve_Calisma_Standartlari.md`: ana kurallar ve güncel 13 haftalık rota.
- `Backend_Gelisim_Programi_Ilk_2_Hafta.pdf`: 1–10. günler; eski saat/format hükümleri geçerli değil.
- `Backend_Gelisim_Programi_Hafta_03_04.html`: 11–20. günlerin ayrıntılı müfredatı. Standartlarda adı geçen MD eş dosyası mevcut proje kaynaklarında görülmedi; HTML esas alınabilir.
- `Backend_Gun_07_Calisma_Rehberi.md` ve `.html`: içerik/tasarım örneği ve Shop API görevleri.
- `Backend_Gun_16_Calisma_Rehberi.md` – `Backend_Gun_20_Calisma_Rehberi.md`: güncel ayrıntılı görevler. Bunların HTML eşleri bu kaynak listesinde yok; kullanıcıda ayrıca bulunabilir.

Bir rehberin kaynaklarda olmaması öğrencinin o günü tamamlamadığı veya dosyanın hiç bulunmadığı anlamına gelmez. Gerektiğinde güncel dosyayı iste; kaynakta bulunmayan ayrıntılı şartları uydurma.
