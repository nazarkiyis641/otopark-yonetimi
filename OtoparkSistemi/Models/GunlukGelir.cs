namespace OtoparkSistemi.Models
{
    /// <summary>SQL raporundaki bir gün için çıkış sayısı ve toplam gelir (GROUP BY tarih sonucu).</summary>
    public class GunlukGelir
    {
        public string Tarih { get; }
        public int Adet { get; }
        public decimal Gelir { get; }

        public GunlukGelir(string tarih, int adet, decimal gelir)
        {
            Tarih = tarih;
            Adet = adet;
            Gelir = gelir;
        }
    }
}
