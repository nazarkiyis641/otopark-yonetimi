using Npgsql;

namespace OtoparkSistemi.Data
{
    public static class VeritabaniBaglantisi
    {
        private const string BaglantiMetni =
            "Host=127.0.0.1;Port=5432;Database=otopark;Username=postgres;Password=1938";

        private const string TabloSql = @"
CREATE TABLE IF NOT EXISTS arac_turleri (
    id                  SERIAL PRIMARY KEY,
    ad                  VARCHAR(50)   NOT NULL UNIQUE,
    ilk_saat_ucreti     NUMERIC(10,2) NOT NULL,
    sonraki_saat_ucreti NUMERIC(10,2) NOT NULL,
    gunluk_tavan        NUMERIC(10,2) NOT NULL,
    indirim_orani       NUMERIC(4,2)  NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS park_kayitlari (
    id            SERIAL PRIMARY KEY,
    plaka         VARCHAR(10)   NOT NULL,
    tur_id        INTEGER       NOT NULL REFERENCES arac_turleri(id),
    giris_zamani  TIMESTAMP     NOT NULL,
    cikis_zamani  TIMESTAMP     NULL,
    ucret         NUMERIC(10,2) NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_iceride_plaka
    ON park_kayitlari (plaka) WHERE cikis_zamani IS NULL;

INSERT INTO arac_turleri (ad, ilk_saat_ucreti, sonraki_saat_ucreti, gunluk_tavan, indirim_orani)
SELECT * FROM (VALUES
    ('Otomobil',            40, 25, 250, 0),
    ('Elektrikli Otomobil', 40, 25, 250, 0.25),
    ('Motosiklet',          20, 12, 120, 0),
    ('Minibüs',             80, 50, 500, 0)
) AS v (ad, ilk, sonraki, tavan, indirim)
WHERE NOT EXISTS (SELECT 1 FROM arac_turleri);
";

        /// <summary>Her sorgu için yeni bir bağlantı nesnesi üretir (açmak ve kapatmak çağıranın işi).</summary>
        public static NpgsqlConnection BaglantiOlustur()
        {
            return new NpgsqlConnection(BaglantiMetni);
        }

        /// <summary>Tablolar yoksa oluşturur; arac_turleri boşsa başlangıç tarifelerini ekler.</summary>
        public static void TablolariHazirla()
        {
            using (NpgsqlConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                using (NpgsqlCommand komut = new NpgsqlCommand(TabloSql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }
    }
}
