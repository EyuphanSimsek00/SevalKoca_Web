# 👗 Seval Koca - Kadın Giyim E-Ticaret Platformu

Modern, estetik ve akıcı bir kullanıcı deneyimi sunmak amacıyla tasarlanmış, uçtan uca dinamik kadın giyim mağazası web projesi. 

## ✨ Öne Çıkan Özellikler
* **Mobil Uyumluluk (Responsive):** Bootstrap 5 ile tüm cihazlarda kusursuz görünüm ve akıcı tasarım dili.
* **Gelişmiş Yetkilendirme ve Güvenlik:** Session tabanlı kimlik doğrulama, rol bazlı erişim kontrolü (Admin / Kullanıcı) ve sunucu taraflı matematiksel CAPTCHA doğrulaması.
* **Dinamik Sepet Yönetimi:** Pipe-delimited session tabanlı, hızlı ve esnek alışveriş sepeti mimarisi.
* **Akıllı Arayüz İşlemleri:** Türkçe yerel sıralama mantığıyla (`localeCompare('tr')`) sorunsuz çalışan istemci taraflı veri tablosu sıralayıcı.

## 💻 Kullanılan Teknolojiler
* **Backend:** ASP.NET Core MVC (C#)
* **Veritabanı:** MSSQL Server (ADO.NET)
* **Frontend:** Razor Views, JavaScript, Bootstrap 5

## 🚀 Kurulum ve Çalıştırma

# 1. Depoyu bilgisayarınıza klonlayın
git clone https://github.com/eyuphansimsek00/sevalkoca_web.git

# 2. Proje dizinine gidin ve gerekli .NET bağımlılıklarını yükleyin
cd sevalkoca_web
dotnet restore

# 3. appsettings.json dosyasından veritabanı bağlantı dizenizi (Connection String) güncelleyin.

# 4. Geliştirme sunucusunu başlatın
dotnet run

# 5. Tarayıcınızda terminalde belirtilen adrese (örn: http://localhost:5000) gidin.
