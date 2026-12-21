using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OtoparkSistemi.Models;

namespace OtoparkSistemi.Tests
{
    /// <summary>
    /// Birim testleri: ücret hesabı (tarifeler), plaka doğrulama, otopark kuralları ve istatistikler.
    /// Çalıştırmak için: Visual Studio -> Test -> Test Gezgini -> Tümünü Çalıştır.
    /// </summary>
    [TestClass]
    public class UcretHesabiTestleri
    {
        private static readonly DateTime Giris = new DateTime(2026, 12, 12, 9, 0, 0);
        private const string Plaka = "43 ABC 123";

        private static TimeSpan Sure(int saat, int dakika)
        {
            return new TimeSpan(saat, dakika, 0);
        }

        // ---------- Otomobil ----------

        [TestMethod]
        public void Otomobil_15Dakika_Ucretsiz()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.AreEqual(0m, a.UcretHesapla(Sure(0, 15)));
        }

        [TestMethod]
        public void Otomobil_16Dakika_IlkSaatUcreti()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.AreEqual(40m, a.UcretHesapla(Sure(0, 16)));
        }

        [TestMethod]
        public void Otomobil_TamBirSaat_40TL()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.AreEqual(40m, a.UcretHesapla(Sure(1, 0)));
        }

        [TestMethod]
        public void Otomobil_1Saat1Dakika_65TL()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.AreEqual(65m, a.UcretHesapla(Sure(1, 1)));
        }

        [TestMethod]
        public void Otomobil_2Saat30Dakika_90TL()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.AreEqual(90m, a.UcretHesapla(Sure(2, 30)));
        }

        [TestMethod]
        public void Otomobil_10Saat_GunlukTavan250TL()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.AreEqual(250m, a.UcretHesapla(Sure(10, 0)));
        }

        [TestMethod]
        public void Otomobil_TamBirGun_250TL()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.AreEqual(250m, a.UcretHesapla(Sure(24, 0)));
        }

        [TestMethod]
        public void Otomobil_25Saat_290TL()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.AreEqual(290m, a.UcretHesapla(Sure(25, 0)));
        }

        // ---------- Motosiklet ve Minibüs ----------

        [TestMethod]
        public void Motosiklet_2Saat30Dakika_44TL()
        {
            Arac a = new Motosiklet(Plaka, Giris);
            Assert.AreEqual(44m, a.UcretHesapla(Sure(2, 30)));
        }

        [TestMethod]
        public void Motosiklet_10Saat_GunlukTavan120TL()
        {
            Arac a = new Motosiklet(Plaka, Giris);
            Assert.AreEqual(120m, a.UcretHesapla(Sure(10, 0)));
        }

        [TestMethod]
        public void Minibus_2Saat30Dakika_180TL()
        {
            Arac a = new Minibus(Plaka, Giris);
            Assert.AreEqual(180m, a.UcretHesapla(Sure(2, 30)));
        }

        [TestMethod]
        public void Minibus_10Saat_GunlukTavan500TL()
        {
            Arac a = new Minibus(Plaka, Giris);
            Assert.AreEqual(500m, a.UcretHesapla(Sure(10, 0)));
        }

        // ---------- Elektrikli otomobil (kalıtım + base) ----------

        [TestMethod]
        public void ElektrikliOtomobil_2Saat30Dakika_YuzdeYirmiBesIndirimli()
        {
            Arac a = new ElektrikliOtomobil(Plaka, Giris);
            Assert.AreEqual(67.5m, a.UcretHesapla(Sure(2, 30)));
        }

        [TestMethod]
        public void ElektrikliOtomobil_15Dakika_Ucretsiz()
        {
            Arac a = new ElektrikliOtomobil(Plaka, Giris);
            Assert.AreEqual(0m, a.UcretHesapla(Sure(0, 15)));
        }

        [TestMethod]
        public void ElektrikliOtomobil_BilgiYazdir_BaseMetodunuKapsar()
        {
            Arac a = new ElektrikliOtomobil(Plaka, Giris);
            string bilgi = a.BilgiYazdir();
            StringAssert.Contains(bilgi, "43ABC123");   // base.BilgiYazdir() çıktısı
            StringAssert.Contains(bilgi, "şarj");       // alt sınıfın eklediği kısım
        }

        // ---------- Polimorfizm ----------

        [TestMethod]
        public void Polimorfizm_AyniSureFarkliTarife()
        {
            List<Arac> araclar = new List<Arac>();
            araclar.Add(new Otomobil(Plaka, Giris));
            araclar.Add(new Motosiklet(Plaka, Giris));
            araclar.Add(new Minibus(Plaka, Giris));
            araclar.Add(new ElektrikliOtomobil(Plaka, Giris));

            decimal[] beklenen = { 90m, 44m, 180m, 67.5m };

            for (int i = 0; i < araclar.Count; i++)
            {
                Assert.AreEqual(beklenen[i], araclar[i].UcretHesapla(Sure(2, 30)), araclar[i].TurAdi);
            }
        }

        // ---------- Geçersiz girdiler ----------

        [TestMethod]
        public void NegatifSure_HataFirlatir()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => a.UcretHesapla(TimeSpan.FromMinutes(-5)));
        }

        [TestMethod]
        public void Plaka_Bos_HataFirlatir()
        {
            Assert.ThrowsException<ArgumentException>(() => new Otomobil("   ", Giris));
        }

        [TestMethod]
        public void Plaka_GecersizIlKodu_HataFirlatir()
        {
            Assert.ThrowsException<ArgumentException>(() => new Otomobil("99 ABC 123", Giris));
        }

        [TestMethod]
        public void Plaka_FazlaHarf_HataFirlatir()
        {
            Assert.ThrowsException<ArgumentException>(() => new Otomobil("43 ABCD 123", Giris));
        }

        [TestMethod]
        public void Plaka_KucukHarfVeBosluk_DuzenlenerekKaydedilir()
        {
            Arac a = new Otomobil("43 abc 123", Giris);
            Assert.AreEqual("43ABC123", a.Plaka);
        }

        [TestMethod]
        public void Fabrika_BilinmeyenTur_HataFirlatir()
        {
            Assert.ThrowsException<ArgumentException>(() => AracFabrikasi.Olustur("Uçak", Plaka, Giris));
        }

        [TestMethod]
        public void Fabrika_DogruAltSinifiUretir()
        {
            Assert.IsInstanceOfType(AracFabrikasi.Olustur("Motosiklet", Plaka, Giris), typeof(Motosiklet));
            Assert.IsInstanceOfType(AracFabrikasi.Olustur("Elektrikli Otomobil", Plaka, Giris), typeof(ElektrikliOtomobil));
        }
    }

    [TestClass]
    public class OtoparkYoneticiTestleri
    {
        private static readonly DateTime T0 = new DateTime(2026, 12, 12, 9, 0, 0);

        [TestMethod]
        public void Kapasite_SifirVeyaNegatif_HataFirlatir()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new OtoparkYonetici(0));
        }

        [TestMethod]
        public void AracGirisi_OtoparkDoluysa_HataFirlatir()
        {
            OtoparkYonetici y = new OtoparkYonetici(1);
            y.AracGirisi(new Otomobil("43 ABC 123", T0));
            Assert.ThrowsException<InvalidOperationException>(() => y.AracGirisi(new Otomobil("42 DEF 456", T0)));
        }

        [TestMethod]
        public void AracGirisi_AyniPlakaIkinciKez_HataFirlatir()
        {
            OtoparkYonetici y = new OtoparkYonetici(5);
            y.AracGirisi(new Otomobil("43 ABC 123", T0));
            Assert.ThrowsException<InvalidOperationException>(() => y.AracGirisi(new Motosiklet("43abc123", T0)));
        }

        [TestMethod]
        public void AracCikisi_UcretiVeKaydiDogruHesaplar()
        {
            OtoparkYonetici y = new OtoparkYonetici(5);
            y.AracGirisi(new Otomobil("43 ABC 123", T0));

            CikisKaydi k = y.AracCikisi("43 ABC 123", T0.AddHours(2).AddMinutes(30));

            Assert.AreEqual(90m, k.Ucret);
            Assert.AreEqual(new TimeSpan(2, 30, 0), k.Sure);
            Assert.AreEqual(0, y.Icerdekiler.Count);
            Assert.AreEqual(1, y.Gecmis.Count);
            Assert.AreEqual(90m, y.ToplamGelir);
        }

        [TestMethod]
        public void AracCikisi_OtoparktaOlmayanPlaka_HataFirlatir()
        {
            OtoparkYonetici y = new OtoparkYonetici(5);
            Assert.ThrowsException<InvalidOperationException>(() => y.AracCikisi("43 ABC 123", T0));
        }

        [TestMethod]
        public void AracCikisi_GiristenOnceCikis_HataFirlatir()
        {
            OtoparkYonetici y = new OtoparkYonetici(5);
            y.AracGirisi(new Otomobil("43 ABC 123", T0));
            Assert.ThrowsException<ArgumentException>(() => y.AracCikisi("43 ABC 123", T0.AddMinutes(-1)));
        }

        [TestMethod]
        public void DolulukYuzdesi_DortYerdenBiriDolu_Yuzde25()
        {
            OtoparkYonetici y = new OtoparkYonetici(4);
            y.AracGirisi(new Otomobil("43 ABC 123", T0));

            Assert.AreEqual(25.0, y.DolulukYuzdesi, 0.0001);
            Assert.AreEqual(3, y.BosYer);
        }

        [TestMethod]
        public void Istatistik_IkiCikis_ToplamOrtalamaVeEnUzunKalis()
        {
            OtoparkYonetici y = new OtoparkYonetici(5);
            y.AracGirisi(new Otomobil("43 ABC 123", T0));      // 2 sa 30 dk -> 90 TL
            y.AracGirisi(new Motosiklet("34 MTR 11", T0));     // 1 sa      -> 20 TL
            y.AracCikisi("43 ABC 123", T0.AddHours(2).AddMinutes(30));
            y.AracCikisi("34 MTR 11", T0.AddHours(1));

            Assert.AreEqual(110m, y.ToplamGelir);
            Assert.AreEqual(55m, y.OrtalamaUcret);
            Assert.AreEqual(new TimeSpan(1, 45, 0), y.OrtalamaKalisSuresi);
            Assert.AreEqual("43ABC123", y.EnUzunKalis().Plaka);
        }

        [TestMethod]
        public void Istatistik_HicCikisYoksa_SifirDegerlerDoner()
        {
            OtoparkYonetici y = new OtoparkYonetici(5);
            Assert.AreEqual(0m, y.ToplamGelir);
            Assert.AreEqual(0m, y.OrtalamaUcret);
            Assert.AreEqual(TimeSpan.Zero, y.OrtalamaKalisSuresi);
            Assert.IsNull(y.EnUzunKalis());
        }

        [TestMethod]
        public void TurBazliOzet_HerTurunAdetVeGeliriDogru()
        {
            OtoparkYonetici y = new OtoparkYonetici(10);
            y.AracGirisi(new Otomobil("43 ABC 123", T0));
            y.AracGirisi(new Otomobil("42 DEF 456", T0));
            y.AracGirisi(new Minibus("06 MNB 789", T0));
            y.AracCikisi("43 ABC 123", T0.AddHours(2).AddMinutes(30));   // 90
            y.AracCikisi("42 DEF 456", T0.AddHours(1));                  // 40
            y.AracCikisi("06 MNB 789", T0.AddHours(2).AddMinutes(30));   // 180

            foreach (TurOzeti t in y.TurBazliOzet())
            {
                if (t.Tur == "Otomobil")
                {
                    Assert.AreEqual(2, t.Adet);
                    Assert.AreEqual(130m, t.Gelir);
                }
                if (t.Tur == "Minibüs")
                {
                    Assert.AreEqual(1, t.Adet);
                    Assert.AreEqual(180m, t.Gelir);
                }
                if (t.Tur == "Motosiklet")
                {
                    Assert.AreEqual(0, t.Adet);
                }
            }
        }
    }
}
