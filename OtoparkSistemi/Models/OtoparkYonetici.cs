using System;
using System.Collections.Generic;
using System.Text;

namespace OtoparkSistemi.Models
{
    /// <summary>
    /// Otoparkın iş kurallarını yönetir: giriş, çıkış, doluluk ve istatistikler.
    /// Arayüzden bağımsızdır; bu yüzden birim testleri doğrudan bu sınıfı sınayabilir.
    /// </summary>
    public class OtoparkYonetici
    {
        private readonly List<Arac> icerdekiler = new List<Arac>();
        private readonly List<CikisKaydi> gecmis = new List<CikisKaydi>();

        public int Kapasite { get; }

        public List<Arac> Icerdekiler
        {
            get { return icerdekiler; }
        }

        public List<CikisKaydi> Gecmis
        {
            get { return gecmis; }
        }

        public OtoparkYonetici(int kapasite)
        {
            if (kapasite <= 0)
            {
                throw new ArgumentOutOfRangeException("kapasite", "Kapasite 0'dan büyük olmalı.");
            }
            Kapasite = kapasite;
        }

        // ---------- Giriş / Çıkış ----------

        public void AracGirisi(Arac arac)
        {
            if (arac == null)
            {
                throw new ArgumentNullException("arac");
            }
            if (icerdekiler.Count >= Kapasite)
            {
                throw new InvalidOperationException("Otopark dolu! Boş yer yok.");
            }
            foreach (Arac a in icerdekiler)
            {
                if (a.Plaka == arac.Plaka)
                {
                    throw new InvalidOperationException(arac.Plaka + " plakalı araç zaten otoparkta.");
                }
            }
            icerdekiler.Add(arac);
        }

        public CikisKaydi AracCikisi(string plaka, DateTime cikisZamani)
        {
            string duzenli = Arac.PlakaDuzenle(plaka);

            Arac bulunan = null;
            foreach (Arac a in icerdekiler)
            {
                if (a.Plaka == duzenli)
                {
                    bulunan = a;
                    break;
                }
            }

            if (bulunan == null)
            {
                throw new InvalidOperationException(duzenli + " plakalı araç otoparkta bulunamadı.");
            }
            if (cikisZamani < bulunan.GirisZamani)
            {
                throw new ArgumentException("Çıkış zamanı giriş zamanından önce olamaz.");
            }

            TimeSpan sure = cikisZamani - bulunan.GirisZamani;

            // POLİMORFİZM: hangi tür olduğunu bilmeden UcretHesapla çağırıyoruz;
            // doğru türün kendi tarifesi çalışır.
            decimal ucret = bulunan.UcretHesapla(sure);

            CikisKaydi kayit = new CikisKaydi(bulunan.Plaka, bulunan.TurAdi, bulunan.GirisZamani, cikisZamani, ucret);
            icerdekiler.Remove(bulunan);
            gecmis.Add(kayit);
            return kayit;
        }

        // ---------- İstatistikler ----------

        public int BosYer
        {
            get { return Kapasite - icerdekiler.Count; }
        }

        public double DolulukYuzdesi
        {
            get { return (double)icerdekiler.Count * 100 / Kapasite; }
        }

        public decimal ToplamGelir
        {
            get
            {
                decimal toplam = 0m;
                foreach (CikisKaydi k in gecmis)
                {
                    toplam += k.Ucret;
                }
                return toplam;
            }
        }

        public decimal OrtalamaUcret
        {
            get
            {
                if (gecmis.Count == 0)
                {
                    return 0m;
                }
                return ToplamGelir / gecmis.Count;
            }
        }

        public TimeSpan OrtalamaKalisSuresi
        {
            get
            {
                if (gecmis.Count == 0)
                {
                    return TimeSpan.Zero;
                }
                long toplamTick = 0;
                foreach (CikisKaydi k in gecmis)
                {
                    toplamTick += k.Sure.Ticks;
                }
                return TimeSpan.FromTicks(toplamTick / gecmis.Count);
            }
        }

        /// <summary>En uzun süre kalan aracın kaydı; hiç çıkış yoksa null.</summary>
        public CikisKaydi EnUzunKalis()
        {
            CikisKaydi enUzun = null;
            foreach (CikisKaydi k in gecmis)
            {
                if (enUzun == null || k.Sure > enUzun.Sure)
                {
                    enUzun = k;
                }
            }
            return enUzun;
        }

        /// <summary>Her araç türü için çıkış sayısı ve toplam gelir (hiç aracı olmayan türler de 0 ile listelenir).</summary>
        public List<TurOzeti> TurBazliOzet()
        {
            List<TurOzeti> sonuc = new List<TurOzeti>();
            foreach (string tur in AracFabrikasi.Turler)
            {
                int adet = 0;
                decimal gelir = 0m;
                foreach (CikisKaydi k in gecmis)
                {
                    if (k.Tur == tur)
                    {
                        adet++;
                        gelir += k.Ucret;
                    }
                }
                sonuc.Add(new TurOzeti(tur, adet, gelir));
            }
            return sonuc;
        }

        public string RaporOlustur(DateTime zaman)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("KAMPÜS OTOPARK RAPORU");
            sb.AppendLine("Rapor zamanı : " + zaman.ToString("dd.MM.yyyy HH:mm"));
            sb.AppendLine(new string('=', 42));
            sb.AppendLine();

            sb.AppendLine("DOLULUK");
            sb.AppendLine("  Kapasite          : " + Kapasite);
            sb.AppendLine("  İçerideki araç    : " + icerdekiler.Count);
            sb.AppendLine("  Boş yer           : " + BosYer);
            sb.AppendLine("  Doluluk oranı     : %" + DolulukYuzdesi.ToString("N1"));
            sb.AppendLine();

            sb.AppendLine("GELİR (çıkış yapan araçlar)");
            sb.AppendLine("  Çıkış yapan araç  : " + gecmis.Count);
            sb.AppendLine("  Toplam gelir      : " + ToplamGelir.ToString("N2") + " TL");
            sb.AppendLine("  Ortalama ücret    : " + OrtalamaUcret.ToString("N2") + " TL");
            sb.AppendLine("  Ort. kalış süresi : " + Bicimlendirme.Sure(OrtalamaKalisSuresi));

            CikisKaydi enUzun = EnUzunKalis();
            if (enUzun != null)
            {
                sb.AppendLine("  En uzun kalış     : " + enUzun.Plaka + " (" + Bicimlendirme.Sure(enUzun.Sure) + ")");
            }
            sb.AppendLine();

            sb.AppendLine("TÜR BAZLI ÖZET");
            foreach (TurOzeti t in TurBazliOzet())
            {
                sb.AppendLine("  " + t.Tur.PadRight(20) + t.Adet + " araç, " + t.Gelir.ToString("N2") + " TL");
            }
            sb.AppendLine();

            sb.AppendLine("TARİFELER (ilk " + Arac.UcretsizSure.TotalMinutes + " dakika ücretsiz)");
            sb.Append(AracFabrikasi.TarifeListesi());

            return sb.ToString();
        }

        // ---------- Dosyadan yükleme / sıfırlama ----------

        public void GeriYukle(List<Arac> icerdeki, List<CikisKaydi> gecmisKayitlar)
        {
            icerdekiler.Clear();
            gecmis.Clear();
            icerdekiler.AddRange(icerdeki);
            gecmis.AddRange(gecmisKayitlar);
        }

        public void Sifirla()
        {
            icerdekiler.Clear();
            gecmis.Clear();
        }
    }
}
