-- Seval Koca web sitesi: veritabanı kurulumu
--
-- Veritabanını Türkçe harmanlamayla oluşturur, tabloları kurar ve sitenin ürünleriyle doldurur.
-- Ürünler sitenin ilk haliyle aynıdır; görselleri wwwroot/assets altındaki fotoğraflardır.
--
-- Kullanıcı tablosu boş kurulur. Site ilk açılışta yönetici hesabını oluşturmanı ister;
-- parolalar düz metin değil, ASP.NET Core PasswordHasher özeti olarak saklanır.
--
-- Çalıştırma: SQL Server Management Studio'da açıp çalıştırın ya da
--   sqlcmd -S . -E -f 65001 -i veritabani\kurulum.sql

-- Veritabanı zaten varsa içindeki veriyi ezmemek için hiçbir şey yapmadan duruyorum
IF DB_ID(N'SevalKocaDatabase') IS NOT NULL
BEGIN
    RAISERROR(N'SevalKocaDatabase veritabanı zaten var; kurulum yapılmadı.', 16, 1);
    SET NOEXEC ON;
END
GO

CREATE DATABASE [SevalKocaDatabase] COLLATE Turkish_CI_AS;
GO

USE [SevalKocaDatabase];
GO

CREATE TABLE [Kategoriler] (
    [KategoriID]  INT IDENTITY(1,1) PRIMARY KEY,
    [KategoriAdi] NVARCHAR(100) NOT NULL
);
GO

INSERT INTO [Kategoriler] ([KategoriAdi]) VALUES (N'Üst Giyim'), (N'Alt Giyim'), (N'Aksesuar');
GO

CREATE TABLE [Urunler] (
    [UrunID]        INT IDENTITY(1,1) PRIMARY KEY,
    [KategoriID]    INT NULL,
    [UrunAdi]       NVARCHAR(150) NOT NULL,
    [Fiyat]         DECIMAL(10,2) NOT NULL,
    [Aciklama]      NVARCHAR(MAX) NULL,
    [GorselURL]     NVARCHAR(255) NULL,
    [StokMiktari]   INT NULL DEFAULT 0,
    [EklenmeTarihi] DATETIME NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_Urunler_Kategoriler] FOREIGN KEY ([KategoriID]) REFERENCES [Kategoriler] ([KategoriID])
);
GO

INSERT INTO [Urunler] ([KategoriID], [UrunAdi], [Fiyat], [Aciklama], [GorselURL], [StokMiktari]) VALUES
 (1, N'Parlak Bordo Krokodil Dokulu Kısa Deri Ceket', 3499.00, N'Özel krokodil dokulu, iddialı tasarım.', N'assets/ceket.jpg', 15),
 (1, N'Deri Takım', 1599.00, N'Özel tasarım deri Takım', N'assets/takim.jpg', 15),
 (2, N'Kahverengi Pantolon', 999.99, N'Kumaş havadar ve esnek pantolon', N'assets/pantolon.jpg', 15),
 (1, N'Pileli Siyah Etek', 1099.99, N'Esnek Pileli ve rahat tasarımlı etek', N'assets/yeni-urun.jpg', 10),
 (1, N'Kahverengi Tayt', 1749.99, NULL, N'assets/Kahverengi-Tayt.jpg', 15),
 (2, N'Kırmızı Deri Pantolon', 2999.99, NULL, N'assets/Kırmızı-Deri-Pantolon.jpg', 15),
 (3, N'Kahverengi Çanta', 5999.99, N'Estetik ve göz hitabına uygun tasarım.', N'assets/aksesuar.jpg', 15),
 (2, N'Yeşil Etek', 2299.00, N'Doğanın en zarif tonlarını üzerinizde taşımaya hazır olun! Yeni sezonun favorisi olan Yeşil Etek, günlük stilinize taptaze ve dinamik bir dokunuş katar.', N'assets/yesil-etek.jpg', 14),
 (3, N'Kahverengi Altın Tokalı Kemer', 759.99, N'Sade ve modern çizgilerin buluştuğu bu kahverengi kemer, stilinize sofistike bir dokunuş katmak için tasarlandı. ', N'assets/kemer.jpg', 15),
 (3, N'Kolye', 659.99, N'Boynunuzda adeta yokmuş gibi duran bu zarif tasarımlı kolye, günlük stilinizin vazgeçilmez bir parçası olmaya aday.', N'assets/kolye.jpg', 15);
GO

-- Kullanıcılar: parola sütunu düz metin değil, özet (SifreHash). Tablo boş kurulur; ilk yönetici site açılışında oluşturulur.
CREATE TABLE [Kullanicilar] (
    [KullaniciID] INT IDENTITY(1,1) PRIMARY KEY,
    [Ad]          NVARCHAR(100) NOT NULL,
    [Soyad]       NVARCHAR(100) NOT NULL,
    [Email]       NVARCHAR(200) NOT NULL UNIQUE,
    [SifreHash]   NVARCHAR(255) NOT NULL,
    [Rol]         NVARCHAR(20)  NULL DEFAULT N'User',
    [KayitTarihi] DATETIME NULL DEFAULT GETDATE()
);
GO

SET NOEXEC OFF;
GO
