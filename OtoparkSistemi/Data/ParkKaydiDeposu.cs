using System;
using System.Collections.Generic;
using Npgsql;
using NpgsqlTypes;
using OtoparkSistemi.Models;

namespace OtoparkSistemi.Data
{
    /// <summary>
    /// park_kayitlari tablosu için ekleme, güncelleme, listeleme ve SQL rapor sorguları.
    /// Bütün sorgular PARAMETRELİDİR (@plaka gibi): kullanıcının yazdığı metin SQL'in içine
    /// doğrudan eklenmez, böylece SQL injection saldırısı engellenir.
    /// </summary>
    public class ParkKaydiDeposu
    {
        // ------------------------------------------------------------------
        //  Yardımcı: zaman parametresini "timestamp" tipinde ekler
        // ------------------------------------------------------------------
        private static void ZamanEkle(NpgsqlCommand komut, string ad, DateTime zaman)
        {
            NpgsqlParameter p = komut.Parameters.Add(ad, NpgsqlDbType.Timestamp);
            p.Value = DateTime.SpecifyKind(zaman, DateTimeKind.Unspecified);
        }

        // ------------------------------------------------------------------
        //  INSERT / UPDATE / DELETE
        // ------------------------------------------------------------------

        /// <summary>Araç girişini ekler (çıkış zamanı ve ücret boş kalır).</summary>
        public void GirisEkle(Arac arac)
        {
            using (NpgsqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                string sql = "INSERT INTO park_kayitlari (plaka, tur_id, giris_zamani) " +
                             "VALUES (@plaka, (SELECT id FROM arac_turleri WHERE ad = @tur), @giris)";

                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("plaka", arac.Plaka);
                    komut.Parameters.AddWithValue("tur", arac.TurAdi);
                    ZamanEkle(komut, "giris", arac.GirisZamani);
                    komut.ExecuteNonQuery();
                }
            }
        }

        /// <summary>Çıkış yapan aracın kaydını günceller (çıkış zamanı ve ücret yazılır).</summary>
        public void CikisYap(CikisKaydi kayit)
        {
            using (NpgsqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                string sql = "UPDATE park_kayitlari SET cikis_zamani = @cikis, ucret = @ucret " +
                             "WHERE plaka = @plaka AND cikis_zamani IS NULL";

                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    ZamanEkle(komut, "cikis", kayit.CikisZamani);
                    komut.Parameters.AddWithValue("ucret", kayit.Ucret);
                    komut.Parameters.AddWithValue("plaka", kayit.Plaka);

                    int etkilenen = komut.ExecuteNonQuery();
                    if (etkilenen == 0)
                    {
                        throw new InvalidOperationException(kayit.Plaka + " için veritabanında açık (çıkışı yapılmamış) kayıt bulunamadı.");
                    }
                }
            }
        }

        /// <summary>Bütün park kayıtlarını siler (demo verisi ve sıfırlama için).</summary>
        public void TumKayitlariSil()
        {
            using (NpgsqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();
                using (NpgsqlCommand komut = new NpgsqlCommand("DELETE FROM park_kayitlari", baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }

        // ------------------------------------------------------------------
        //  SELECT: kayıtları nesnelere çevir
        // ------------------------------------------------------------------

        /// <summary>Çıkışı yapılmamış (hâlâ içeride olan) araçları getirir.</summary>
        public List<Arac> IcerdekileriGetir()
        {
            List<Arac> sonuc = new List<Arac>();

            using (NpgsqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                string sql = "SELECT p.plaka, t.ad, p.giris_zamani " +
                             "FROM park_kayitlari p " +
                             "JOIN arac_turleri t ON t.id = p.tur_id " +
                             "WHERE p.cikis_zamani IS NULL " +
                             "ORDER BY p.giris_zamani";

                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            string plaka = okuyucu.GetString(0);
                            string tur = okuyucu.GetString(1);
                            DateTime giris = okuyucu.GetDateTime(2);

                            // Türe göre doğru alt sınıftan nesne üretilir
                            sonuc.Add(AracFabrikasi.Olustur(tur, plaka, giris));
                        }
                    }
                }
            }

            return sonuc;
        }

        /// <summary>Çıkış yapmış araçların geçmiş kayıtlarını getirir.</summary>
        public List<CikisKaydi> GecmisiGetir()
        {
            List<CikisKaydi> sonuc = new List<CikisKaydi>();

            using (NpgsqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                string sql = "SELECT p.plaka, t.ad, p.giris_zamani, p.cikis_zamani, p.ucret " +
                             "FROM park_kayitlari p " +
                             "JOIN arac_turleri t ON t.id = p.tur_id " +
                             "WHERE p.cikis_zamani IS NOT NULL " +
                             "ORDER BY p.cikis_zamani";

                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            sonuc.Add(new CikisKaydi(
                                okuyucu.GetString(0),
                                okuyucu.GetString(1),
                                okuyucu.GetDateTime(2),
                                okuyucu.GetDateTime(3),
                                okuyucu.GetDecimal(4)));
                        }
                    }
                }
            }

            return sonuc;
        }

        // ------------------------------------------------------------------
        //  SQL RAPOR SORGULARI (SUM, AVG, COUNT, GROUP BY)
        // ------------------------------------------------------------------

        /// <summary>SUM: çıkış yapan tüm araçların toplam ücreti.</summary>
        public decimal ToplamGelir()
        {
            return TekDegerOku("SELECT COALESCE(SUM(ucret), 0) FROM park_kayitlari WHERE cikis_zamani IS NOT NULL");
        }

        /// <summary>AVG: çıkış başına ortalama ücret.</summary>
        public decimal OrtalamaUcret()
        {
            return TekDegerOku("SELECT COALESCE(AVG(ucret), 0) FROM park_kayitlari WHERE cikis_zamani IS NOT NULL");
        }

        private decimal TekDegerOku(string sql)
        {
            using (NpgsqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();
                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    return Convert.ToDecimal(komut.ExecuteScalar());
                }
            }
        }

        /// <summary>GROUP BY: araç türüne göre çıkış sayısı ve toplam gelir (hiç çıkışı olmayan türler 0 görünür).</summary>
        public List<TurOzeti> TurBazliOzet()
        {
            List<TurOzeti> sonuc = new List<TurOzeti>();

            using (NpgsqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                string sql = "SELECT t.ad, COUNT(p.id), COALESCE(SUM(p.ucret), 0) " +
                             "FROM arac_turleri t " +
                             "LEFT JOIN park_kayitlari p ON p.tur_id = t.id AND p.cikis_zamani IS NOT NULL " +
                             "GROUP BY t.id, t.ad " +
                             "ORDER BY t.id";

                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            sonuc.Add(new TurOzeti(
                                okuyucu.GetString(0),
                                Convert.ToInt32(okuyucu.GetInt64(1)),
                                okuyucu.GetDecimal(2)));
                        }
                    }
                }
            }

            return sonuc;
        }

        /// <summary>GROUP BY: çıkış tarihine göre günlük araç sayısı ve gelir.</summary>
        public List<GunlukGelir> GunlukGelirler()
        {
            List<GunlukGelir> sonuc = new List<GunlukGelir>();

            using (NpgsqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                string sql = "SELECT to_char(cikis_zamani, 'DD.MM.YYYY'), COUNT(*), SUM(ucret) " +
                             "FROM park_kayitlari " +
                             "WHERE cikis_zamani IS NOT NULL " +
                             "GROUP BY to_char(cikis_zamani, 'DD.MM.YYYY') " +
                             "ORDER BY MIN(cikis_zamani)";

                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            sonuc.Add(new GunlukGelir(
                                okuyucu.GetString(0),
                                Convert.ToInt32(okuyucu.GetInt64(1)),
                                okuyucu.GetDecimal(2)));
                        }
                    }
                }
            }

            return sonuc;
        }
    }
}
