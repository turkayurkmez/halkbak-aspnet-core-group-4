# E-Commerce Eğitim Projesi

Bu repo, ASP.NET Core Web API konularını uygulamalı olarak öğrenmek için kullanılan bir eğitim projesidir. Günlük ders notları aşağıda tarihe göre tutulur.

## Günlük Ders Notları

### 9 Aralık 2026

- **Serilog ile yapılandırılabilir loglama:** `Program.cs` içinde önce yalnızca konsola yazan bir bootstrap logger kurulur (host ayağa kalkarken oluşan hatalar da loglansın diye). Ardından `builder.Host.UseSerilog(...)` ile asıl yapılandırma `appsettings.json` içindeki `Serilog` bölümünden (`ReadFrom.Configuration`), DI servislerinden (`ReadFrom.Services`) ve `Enrich.FromLogContext()` ile okunur. Eski `Logging:LogLevel` bölümü kaldırıldı.
  - Varsayılan seviye `Information`; `Microsoft` ve `System` ad alanları `Warning` seviyesine çekilir.
  - İki sink vardır: `Console` (özel `outputTemplate` ile) ve `File` (`logs/ecommerce-.log`, günlük dosya döngüsü, en fazla 7 dosya saklanır). Tüm loglara `Application = ECommerce.API` özelliği eklenir.
  - `appsettings.Development.json` içinde `Microsoft.EntityFrameworkCore.Database.Command` `Information` seviyesine açılır; böylece geliştirme ortamında EF Core'un ürettiği SQL sorguları da görülür.
- **Birim testi projesi (`ECommerce.UnitTests`):** xUnit, FluentAssertions ve Moq kullanan yeni test projesi `ECommerce.slnx` içine eklendi; Domain, Application ve Infrastructure projelerine başvurur. Testler AAA (Arrange-Act-Assert) düzeniyle yazılır ve `dotnet test` ile çalıştırılır. Test adları davranışı Türkçe cümleyle anlatır.
- **Sipariş indirimi (`Order.CalculateTotal`):** Siparişteki tüm kalemlerin toplam adedi en az 10 ise ara toplama %5 indirim (`0.95` çarpanı) uygulanır. Eşik, tek bir kaleme değil kalemlerin adet toplamına bakar. `OrderTests` iki durumu doğrular: tek üründen 10 adet (10 × 100 = 950) ve farklı ürünlerden toplam 10 adet (6 × 100 + 4 × 50 = 800 → 760). Eşik ve oran şimdilik metot içinde sabit değerlerdir.
- **Servis katmanında `NotFoundException`:** `ProductService.GetProductByIdAsync`, ürün bulunamazsa `null` döndürmek yerine `{id} id'li ürün bulunamadı` mesajlı `NotFoundException` fırlatır. Bu sınıf `ECommerce.Application/Services/` altında tanımlı, `Exception`'dan türeyen ayrı bir sınıftır; API katmanındaki `AppException` tabanlı `NotFoundException` (`404`) ile aynı ada sahiptir ama farklı bir tiptir. Hata yönetimi middleware'inin bu istisnayı `404`'e çevirmesi için ikisinin tek bir tipte birleştirilmesi gerekir.
- **Moq ile servis testi:** `ProductServiceTests`, `IUnitOfWork` ve `IProductRepository` bağımlılıklarını `Mock<T>` ile taklit eder; `GetByIdAsync(42)` için `null` döndürüp `ThrowAsync<NotFoundException>().WithMessage("*42*")` ile istisnanın fırlatıldığını doğrular. Servis gerçek veritabanı olmadan, yalnızca arayüzler üzerinden test edilir.

### 8 Aralık 2026

- **Rol tabanlı yetkilendirme:** `POST /api/products/add` artık `[Authorize(Roles = AppRoles.Admin)]` ile korunur. Token'sız istek `401`, `Customer` token'ı ile yapılan istek `403` alır.
- **Claim tabanlı politika:** `AddAuthorization` içinde tanımlanan `EmailRequired` politikası, doğrulanmış kullanıcı ve token'da `email` claim'i ister. `GET /api/products` bu politikayla korunur; artık token olmadan ürün listelenemez.
- **Özel yetkilendirme gereksinimi:** `MinimumAgeRequirement(int MinimumAge)` kuralın verisini (`IAuthorizationRequirement`), `MinimumAgeHandler` ise denetim mantığını taşır. Handler `birthdate` claim'ini `yyyy-MM-dd` biçiminde okur, yaşı `TimeProvider` üzerinden alınan bugünün tarihine göre (doğum günü henüz gelmediyse bir eksilterek) hesaplar ve koşul sağlanırsa `context.Succeed` çağırır. `MinimumAge16` politikası `POST /api/orders` endpoint'ine uygulanır. Handler, `Program.cs` içinde `AddSingleton<IAuthorizationHandler, MinimumAgeHandler>()` ile kaydedilir; kayıt unutulursa gereksinim hiç karşılanmaz ve endpoint herkese `403` döner.
- **Özel istisna sınıfları:** Soyut `AppException`, mesajın yanında HTTP durum kodunu taşır; `NotFoundException` (`404`) ve `ForbiddenException` (`403`) bundan türer. `GET /api/products/{id}` ürün bulunamazsa `NotFoundException` fırlatır.
- **ProblemDetails ile tek tip hata yanıtı:** `ExceptionHandlingMiddleware` ayrı `catch` blokları yerine tek bir `catch` ve `WriteProblemAsync` içindeki `switch` (pattern matching) kullanır. Doğrulama hataları `400`, `AppException` türevleri kendi durum kodları, `UnauthorizedAccessException` `401`, diğer hatalar `500` olarak `title`, `status` ve `instance` alanlarıyla döner. İlk üç durum uyarı, beklenmeyen hatalar hata seviyesinde loglanır. Yanıt başlamışsa hata loglanıp yeniden fırlatılır.
- **Örneğin sınırları:** `ForbiddenException` henüz kullanılmaz. `Serilog.AspNetCore` ve `Serilog.Sinks.Seq` paketleri eklendi ancak yapılandırılmadı. `AddProblemDetails()` ve `UseExceptionHandler()` satırları yorumdadır.

### 7 Aralık 2026

- **JWT üretimi:** `JwtService.CreateToken`, `SecurityTokenDescriptor` ile issuer, audience, `IssuedAt`, `NotBefore` ve 15 dakikalık `Expires` değerlerini belirler, token'ı `JsonWebTokenHandler` ile üretip `AuthResponse(Token, expires)` döndürür. Claim'ler `sub` (kullanıcı kimliği), `email`, `name`, `birthdate` (`yyyy-MM-dd`) ve `role`'dür. İmza için simetrik anahtar ve `SecurityAlgorithms.HmacSha256` kullanılır (`SecurityAlgorithms.Sha256` bir imzalama değil özet algoritmasıdır). `IJWTService` → `JwtService` kaydı `AddApplication()` içinde scoped olarak yapılır.
- **Token gövdesi:** Claim'lere yalnızca kullanıcının rızası olan ve sistemin erişmesi gereken bilgiler konmalıdır. Gövde şifrelenmez, imzalanır; token'ı ele geçiren herkes içeriğini okuyabilir.
- **Token doğrulama:** `AddJwtBearer` artık `TokenValidationParameters` ile issuer, audience, imzalama anahtarı, algoritma (`HS256`) ve geçerlilik süresini denetler. `MapInboundClaims = false` claim adlarının token'daki haliyle kalmasını sağlar; `RoleClaimType = "role"` rollerin hangi claim'den okunacağını belirtir.
- **Kayıt (register):** `POST /api/auth/register`, `RegisterRequest`'i mediator ile `RegisterCommandHandler`'a gönderir. Handler yeni kimliği `InMemoryUsers.LastId + 1` ile hesaplar, kullanıcıyı `Customer` rolüyle ekler ve token ile `201 Created` döner. `RegisterRequestValidator` e-postanın dolu ve geçerli biçimde olmasını, doğum tarihinin gelecekte olmamasını denetler.
- **Giriş (login):** `POST /api/auth/login`, `LoginRequest(Email, Password)`'ü `LoginCommandHandler`'a gönderir; bilgiler doğruysa token ile `200 OK` döner. Hatalıysa handler `UnauthorizedAccessException` fırlatır, `ExceptionHandlingMiddleware` bunu yakalayıp `401` ve hata mesajı döndürür. E-posta mı parola mı yanlış olduğu belirtilmez. (8 Aralık'tan itibaren yanıt ProblemDetails biçimindedir.)
- **OpenAPI ve Scalar'da Bearer:** `BearerSecuritySchemeTranformer` (document transformer) OpenAPI belgesine `Bearer` güvenlik şemasını ekler. `AuthorizeOperationTransformer` (operation transformer) bu gereksinimi yalnızca `[Authorize]` taşıyan ve `[AllowAnonymous]` olmayan işlemlere uygular. Scalar'da başlık `ECommerce API`, tercih edilen şema `Bearer` olarak ayarlandı.
- **Roller:** Örnek kullanıcılardan yalnızca `admin@shop.local` `Admin` rolünde kaldı; `filiz@shop.local` ve `can@shop.local` `Customer` oldu.
- **Repo temizliği:** SQLite'ın geçici `ecommerce.db-shm` ve `ecommerce.db-wal` dosyaları repodan kaldırıldı.
- **Örneğin sınırları:** Kayıtlı bir e-postayla tekrar kayıt olunursa `400`/`409` yerine `500` döner. Parola ve ad soyad doğrulanmaz. Kullanıcılar bellekte tutulduğundan uygulama yeniden başlayınca yeni kayıtlar kaybolur. `POST /api/products/add` yalnızca giriş yapılmış olmasını ister, rol denetlemez; `Customer` token'ı ile de ürün eklenebilir. Parolalar düz metindir ve imzalama anahtarı kodda sabittir. (8 Aralık'ta ürün ekleme `Admin` rolüyle sınırlandı.)

Scalar'da denemek için: `POST /api/auth/login` ile `{"email":"admin@shop.local","password":"Pass123!"}` gönderin, dönen `token` değerini Bearer kimlik doğrulama alanına yapıştırıp `POST /api/products/add` çağrısını yapın.

### 4 Aralık 2026

- **MediatR ile kategori oluşturma:** `POST /api/categories`, `CreateCategoryRequest(Name)`'i `IMediator.Send` ile `CreateCategoryCommandHandler`'a gönderir. Handler isteği Mapster ile `Category`'ye dönüştürür, `IUnitOfWork.Categories` üzerinden ekleyip `SaveChangesAsnc()` ile kaydeder ve `CategoryResponse(Id, Name)` döndürür. Controller `CreatedAtAction` ile `201 Created` üretir.
- **Kategori doğrulaması:** `CreateCategoryRequestValidator`, kategori adının boş olmamasını ve en az 2 karakter olmasını Türkçe hata mesajlarıyla denetler. Doğrulama, MediatR pipeline'ındaki `ValidationBehavior` tarafından handler'dan önce çalıştırılır.
- **Doğrulama hataları artık 400:** `ExceptionHandlingMiddleware`, genel `catch` bloğundan önce `FluentValidation.ValidationException`'ı ayrıca yakalar (yanıt henüz başlamadıysa). Hatalar `PropertyName`'e göre gruplanıp `Results.ValidationProblem` ile `400` ProblemDetails yanıtı olarak döner ve uyarı seviyesinde loglanır. `ValidationBehavior` içinde `System.ComponentModel.DataAnnotations.ValidationException` ile karışmaması için tam ad (`FluentValidation.ValidationException`) kullanılır.
- **Mapster ayarları devre dışı:** `AddApplication()` içindeki Mapster global ayarları (`RequireDestinationMemberSource`, `ProductMappingConfig` taraması, `AddMapster()`, `Compile()`) yorum satırına alındı. `Adapt` çağrıları artık Mapster'ın varsayılan ad eşleştirme kurallarıyla çalışır; `ProductMappingConfig` içindeki özel kurallar uygulanmaz.
- **JWT kimlik doğrulama altyapısı:** API projesine `AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer()` ve `AddAuthorization()` eklendi; pipeline'da `UseAuthentication()` (sen kimsin?) ardından `UseAuthorization()` (yetkin var mı?) çağrılır. `POST /api/products/add` `[Authorize]` ile korunur. Application projesine `Microsoft.AspNetCore.Authentication.JwtBearer` paketi eklendi.
- **Kullanıcı ve token modelleri:** `AppUser` (kimlik, e-posta, parola, ad soyad, doğum tarihi, roller) kaydı ve `AppRoles` (`Admin`, `Customer`) sabitleri eklendi. `InMemoryUsers`, kullanıcıları e-postaya göre `ConcurrentDictionary` içinde tutar, üç örnek kullanıcıyla (`admin@`, `filiz@`, `can@shop.local`, parola `Pass123!`) başlar ve singleton olarak kaydedilir; aynı e-posta ikinci kez eklenirse `ArgumentException` fırlatır. `IJWTService`/`JwtService`, issuer, audience, imzalama anahtarı ve 15 dakikalık süre sabitlerini tanımlar ve `AuthResponse(Token, expires)` döndürecektir. `RegisterRequest` (e-posta, parola, ad soyad, doğum tarihi) kayıt komutu olarak eklendi.
- **Örneğin sınırları:** `JwtService.CreateToken` henüz `NotImplementedException` fırlatır; `RegisterRequest` için handler, login akışı ve auth controller yoktur. `AddJwtBearer()` token doğrulama parametreleri (issuer, audience, imzalama anahtarı) verilmeden çağrılır ve `IJWTService` DI'a kaydedilmemiştir. Bu nedenle şu an geçerli token üretilemez ve `POST /api/products/add` `401` döner. `GET /api/categories` yalnızca boş `200 OK` döndüren bir yer tutucudur. Parolalar düz metin tutulur, imzalama anahtarı kodda sabittir ve örnek kullanıcıların hepsi `Admin` rolündedir; bunlar yalnızca eğitim amaçlıdır. (Token üretimi ve doğrulaması, register/login akışı ve roller 7 Aralık'ta tamamlandı.)

### 3 Aralık 2026

- **MediatR ile ürün oluşturma:** `POST /api/products/add`, `CreateProductRequest`'i `IMediator.Send` ile `CreateProductCommandHandler`'a gönderir. Handler isteği `Product` modeline Mapster ile dönüştürür, `IUnitOfWork` üzerinden kaydeder ve `CreatedProductResponse` döndürür; controller bu yanıtla `201 Created` ve ürünün detay adresini üretir.
- **MediatR ile ürün listeleme:** `GET /api/products`, `GetProductsRequest` sorgusunu mediator üzerinden `GetProductsQueryHandler`'a gönderir. Handler ürünleri `IUnitOfWork` üzerinden alır, `ProductListResponse` listesine eşler ve controller `200 OK` ile döndürür.
- **Pipeline doğrulaması:** `AddApplication()` MediatR handler'larını assembly taramasıyla kaydeder ve `ValidationBehavior<TRequest, TResponse>`'ı açık pipeline behavior olarak ekler. Behavior, istek için kayıtlı FluentValidation doğrulayıcılarını çalıştırır; hata varsa `ValidationException` fırlatıp handler'ın çalışmasını engeller. Mevcut `ExceptionHandlingMiddleware` bu istisnayı genel hata olarak ele aldığından yanıt `400` değil `500` olur. (4 Aralık'tan itibaren middleware bu istisnayı ayrıca yakalar ve `400` döndürür.)
- **Ürün oluşturma bildirimi:** Oluşturma başarılı olduktan sonra controller `ProductCreatedNotification`'ı `mediator.Publish` ile yayımlar. Bildirim handler'ı ürün kimliği ve adını bilgi seviyesinde loglar; harici bir bildirim kanalı çağırmaz.

### 2 Aralık 2026

- **Kategoriye göre ürünler:** `GET /api/products/from-category/{id}` endpoint'i kategoriye ait ürünleri döndürür. `ProductRepository.GetByCategoryAsync`, kategori ilişkisini `Include` ile yükler; servis sonuçları `ProductWithCategoryResponse` biçimine Mapster ile dönüştürür (`Name`, `Sku`, `Price`, `Stock`, `CategoryName`).
- **Mapster ile eşleme:** `ProductMappingConfig`, `Product` → `ProductWithCategoryResponse` dönüşümünde kategori adını, kategori yoksa boş metin olarak belirler. `CreateProductRequest` → `Product` eşlemesinde veritabanı kimliği ve kategori gezinme özelliği eşlemeden çıkarılır; ürün oluşturma servisi elle alan kopyalamak yerine `Adapt<Product>()` kullanır.
- **Merkezi Application kayıtları:** Servisler, bildirim kanalları, FluentValidation doğrulayıcıları ve Mapster ayarları `ECommerce.Application/Extensions/ApplicationExtensions.cs` içindeki `AddApplication()` üzerinden kaydedilir. API başlangıcındaki ayrı ayrı servis ve validatör kayıtları bu uzantı çağrısıyla değiştirilmiştir; `IUnitOfWork` ve `AppDbContext` kayıtları API tarafında kalır.
- **Ürün isteği doğrulaması:** SKU zorunludur ve yalnızca büyük harf, rakam ve tire içeren 4-20 karakterlik biçime (`^[A-Z0-9-]{4,20}$`) uymalıdır. Kategori kimliği de asenkron olarak veritabanında aranır; mevcut olmayan kategori için doğrulama hatası döner. Ad, fiyat ve stok kuralları da uygulanmaya devam eder.
- **Güncelleme kimliği kontrolü:** `PUT /api/products/{id}` isteğinde rota kimliği ile gövdedeki ürün kimliği eşleşmezse işlem yapılmadan `400 BadRequest` döndürülür; eşleşme halinde ürün yoksa `404`, varsa güncelleme sonrası `204 NoContent` döner.

### 1 Aralık 2026

- **IEntity ve genel depo:** `ECommerce.Domain/IEntity.cs`, yalnızca `Id` alanını tanımlayan bir işaretleyici (marker) arayüzdür; `Product`, `Category`, `Customer`, `Order` ve `OrderItem` bu arayüzü uygular. `IRepository<T>` kısıtı `IEntity` içerecek şekilde güncellendi. `Repository<T>`, ortak işlemleri (`AddAsync`, `GetByIdAsync`, `IsExistsAsync`, `ListAsync`, `Update`, `Remove`) tek yerde uygular; `ProductRepository` bu sınıftan türer ve yalnızca ürüne özgü sorguları barındırır.
- **Unit of Work:** `IUnitOfWork`, `Products`, `Categories` ve `Customers` depolarını ve `SaveChangesAsnc()` metodunu sunar (metot adındaki yazım hatası koddaki haliyle bırakılmıştır). `UnitOfWork` bu depoları aynı `AppDbContext` üzerinden oluşturur; `DbUpdateException` hatalarını `InvalidOperationException` olarak sarar. `Program.cs` içinde tek tek depo kaydı yerine yalnızca `IUnitOfWork` scoped olarak eklenir ve `ProductService` artık `IUnitOfWork` kullanır.
- **Ürün oluşturma ve güncelleme:** `POST /api/products/add` artık `Product` yerine `CreateProductRequest` (ad, SKU, fiyat, stok, kategori kimliği) alır; servis bu istekten `Product` üretip kaydeder ve değişiklikleri `SaveChangesAsnc()` ile yazar. Yeni `PUT /api/products/{id}` endpoint'i ürün yoksa `404` ve mesaj, varsa güncelleme sonrası `204 NoContent` döndürür.
- **FluentValidation:** `CreateProductRequestValidator` ad (zorunlu, 2-200 karakter), fiyat (0'dan büyük) ve stok (negatif olamaz) kurallarını denetler. Validatörler `AddValidatorsFromAssemblyContaining` ile toplu kaydedilir; `ProductsController.Create` geçersiz istekte `400 BadRequest` ile `PropertyName` ve `ErrorMessage` listesini döndürür.
- **Örneğin sınırları:** `UnitOfWork` içindeki depo özellikleri oluşturduğu nesneyi alanda saklamaz; her erişimde yeni depo örneği üretilir (aynı `AppDbContext` paylaşıldığı için çalışmayı bozmaz). `PUT` endpoint'i istek gövdesindeki `Product` için doğrulama yapmaz ve rota kimliği ile gövdedeki kimliğin eşleştiğini denetlemez. Kategori kimliğinin varlığı doğrulanmaz.

### 30 Kasım 2026

- **Ürün deposu ve servis:** `ProductRepository`, `AppDbContext` üzerinden ürün verilerini okur ve `Program.cs` içinde `IProductRepository` olarak scoped kaydedilir. (1 Aralık'tan itibaren kayıt `IUnitOfWork` üzerinden yapılır.) `ProductService`, listeleme ve kimliğe göre getirme işlemlerini artık bu depoya yönlendirir; sorgularda `AsNoTracking` kullanılır ve ürün detayı kategoriyle birlikte yüklenir.
- **Asenkron sorgular:** Depoda kategoriye göre listeleme (`GetByCategoryAsync`), ada göre arama (`SearchByName`) ve ürünün varlığını kontrol etme (`IsExistsAsync`) EF Core asenkron sorgularıyla uygulanır.
- **Projeksiyon:** `ProductSummary`, ürünün yalnızca kimlik, ad ve fiyat alanlarını taşıyan bir kayıt türüdür. `ListWithProjectionAsync`, `Select` ile bu alanları veritabanından seçer; `GET /api/products/product-summary` sonucu döndürür.
- **Veritabanı tohumlama:** `DbSeeder`, Development ortamında uygulama başlarken migration'ları uygular; henüz kategori yoksa üç kategori ve örnek ürünleri ekler. Tohumlama yalnızca kategori tablosu boşken yapılır.
- **Serileştirme ve o günkü uygulama durumu:** API JSON ayarları döngüsel referansları yok sayar ve null alanları yanıta yazmaz. 30 Kasım itibarıyla depodaki `AddAsync`, `Update` ve `Remove` henüz uygulanmamış, ürün oluşturma akışı tamamlanmamıştı; bu akış 1 Aralık'ta Unit of Work ile tamamlandı.

### 27 Kasım 2026

- **Infrastructure katmanı:** Çözüme `ECommerce.Infrastructure` sınıf kütüphanesi eklendi; veri erişimi için `Microsoft.EntityFrameworkCore.Sqlite` paketini kullanır. Proje başta `ECommerce.Domain`'e referans veriyordu, sonra `ECommerce.Application`'a referans verecek şekilde değiştirildi (Domain'e dolaylı erişir). `ECommerce.API` artık doğrudan `ECommerce.Infrastructure`'a referans verir; Application ve Domain'e bu zincir üzerinden ulaşır.
- **EF Core araçları:** `ECommerce.Infrastructure/dotnet-tools.json` ile `dotnet-ef` (10.0.15) yerel araç olarak tanımlanır; `ECommerce.API` projesine de `Microsoft.EntityFrameworkCore.Design` paketi eklendi. Bu paket startup projesinde (API) bulunmalıdır.
- **Domain modelleri:** `Customer` (ad, e-posta, siparişler), `Order` (müşteri, oluşturulma tarihi, kalemler, `CalculateTotal()` ile toplam tutar) ve `OrderItem` (ürün, adet, birim fiyat) eklendi; `Category` ürün koleksiyonu kazandı, `Product`'a doğrulama öznitelikleri (`Required`, `MinLength(2)`, `MaxLength(200)`) eklendi.
- **AppDbContext:** `Data/AppDbContext.cs` içinde `Products`, `Categories`, `Orders`, `Customers` ve `OrderItems` `DbSet`'leri bulunur. `OnModelCreating` ile `Product.Name` zorunlu ve en çok 200 karakter, `Sku` zorunlu, en çok 50 karakter ve tekil (unique index), `Price` `decimal(18,2)` olur. `Product`→`Category` ve `OrderItem`→`Product` ilişkilerinde silme davranışı `Restrict`, `Order`→`Items` ilişkisinde `Cascade`'dir.
- **Bağlantı ve kayıt:** `appsettings.json` içine `ConnectionStrings:Default` (`Data Source=ecommerce.db`) eklendi; `Program.cs` içinde `AddDbContext<AppDbContext>` ile SQLite kullanılacak şekilde kaydedilir.
- **Migration:** `Data/Migrations` altında `InitialCreate` migration'ı ve model snapshot'ı oluşturuldu (Categories, Customers, Products, Orders, OrderItems tabloları). Oluşan `ecommerce.db` dosyası da repoya eklenmiştir.
- **Örneğin sınırları:** Servisler hâlâ bellek içi listeleri kullanır; `IRepository<T>`/`IProductRepository` uygulamaları yoktur ve `Class1` hâlâ durur. `DbContext` yalnızca kayıtlıdır, controller/servisler tarafından kullanılmaz.

Migration komutları (`ECommerce.Infrastructure` dizininden; önce `dotnet tool restore`):

```bash
dotnet ef migrations add InitialCreate -s ../ECommerce.API/ECommerce.API.csproj -o Data/Migrations
dotnet ef database update -s ../ECommerce.API/ECommerce.API.csproj
```

`-s` değeri `.csproj` dosyasını göstermelidir; yanlış yol "Unable to retrieve project metadata" uyarısına yol açabilir.

### 26 Kasım 2026

- **Repository sözleşmeleri:** `ECommerce.Application/Contracts` altına genel `IRepository<T>` (`GetByIdAsync`, `ListAsync`, `AddAsync`, `Update`, `Remove`, `IsExistsAsync`) ve ürüne özgü `IProductRepository` (`GetByCategoryAsync`, `SearchByName`) arayüzleri eklendi. Henüz uygulaması yoktur; Infrastructure katmanında uygulanması planlanır.
- **Bağımlılık enjeksiyonu ömürleri (lifetime):** `Demo/Demo.LifeTime`, ASP.NET Core MVC şablonu üzerine kurulu bir demodur. `Services/LifeTimeService.cs` içinde `Guid` değerini tutan ortak `IGuidGenerator` arayüzünden türeyen `ISingleton`, `IScoped` ve `ITransient` arayüzleri ile bunların `Singleton`, `Scoped` ve `Transient` uygulamaları bulunur. Her uygulama, oluşturulurken (constructor) yeni bir `Guid` üretir; böylece aynı nesnenin mi yoksa yeni bir nesnenin mi kullanıldığı `Guid` değerinden anlaşılır.
- **Kayıtlar:** `Program.cs` içinde `ISingleton` → `AddSingleton`, `IScoped` → `AddScoped`, `ITransient` → `AddTransient` ile kaydedilir. `LifeTimeService` de transient olarak kaydedilir ve constructor'ında üç servisi alıp `Singleton`, `Scoped`, `Transient` özelliklerinde tutar.
- **Gözlem:** `HomeController`, üç servisi doğrudan, `LifeTimeService` üzerinden de bir kez daha alır. `Index` action'ı bu altı `Guid` değerini `ViewBag` ile `Views/Home/Index.cshtml` sayfasına aktarır; sayfa önce doğrudan enjekte edilen, ardından `LifeTimeService` içindeki değerleri listeler.
- **Beklenen sonuç:** Singleton değeri uygulama çalıştığı sürece tüm isteklerde ve iki satırda aynıdır. Scoped değeri aynı istekte iki satırda aynıdır, her yeni istekte (sayfa yenilemede) değişir. Transient değeri ise aynı istek içinde bile iki satırda farklıdır; çünkü her bağımlılık çözümlemesinde yeni nesne oluşturulur.
- **Arayüz tabanlı kayıt (ECommerce):** `ECommerce.Application/Services` altına `IOrderService` ve `IProductService` arayüzleri eklendi. `OrderService` ve `ProductService` bu arayüzleri uygular; `Program.cs` içinde `AddScoped<IProductService, ProductService>` ve `AddScoped<IOrderService, OrderService>` olarak kaydedilir. `OrdersController` ve `ProductsController` artık somut sınıflar yerine arayüzlere bağımlıdır. `ProductService`'in namespace'i `ECommerce.Application` yerine `ECommerce.Application.Services` oldu; endpoint davranışları değişmedi.
- **Çözüm dosyası:** `Demo.LifeTime` projesi `ECommerce.slnx` çözümüne eklendi.
- **Örneğin sınırları:** Demo yalnızca ömür farklarını gösterir; Singleton, Scoped ve Transient sınıfları iş mantığı içermez. `ViewBag` kullanımı örneği kısa tutmak içindir.

`ECommerce` dizininden örnek çalıştırma:

```bash
dotnet run --project ../Demo/Demo.LifeTime
```

Açılan sayfada tarayıcıyı birkaç kez yenileyip hangi `Guid` değerlerinin değiştiğini karşılaştırın.

### 25 Kasım 2026

- **Sipariş ve bildirim akışı:** `POST /api/orders`, `OrdersController` üzerinden `OrderService.CreateOrder` metodunu çağırır ve işlem tamamlandığında HTTP 200 döndürür. Servis, `NotificationService` aracılığıyla örnek müşteriye “Siparişiniz oluşturuldu” mesajını iletir.
- **ECommerce'de SRP:** Sipariş işlemini `OrderService`, bildirimlerin dağıtımını `NotificationService`, kanala özgü gönderim davranışını ise `EmailChannel`, `SMSChannel` ve `WhatsAppChannel` üstlenir. Böylece sipariş akışı ile bildirim sorumlulukları ayrılır.
- **ECommerce'de OCP:** Kanallar ortak `INotificationChannel` arayüzündeki `Name` ve `SendAsync` üyelerini uygular. `NotificationService`, bağımlılık enjeksiyonundan aldığı `IEnumerable<INotificationChannel>` içindeki kanalları sırayla çağırır. Yeni bir kanal eklemek için arayüzü uygulayan bir sınıf yazıp `Program.cs` içinde `INotificationChannel` olarak kaydetmek yeterlidir; bildirim servisini değiştirmek gerekmez. Mevcut kanallar singleton, `NotificationService` ve `OrderService` ise scoped olarak kayıtlıdır.
- **Örneğin sınırları:** Sipariş veritabanına kaydedilmez; müşteri adresi ve mesajı örnek değerlerdir. Üç kanal gerçek e-posta, SMS veya WhatsApp mesajı göndermek yerine yalnızca bilgi seviyesinde log yazar. Aynı alıcı ve mesaj kayıtlı tüm kanallara iletilir.
- **OCP demosu:** `Demo/Demo.Solid/OCP.cs`, indirimleri `switch` ile seçen eski yaklaşım yerine `CartType` soyut sınıfını ve `Standard`, `Silver`, `Gold`, `Premium` uygulamalarını kullanır. `OrderProcessorAfter`, indirim hesabını müşterinin kart tipine devreder; yeni bir kart tipi işlemci değiştirilmeden eklenebilir.
- **LSP demosu:** `Demo/Demo.Solid/LSP.cs` içinde `Rectangle` ve `Square`, birbirinden türemek yerine ortak `IArea` arayüzünü uygular. `Geometry.CreateRect`, verilen ölçülere göre kare veya dikdörtgen döndürür; çağıran kod her ikisinin alanını aynı arayüz üzerinden hesaplar.
- **Konsol çıktısı:** SOLID demosu artık `Hello, World!` yanında Premium kart için 1000 üzerinden indirimli fiyatı (800) ve örnek karenin ve dikdörtgenin alanlarını (25 ve 15) da yazdırır.

### 24 Kasım 2026

- **Katmanlı yapı:** `ECommerce.Application` ve `ECommerce.Domain` projeleri eklendi. API, Application'a; Application da Domain'e referans verir. Domain'deki `Product` ürünün kimlik, ad, SKU, fiyat, stok ve kategori kimliği alanlarını; `Category` ise kimlik ve ad alanlarını içerir.
- **Ürün servisi ve bağımlılık enjeksiyonu:** `ProductService`, `AddScoped` ile kaydedilir ve `ProductsController` tarafından kullanılır. Servis, başlangıçta üç ürün içeren örnek bir bellek içi liste üzerinden ürünleri listeler, kimliğe göre arar ve yeni ürün ekler.
- **Ürün endpoint'leri:** `GET /api/products` ürünleri listeler; `GET /api/products/{id}` kimliğe göre arar; `POST /api/products/add` istek gövdesindeki ürünü ekler ve `CreatedAtAction` ile ürünün adresini içeren yanıt döndürür. `GET /api/products/info` mağaza ayarlarını döndürmeye devam eder.
- **Örneğin sınırları:** Ürün listesi veritabanına kaydedilmez. Servis her HTTP isteği için ayrı oluşturulduğundan eklenen ürünler sonraki isteklerde korunmaz. Yeni ürünün kimliği servis tarafından üretilmez; bulunamayan ürün için ayrıca `NotFound` yanıtı tanımlanmamıştır.
- **OpenAPI ve Scalar:** Development ortamında OpenAPI ve Scalar etkinleştirilir. `http` profili tarayıcıyı `/scalar` adresinde açacak şekilde ayarlanmıştır; Production ortamında bu endpoint'ler eşlenmez.
- **SOLID ve tek sorumluluk ilkesi (SRP):** `Demo/Demo.Solid` konsol projesinde SOLID ilkeleri listelenir. `SRP.cs`, ürün oluşturma, e-posta ve arayüz sorumluluklarını tek sınıfta toplama örneğini; ardından ürün deposu, e-posta servisi ve ekran sınıflarına ayıran bir örneği gösterir. Konsolun güncel davranışı için 25 Kasım notlarına bakın.

### 23 Kasım 2026

- **Merkezi hata yönetimi:** `ExceptionHandlingMiddleware`, sonraki aşamalarda oluşan hataları loglar. Yanıt henüz başlamamışsa HTTP 500 ve `{"error":"Beklenmeyen bir hata oluştu"}` döndürür; başlamışsa hatayı yeniden fırlatır. `/hata` endpoint'i bu davranışı denemek için istisna üretir. (8 Aralık'tan itibaren hata yanıtları ProblemDetails biçimindedir.)
- **Middleware sırası:** Pipeline'da önce hata yönetimi, ardından istek loglama ve süre ölçümü bulunur. Normal akışta istek logu ve kronometre endpoint'ten önce, süre ve yanıt logları ise endpoint'ten sonra çalışır.
- **Controller tabanlı API:** `AddControllers` ve `MapControllers` ile controller'lar etkinleştirilir. O gün `GET /api/products` örnek bir mesaj, `GET /api/products/info` ise mağaza ayarlarını döndürüyordu; ürün endpoint'lerinin güncel davranışı için 24 Kasım notlarına bakın.
- **Options ve yapılandırma:** `Shop` bölümü `ShopOptions` sınıfına bağlanır ve controller'a `IOptions<ShopOptions>` ile aktarılır. `StoreName`, `MaxOrderItems` ve `Currency` ayarları tanımlıdır; `Program.cs` içinde `Shop:Currency` değerine doğrudan yapılandırma üzerinden de erişilir.
- **Ortamlar:** Temel yapılandırmada para birimi `USD`, Development ortamında `TL`, Production ortamında `EUR` olarak tanımlıdır. Ortama özgü ayarlar temel ayarları geçersiz kılar; diğer yapılandırma kaynakları da etkin değeri değiştirebilir. Projede User Secrets kimliği de tanımlanmıştır.
- **Başlatma profilleri:** `http` profili Development ortamında `http://localhost:5050`, `http-pro` profili Production ortamında `http://localhost:6060` adresini kullanır. `https` profili Development ortamında `https://localhost:7255` ve `http://localhost:5031` adreslerini kullanır.
- **Geliştirme konteyneri:** .NET 10 geliştirme konteyneri, VS Code uzantıları ve çözüm için `dotnet restore` adımı eklenmiştir. Konteyner yapılandırması 5000, 5031 ve 7255 portlarını yönlendirir; 5050 ve 6060 profilleri için gerekirse bu portları ayrıca yönlendirin.

`ECommerce` dizininden örnek çalıştırma:

```bash
dotnet run --project ECommerce.API --launch-profile http
dotnet run --project ECommerce.API --launch-profile http-pro
```

### 20 Kasım 2026

- **ASP.NET Core uygulama başlangıcı:** `WebApplication.CreateBuilder` ile uygulama yapılandırmasını hazırlama ve `builder.Build()` ile uygulamayı oluşturma.
- **HTTP istek pipeline'ı:** Middleware'leri `UseMiddleware` ile sıraya ekleme ve her middleware'den sonraki adıma `RequestDelegate` (`_next`) aracılığıyla geçme.
- **Özel middleware yazımı:** Constructor'da `RequestDelegate` alma, `InvokeAsync` içinde `HttpContext` ile çalıştırma.
- **İstek loglama:** İstek öncesinde ve endpoint çalıştıktan sonra HTTP metodu, yolu ve yanıt durum kodunu loglama (`RequestLoggingMiddleware`).
- **İşlem süresini ölçme:** `Stopwatch` ile isteğin işlenme süresini ölçüp loglama (`RequestTimingMiddleware`).
- **Minimal API endpoint'i:** `/ping` adresinde uygulamanın ayakta olduğunu bildiren bir `GET` endpoint'i tanımlama.

Bugünkü örnekte pipeline sırası önce istek loglama, sonra süre ölçümüdür; her iki middleware de endpoint'e geçişi `_next(context)` ile sağlar.

## Proje Yapısı

- `ECommerce.API/Program.cs`: Uygulama başlangıcı, servisler, middleware sırası ve minimal API endpoint'leri.
- `ECommerce.API/Middlewares/`: Hata yönetimi, istek loglama ve süre ölçümü middleware sınıfları.
- `ECommerce.API/Controllers/`: Kimlik doğrulama, kategori, ürün, mağaza bilgisi ve sipariş endpoint'leri.
- `ECommerce.API/Authorization/`: Minimum yaş gereksinimi ve handler'ı.
- `ECommerce.API/Exceptions/`: `AppException` ve ondan türeyen istisna sınıfları.
- `ECommerce.API/OpenApi/`: OpenAPI belgesine Bearer güvenlik tanımını ekleyen transformer'lar.
- `ECommerce.API/Options/`: Mağaza yapılandırmasını temsil eden `ShopOptions` sınıfı.
- `ECommerce.API/appsettings*.json`: Temel ve ortama özgü yapılandırma (Serilog ayarları dahil).
- `ECommerce.API/Properties/launchSettings.json`: Geliştirme ve üretim başlatma profilleri.
- `ECommerce.Application/Services/`: `IProductService`/`IOrderService` arayüzleri; repository tabanlı ürün servisi ve örnek sipariş servisi.
- `ECommerce.Application/Features/`: MediatR komut ve sorgu handler'ları (register/login, kategori ve ürün oluşturma, ürün listeleme).
- `ECommerce.Application/Auth/`: `AppUser`, `AppRoles`, bellek içi kullanıcı deposu ve `JwtService`.
- `ECommerce.Application/Behaviors/`: İstek handler'larından önce FluentValidation doğrulayıcılarını çalıştıran MediatR pipeline behavior'ı.
- `ECommerce.Application/Notifications/`: Bildirim kanalı arayüzü, kanal uygulamaları ve bildirim servisi; ayrıca ürün oluşturma MediatR bildirimi ve log handler'ı.
- `ECommerce.Application/Contracts/`: Repository ve Unit of Work arayüzleri (`IRepository<T>`, `IProductRepository`, `IUnitOfWork`).
- `ECommerce.Application/Extensions/`: Application servisleri, doğrulayıcıları ve eşleme ayarları için `AddApplication()` DI uzantısı.
- `ECommerce.Application/Mapping/` ve `ECommerce.Application/Responses/`: Mapster eşleme yapılandırması ve ürün-kategori yanıt modeli.
- `ECommerce.Application/Requests/` ve `ECommerce.Application/Validations/`: MediatR istekleri (`CreateProductRequest`, `GetProductsRequest`) ve FluentValidation doğrulayıcıları.
- `ECommerce.Domain/`: `IEntity` işaretleyici arayüzü; ürün, kategori, müşteri, sipariş ve sipariş kalemi modelleri.
- `ECommerce.Infrastructure/`: EF Core (SQLite) `AppDbContext`'i, genel `Repository<T>`, `ProductRepository`, `UnitOfWork`, `DbSeeder`, `Data/Migrations` ve `dotnet-ef` araç tanımı.
- `../Demo/Demo.Solid/`: SRP, OCP ve LSP örneklerini içeren konsol projesi.
- `../Demo/Demo.LifeTime/`: Singleton, Scoped ve Transient ömürlerini gösteren ASP.NET Core MVC projesi.
- `ECommerce.UnitTests/`: xUnit, FluentAssertions ve Moq ile yazılmış birim testleri (`OrderTests`, `ProductServiceTests`).
- `ECommerce.slnx`: API, Application, Domain, Infrastructure, UnitTests, SOLID ve LifeTime demo projelerini içeren çözüm.

## Günlük Güncelleme

Her ders gününde `Günlük Ders Notları` bölümünün en üstüne yeni bir tarih başlığı ekleyip o gün işlenen konuları ve ilgili örnekleri maddeler halinde yazın.