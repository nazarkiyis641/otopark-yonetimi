using System;

namespace OtoparkSistemi.Models
{
    /// <summary>Otoparktan çıkış yapan bir aracın geçmiş kaydı (gelir istatistiği bu kayıtlardan hesaplanır).</summary>
    public class CikisKaydi
    {
        public string Plaka { get; }
        public string Tur { get; }
        public DateTime GirisZamani { get; }
        public DateTime CikisZamani { get; }
        public decimal Ucret { get; }

        public TimeSpan Sure
        {
            get { return CikisZamani - GirisZamani; }
        }

        public CikisKaydi(string plaka, string tur, DateTime girisZamani, DateTime cikisZamani, decimal ucret)
        {
            Plaka = plaka;
            Tur = tur;
            GirisZamani = girisZamani;
            CikisZamani = cikisZamani;
            Ucret = ucret;
        }
    }

    /// <summary>Araç türü bazında özet (kaç araç, ne kadar gelir).</summary>
    public class TurOzeti
    {
        public string Tur { get; }
        public int Adet { get; }
        public decimal Gelir { get; }

        public TurOzeti(string tur, int adet, decimal gelir)
        {
            Tur = tur;
            Adet = adet;
            Gelir = gelir;
        }
    }
}
