# Seval Koca · Kadın Giyim E-Ticaret Sitesi

[![Derleme](https://github.com/EyuphanSimsek00/SevalKoca_Web/actions/workflows/ci.yml/badge.svg)](https://github.com/EyuphanSimsek00/SevalKoca_Web/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-5C2D91)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927)
![Lisans](https://img.shields.io/badge/lisans-MIT-blue)

Kadın giyim mağazası için yapılmış, ürün listeleme, arama, üyelik, sepet ve yönetim paneli içeren bir e-ticaret sitesi. Ürün fotoğrafları ve marka adı Seval Koca'ya aittir (aşağıdaki Lisans bölümüne bakın).

> **In English:** An e-commerce site for a women's clothing store, built with ASP.NET Core MVC (.NET 10) and SQL Server through ADO.NET. It has category browsing with sorting, product search, product pages with size selection, a session-based cart, registration with a math CAPTCHA, role-based access (Admin / User) and an admin panel for managing products. Passwords are stored as salted hashes, every state-changing request requires an antiforgery token, and the first administrator is created on first launch instead of shipping a default password. The checkout page is a UI mock-up and takes no payment. The product photos and the brand name belong to Seval Koca and are not covered by the MIT license; the interface is in Turkish.

<p align="center">
  <img src="docs/ekranlar/ana-sayfa.png" width="720" alt="Ana sayfa: vitrin, kategoriler ve en yeni ürünler">
</p>

## Özellikler

- **Kategoriler ve sıralama:** Üst giyim, alt giyim ve aksesuar sayfaları. Fiyata (artan, azalan) ya da isme (A-Z) göre sıralanır; varsayılan en yeni ürünler önde.
- **Arama:** Üst çubuktan ürün adına göre arama.
- **Ürün sayfası:** Açıklama, fiyat ve beden seçimi.
- **Sepet:** Oturumda tutulur; 20 dakika işlem yapılmazsa oturum kapanır.
- **Üyelik:** Kayıt sırasında basit bir toplama sorusu (CAPTCHA) sorulur. İki rol vardır: Admin ve User.
- **Yönetim paneli:** Yalnızca Admin görür. Ürün ekleme, düzenleme ve silme; tablo sütunlarına tıklayarak Türkçe sıralamayla sıralama.
- **Ödeme sayfası:** Arayüz maketidir. Sayfada demo uyarısı vardır; kart bilgileri sunucuya gönderilmez.

<p align="center">
  <img src="docs/ekranlar/kategori.png" width="360" alt="Kategori sayfası">
  <img src="docs/ekranlar/urun-detay.png" width="360" alt="Ürün sayfası">
</p>
<p align="center">
  <img src="docs/ekranlar/yonetim-paneli.png" width="520" alt="Ürün yönetim paneli">
</p>

## Güvenlik

- **Parolalar düz metin saklanmaz.** ASP.NET Core `PasswordHasher` ile tuzlu özet olarak saklanır; giriş sırasında özet doğrulanır.
- **Hazır yönetici parolası yok.** Kurulum betiği kullanıcı eklemez. Sistemde yönetici yokken site giriş sayfasını açmaz, ilk yöneticiyi oluşturma sayfasına yönlendirir; yönetici oluşunca o sayfa kapanır.
- **Antiforgery:** Veriyi değiştiren (POST) bütün isteklerde token zorunludur. Ürün silme ve sepetten çıkarma bağlantıyla değil, POST formuyla yapılır.
- **Yetki kontrolü** her yönetici işleminde sunucuda yapılır; normal kullanıcı yönetim sayfalarını açamaz.
- **Bütün SQL sorguları parametrelidir.** Girişte kullanıcı olmasa da aynı maliyetli parola doğrulaması yapılır; böylece yanıt süresinden hangi e-postaların kayıtlı olduğu anlaşılmaz.
- Depoda parola, bağlantı sırrı ya da gerçek müşteri verisi yoktur. Bağlantı Windows kimlik doğrulamasıyla yapılır.

## Teknik yapı

| Katman | Kullanılan |
|---|---|
| Web | ASP.NET Core MVC, Razor görünümleri |
| Veri erişimi | ADO.NET (Microsoft.Data.SqlClient) |
| Veritabanı | Microsoft SQL Server |
| Ön yüz | Bootstrap 5, Font Awesome, küçük JavaScript parçaları |
| Hedef | .NET 10 |

```
SevalKocaApp/
├── Controllers/   HomeController: bütün sayfalar, giriş, sepet, yönetim işlemleri
├── Models/        Urun, hata modeli
├── Views/         Razor sayfaları
└── wwwroot/       CSS, JavaScript, ürün fotoğrafları (assets)
veritabani/
└── kurulum.sql    Veritabanını, tabloları ve sitenin ürünlerini kurar
```

## Kurulum

Gerekenler: [.NET 10 SDK](https://dotnet.microsoft.com/download) ve SQL Server (Express ya da Developer).

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/EyuphanSimsek00/SevalKoca_Web.git
   cd SevalKoca_Web
   ```
2. Veritabanını kurun:
   ```bash
   sqlcmd -S . -E -f 65001 -i veritabani\kurulum.sql
   ```
   SQL Server Express kullanıyorsanız `-S .\SQLEXPRESS` yazın. Betik, veritabanı zaten varsa hiçbir şeyi değiştirmeden durur.
3. Express kullanıyorsanız `SevalKocaApp/appsettings.json` içindeki `Server=.` değerini `Server=.\SQLEXPRESS` yapın.
4. Siteyi başlatın:
   ```bash
   dotnet run --project SevalKocaApp
   ```
5. Tarayıcıda terminalde yazan adresi açın. İlk açılışta yönetici hesabını oluşturmanız istenir (parola en az 8 karakter).

## Bilinen sınırlar

- Sipariş ve ödeme yoktur; "Satın Al" sayfası bir maket olarak durur.
- Giriş denemelerinde bekleme ya da hesap kilidi yoktur.
- Oturum kimliği girişte yenilenmez (oturum tabanlı kimlik doğrulama kullanılıyor); çerez tabanlı kimlik doğrulamaya geçmek bunu kapatır.
- İlk yönetici oluşturulana kadar kurulum sayfası herkese açıktır. Siteyi internete açmadan önce yöneticiyi oluşturun.
- Eski şemayla kurulmuş bir veritabanı (düz metin `Sifre` sütunu) bu sürümle çalışmaz; `veritabani/kurulum.sql` ile yeniden kurun ya da kullanıcı tablosunu `SifreHash` sütununa çevirin.
- Sepet oturumda tutulur, veritabanına yazılmaz.

## Lisans

Kod [MIT](LICENSE) lisanslıdır. © Eyüphan Şimşek

MIT lisansı yalnızca kodu kapsar. `SevalKocaApp/wwwroot/assets` altındaki ürün fotoğrafları ve "Seval Koca" adı marka sahibine aittir; izinsiz kopyalanamaz, değiştirilemez ya da başka bir yerde kullanılamaz.
