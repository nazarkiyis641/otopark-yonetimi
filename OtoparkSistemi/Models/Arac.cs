using System;

namespace OtoparkSistemi.Models
{
    /// <summary>
    /// SOYUT SINIF: Otoparka giren her aracın ortak özelliklerini ve kurallarını tutar.
    /// "new Arac(...)" yazılamaz; sadece Otomobil, Motosiklet gibi alt sınıflar oluşturulabilir.
    /// </summary>
    public abstract class Arac : IUcretlendirilebilir
    {
        // İlk 15 dakika ücretsiz (tüm araç türleri için ortak kural)
        public static readonly TimeSpan UcretsizSure = TimeSpan.FromMinutes(15);

        public string Plaka { get; }
        public DateTime GirisZamani { get; }

        // protected: sadece alt sınıflar base(...) ile bu kurucuyu çağırabilir
        protected Arac(string plaka, DateTime girisZamani)
        {
            Plaka = PlakaDuzenle(plaka);
            GirisZamani = girisZamani;
        }

        /// <summary>Plakayı doğrular; boşlukları siler ve büyük harfe çevirir (43 abc 123 -> 43ABC123).</summary>
        public static string PlakaDuzenle(string plaka)
        {
            if (string.IsNullOrWhiteSpace(plaka))
            {
                throw new ArgumentException("Plaka boş olamaz.");
            }

            string duzenli = plaka.Replace(" ", "").ToUpperInvariant();

            if (!PlakaGecerliMi(duzenli))
            {
                throw new ArgumentException(
                    "Geçersiz plaka. Örnek: 43 ABC 123 (il kodu 01-81, 1-3 harf, 2-4 rakam; Türkçe karakter kullanılamaz).");
            }

            return duzenli;
        }

        private static bool HarfMi(char c)
        {
            return c >= 'A' && c <= 'Z';
        }

        private static bool RakamMi(char c)
        {
            return c >= '0' && c <= '9';
        }

        /// <summary>
        /// Türk plaka biçimi: il kodu (01-81) + 1-3 harf + 2-4 rakam. Örnek: 43ABC123
        /// Metni soldan sağa karakter karakter kontrol eder.
        /// </summary>
        private static bool PlakaGecerliMi(string p)
        {
            // En az: 2 (il kodu) + 1 (harf) + 2 (rakam) = 5 karakter
            if (p.Length < 5)
            {
                return false;
            }

            // İlk iki karakter rakam olmalı ve 01-81 arasında olmalı
            if (!RakamMi(p[0]) || !RakamMi(p[1]))
            {
                return false;
            }
            int il = (p[0] - '0') * 10 + (p[1] - '0');
            if (il < 1 || il > 81)
            {
                return false;
            }

            // Sonra 1-3 harf
            int i = 2;
            int harfSayisi = 0;
            while (i < p.Length && HarfMi(p[i]))
            {
                harfSayisi++;
                i++;
            }
            if (harfSayisi < 1 || harfSayisi > 3)
            {
                return false;
            }

            // Sonra 2-4 rakam
            int rakamSayisi = 0;
            while (i < p.Length && RakamMi(p[i]))
            {
                rakamSayisi++;
                i++;
            }
            if (rakamSayisi < 2 || rakamSayisi > 4)
            {
                return false;
            }

            // Hâlâ karakter kaldıysa (örneğin rakamdan sonra harf) plaka geçersizdir
            return i == p.Length;
        }

        // SOYUT üyeler: gövdesi yok, her alt sınıf kendi değerini/hesabını yazmak ZORUNDA
        public abstract string TurAdi { get; }
        public abstract string TarifeBilgisi { get; }
        public abstract decimal UcretHesapla(TimeSpan sure);

        /// <summary>
        /// AŞIRI YÜKLEME (overloading): aynı isim (UcretHesapla), farklı parametre.
        /// Bu sürüm süreyi dakika (int) olarak alır ve asıl metodu çağırır.
        /// </summary>
        public decimal UcretHesapla(int dakika)
        {
            return UcretHesapla(TimeSpan.FromMinutes(dakika));
        }

        /// <summary>Aracın verilen ana kadar otoparkta kaldığı süre.</summary>
        public TimeSpan KalisSuresi(DateTime simdi)
        {
            if (simdi > GirisZamani)
            {
                return simdi - GirisZamani;
            }
            return TimeSpan.Zero;
        }

        // VIRTUAL: alt sınıflar isterse override edip genişletebilir (base.BilgiYazdir() ile)
        public virtual string BilgiYazdir()
        {
            return TurAdi + " | " + Plaka + " | Giriş: " + GirisZamani.ToString("dd.MM.yyyy HH:mm");
        }

        /// <summary>
        /// Alt sınıfların ortak kullandığı kademeli tarife hesabı:
        /// ilk 15 dk ücretsiz; başlanan ilk saat "ilkSaat"; sonraki her başlanan saat "sonrakiSaat";
        /// bir gün (24 saat) için ücret "gunlukTavan"ı geçmez.
        /// </summary>
        protected static decimal KademeliUcret(TimeSpan sure, decimal ilkSaat, decimal sonrakiSaat, decimal gunlukTavan)
        {
            if (sure < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException("sure", "Süre negatif olamaz.");
            }

            if (sure <= UcretsizSure)
            {
                return 0m;
            }

            int tamGun = (int)(sure.TotalHours / 24);
            TimeSpan kalan = sure - TimeSpan.FromDays(tamGun);
            decimal toplam = tamGun * gunlukTavan;

            if (kalan > TimeSpan.Zero)
            {
                int baslananSaat = (int)Math.Ceiling(kalan.TotalHours);
                decimal gunlukUcret = ilkSaat + (baslananSaat - 1) * sonrakiSaat;
                if (gunlukUcret > gunlukTavan)
                {
                    gunlukUcret = gunlukTavan;
                }
                toplam += gunlukUcret;
            }

            return toplam;
        }
    }
}
