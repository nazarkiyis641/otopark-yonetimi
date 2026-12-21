using System;

namespace OtoparkSistemi.Models
{
    /// <summary>
    /// ARAYÜZ (interface): "ücret hesaplayabilen her şey" için sözleşme.
    /// Arayüzde sadece neyin yapılacağı yazılır, nasıl yapılacağı yazılmaz.
    /// Arac sınıfı bu sözleşmeyi uygular, alt sınıflar da ücreti kendi tarifesine göre hesaplar.
    /// </summary>
    public interface IUcretlendirilebilir
    {
        // Tarifenin okunabilir özeti (örn. "İlk saat 40 TL, sonraki her saat 25 TL ...")
        string TarifeBilgisi { get; }

        // Verilen süre için ödenecek ücret
        decimal UcretHesapla(TimeSpan sure);
    }
}
