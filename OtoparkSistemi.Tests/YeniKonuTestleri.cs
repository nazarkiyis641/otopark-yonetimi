using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OtoparkSistemi.Models;

namespace OtoparkSistemi.Tests
{
    /// <summary>
    /// Arayüz, metot aşırı yükleme, metot gizleme (new) / ezme (override) ve tarife listesi testleri.
    /// Bu testler veritabanına bağlanmaz.
    /// </summary>
    [TestClass]
    public class ArayuzAsiriYuklemeGizlemeTestleri
    {
        private static readonly DateTime Giris = new DateTime(2026, 12, 12, 9, 0, 0);
        private const string Plaka = "43 ABC 123";

        // Tarife listesi static olduğu için her testten sonra varsayılana döndürülür
        [TestCleanup]
        public void Temizle()
        {
            Tarifeler.VarsayilanlaraDon();
        }

        [TestMethod]
        public void Arayuz_Otomobil_2Saat30Dakika_90TL()
        {
            IUcretlendirilebilir u = new Otomobil(Plaka, Giris);
            Assert.AreEqual(90m, u.UcretHesapla(new TimeSpan(2, 30, 0)));
        }

        [TestMethod]
        public void AsiriYukleme_DakikaIleTimeSpanAyniSonucuVerir()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.AreEqual(a.UcretHesapla(new TimeSpan(2, 30, 0)), a.UcretHesapla(150));
        }

        [TestMethod]
        public void AsiriYukleme_NegatifDakika_HataFirlatir()
        {
            Arac a = new Otomobil(Plaka, Giris);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => a.UcretHesapla(-5));
        }

        [TestMethod]
        public void MetotGizleme_Motosiklet_DegiskenTipineGoreFarkliCalisir()
        {
            Motosiklet moto = new Motosiklet(Plaka, Giris);
            Arac aracOlarak = moto;   // aynı nesne, "Arac" tipinde değişken

            StringAssert.Contains(moto.BilgiYazdir(), "motosiklet park alanı");
            Assert.IsFalse(aracOlarak.BilgiYazdir().Contains("motosiklet park alanı"));
        }

        [TestMethod]
        public void MetotEzme_Minibus_GercekTipeGoreHerZamanAyniCalisir()
        {
            Minibus mini = new Minibus(Plaka, Giris);
            Arac aracOlarak = mini;

            Assert.AreEqual(mini.BilgiYazdir(), aracOlarak.BilgiYazdir());
            StringAssert.Contains(aracOlarak.BilgiYazdir(), "büyük araç alanı");
        }

        [TestMethod]
        public void Tarife_VeritabanindanGelenDegerler_UcretiDegistirir()
        {
            // Veritabanından yeni tarife geldiğini taklit ediyoruz: ilk saat 50, sonraki 30, tavan 300
            Tarifeler.Yukle(new List<Tarife> { new Tarife("Otomobil", 50m, 30m, 300m, 0m) });

            Arac otomobil = new Otomobil(Plaka, Giris);
            Arac elektrikli = new ElektrikliOtomobil(Plaka, Giris);

            Assert.AreEqual(110m, otomobil.UcretHesapla(new TimeSpan(2, 30, 0)));    // 3 saat: 50 + 2 x 30
            Assert.AreEqual(82.5m, elektrikli.UcretHesapla(new TimeSpan(2, 30, 0))); // 110 x 0,75
        }

        [TestMethod]
        public void Tarife_BilinmeyenTur_HataFirlatir()
        {
            Assert.ThrowsException<ArgumentException>(() => Tarifeler.Al("Uçak"));
        }
    }
}
