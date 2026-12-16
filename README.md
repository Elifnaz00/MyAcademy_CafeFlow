# ☕ CafeFlow – Design Patterns Based Cafe Management System

**M&Y Yazılım Eğitim Akademi Danışmanlık** kapsamında geliştirdiğim CafeFlow, ASP.NET Core MVC ve Design Patterns tabanlı bir kafe sipariş ve yönetim sistemidir.

Proje; online teslimat, gel-al ve QR masa siparişi olmak üzere üç farklı sipariş kanalını desteklemektedir.

Projenin temel amacı, değişebilir iş kurallarını tasarım desenleri ve SOLID prensipleri kullanarak sürdürülebilir, genişletilebilir ve yönetilebilir bir yazılım mimarisiyle çözmektir.

---

## 🚀 Proje Özellikleri

### 🛒 Müşteri Arayüzü

- Dinamik ana sayfa ve ürün listeleme
- Popüler ve öne çıkan ürünlerin gösterilmesi
- Kategori bazlı filtreleme ve ürün arama
- Ürün boyutu ve ek malzeme seçimi
- Özelleştirmelere göre dinamik fiyat hesaplama
- Session tabanlı sepet yönetimi
- Sepette ürün miktarı güncelleme ve ürün kaldırma
- Sipariş kanalına göre teslimat ücreti hesaplama
- Online teslimat, gel-al ve QR masa siparişi
- Üyelik gerektirmeden sipariş oluşturma
- Sipariş başarı ekranı

### 🖥️ Admin Paneli

- ASP.NET Core Identity ile admin giriş sistemi
- Rol bazlı yetkilendirme
- Ortak sidebar ve navbar yapısı
- Kategori listeleme, ekleme, güncelleme ve silme
- Kategori aktif/pasif durum yönetimi
- Sipariş listeleme ve filtreleme
- Sipariş detaylarını görüntüleme
- Sipariş durumunu güncelleme
- Sipariş durum geçmişini görüntüleme
- Durum değişikliğini gerçekleştiren yöneticinin kayıt altına alınması

---


### Uygulanan Mimari Yaklaşımlar

- N-Layer Architecture
- Generic Repository Pattern
- Unit of Work Pattern
- Dependency Injection
- SOLID Principles
- DTO Pattern
- Code First
- Asynchronous Programming
- Transaction Management

---

## 🧩 Uygulanan Design Patterns

Proje kapsamında 6 farklı tasarım deseni gerçek iş senaryolarına entegre edilmiştir.

| Design Pattern | Kullanıldığı İş Senaryosu |
|---|---|
| Strategy | Sipariş kanalına göre ücret hesaplama |
| Factory Method | Sipariş türüne özgü nesne oluşturma |
| Observer | Sipariş oluşturulduğunda ilgili bileşenleri bilgilendirme |
| State | Sipariş durum geçişlerini yönetme |
| Decorator | Ürün özelleştirmeleri ve fiyat hesaplama |
| Chain of Responsibility | Sipariş doğrulama zinciri |

---

### 1️⃣ Strategy Pattern

#### Amaç

Farklı sipariş kanallarına ait ücret hesaplama algoritmalarını birbirinden bağımsız hale getirmek.

#### Kullanılan Sınıflar

- `IOrderPricingStrategy`
- `DeliveryPricingStrategy`
- `PickupPricingStrategy`
- `DineInPricingStrategy`
- `OrderPricingStrategyResolver`

#### İş Kuralları

| Sipariş Türü | Teslimat Ücreti |
|---|---:|
| Delivery – 500 TL altı | 40 TL |
| Delivery – 500 TL ve üzeri | Ücretsiz |
| Pickup | Ücretsiz |
| DineIn | Ücretsiz |

Boş sepet için teslimat ücreti hesaplanmaz.

#### Tetiklendiği İş Akışı

Müşteri sepette sipariş türünü veya ürün miktarını değiştirdiğinde ilgili Strategy sınıfı seçilerek teslimat ücreti ve toplam sipariş tutarı yeniden hesaplanır.

```mermaid
flowchart TD
    A[Cart Service] --> B[Strategy Resolver]
    B --> C[Delivery Pricing Strategy]
    B --> D[Pickup Pricing Strategy]
    B --> E[DineIn Pricing Strategy]
    C --> F[Delivery Fee]
    D --> F
    E --> F
```

Bu yapı sayesinde farklı ücret hesaplama algoritmaları birbirinden ayrılmıştır. Yeni bir ücret hesaplama kuralı, mevcut Strategy sınıflarının değiştirilmesine gerek kalmadan sisteme eklenebilir.

---

### 2️⃣ Factory Method Pattern

#### Amaç

Farklı sipariş türlerine özgü nesne oluşturma süreçlerini birbirinden ayırmak.

#### Kullanılan Sınıflar

- `IOrderFactory`
- `OrderFactory`
- `DeliveryOrderFactory`
- `PickupOrderFactory`
- `DineInOrderFactory`
- `OrderFactoryResolver`
- `OrderCreationContext`

#### İş Kuralları

- **DeliveryOrderFactory:** Müşteri ve teslimat adresine bağlı sipariş oluşturur.
- **PickupOrderFactory:** Müşteri ve teslim alma tercihine bağlı sipariş oluşturur.
- **DineInOrderFactory:** QR kod ile doğrulanan masa kaydına bağlı sipariş oluşturur.

#### Tetiklendiği İş Akışı

Müşteri sipariş oluşturduğunda sipariş kanalına uygun Factory sınıfı seçilir. Ortak sipariş oluşturma işlemleri temel Factory sınıfında, kanala özgü işlemler ise ilgili alt sınıflarda gerçekleştirilir.

```mermaid
flowchart TD
    A[Order Service] --> B[Order Factory Resolver]
    B --> C[Delivery Order Factory]
    B --> D[Pickup Order Factory]
    B --> E[DineIn Order Factory]
    C --> F[Order]
    D --> F
    E --> F
    F --> G[(SQL Server)]
```

Sipariş oluşturma sorumluluğu OrderService içerisinden ayrılarak daha sürdürülebilir bir yapı elde edilmiştir.

---

### 3️⃣ Observer Pattern

#### Amaç

Sipariş oluşturulduğunda birden fazla bileşenin birbirinden bağımsız şekilde bilgilendirilmesini sağlamak.

#### Kullanılan Sınıflar

- `IOrderObserver`
- `IOrderSubject`
- `OrderSubject`
- `KitchenObserver`
- `CashierObserver`
- `CustomerObserver`

#### Bildirim Bileşenleri

| Observer | Sorumluluk |
|---|---|
| KitchenObserver | Mutfağa yeni sipariş bildirimi oluşturur. |
| CashierObserver | Kasaya sipariş ve tutar bildirimi oluşturur. |
| CustomerObserver | Müşteriye sipariş alındı bildirimi oluşturur. |

#### Tetiklendiği İş Akışı

Sipariş başarıyla oluşturulup transaction tamamlandıktan sonra OrderSubject tetiklenir. Dependency Injection aracılığıyla `IEnumerable<IOrderObserver>` koleksiyonu üzerinden bütün Observer sınıfları çalıştırılır.

```mermaid
flowchart TD
    A[Order Created] --> B[Transaction Commit]
    B --> C[Order Subject]
    C --> D[Kitchen Observer]
    C --> E[Cashier Observer]
    C --> F[Customer Observer]
    D --> G[(Notifications)]
    E --> G
    F --> G
```

Yeni bir Observer eklenmesi durumunda mevcut Observer sınıflarının değiştirilmesine gerek kalmaz.

Gerçek SMS, e-posta veya harici bildirim servisi yerine veritabanı tabanlı bildirim simülasyonu kullanılmıştır.

---

### 4️⃣ State Pattern

#### Amaç

Siparişin mevcut durumuna göre gerçekleştirebileceği durum geçişlerini kontrol etmek ve geçersiz durum değişikliklerini engellemek.

#### Kullanılan Sınıflar

- `IOrderState`
- `ReceivedState`
- `PreparingState`
- `ReadyState`
- `DeliveredState`
- `CancelledState`
- `OrderStateContext`
- `OrderStateResolver`

#### İzin Verilen Durum Geçişleri

| Mevcut Durum | Geçilebilecek Durumlar |
|---|---|
| Received | Preparing, Cancelled |
| Preparing | Ready, Cancelled |
| Ready | Delivered |
| Delivered | Geçiş yapılamaz |
| Cancelled | Geçiş yapılamaz |

```mermaid
stateDiagram-v2
    [*] --> Received
    Received --> Preparing
    Received --> Cancelled
    Preparing --> Ready
    Preparing --> Cancelled
    Ready --> Delivered
    Delivered --> [*]
    Cancelled --> [*]
```

#### Tetiklendiği İş Akışı

Yönetici admin panelinden sipariş durumunu değiştirmek istediğinde mevcut State sınıfı üzerinden geçişin uygunluğu kontrol edilir.

Admin arayüzünde yalnızca mevcut durumun izin verdiği sonraki durumlar gösterilir. Geçersiz durum geçişleri Business katmanında da engellenir.

Başarılı durum değişiklikleri `OrderStatusHistories` tablosuna kaydedilir.

Durum geçmişinde;

- Önceki durum
- Yeni durum
- Açıklama
- Değişiklik tarihi
- Değişikliği gerçekleştiren yönetici

bilgileri saklanmaktadır.

---

### 5️⃣ Decorator Pattern

#### Amaç

Ürünlere dinamik olarak ek özellikler kazandırmak ve özelleştirilmiş ürün fiyatını hesaplamak.

#### Kullanılan Sınıflar

- `IProductComponent`
- `BaseProductComponent`
- `ProductDecorator`
- `SizeDecorator`
- `ExtraShotDecorator`
- `MilkDecorator`
- `SyrupDecorator`
- `ToppingDecorator`
- `ProductPricingService`

#### Örnek Fiyat Hesaplaması

| Ürün / Özelleştirme | Fiyat |
|---|---:|
| Iced Mocha | 180 TL |
| Medium Size | 20 TL |
| Hazelnut Syrup | 15 TL |
| Chocolate Sauce | 15 TL |
| **Birim Fiyat** | **230 TL** |
| **2 Adet Ürün** | **460 TL** |

```mermaid
flowchart TD
    A[Base Product - 180 TL] --> B[Size Decorator - 20 TL]
    B --> C[Syrup Decorator - 15 TL]
    C --> D[Topping Decorator - 15 TL]
    D --> E[Final Price - 230 TL]
```

#### Tetiklendiği İş Akışı

Müşteri ürün boyutu ve ek malzemeleri seçtiğinde ilgili Decorator sınıfları temel ürün bileşenini sararak fiyatı hesaplar.

Her Decorator, kendisinden önceki bileşenin fiyatına kendi ek ücretini dahil eder.

Bu sayede bütün ürün ve özelleştirme kombinasyonları için ayrı sınıflar oluşturulmasına gerek kalmaz.

Ürün fiyatları istemciden gelen tutarlara güvenilmeden sunucu tarafında yeniden hesaplanmaktadır.

Aynı ürünün farklı boyut veya ek malzemelerle özelleştirilmesi durumunda ayrı sepet ve sipariş kalemleri oluşturulmaktadır.

---

### 6️⃣ Chain of Responsibility Pattern

#### Amaç

Sipariş doğrulama işlemlerini birbirinden bağımsız sorumluluklara ayırmak ve zincir halinde çalıştırmak.

#### Kullanılan Sınıflar

- `IOrderValidationHandler`
- `OrderValidationHandler`
- `OrderValidationContext`
- `OrderValidationChain`
- `CartValidationHandler`
- `ProductValidationHandler`
- `OrderTypeValidationHandler`
- `CustomerValidationHandler`
- `DeliveryAddressValidationHandler`
- `TableValidationHandler`
- `PriceValidationHandler`

#### Doğrulama Sorumlulukları

| Handler | Sorumluluk |
|---|---|
| CartValidationHandler | Sepet ve ürün miktarı kontrolü |
| ProductValidationHandler | Ürünlerin satışa uygunluk kontrolü |
| OrderTypeValidationHandler | Sipariş kanalı kontrolü |
| CustomerValidationHandler | Müşteri bilgilerinin doğrulanması |
| DeliveryAddressValidationHandler | Teslimat adresi kontrolü |
| TableValidationHandler | QR kod ve aktif masa doğrulaması |
| PriceValidationHandler | Ürün fiyatlarının ve toplam tutarın yeniden hesaplanması |

```mermaid
flowchart TD
    A[Checkout] --> B[Cart Validation]
    B --> C[Product Validation]
    C --> D[Order Type Validation]
    D --> E[Customer Validation]
    E --> F[Delivery Address Validation]
    F --> G[Table Validation]
    G --> H[Price Validation]
    H --> I[Order Creation]
```

#### Tetiklendiği İş Akışı

Müşteri sipariş oluşturmak istediğinde sipariş veritabanına kaydedilmeden önce doğrulama zinciri çalıştırılır.

Her Handler yalnızca kendi sorumluluğundaki doğrulamayı gerçekleştirir. Doğrulama başarılıysa işlem bir sonraki Handler'a aktarılır.

Herhangi bir doğrulamanın başarısız olması durumunda zincir durdurulur ve sipariş oluşturulmaz.

Bu yapı sayesinde doğrulama işlemlerinin tek bir servis içerisinde karmaşık koşul blokları halinde birikmesi önlenmiştir.

---

## 🔄 Genel Sipariş İş Akışı

```mermaid
flowchart TD
    A[Customer] --> B[Product Customization]
    B --> C[Decorator Pattern]
    C --> D[Shopping Cart]
    D --> E[Strategy Pattern]
    E --> F[Checkout]
    F --> G[Chain of Responsibility]
    G --> H{Validation Successful?}
    H -->|No| I[Validation Error]
    H -->|Yes| J[Factory Method]
    J --> K[(SQL Server)]
    K --> L[Observer Pattern]
    L --> M[Kitchen Observer]
    L --> N[Cashier Observer]
    L --> O[Customer Observer]
    P[Admin Panel] --> Q[State Pattern]
    Q --> K
```

---

## 📦 Sipariş Kanalları

### Online Teslimat (Delivery)

- Müşteri bilgileri alınır.
- Teslimat adresi doğrulanır.
- Strategy Pattern ile teslimat ücreti hesaplanır.
- DeliveryOrderFactory ile sipariş oluşturulur.

### Gel-Al (Pickup)

- Müşteri bilgileri alınır.
- İsteğe bağlı teslim alma zamanı belirlenir.
- Teslimat ücreti uygulanmaz.
- PickupOrderFactory ile sipariş oluşturulur.

### QR Masa Siparişi (DineIn)

- Her masa için benzersiz QR kod tanımlanır.
- QR bağlantısı veritabanındaki masa kaydıyla doğrulanır.
- Aktif masa bilgisi Session içerisinde saklanır.
- Sipariş türü otomatik olarak DineIn seçilir.
- Teslimat ücreti uygulanmaz.
- Sipariş oluşturulurken QR kod tekrar doğrulanır.
- DineInOrderFactory ile ilgili masaya bağlı sipariş oluşturulur.

Geçersiz veya pasif masaya ait QR kodlarla sipariş oluşturulması engellenir.

---

## 🗄️ Veritabanı Yapısı

Veritabanı Entity Framework Core Code First yaklaşımıyla oluşturulmuştur.

### Temel Tablolar

| Tablo | Açıklama |
|---|---|
| Categories | Ürün kategorileri |
| Products | Kafe ürünleri |
| ProductSizes | Ürün boyutları ve ek ücretleri |
| ProductOptions | Ürün özelleştirme seçenekleri |
| Customers | Müşteri bilgileri |
| Tables | Masa ve QR kod bilgileri |
| Orders | Sipariş kayıtları |
| OrderDetails | Sipariş kalemleri |
| OrderDetailOptions | Sipariş kalemlerine ait özelleştirmeler |
| OrderStatusHistories | Sipariş durum geçmişi |
| Notifications | Observer bildirim kayıtları |
| AspNetUsers | Identity kullanıcıları |
| AspNetRoles | Kullanıcı rolleri |
| AspNetUserRoles | Kullanıcı ve rol ilişkileri |

ASP.NET Core Identity tarafından oluşturulan diğer yardımcı tablolar da veritabanında bulunmaktadır.

### Veritabanı İlişkileri

```mermaid
erDiagram
    CATEGORIES ||--o{ PRODUCTS : contains
    PRODUCTS ||--o{ PRODUCT_SIZES : has
    PRODUCTS ||--o{ PRODUCT_OPTIONS : has
    CUSTOMERS o|--o{ ORDERS : places
    TABLES o|--o{ ORDERS : receives
    ORDERS ||--o{ ORDER_DETAILS : contains
    PRODUCTS ||--o{ ORDER_DETAILS : references
    PRODUCT_SIZES ||--o{ ORDER_DETAILS : references
    ORDER_DETAILS ||--o{ ORDER_DETAIL_OPTIONS : contains
    PRODUCT_OPTIONS ||--o{ ORDER_DETAIL_OPTIONS : references
    ORDERS ||--o{ ORDER_STATUS_HISTORIES : tracks
    ORDERS ||--o{ NOTIFICATIONS : generates
```

### Veri Bütünlüğü ve Veritabanı Kuralları

- Primary Key ve Foreign Key tanımları
- Unique Index
- Filtered Unique Index
- Check Constraints
- Decimal Precision
- DeleteBehavior.Restrict
- Entity Configuration
- Transaction Management

Veritabanı seviyesinde negatif fiyat, geçersiz miktar, geçersiz sipariş türü ve tutarsız sipariş tutarı gibi durumların engellenmesi için Check Constraint tanımları kullanılmıştır.

### Transaction Yönetimi

Sipariş oluşturma sırasında;

- Müşteri kaydı
- Sipariş kaydı
- Sipariş kalemleri
- Ürün özelleştirmeleri
- İlk sipariş durum geçmişi

tek transaction kapsamında kaydedilmektedir.

İşlemlerden herhangi birinin başarısız olması durumunda Rollback gerçekleştirilerek veri bütünlüğü korunmaktadır.

Observer bildirimleri ana sipariş transaction'ı başarıyla tamamlandıktan sonra oluşturulmaktadır.

---

## 🌱 Seed Data

Uygulamanın geliştirme ortamında başlangıç verileri otomatik olarak oluşturulmaktadır.

| Veri | Başlangıç Kayıt Sayısı |
|---|---:|
| Categories | 8 |
| Products | 20 |
| ProductSizes | 38 |
| ProductOptions | 97 |
| Tables | 15 |
| Admin User | 1 |
| Admin Role | 1 |

Seed işlemleri idempotent olacak şekilde tasarlanmıştır. Uygulama tekrar çalıştırıldığında mevcut başlangıç kayıtlarının gereksiz yere çoğaltılması önlenmektedir.

Müşteri ve sipariş kayıtları ise müşteri arayüzündeki sipariş oluşturma işlemi sırasında meydana gelmektedir.

---

## 🔐 Güvenlik ve Validasyon

- ASP.NET Core Identity ile kimlik doğrulama
- Rol bazlı admin yetkilendirmesi
- Password Hashing
- Anti-Forgery Token
- FluentValidation ile DTO doğrulama
- Sunucu tarafında fiyat hesaplama
- QR kod ve aktif masa doğrulaması
- Session tabanlı sepet yönetimi
- User Secrets ile hassas bilgilerin korunması
- İş kurallarına uygun durum geçişleri
- Transaction ve hata yönetimi

---

## 📸 Proje Ekran Görüntüleri

### 🏠 Ana Sayfa

![Home Page](images/homepage.png)

### ☕ Ürün Listeleme

![Products](images/products.png)

### 🔍 Kategori Filtreleme

![Category Filter](images/products-category-filter.png)

### 🔎 Ürün Arama

![Product Search](images/products-search.png)

### 🥤 Ürün Detay

![Product Detail](images/product-detail.png)

### 🧩 Decorator Pattern – Ürün Özelleştirme

![Product Customization](images/product-customization.png)

### 🛒 Sepet Yönetimi

![Shopping Cart](images/cart.png)

### 🚚 Strategy Pattern – Teslimat Ücreti

![Delivery Fee](images/cart-delivery.png)

### Ücretsiz Teslimat

![Free Delivery](images/cart-free-delivery.png)

### Gel-Al Siparişi

![Pickup](images/cart-pickup.png)

### 📱 QR Masa Siparişi

![QR Checkout](images/qr-checkout.png)

### Sipariş Başarı Ekranı

![Order Success](images/qr-order-success.png)

### 🔐 Admin Giriş

![Admin Login](images/admin-login.png)

### 📂 Admin Kategori Yönetimi

![Category Management](images/admin-categories.png)

### Kategori Ekleme

![Create Category](images/admin-category-create.png)

### Kategori Güncelleme

![Edit Category](images/admin-category-edit.png)

### 📦 Admin Sipariş Yönetimi

![Order Management](images/admin-orders.png)

### Sipariş Filtreleme

![Order Filter](images/admin-order-filter.png)

### Sipariş Detay

![Order Detail](images/admin-order-detail.png)

### 🔄 State Pattern – Sipariş Durum Yönetimi

![Order State](images/admin-order-state.png)

### Sipariş Durum Geçmişi

![Order History](images/admin-order-history.png)

### State Pattern – Veritabanı Sonucu

![State Database Result](images/state-database-result.png)

### 🔔 Observer Pattern – Bildirim Kayıtları

![Observer Notifications](images/observer-notifications.png)

### QR Masa Siparişi – Admin Detay

![Table Order](images/admin-table-order.png)

### QR Masa Siparişi – Veritabanı Sonucu

![QR Database Result](images/qr-database-result.png)

### 🗄️ Veritabanı Diyagramı

![Database Diagram](images/database-diagram.png)

### Veritabanı Tabloları

![Database Tables](images/database-tables.png)

### Veritabanı Index Yapıları

![Database Indexes](images/database-indexes.png)

### Veritabanı Constraint Yapıları

![Database Constraints](images/database-constraints.png)

### Seed Data

![Seed Data](images/database-seed-data.png)

---

## 🧪 Örnek Test Senaryoları

| Test Senaryosu | Beklenen Sonuç |
|---|---|
| Ürün boyutu değiştirme | Ürün fiyatının yeniden hesaplanması |
| Ek malzeme seçimi | Ek ücretin ürün fiyatına dahil edilmesi |
| Aynı ürünün farklı özelleştirilmesi | Ayrı sepet kalemlerinin oluşturulması |
| 500 TL altı online sipariş | 40 TL teslimat ücreti |
| 500 TL ve üzeri online sipariş | Ücretsiz teslimat |
| Gel-al siparişi | Teslimat ücretinin sıfır olması |
| Geçerli QR kod | Siparişin ilgili masaya bağlanması |
| Geçersiz QR kod | Sipariş oluşturmanın engellenmesi |
| Pasif masa QR kodu | Sipariş oluşturmanın engellenmesi |
| Boş sepet | Sipariş oluşturmanın engellenmesi |
| Yeni sipariş | Üç Observer bildirim kaydının oluşturulması |
| Received → Preparing | Durum geçişinin gerçekleşmesi |
| Preparing → Ready | Durum geçişinin gerçekleşmesi |
| Ready → Delivered | Durum geçişinin gerçekleşmesi |
| Received → Delivered | Geçersiz durum geçişinin engellenmesi |
| Delivered → Preparing | Geçersiz durum geçişinin engellenmesi |
| İlişkili ürünü bulunan kategori silme | Silme işleminin engellenmesi |

---

## ⚙️ Kurulum ve Çalıştırma

### Gereksinimler

- .NET 8 SDK
- Visual Studio 2022 veya uyumlu IDE
- Microsoft SQL Server
- SQL Server Management Studio (isteğe bağlı)

### 1. Repository'yi klonlayın

```bash
git clone https://github.com/Elifnaz00/MyAcademy_CafeFlow.git
cd MyAcademy_CafeFlow
```

### 2. NuGet paketlerini yükleyin

```bash
dotnet restore
```

### 3. Veritabanı bağlantısını yapılandırın

`CafeFlow.Web/appsettings.json` dosyasındaki bağlantı bilgisini kendi SQL Server ortamınıza göre düzenleyin.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=CafeFlowDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 4. Admin bilgilerini yapılandırın

Visual Studio üzerinden `CafeFlow.Web` projesine sağ tıklayın ve **Manage User Secrets** seçeneğini açın.

```json
{
  "AdminSeed": {
    "Email": "admin@cafeflow.com",
    "Password": "YourStrongPassword123!"
  }
}
```

Örnek şifre yerine kendi güçlü şifrenizi belirleyin.

### 5. Migration işlemini gerçekleştirin

Package Manager Console üzerinden:

- Default Project: `CafeFlow.DataAccess`
- Startup Project: `CafeFlow.Web`

```powershell
Update-Database -Context CafeFlowContext
```

### 6. Uygulamayı çalıştırın

`CafeFlow.Web` projesini Development ortamında çalıştırın.

Başlangıç verileri ve admin hesabı seed işlemiyle otomatik olarak oluşturulacaktır.

### 7. Admin paneline erişin

```text
/Account/Login
```

User Secrets içerisinde belirlediğiniz admin bilgileriyle giriş yapabilirsiniz.

### 8. QR masa siparişini deneyin

SQL Server üzerinden aktif masaları listeleyin.

```sql
SELECT
    Id,
    TableNumber,
    QrCode,
    IsActive
FROM Tables
WHERE IsActive = 1;
```

Aktif bir masanın QR kodunu kullanarak aşağıdaki bağlantıyı tarayıcıda açın.

```text
https://localhost:PORT/Table/Scan?qrCode=YOUR_TABLE_QR_CODE
```

PORT ve QR kod değerlerini kendi çalışma ortamınıza göre düzenleyin.

---

## 🎓 Proje Kapsamında Kazanılan Deneyimler

- Design Patterns'in gerçek iş senaryolarında uygulanması
- Strategy ile değişebilir algoritmaların yönetilmesi
- Factory Method ile nesne oluşturma sorumluluğunun ayrılması
- Observer ile bağımsız bileşenlerin bilgilendirilmesi
- State ile durum geçişlerinin kontrol edilmesi
- Decorator ile dinamik özellik ve fiyat hesaplama
- Chain of Responsibility ile doğrulama zinciri oluşturulması
- SOLID prensiplerinin uygulanması
- Dependency Injection ile bağımlılıkların yönetilmesi
- Katmanlı mimari ile sorumlulukların ayrılması
- Repository ve Unit of Work kullanımı
- Transaction ile veri bütünlüğünün korunması
- ASP.NET Core Identity ile rol bazlı yetkilendirme
- Session tabanlı sepet yönetimi
- Entity Framework Core ile ilişkisel veritabanı tasarımı

---

## 📌 Proje Kapsamı

Bu proje eğitim ve tasarım desenlerinin uygulanması amacıyla geliştirilmiştir.

Gerçek ödeme altyapısı, kurye entegrasyonu ve harici SMS/e-posta servisleri proje kapsamına dahil edilmemiştir.

Bildirim süreçlerinde veritabanı tabanlı simülasyon kullanılmaktadır.

Projenin odağı daha fazla ekran oluşturmak değil; değişebilir iş kurallarını sürdürülebilir, test edilebilir ve genişletilebilir bir mimariyle çözmektir.

---

## 👩‍💻 Developer

**Elif Naz Demir**

Computer Engineer | .NET Developer

[![GitHub](https://img.shields.io/badge/GitHub-Elifnaz00-181717?style=for-the-badge&logo=github)](https://github.com/Elifnaz00)

---

⭐ Bu proje M&Y Yazılım Eğitim Akademi Danışmanlık kapsamında gerçekleştirilen 8. proje case çalışmasıdır.
