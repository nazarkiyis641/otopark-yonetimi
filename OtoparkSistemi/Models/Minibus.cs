using System;

namespace OtoparkSistemi.Models
{
    public class Minibus : Arac
    {
        public Minibus(string plaka, DateTime girisZamani) : base(plaka, girisZamani)
        {
        }

        public override string TurAdi
        {
            get { return "Minibüs"; }
        }

        public override string TarifeBilgisi
        {
            get { return Tarifeler.Al("Minibüs").Ozet(); }
        }

        public override decimal UcretHesapla(TimeSpan sure)
        {
            Tarife t = Tarifeler.Al("Minibüs");
            return KademeliUcret(sure, t.IlkSaatUcreti, t.SonrakiSaatUcreti, t.GunlukTavan);
        }

        // OVERRIDE (ezme): üst sınıftaki virtual metodu yeniden yazar
        public override string BilgiYazdir()
        {
            return base.BilgiYazdir() + " [büyük araç alanı]";
        }
    }
}
