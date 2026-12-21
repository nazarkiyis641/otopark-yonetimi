-- =====================================================================
--  Kampüs Otopark Yönetim Sistemi - PostgreSQL veritabanı betiği
--  Kullanım: DBeaver'da "otopark" adlı bir veritabanı oluşturun,
--  bu dosyayı o veritabanında çalıştırın (Alt+X ile betik olarak).
--  Çalıştırmasanız da uygulama açılışta aynı tabloları kendisi oluşturur.
-- =====================================================================

-- 1) Araç türleri ve tarifeleri
CREATE TABLE IF NOT EXISTS arac_turleri (
    id                  SERIAL PRIMARY KEY,
    ad                  VARCHAR(50)   NOT NULL UNIQUE,
    ilk_saat_ucreti     NUMERIC(10,2) NOT NULL,
    sonraki_saat_ucreti NUMERIC(10,2) NOT NULL,
    gunluk_tavan        NUMERIC(10,2) NOT NULL,
    indirim_orani       NUMERIC(4,2)  NOT NULL DEFAULT 0
);

-- 2) Park kayıtları (cikis_zamani ve ucret, araç çıkana kadar NULL kalır)
CREATE TABLE IF NOT EXISTS park_kayitlari (
    id            SERIAL PRIMARY KEY,
    plaka         VARCHAR(10)   NOT NULL,
    tur_id        INTEGER       NOT NULL REFERENCES arac_turleri(id),
    giris_zamani  TIMESTAMP     NOT NULL,
    cikis_zamani  TIMESTAMP     NULL,
    ucret         NUMERIC(10,2) NULL
);

-- Aynı plaka aynı anda iki kez "içeride" olamaz
CREATE UNIQUE INDEX IF NOT EXISTS ux_iceride_plaka
    ON park_kayitlari (plaka) WHERE cikis_zamani IS NULL;

-- 3) Başlangıç tarifeleri
INSERT INTO arac_turleri (ad, ilk_saat_ucreti, sonraki_saat_ucreti, gunluk_tavan, indirim_orani)
SELECT * FROM (VALUES
    ('Otomobil',            40, 25, 250, 0),
    ('Elektrikli Otomobil', 40, 25, 250, 0.25),
    ('Motosiklet',          20, 12, 120, 0),
    ('Minibüs',             80, 50, 500, 0)
) AS v (ad, ilk, sonraki, tavan, indirim)
WHERE NOT EXISTS (SELECT 1 FROM arac_turleri);

-- =====================================================================
--  Rapor için örnek sorgular (DBeaver'da deneyin, ekran görüntüsü alın)
-- =====================================================================

-- İçerideki araçlar (JOIN)
SELECT p.plaka, t.ad AS tur, p.giris_zamani
FROM park_kayitlari p
JOIN arac_turleri t ON t.id = p.tur_id
WHERE p.cikis_zamani IS NULL
ORDER BY p.giris_zamani;

-- Toplam gelir ve ortalama ücret (SUM, AVG)
SELECT SUM(ucret) AS toplam_gelir, AVG(ucret) AS ortalama_ucret
FROM park_kayitlari
WHERE cikis_zamani IS NOT NULL;

-- Araç türüne göre adet ve gelir (GROUP BY)
SELECT t.ad, COUNT(p.id) AS adet, COALESCE(SUM(p.ucret), 0) AS gelir
FROM arac_turleri t
LEFT JOIN park_kayitlari p ON p.tur_id = t.id AND p.cikis_zamani IS NOT NULL
GROUP BY t.id, t.ad
ORDER BY t.id;

-- En uzun kalan araç
SELECT plaka, cikis_zamani - giris_zamani AS kalis_suresi
FROM park_kayitlari
WHERE cikis_zamani IS NOT NULL
ORDER BY cikis_zamani - giris_zamani DESC
LIMIT 1;
