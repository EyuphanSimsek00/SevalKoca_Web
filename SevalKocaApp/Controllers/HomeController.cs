
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SevalKocaApp.Models;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http; // Session işlemleri için gerekli kütüphane

namespace SevalKocaApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString;

        // Parolalar düz metin değil, tuzlu PBKDF2 özeti olarak saklanır. ASP.NET Core'un hazır hasher'ı;
        // özetin içinde algoritma sürümü de durduğu için ileride tekrar sayısı artırılsa eski kayıtlar doğrulanmaya devam eder.
        private static readonly PasswordHasher<object> _parolaHasher = new PasswordHasher<object>();

        // appsettings.json dosyasından veritabanı yolumuzu çekiyoruz
        public HomeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // Ana Sayfa (Index.cshtml) Yüklendiğinde Çalışacak Metot
        public IActionResult Index()
        {
            List<Urun> urunler = new List<Urun>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                // Sadece son eklenen 4 ürünü çek
                string query = "SELECT TOP 4 UrunID, UrunAdi, Fiyat, GorselURL FROM Urunler ORDER BY UrunID DESC";
                
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Urun u = new Urun();
                            u.UrunID = Convert.ToInt32(reader["UrunID"]);
                            u.UrunAdi = reader["UrunAdi"].ToString();
                            u.Fiyat = Convert.ToDecimal(reader["Fiyat"]);
                            u.GorselURL = reader["GorselURL"].ToString();
                            urunler.Add(u);
                        }
                    }
                }
            }
            return View(urunler);
        }

        // ==========================================
        //  ARAMA METODU
        // ==========================================

        // ARAMA: Navbar'daki arama ikonundan gelen arama sorgusunu işler
        public IActionResult Ara(string q)
        {
            List<Urun> sonuclar = new List<Urun>();

            // Arama terimi boş değilse sorguyu çalıştır
            if (!string.IsNullOrWhiteSpace(q))
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    // LIKE '%aranan%' mantığıyla ürün adına göre arama
                    string query = "SELECT UrunID, UrunAdi, Fiyat, GorselURL FROM Urunler WHERE UrunAdi LIKE @aranan";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@aranan", "%" + q + "%");
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Urun u = new Urun();
                                u.UrunID = Convert.ToInt32(reader["UrunID"]);
                                u.UrunAdi = reader["UrunAdi"].ToString();
                                u.Fiyat = Convert.ToDecimal(reader["Fiyat"]);
                                u.GorselURL = reader["GorselURL"].ToString();
                                sonuclar.Add(u);
                            }
                        }
                    }
                }
            }

            // Aranan kelimeyi View'da gösterebilmek için ViewBag'e yazıyoruz
            ViewBag.AramaTerimi = q;
            return View(sonuclar);
        }

        // ==========================================
        //  KATEGORİ SAYFASI (DİNAMİK FİLTRELEME + SIRALAMA)
        // ==========================================

        // Kategori Sayfasına Yönlendirme Metodu (Dinamik KategoriID + Sıralama desteği)
        public IActionResult Kategori(int? id, string siralama)
        {
            List<Urun> kategoriUrunleri = new List<Urun>();
            string kategoriAdi = "TÜM ÜRÜNLER";

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                // 1. Eğer kategori ID geliyorsa, o kategorinin adını çek
                if (id.HasValue)
                {
                    string kategoriQuery = "SELECT KategoriAdi FROM Kategoriler WHERE KategoriID = @katId";
                    using (SqlCommand katCmd = new SqlCommand(kategoriQuery, con))
                    {
                        katCmd.Parameters.AddWithValue("@katId", id.Value);
                        con.Open();
                        object sonuc = katCmd.ExecuteScalar();
                        if (sonuc != null)
                        {
                            kategoriAdi = sonuc.ToString().ToUpper();
                        }
                        con.Close();
                    }
                }

                // 2. Ürünleri çek (filtreli veya filtresiz)
                string query = "SELECT UrunID, UrunAdi, Fiyat, GorselURL FROM Urunler";

                if (id.HasValue)
                {
                    query += " WHERE KategoriID = @katId";
                }

                // Sıralama parametresine göre ORDER BY ekle
                switch (siralama)
                {
                    case "FiyatArtan":
                        query += " ORDER BY Fiyat ASC";
                        break;
                    case "FiyatAzalan":
                        query += " ORDER BY Fiyat DESC";
                        break;
                    case "IsimAZ":
                        query += " ORDER BY UrunAdi ASC";
                        break;
                    default:
                        query += " ORDER BY UrunID DESC"; // Varsayılan: en yeni önce
                        break;
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (id.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@katId", id.Value);
                    }

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Urun u = new Urun();
                            u.UrunID = Convert.ToInt32(reader["UrunID"]);
                            u.UrunAdi = reader["UrunAdi"].ToString();
                            u.Fiyat = Convert.ToDecimal(reader["Fiyat"]);
                            u.GorselURL = reader["GorselURL"].ToString();
                            kategoriUrunleri.Add(u);
                        }
                    }
                }
            }

            // View'a gönderilecek bilgiler
            ViewBag.KategoriAdi = kategoriAdi;
            ViewBag.SeciliKategoriID = id;
            ViewBag.SeciliSiralama = siralama;
            return View(kategoriUrunleri);
        }

        // ==========================================
        //  ÜRÜN DETAY SAYFASI (DİNAMİK AÇIKLAMA DESTEKLİ)
        // ==========================================

        // Ürün Detay Sayfasına Yönlendirme Metodu
        public IActionResult UrunDetay(int id)
        {
            // 1. GÜVENLİK: Eğer linkte ID numarası yoksa, direkt ana sayfaya yolla.
            if (id == 0) 
            {
                return RedirectToAction("Index"); 
            }

            Urun secilenUrun = null; // Başlangıçta boş bırakıyoruz.

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                // Aciklama sütunu da sorguya eklendi (dinamik açıklama için)
                string query = "SELECT UrunID, UrunAdi, Fiyat, GorselURL, Aciklama FROM Urunler WHERE UrunID = @gelenId";
                
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@gelenId", id);
                    
                    con.Open();
                    
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) // Veritabanında eşleşen ürün bulunduysa:
                        {
                            secilenUrun = new Urun();
                            secilenUrun.UrunID = Convert.ToInt32(reader["UrunID"]);
                            secilenUrun.UrunAdi = reader["UrunAdi"].ToString();
                            secilenUrun.Fiyat = Convert.ToDecimal(reader["Fiyat"]);
                            secilenUrun.GorselURL = reader["GorselURL"].ToString();
                            secilenUrun.Aciklama = reader["Aciklama"]?.ToString();
                        }
                    }
                }
            }

            // 2. GÜVENLİK: Veritabanında bu ID'ye sahip bir ürün yoksa, yine sayfayı çökertme, ana sayfaya yolla.
            if (secilenUrun == null)
            {
                return RedirectToAction("Index");
            }

            // Her şey yolundaysa, bulduğun ürünü HTML'e (View'a) gönder.
            return View(secilenUrun);
        }

        // ==========================================
        //  ADMİN: ÜRÜN EKLEME (KATEGORİ DROPDOWN DESTEKLİ)
        // ==========================================

        // ADMIN: Ürün Ekleme Sayfasını Açan Metot (GET)
        public IActionResult UrunEkle()
        {
            // 🔒 KORUMA KALKANI: Sadece Admin rolündeki kullanıcı erişebilir
            if (HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login");
            }

            // Kategoriler tablosundan tüm kategorileri çekip ViewBag ile View'a gönderiyoruz
            List<dynamic> kategoriler = new List<dynamic>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT KategoriID, KategoriAdi FROM Kategoriler";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            kategoriler.Add(new
                            {
                                KategoriID = Convert.ToInt32(reader["KategoriID"]),
                                KategoriAdi = reader["KategoriAdi"].ToString()
                            });
                        }
                    }
                }
            }

            ViewBag.Kategoriler = kategoriler;
            return View();
        }

        // ADMIN: Formdan Gelen Verileri SQL'e Kaydeden Metot (POST)
        [HttpPost]
        public IActionResult UrunEkle(Urun yeniUrun)
        {
            // 🔒 KORUMA KALKANI: Sadece Admin rolündeki kullanıcı erişebilir
            if (HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login");
            }

            // Basit bir doğrulama: Model boş değilse işlemleri yap
            if (yeniUrun != null)
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    // SQL Ekleme Sorgumuz — KategoriID artık formdan geliyor (hardcoded değil)
                    string query = "INSERT INTO Urunler (KategoriID, UrunAdi, Fiyat, GorselURL, Aciklama, StokMiktari, EklenmeTarihi) " +
                                   "VALUES (@kategoriId, @urunAdi, @fiyat, @gorselUrl, @aciklama, 15, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Formdan gelen dinamik verileri sorgumuza güvenli bir şekilde bağlıyoruz
                        cmd.Parameters.AddWithValue("@kategoriId", yeniUrun.KategoriID);
                        cmd.Parameters.AddWithValue("@urunAdi", yeniUrun.UrunAdi);
                        cmd.Parameters.AddWithValue("@fiyat", yeniUrun.Fiyat);
                        cmd.Parameters.AddWithValue("@gorselUrl", yeniUrun.GorselURL ?? "assets/ceket.jpg");
                        cmd.Parameters.AddWithValue("@aciklama", yeniUrun.Aciklama ?? (object)DBNull.Value);

                        con.Open();
                        cmd.ExecuteNonQuery(); // Sorguyu çalıştır ve SQL'e satırı ekle
                    }
                }
            }

            // Ürün başarıyla eklendikten sonra kullanıcıyı otomatik olarak Yönetim Paneli'ne fırlat
            return RedirectToAction("UrunYonetimi");
        }

        // ADMIN: Ürün Düzenleme Sayfasını Açan Metot (GET)
        [HttpGet]
        public IActionResult UrunDuzenle(int id)
        {
            if (HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login");
            }

            List<dynamic> kategoriler = new List<dynamic>();
            Urun urun = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                // Kategorileri çek
                string catQuery = "SELECT KategoriID, KategoriAdi FROM Kategoriler";
                using (SqlCommand cmdCat = new SqlCommand(catQuery, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmdCat.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            kategoriler.Add(new { KategoriID = Convert.ToInt32(reader["KategoriID"]), KategoriAdi = reader["KategoriAdi"].ToString() });
                        }
                    }
                    con.Close();
                }

                // Ürün bilgilerini çek
                string urunQuery = "SELECT * FROM Urunler WHERE UrunID = @id";
                using (SqlCommand cmdUrun = new SqlCommand(urunQuery, con))
                {
                    cmdUrun.Parameters.AddWithValue("@id", id);
                    con.Open();
                    using (SqlDataReader reader = cmdUrun.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            urun = new Urun
                            {
                                UrunID = Convert.ToInt32(reader["UrunID"]),
                                UrunAdi = reader["UrunAdi"].ToString(),
                                KategoriID = Convert.ToInt32(reader["KategoriID"]),
                                Fiyat = Convert.ToDecimal(reader["Fiyat"]),
                                Aciklama = reader["Aciklama"] != DBNull.Value ? reader["Aciklama"].ToString() : null,
                                GorselURL = reader["GorselURL"].ToString(),
                                StokMiktari = Convert.ToInt32(reader["StokMiktari"])
                            };
                        }
                    }
                    con.Close();
                }
            }

            if (urun == null)
            {
                return RedirectToAction("UrunYonetimi");
            }

            ViewBag.Kategoriler = kategoriler;
            return View(urun);
        }

        // ADMIN: Ürün Güncellemesini SQL'e Yazan Metot (POST)
        [HttpPost]
        public IActionResult UrunDuzenle(Urun guncelUrun)
        {
            if (HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login");
            }

            if (guncelUrun != null)
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    string query = "UPDATE Urunler SET UrunAdi=@ad, KategoriID=@kategori, Fiyat=@fiyat, Aciklama=@aciklama, GorselURL=@gorsel, StokMiktari=@stok WHERE UrunID=@id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", guncelUrun.UrunID);
                        cmd.Parameters.AddWithValue("@ad", guncelUrun.UrunAdi);
                        cmd.Parameters.AddWithValue("@kategori", guncelUrun.KategoriID);
                        cmd.Parameters.AddWithValue("@fiyat", guncelUrun.Fiyat);
                        cmd.Parameters.AddWithValue("@aciklama", guncelUrun.Aciklama ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@gorsel", guncelUrun.GorselURL ?? "assets/ceket.jpg");
                        cmd.Parameters.AddWithValue("@stok", guncelUrun.StokMiktari > 0 ? guncelUrun.StokMiktari : 15);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            return RedirectToAction("UrunYonetimi");
        }

        // ==========================================
        //  ADMİN: ÜRÜN YÖNETİM PANELİ
        // ==========================================

        // ADMIN: Tüm Ürünleri Tablo Halinde Listeleyen Yönetim Sayfası
        public IActionResult UrunYonetimi()
        {
            // 🔒 KORUMA KALKANI: Sadece Admin rolündeki kullanıcı erişebilir
            if (HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login");
            }

            List<Urun> urunler = new List<Urun>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT UrunID, UrunAdi, Fiyat, GorselURL FROM Urunler";
                
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Urun u = new Urun();
                            u.UrunID = Convert.ToInt32(reader["UrunID"]);
                            u.UrunAdi = reader["UrunAdi"].ToString();
                            u.Fiyat = Convert.ToDecimal(reader["Fiyat"]);
                            u.GorselURL = reader["GorselURL"].ToString();
                            urunler.Add(u);
                        }
                    }
                }
            }
            return View(urunler);
        }

        // ADMIN: Seçilen Ürünü Veritabanından Silen Metot
        // Silme GET ile yapılırsa bir bağlantıya tıklatılarak ürün sildirilebilir; bu yüzden yalnızca POST.
        [HttpPost]
        public IActionResult UrunSil(int id)
        {
            // 🔒 KORUMA KALKANI: Sadece Admin rolündeki kullanıcı erişebilir
            if (HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login");
            }

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                // SQL Delete Sorgusu: Sadece tıklanan ID'ye sahip ürünü sil
                string query = "DELETE FROM Urunler WHERE UrunID = @gelenId";
                
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@gelenId", id);
                    con.Open();
                    cmd.ExecuteNonQuery(); // Sorguyu çalıştır
                }
            }

            // Silme işlemi bittikten sonra sayfayı tazelemek için tekrar listeye geri dön
            return RedirectToAction("UrunYonetimi");
        }

        // ==========================================
        //  OTURUM YÖNETİMİ METOTLARI (LOGIN / KAYIT OL / LOGOUT)
        // ==========================================

        // LOGIN: Giriş Sayfasını Açan Metot (GET)
        public IActionResult Login()
        {
            // Yönetici yoksa giriş yapılacak kimse de yok; ilk kurulum sayfasına yönlendiriyorum
            if (!YoneticiVarMi()) return RedirectToAction("Kurulum");

            // Matematiksel CAPTCHA: 1-10 arası iki rastgele sayı üret
            Random rnd = new Random();
            int sayi1 = rnd.Next(1, 11);
            int sayi2 = rnd.Next(1, 11);
            int toplam = sayi1 + sayi2;

            // Doğru cevabı güvenli Session'a kaydet (kullanıcı göremez)
            HttpContext.Session.SetInt32("CaptchaCevap", toplam);

            // Görüntenenecek soruyu ViewBag ile View'a ilet
            ViewBag.CaptchaSorusu = $"{sayi1} + {sayi2} kaçtır?";

            return View();
        }

        // Kullanıcı bulunamadığında da aynı maliyetli doğrulamayı yapıyorum; yoksa yanıt süresinden hangi e-postaların
        // kayıtlı olduğu anlaşılırdı.
        private static readonly string _sahteOzet = _parolaHasher.HashPassword(null, "sahte-parola");

        private static bool ParolaDogruMu(string kayit, string girilen)
        {
            bool sahte = string.IsNullOrEmpty(kayit);
            if (sahte) kayit = _sahteOzet;
            if (string.IsNullOrEmpty(girilen)) return false;

            // Doğrulama her durumda çalışıyor (sonucu önce hesaplıyorum); sahte kayıt için sonuç yine de false
            bool eslesti = _parolaHasher.VerifyHashedPassword(null, kayit, girilen) != PasswordVerificationResult.Failed;
            return eslesti && !sahte;
        }

        // KURULUM: Sistemde hiç yönetici yokken ilk yöneticiyi oluşturan sayfa.
        // Kurulum betiği hazır bir yönetici parolası eklemiyor; yönetici varsa bu sayfa kapalıdır.
        private bool YoneticiVarMi()
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Kullanicilar WHERE Rol = 'Admin'", con))
            {
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public IActionResult Kurulum()
        {
            if (YoneticiVarMi()) return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        public IActionResult Kurulum(string ad, string soyad, string email, string sifre)
        {
            if (YoneticiVarMi()) return RedirectToAction("Login");

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(sifre) || sifre.Length < 8)
            {
                ViewBag.Hata = "Ad ve e-posta boş olamaz, parola en az 8 karakter olmalı.";
                return View();
            }

            using (SqlConnection con = new SqlConnection(_connectionString))
            // Başka biri aynı anda yönetici oluşturmuşsa ikinci bir yönetici eklenmesin diye koşulu SQL'in içinde de koyuyorum
            using (SqlCommand cmd = new SqlCommand(
                @"IF NOT EXISTS (SELECT 1 FROM Kullanicilar WHERE Rol = 'Admin')
                  INSERT INTO Kullanicilar (Ad, Soyad, Email, SifreHash, Rol, KayitTarihi)
                  VALUES (@ad, @soyad, @email, @sifre, 'Admin', GETDATE())", con))
            {
                cmd.Parameters.AddWithValue("@ad", ad);
                cmd.Parameters.AddWithValue("@soyad", soyad ?? "");
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@sifre", _parolaHasher.HashPassword(null, sifre));
                con.Open();
                try
                {
                    // Koşul sağlanmazsa (aynı anda başka biri yönetici oluşturduysa) satır eklenmez ve sayı 1 olmaz
                    if (cmd.ExecuteNonQuery() != 1) return RedirectToAction("Login");
                }
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                {
                    // E-posta sütunu benzersiz; bu adresle zaten bir hesap var
                    ViewBag.Hata = "Bu e-posta adresiyle zaten bir hesap kayıtlı.";
                    return View();
                }
            }

            return RedirectToAction("Login");
        }

        // LOGIN: Veritabanı Tabanlı Giriş Kontrolü (POST)
        [HttpPost]
        public IActionResult Login(string email, string sifre)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                // Kullanıcılar tablosundan email ve şifre eşleşmesi kontrol ediliyor
                // Özet SQL'de karşılaştırılamaz; e-postayla kaydı alıp parolayı kodda doğruluyorum
                string query = "SELECT KullaniciID, Ad, Soyad, Rol, SifreHash FROM Kullanicilar WHERE Email = @email";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@email", email ?? "");
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool kullaniciVar = reader.Read();
                        if (ParolaDogruMu(kullaniciVar ? reader["SifreHash"].ToString() : null, sifre) && kullaniciVar)
                        {
                            // Giriş öncesi oturumda kalan (örneğin sepet dışındaki) değerleri atıyorum. Not: bu oturum
                            // kimliğini yenilemez; tam koruma için çerez tabanlı kimlik doğrulamaya geçilebilir.
                            HttpContext.Session.Clear();

                            // Bilgiler doğruysa Session'a kullanıcı bilgilerini kaydet
                            HttpContext.Session.SetString("GirisYapildi", "Evet");
                            HttpContext.Session.SetString("KullaniciAd", reader["Ad"].ToString());
                            HttpContext.Session.SetString("KullaniciSoyad", reader["Soyad"].ToString());
                            HttpContext.Session.SetString("KullaniciRol", reader["Rol"].ToString());
                            HttpContext.Session.SetInt32("KullaniciID", Convert.ToInt32(reader["KullaniciID"]));

                            // Rol kontrolü: Admin ise panele, User ise ana sayfaya yönlendir
                            if (reader["Rol"].ToString() == "Admin")
                            {
                                return RedirectToAction("UrunYonetimi");
                            }
                            return RedirectToAction("Index");
                        }
                    }
                }
            }

            // Hatalıysa ekranda gösterilecek mesajı yükle
            ViewBag.HataMesaji = "E-posta veya şifre hatalı!";
            return View();
        }

        // KAYIT OL: Yeni Kullanıcı Kaydı (POST)
        [HttpPost]
        public IActionResult KayitOl(string ad, string soyad, string email, string sifre, int KullaniciCaptchaCevabi)
        {
            // ==========================================
            //  CAPTCHA DOGRULAMASI (ilk şey bu!)
            // ==========================================
            int? dogruCevap = HttpContext.Session.GetInt32("CaptchaCevap");
            if (dogruCevap == null || KullaniciCaptchaCevabi != dogruCevap.Value)
            {
                ViewBag.KayitHata = "Güvenlik sorusunu yanlış cevapladınız! Lütfen tekrar deneyin.";
                ViewBag.AktifSekme = "kayit";

                // Yeni bir CAPTCHA sorusu üret ve tekrar sayfaya gönder
                Random rnd = new Random();
                int sayi1 = rnd.Next(1, 11);
                int sayi2 = rnd.Next(1, 11);
                HttpContext.Session.SetInt32("CaptchaCevap", sayi1 + sayi2);
                ViewBag.CaptchaSorusu = $"{sayi1} + {sayi2} kaçtır?";

                return View("Login");
            }

            // Basit doğrulama
            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(sifre))
            {
                ViewBag.KayitHata = "Tüm alanları doldurun!";
                ViewBag.AktifSekme = "kayit"; // Kayıt sekmesini açık tut
                return View("Login");
            }

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                // Önce bu e-posta ile kayıtlı kullanıcı var mı kontrol et
                string kontrolQuery = "SELECT COUNT(*) FROM Kullanicilar WHERE Email = @email";
                using (SqlCommand kontrolCmd = new SqlCommand(kontrolQuery, con))
                {
                    kontrolCmd.Parameters.AddWithValue("@email", email);
                    con.Open();
                    int kayitliMi = (int)kontrolCmd.ExecuteScalar();
                    con.Close();

                    if (kayitliMi > 0)
                    {
                        ViewBag.KayitHata = "Bu e-posta adresi zaten kayıtlı!";
                        ViewBag.AktifSekme = "kayit";
                        return View("Login");
                    }
                }

                // Yeni kullanıcıyı veritabanına ekle (Rol varsayılan olarak "User")
                string query = "INSERT INTO Kullanicilar (Ad, Soyad, Email, SifreHash, Rol, KayitTarihi) " +
                               "VALUES (@ad, @soyad, @email, @sifre, 'User', GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@soyad", soyad);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@sifre", _parolaHasher.HashPassword(null, sifre));

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // Kayıt başarılı, giriş sayfasına yönlendir ve başarı mesajı göster
            ViewBag.BasariMesaji = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
            return View("Login");
        }

        // LOGOUT: Oturumu Tamamen Temizleme ve Çıkış Yapma
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Hafızadaki oturum verilerini sıfırla
            return RedirectToAction("Index"); // Ana sayfaya güvenle geri gönder
        }

        // ==========================================
        //  SEPET İŞLEMLERİ
        // ==========================================

        // SEPET: Ürün bilgilerini tek bir metin (string) haline getirip hafızaya yazan basit metot
        [HttpPost]
        public IActionResult SepeteEkle(int urunId, string secilenBeden)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT UrunAdi, Fiyat, GorselURL FROM Urunler WHERE UrunID = @id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", urunId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // 1. Veritabanından verileri değişkene al
                            string urunAdi = reader["UrunAdi"].ToString();
                            string fiyat = reader["Fiyat"].ToString();
                            string gorsel = reader["GorselURL"].ToString();
                            string beden = string.IsNullOrEmpty(secilenBeden) ? "Standart" : secilenBeden;

                            // 2. Ürün bilgilerini aralarına "|" (dik çizgi) koyarak yapıştır.
                            string yeniUrunMetni = $"{urunAdi}|{fiyat}|{gorsel}|{beden}";

                            // 3. Hafızadaki eski sepet metnini çağır
                            string eskiSepet = HttpContext.Session.GetString("Sepetim");

                            if (string.IsNullOrEmpty(eskiSepet))
                            {
                                // Eğer sepet boşsa, sadece bu ürünü metin olarak kaydet
                                HttpContext.Session.SetString("Sepetim", yeniUrunMetni);
                            }
                            else
                            {
                                // Eğer sepette başka ürünler varsa, eski metnin sonuna "*" (yıldız) koyup yenisini ekle
                                HttpContext.Session.SetString("Sepetim", eskiSepet + "*" + yeniUrunMetni);
                            }
                        }
                    }
                }
            }

            // İşlem bitince kullanıcıyı ürün sayfasına geri yolla
            return RedirectToAction("UrunDetay", new { id = urunId });
        }
        
        // SEPET: Eklenen ürünü sepetten çıkaran basit metot (Sıra numarasına göre çalışır)
        [HttpPost]
        public IActionResult SepettenSil(int id)
        {
            string sepetMetni = HttpContext.Session.GetString("Sepetim");
            
            if (!string.IsNullOrEmpty(sepetMetni))
            {
                // 1. Hafızadaki metni tekrar listeye çevir
                var urunler = sepetMetni.Split('*', StringSplitOptions.RemoveEmptyEntries).ToList();

                // 2. Eğer gönderilen sıra numarası geçerliyse, o sıradaki ürünü listeden at
                if (id >= 0 && id < urunler.Count)
                {
                    urunler.RemoveAt(id);

                    // 3. Kalan ürünleri tekrar yıldızla birleştirip hafızaya kaydet
                    string yeniSepet = string.Join("*", urunler);
                    HttpContext.Session.SetString("Sepetim", yeniSepet);
                }
            }

            // İşlem bitince kullanıcının az önce bulunduğu sayfaya dön. Referer boş olabilir ya da başka bir siteyi
            // gösterebilir (açık yönlendirme); yalnızca bu sitenin adreslerine dönüyorum.
            string geri = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(geri) && Uri.TryCreate(geri, UriKind.Absolute, out var geriUri)
                && geriUri.Authority == Request.Host.Value)
            {
                return Redirect(geriUri.PathAndQuery);
            }
            return RedirectToAction("Index");
        }

        // ==========================================
        //  SATIN ALMA SAYFASI (SADECE UI — VERİTABANI KAYDI YOK)
        // ==========================================

        // SATIN AL: Sepet özetini gösterip teslimat formu sunan Checkout sayfası
        public IActionResult SatinAl()
        {
            // Session'daki sepet verisini View'a taşımak için ViewBag kullanıyoruz
            string sepetMetni = HttpContext.Session.GetString("Sepetim") ?? "";
            ViewBag.SepetMetni = sepetMetni;
            return View();
        }
    }
}
