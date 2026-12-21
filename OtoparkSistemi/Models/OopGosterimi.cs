using System;
using System.Text;

namespace OtoparkSistemi.Models
{
    /// <summary>
    /// Sunumda canlı gösterim için: metot gizleme (new) ile ezme (override) farkını,
    /// aşırı yüklemeyi ve arayüzü aynı ekranda gösterir. Arayüzdeki "OOP Gösterimi" düğmesi bunu çağırır.
    /// </summary>
    public static class OopGosterimi
    {
        public static string Calistir()
        {
            DateTime t = new DateTime(2026, 12, 12, 9, 0, 0);
            StringBuilder sb = new StringBuilder();

            // ---- 1) Metot gizleme (new) ----
            Motosiklet moto = new Motosiklet("34 MTR 11", t);
            Arac motoAracOlarak = moto;   // AYNI nesne, ama "Arac" tipinde bir değişkenle tutuluyor

            sb.AppendLine("1) METOT GİZLEME (new) - Motosiklet");
            sb.AppendLine("   Motosiklet tipinde çağır : " + moto.BilgiYazdir());
            sb.AppendLine("   Arac tipinde çağır       : " + motoAracOlarak.BilgiYazdir());
            sb.AppendLine("   Sonuç FARKLI. new kullanınca hangi metodun çalışacağını DEĞİŞKENİN TİPİ belirler.");
            sb.AppendLine();

            // ---- 2) Metot ezme (override) ----
            Minibus mini = new Minibus("06 MNB 789", t);
            Arac miniAracOlarak = mini;

            sb.AppendLine("2) METOT EZME (override) - Minibüs");
            sb.AppendLine("   Minibus tipinde çağır    : " + mini.BilgiYazdir());
            sb.AppendLine("   Arac tipinde çağır       : " + miniAracOlarak.BilgiYazdir());
            sb.AppendLine("   Sonuç AYNI. override'da hangi metodun çalışacağını NESNENİN GERÇEK TİPİ belirler (polimorfizm).");
            sb.AppendLine();

            // ---- 3) Aşırı yükleme (overloading) ----
            Otomobil oto = new Otomobil("43 ABC 123", t);
            TimeSpan ikiBucuk = new TimeSpan(2, 30, 0);

            sb.AppendLine("3) AŞIRI YÜKLEME (overloading) - UcretHesapla");
            sb.AppendLine("   UcretHesapla(TimeSpan, 2 sa 30 dk) = " + oto.UcretHesapla(ikiBucuk).ToString("N2") + " TL");
            sb.AppendLine("   UcretHesapla(int, 150 dakika)      = " + oto.UcretHesapla(150).ToString("N2") + " TL");
            sb.AppendLine("   Aynı isim, farklı parametre tipi: derleyici uygun olanı seçer.");
            sb.AppendLine();

            // ---- 4) Arayüz (interface) + dizi ----
            IUcretlendirilebilir[] liste = { oto, moto, mini, new ElektrikliOtomobil("35 EVR 2026", t) };
            string[] adlar = { "Otomobil", "Motosiklet", "Minibüs", "Elektrikli Otomobil" };

            sb.AppendLine("4) ARAYÜZ (interface) - IUcretlendirilebilir dizisi, süre 2 sa 30 dk");
            for (int i = 0; i < liste.Length; i++)
            {
                sb.AppendLine("   " + adlar[i].PadRight(22) + liste[i].UcretHesapla(ikiBucuk).ToString("N2") + " TL");
            }
            sb.AppendLine("   Dizi arayüz tipinde; her eleman kendi tarifesini uygular.");

            return sb.ToString();
        }
    }
}
