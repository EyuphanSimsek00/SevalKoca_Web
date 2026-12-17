-- Seval Koca web sitesi: veritabanı kurulumu
--
-- Veritabanını Türkçe harmanlamayla oluşturur, tabloları kurar ve örnek ürünlerle doldurur.
-- Ürün adları, fiyatlar ve açıklamalar örnektir; görseller assets/urunler altındaki çizimlerdir.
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
 (1, N'Bordo Kısa Ceket',       3499.00, N'Parlak dokulu kumaştan, kısa kesim ceket. Astarlı ve tek sıra düğmeli.', N'assets/urunler/ceket-bordo.svg', 15),
 (1, N'Deri Takım',             1599.00, N'Ceket ve etekten oluşan iki parçalı takım. Birlikte ya da ayrı giyilebilir.', N'assets/urunler/takim.svg', 15),
 (2, N'Kahverengi Pantolon',     999.99, N'Yüksek belli, düz paça pantolon. Günlük kullanıma uygun.', N'assets/urunler/pantolon-kahve.svg', 15),
 (2, N'Pileli Siyah Etek',      1099.99, N'Diz altı boyunda, pileli etek. Belde gizli fermuar.', N'assets/urunler/etek-siyah.svg', 10),
 (2, N'Kahverengi Tayt',        1749.99, N'Esnek kumaşlı, belden lastikli tayt.', N'assets/urunler/tayt.svg', 15),
 (2, N'Kırmızı Pantolon',       2999.99, N'Dar kesim, canlı renkli pantolon.', N'assets/urunler/pantolon-kirmizi.svg', 15),
 (3, N'Kahverengi Çanta',       5999.99, N'Orta boy, tek saplı çanta. İç cepli.', N'assets/urunler/canta.svg', 15),
 (2, N'Yeşil Etek',             2299.00, N'Kalem kesim, dizüstü boyunda etek.', N'assets/urunler/etek-yesil.svg', 14),
 (3, N'Altın Tokalı Kemer',      759.99, N'Geniş kemer, altın renkli toka.', N'assets/urunler/kemer.svg', 15),
 (3, N'İnce Zincirli Kolye',     659.99, N'İnce zincirli, tek taşlı kolye.', N'assets/urunler/kolye.svg', 15);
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
