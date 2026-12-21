using System;
using System.Collections.Generic;

namespace OtoparkSistemi.Models
{
    /// <summary>
    /// Bütün tarifelerin tutulduğu liste. Uygulama açılırken veritabanından doldurulur (Yukle).
    /// Veritabanına bağlanılamazsa aşağıdaki varsayılan tarifeler kullanılır; böylece ücret hesabı
    /// veritabanı olmadan da (örneğin birim testlerinde) çalışır.
    /// </summary>
    public static class Tarifeler
    {
        private static List<Tarife> liste = VarsayilanTarifeler();

        private static List<Tarife> VarsayilanTarifeler()
        {
            List<Tarife> l = new List<Tarife>();
            l.Add(new Tarife("Otomobil", 40m, 25m, 250m, 0m));
            l.Add(new Tarife("Elektrikli Otomobil", 40m, 25m, 250m, 0.25m));
            l.Add(new Tarife("Motosiklet", 20m, 12m, 120m, 0m));
            l.Add(new Tarife("Minibüs", 80m, 50m, 500m, 0m));
            return l;
        }

        /// <summary>Tür adına göre tarifeyi bulur.</summary>
        public static Tarife Al(string turAdi)
        {
            foreach (Tarife t in liste)
            {
                if (t.TurAdi == turAdi)
                {
                    return t;
                }
            }
            throw new ArgumentException("Bu araç türü için tarife bulunamadı: " + turAdi);
        }

        /// <summary>Veritabanından gelen tarifelerle listeyi günceller (aynı türün eskisini değiştirir).</summary>
        public static void Yukle(List<Tarife> yeniTarifeler)
        {
            foreach (Tarife yeni in yeniTarifeler)
            {
                bool bulundu = false;
                for (int i = 0; i < liste.Count; i++)
                {
                    if (liste[i].TurAdi == yeni.TurAdi)
                    {
                        liste[i] = yeni;
                        bulundu = true;
                        break;
                    }
                }
                if (!bulundu)
                {
                    liste.Add(yeni);
                }
            }
        }

        /// <summary>Varsayılan tarifelere döner (testlerden sonra temizlik için).</summary>
        public static void VarsayilanlaraDon()
        {
            liste = VarsayilanTarifeler();
        }
    }
}
