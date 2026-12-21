using System;

namespace OtoparkSistemi.Models
{
    public class Motosiklet : Arac
    {
        public Motosiklet(string plaka, DateTime girisZamani) : base(plaka, girisZamani)
        {
        }

        public override string TurAdi
        {
            get { return "Motosiklet"; }
        }

        public override string TarifeBilgisi
        {
            get { return Tarifeler.Al("Motosiklet").Ozet(); }
        }

        public override decimal UcretHesapla(TimeSpan sure)
        {
            Tarife t = Tarifeler.Al("Motosiklet");
            return KademeliUcret(sure, t.IlkSaatUcreti, t.SonrakiSaatUcreti, t.GunlukTavan);
        }

        // METOT GİZLEME (new): Arac.BilgiYazdir "virtual" olduğu halde burada override YAZMADIK, new yazdık.
        // Fark: değişkenin tipi Motosiklet ise bu metot çalışır; aynı nesne "Arac" tipinde tutulursa
        // üst sınıftaki metot çalışır. (override'da ise nesnenin gerçek tipine bakılır.)
        public new string BilgiYazdir()
        {
            return base.BilgiYazdir() + " [motosiklet park alanı]";
        }
    }
}
