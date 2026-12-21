using System.Collections.Generic;
using Npgsql;
using OtoparkSistemi.Models;

namespace OtoparkSistemi.Data
{
    /// <summary>arac_turleri tablosundan tarifeleri okur.</summary>
    public class AracTuruDeposu
    {
        public List<Tarife> TarifeleriGetir()
        {
            List<Tarife> sonuc = new List<Tarife>();

            using (NpgsqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                string sql = "SELECT ad, ilk_saat_ucreti, sonraki_saat_ucreti, gunluk_tavan, indirim_orani " +
                             "FROM arac_turleri ORDER BY id";

                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            sonuc.Add(new Tarife(
                                okuyucu.GetString(0),
                                okuyucu.GetDecimal(1),
                                okuyucu.GetDecimal(2),
                                okuyucu.GetDecimal(3),
                                okuyucu.GetDecimal(4)));
                        }
                    }
                }
            }

            return sonuc;
        }
    }
}
