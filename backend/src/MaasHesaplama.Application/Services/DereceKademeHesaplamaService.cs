using MaasHesaplama.Application.DTOs;
using MaasHesaplama.Application.Interfaces;
using MaasHesaplama.Domain.Services;
using MaasHesaplama.Domain.ValueObjects;

namespace MaasHesaplama.Application.Services;

public sealed class DereceKademeHesaplamaService : IDereceKademeHesaplamaService
{
    public DereceKademeHesaplaSonucDto Hesapla(DereceKademeHesaplaRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Application katmanı DTO -> Domain value object dönüşümünden sorumludur;
        // Domain katmanı DTO'ları hiç görmez (Onion'ın bağımlılık kuralı budur).
        var mevcutDurum = new DereceKademe(request.MevcutDerece, request.MevcutKademe);
        var hizmetDonemleri = MapDonemler(request.HizmetDonemleri, nameof(request.HizmetDonemleri));
        var askerlikDonemleri = MapDonemler(
            request.AskerlikDonemleri ?? Array.Empty<TarihAraligiDto>(), nameof(request.AskerlikDonemleri));

        var sonuc = KademeIlerlemeHesaplayici.Hesapla(
            mevcutDurum,
            hizmetDonemleri,
            askerlikDonemleri,
            request.LiseHazirlik,
            request.OlumluSicil,
            request.TopluSozlesme,
            request.YuksekLisans,
            DateOnly.FromDateTime(DateTime.Today));

        var uyari = sonuc.TavanaUlasildi
            ? "Hesaplanan kıdem 1. dereceyi aştığı için sonuç 1. derecede sabitlendi."
            : null;

        var netGunFormatli = $"{sonuc.NetGunYil} yıl {sonuc.KalanAy} ay {sonuc.KalanGun} gün";

        return new DereceKademeHesaplaSonucDto(
            sonuc.MevcutDurum.ToString(),
            sonuc.YeniDurum.ToString(),
            sonuc.ToplamHizmetGunu,
            sonuc.ToplamAskerlikGunu,
            sonuc.NetGun,
            netGunFormatli,
            sonuc.KazanilanDerece,
            sonuc.KazanilanKademe,
            sonuc.EkstraDerece,
            sonuc.EkstraKademe,
            $"{sonuc.TerfiyeKalanAy} ay {sonuc.TerfiyeKalanGun} gün",
            sonuc.TerfiTarihi.ToString("dd.MM.yyyy"),
            sonuc.TavanaUlasildi,
            uyari);
    }

    private static List<TarihAraligi> MapDonemler(IReadOnlyList<TarihAraligiDto> donemler, string paramAdi)
    {
        try
        {
            return donemler.Select(d => new TarihAraligi(d.Baslangic, d.Bitis)).ToList();
        }
        catch (ArgumentException ex)
        {
            // Hangi tarih aralığının hatalı olduğunu kullanıcıya taşımak için hata mesajını zenginleştirir.
            throw new ArgumentException($"'{paramAdi}' içindeki bir tarih aralığı geçersiz: {ex.Message}", paramAdi, ex);
        }
    }
}