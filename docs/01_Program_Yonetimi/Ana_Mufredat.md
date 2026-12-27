# Backend Gelişim Programı — Ana Müfredat

Sürüm: 1.0 | Son güncelleme: 2026-12-27

Bu belge mevcut 12 haftalık rota için Markdown yönetim dizinidir; yeni haftalık ders programı veya yeni zorunlu kapsam değildir. Ayrıntılı müfredatlar ve günlük rehberler ayrıca düzenlenir. Kaynak: Kurallar ve Çalışma Standartları §5, ilk iki hafta PDF ve 3–4. hafta HTML.

- 12 hafta × 5 iş günü = 60 planlı gün; planlı başlangıç 30 Kasım 2026.
- Güncel saatler: Pazartesi–Perşembe 5 sa 20 dk; cuma 4 sa 20 dk; hafta 25 sa 40 dk. Takvim, gerçekten tamamlanmışlık kanıtı değildir.

## Genel rota

| Hafta | Günler | Onaylı ana konu | Beklenen yeterlilik (hedef, gerçekleştiği iddiası değil) | Ön koşul |
|---|---|---|---|---|
| 1 | 1–5 | C# temelleri, Collections, LINQ, Exception Handling, OOP, SOLID, Clean Code, Git, xUnit, Async/Await | Koleksiyonlarla, sınıflarla ve testlerle küçük uygulama geliştirme | Temel programlama |
| 2 | 6–10 | HTTP, REST, ASP.NET Core Web API, CRUD, DTO, Validation, DI, Configuration, Middleware, Filters, Logging, hata yönetimi | Controller tabanlı API kurma ve HTTP davranışını açıklama | C# ve OOP |
| 3 | 11–15 | SQL, PostgreSQL, ilişkisel tasarım, sorgular, JOIN, normalization, index, transaction | İlişkisel şema kurma ve bağımsız SQL yazma | Önceki temel beceriler |
| 4 | 16–20 | EF Core, DbContext, migration, ilişkiler, async CRUD, LINQ, tracking, pagination, transaction, concurrency | PostgreSQL üzerinde kalıcı ve tutarlı API geliştirme | SQL, Shop API |
| 5 | 21–25 | Authentication, Authorization, Identity, JWT, API Security | Kimlik doğrulama ve yetkilendirme akışlarını öğrenme | HTTP, API, EF Core |
| 6 | 26–30 | Katmanlı mimari, Clean Architecture, Design Patterns, DDD/CQRS temelleri | Sorumluluk ve bağımlılıkları bilinçli ayırma | OOP, SOLID, çalışan API |
| 7 | 31–35 | Unit ve Integration Testing, test stratejileri, TDD, test veritabanı | Bağımsız ve anlamlı testler tasarlama | Uygulama ve temel xUnit |
| 8 | 36–40 | Redis, caching, ölçüm, sorgu performansı, concurrency | Ölçüme dayalı performans ve cache kararları | SQL, EF Core, test |
| 9 | 41–45 | Linux, networking, Docker, Docker Compose | Yerel servisleri ve bağımlılıkları çalıştırma | Çalışan backend |
| 10 | 46–50 | CI/CD, deployment, logging, monitoring, observability | Dağıtım ve işletim temelleri | Git, Docker, networking |
| 11 | 51–55 | Background Services, RabbitMQ, servis iletişimi, mikroservis temelleri | Servisler arası iletişim ve arka plan işleri | API, deployment |
| 12 | 56–60 | System Design, bitirme projesi, bağımsız yeterlilik değerlendirmesi, teknik mülakat | Öğrenilenleri tasarlama, uygulama, açıklama | Önceki haftaların yeterlilikleri |

5–12. haftaların ana konuları mevcut yol haritasındadır. Bu haftalara ilişkin günlük dağılım, ayrıntılı alt konular, kesin araç seçimi, cuma proje kapsamı ve kabul kriterleri henüz bu belgede onaylanmış değildir. Yukarıdaki hedef/ön koşul sütunları konu sırasını açıklayan özetlerdir.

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

## Proje sürekliliği

- 1. hafta: konsol sipariş uygulaması ve C# / OOP pekiştirmesi.
- 2. hafta: Shop API, controller, DTO, validation, DI ve hata davranışı.
- 3. hafta: ayrı SQL laboratuvarında sipariş/stok şeması.
- 4. hafta: migration ile ayrı EF DB, ilişkiler, kalıcı ürün CRUD ve sipariş API projesi.
- Sonraki haftalar: mevcut projeye devam veya onaylı bağımsız problem; cuma yeni teori yok.

## Kaynak envanteri (27 Aralık 2026 tarihli proje kaynakları)

- `Backend_Gelisim_Programi_Kurallar_ve_Calisma_Standartlari.md`: ana kurallar ve 12 haftalık rota.
- `Backend_Gelisim_Programi_Ilk_2_Hafta.pdf`: 1–10. günler; eski saat/format hükümleri geçerli değil.
- `Backend_Gelisim_Programi_Hafta_03_04.html`: 11–20. günlerin ayrıntılı müfredatı. Standartlarda adı geçen MD eş dosyası mevcut proje kaynaklarında görülmedi; HTML esas alınabilir.
- `Backend_Gun_07_Calisma_Rehberi.md` ve `.html`: içerik/tasarım örneği ve Shop API görevleri.
- `Backend_Gun_16_Calisma_Rehberi.md` – `Backend_Gun_20_Calisma_Rehberi.md`: güncel ayrıntılı görevler. Bunların HTML eşleri bu kaynak listesinde yok; kullanıcıda ayrıca bulunabilir.

Bir rehberin kaynaklarda olmaması öğrencinin o günü tamamlamadığı veya dosyanın hiç bulunmadığı anlamına gelmez. Gerektiğinde güncel dosyayı iste; kaynakta bulunmayan ayrıntılı şartları uydurma.
