using System;

namespace OtoparkSistemi.Models
{
    /// <summary>KALITIM: Arac soyut sınıfından türer.</summary>
    public class Otomobil : Arac
    {
        // base(...) : üst sınıfın kurucusunu çağırır (plaka kontrolü orada yapılır)
        public Otomobil(string plaka, DateTime girisZamani) : base(plaka, girisZamani)
        {
        }

        public override string TurAdi
        {
            get { return "Otomobil"; }
        }

        // Tarife sabit sayılardan değil, Tarifeler listesinden (veritabanından) gelir
        public override string TarifeBilgisi
        {
            get { return Tarifeler.Al("Otomobil").Ozet(); }
        }

        // POLİMORFİZM: soyut metodu bu sınıfa özel tarifeyle uyguluyoruz
        public override decimal UcretHesapla(TimeSpan sure)
        {
            Tarife t = Tarifeler.Al("Otomobil");
            return KademeliUcret(sure, t.IlkSaatUcreti, t.SonrakiSaatUcreti, t.GunlukTavan);
        }
    }
}
