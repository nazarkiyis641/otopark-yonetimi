# Kampüs Otopark Yönetim Sistemi (C# Windows Forms + PostgreSQL)

Kütahya Dumlupınar Üniversitesi - Yönetim Bilişim Sistemleri - C# dersi projesi.

## 1. Çalıştırmadan önce (ilk kurulum)

1. **PostgreSQL** çalışıyor olmalı (Windows'ta "Services" içinde postgresql servisi "Running").
2. **DBeaver** ile bağlanıp `otopark` adında boş bir veritabanı oluşturun
   (veritabanına sağ tık > Create > Database, ya da SQL: `CREATE DATABASE otopark;`).
3. `veritabani.sql` dosyasını `otopark` veritabanında çalıştırın (tabloları ve tarifeleri oluşturur).
   Çalıştırmasanız da program ilk açılışta tabloları kendisi oluşturur.
4. `OtoparkSistemi/Data/VeritabaniBaglantisi.cs` içindeki `SIFRENIZI_YAZIN` yazısını kendi
   PostgreSQL şifrenizle değiştirin. (Şifreyi Copilot'a / yapay zekaya vermeyin.)
5. `OtoparkSistemi.sln` dosyasını Visual Studio ile açın. Npgsql paketi otomatik indirilir
   (internet gerekir): Çözüm > sağ tık > "NuGet paketlerini geri yükle".
6. F5 ile çalıştırın. Başlıkta **[PostgreSQL bağlı]** yazıyorsa her şey tamamdır.

Veritabanına ulaşılamazsa uygulama **geçici mod**da açılır (veri kaydedilmez, ekranda uyarı çıkar).

## 2. Sınıf yapısı

```
IUcretlendirilebilir (arayüz)
        ^
        |
      Arac (abstract)  ---- TurAdi, TarifeBilgisi, UcretHesapla(TimeSpan) [abstract]
        |                    UcretHesapla(int dakika) [aşırı yükleme]
        |                    BilgiYazdir() [virtual]
        +-- Otomobil
        |      +-- ElektrikliOtomobil   (çok seviyeli kalıtım, base.UcretHesapla, %25 indirim)
        +-- Motosiklet                  (BilgiYazdir -> new ile GİZLEME)
        +-- Minibus                     (BilgiYazdir -> override ile EZME)

Tarife / Tarifeler      : tarife bilgisi (veritabanından yüklenir)
AracFabrikasi           : türe göre nesne üretir
OtoparkYonetici         : giriş-çıkış, kapasite, istatistik (bellekte, veritabanından bağımsız)
Data/                   : PostgreSQL katmanı (VeritabaniBaglantisi, AracTuruDeposu, ParkKaydiDeposu)
AnaForm                 : Windows Forms arayüzü (kod ile oluşturulur)
```

## 3. Derste öğrenilen konular ve projedeki yeri

| Konu | Projede nerede |
|---|---|
| Sınıf, nesne, metot, field | Tüm Models klasörü |
| Kapsülleme | `private` alanlar, `public` özellikler (Arac, Tarife) |
| Parametre, aşırı yükleme | `UcretHesapla(TimeSpan)` ve `UcretHesapla(int dakika)` |
| Tip dönüşümü | `Convert`, `decimal`/`int` dönüşümleri, `ToString` biçimlendirme |
| Kalıtım, base | `Otomobil : Arac`, `ElektrikliOtomobil : Otomobil`, `base(...)` |
| Soyut sınıf | `abstract class Arac` |
| Metot ezme (override) | `Minibus.BilgiYazdir`, `ElektrikliOtomobil.BilgiYazdir` |
| Metot gizleme (new) | `Motosiklet.BilgiYazdir` |
| Arayüz | `IUcretlendirilebilir` |
| Diziler, koleksiyonlar | `List<Arac>`, `List<CikisKaydi>`, `Dictionary`/dizi örnekleri |
| Kontrol deyimleri, döngü | Plaka doğrulama (Regex kullanmadan), kademeli ücret |

Ders dışı (bir adım ileri): Windows Forms, PostgreSQL (Npgsql), try-catch, birim testleri.

## 4. Ücret kuralı

- İlk 15 dakika ücretsiz.
- Başlanan saat tam saat sayılır.
- İlk saat + (saat - 1) x sonraki saat, günlük tavanı geçemez; tam günler x günlük tavan.

| Tür | İlk saat | Sonraki saat | Günlük tavan |
|---|---|---|---|
| Otomobil | 40 | 25 | 250 |
| Elektrikli Otomobil | Otomobil - %25 | | |
| Motosiklet | 20 | 12 | 120 |
| Minibüs | 80 | 50 | 500 |

Tarifeler `arac_turleri` tablosundan okunur; DBeaver'da değiştirip programı yeniden açınca ücretler değişir.

## 5. Veritabanı

```
arac_turleri (tur_adi PK, ilk_saat_ucreti, sonraki_saat_ucreti, gunluk_tavan, indirim_orani)
      1
      |
      N
park_kayitlari (id PK, plaka, tur_adi FK, giris_zamani, cikis_zamani NULL, ucret NULL)
```

- `cikis_zamani` boşsa araç içeridedir.
- Aynı plaka aynı anda iki kez içeride olamaz (kısmi tekil indeks `ux_iceride_plaka`).
- Tüm sorgular parametreli yazılmıştır (SQL injection'a karşı).

"SQL Raporları" sekmesindeki sorgular: toplam gelir (SUM), ortalama ücret (AVG), araç sayısı (COUNT),
türe göre özet (LEFT JOIN + GROUP BY), günlük gelir (GROUP BY tarih).

## 6. Testler

`OtoparkSistemi.Tests` projesi: 40 birim testi (ücret hesabı, kapasite, plaka, istatistik,
arayüz, aşırı yükleme, gizleme/ezme, tarife yükleme). Testler veritabanına bağlanmaz.
Visual Studio: Test > Test Gezgini > Tümünü Çalıştır.

## 7. Sunum günü demo akışı

1. Uygulamayı aç, başlıktaki **[PostgreSQL bağlı]** yazısını göster.
2. "Demo verisi" ile örnek kayıtları yükle, DBeaver'da `park_kayitlari` tablosunu göster.
3. Araç girişi yap (geçersiz plaka dene), hızlı simülasyon ile süreyi ilerlet, çıkış yap, ücreti göster.
4. "SQL Raporları" sekmesini aç, aynı sayıları DBeaver'da SQL ile doğrula.
5. "OOP Gösterimi" butonu: gizleme ve ezme farkını, aşırı yüklemeyi göster.
6. Test Gezgini'nde testleri çalıştır.
