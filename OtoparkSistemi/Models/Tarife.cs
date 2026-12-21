namespace OtoparkSistemi.Models
{
    /// <summary>
    /// Bir araç türünün ücret tarifesi. Değerler veritabanındaki arac_turleri tablosundan gelir.
    /// </summary>
    public class Tarife
    {
        public string TurAdi { get; }
        public decimal IlkSaatUcreti { get; }
        public decimal SonrakiSaatUcreti { get; }
        public decimal GunlukTavan { get; }
        public decimal IndirimOrani { get; }   // 0.25 = %25 indirim

        public Tarife(string turAdi, decimal ilkSaatUcreti, decimal sonrakiSaatUcreti, decimal gunlukTavan, decimal indirimOrani)
        {
            TurAdi = turAdi;
            IlkSaatUcreti = ilkSaatUcreti;
            SonrakiSaatUcreti = sonrakiSaatUcreti;
            GunlukTavan = gunlukTavan;
            IndirimOrani = indirimOrani;
        }

        /// <summary>Tarifeyi tek cümleyle özetler.</summary>
        public string Ozet()
        {
            return "İlk saat " + IlkSaatUcreti.ToString("N0") + " TL, sonraki her saat " +
                   SonrakiSaatUcreti.ToString("N0") + " TL, günlük en fazla " + GunlukTavan.ToString("N0") + " TL";
        }
    }
}
