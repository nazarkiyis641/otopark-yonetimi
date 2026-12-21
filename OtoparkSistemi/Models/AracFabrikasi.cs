using System;
using System.Text;

namespace OtoparkSistemi.Models
{
    /// <summary>Tür adına göre doğru alt sınıftan nesne üretir (ComboBox'taki seçimi nesneye çevirmek için).</summary>
    public static class AracFabrikasi
    {
        public static readonly string[] Turler = { "Otomobil", "Elektrikli Otomobil", "Motosiklet", "Minibüs" };

        public static Arac Olustur(string tur, string plaka, DateTime girisZamani)
        {
            switch (tur)
            {
                case "Otomobil":
                    return new Otomobil(plaka, girisZamani);
                case "Elektrikli Otomobil":
                    return new ElektrikliOtomobil(plaka, girisZamani);
                case "Motosiklet":
                    return new Motosiklet(plaka, girisZamani);
                case "Minibüs":
                    return new Minibus(plaka, girisZamani);
                default:
                    throw new ArgumentException("Bilinmeyen araç türü: " + tur);
            }
        }

        /// <summary>Tüm türlerin tarifesini alt alta yazar (raporda kullanılır). Her tür kendi TarifeBilgisi'ni verir.</summary>
        public static string TarifeListesi()
        {
            StringBuilder sb = new StringBuilder();
            foreach (string tur in Turler)
            {
                Arac ornek = Olustur(tur, "34ABC123", DateTime.Now);
                sb.AppendLine(ornek.TurAdi + ":");
                sb.AppendLine("  " + ornek.TarifeBilgisi);
            }
            return sb.ToString();
        }
    }
}
