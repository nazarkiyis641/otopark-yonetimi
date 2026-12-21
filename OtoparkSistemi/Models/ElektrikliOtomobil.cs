using System;

namespace OtoparkSistemi.Models
{
    /// <summary>
    /// ÇOK KATMANLI KALITIM: Arac -> Otomobil -> ElektrikliOtomobil.
    /// Otomobil tarifesini base ile kullanır, üzerine indirim uygular (indirim oranı veritabanından gelir).
    /// </summary>
    public class ElektrikliOtomobil : Otomobil
    {
        public ElektrikliOtomobil(string plaka, DateTime girisZamani) : base(plaka, girisZamani)
        {
        }

        public override string TurAdi
        {
            get { return "Elektrikli Otomobil"; }
        }

        public override string TarifeBilgisi
        {
            get
            {
                decimal indirim = Tarifeler.Al("Elektrikli Otomobil").IndirimOrani;
                return base.TarifeBilgisi + " (elektrikli indirimi %" + (indirim * 100).ToString("0") + ")";
            }
        }

        public override decimal UcretHesapla(TimeSpan sure)
        {
            // base.UcretHesapla: Otomobil'in normal ücreti; üzerine indirim uygulanıyor
            decimal normalUcret = base.UcretHesapla(sure);
            decimal indirim = Tarifeler.Al("Elektrikli Otomobil").IndirimOrani;
            return Math.Round(normalUcret * (1 - indirim), 2);
        }

        // OVERRIDE (ezme): üst sınıftaki virtual metodu yeniden yazar, base ile eskisini de kullanır
        public override string BilgiYazdir()
        {
            return base.BilgiYazdir() + " [şarj noktası hakkı var]";
        }
    }
}
