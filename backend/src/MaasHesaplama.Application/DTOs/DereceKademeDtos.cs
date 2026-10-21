namespace MaasHesaplama.Application.DTOs;

public sealed record TarihAraligiDto(DateOnly Baslangic, DateOnly Bitis);

/// <summary>Panelde "Derece/Kademe Hesapla" formundan gelen istek.</summary>
public sealed record DereceKademeHesaplaRequest(
    int MevcutDerece,
    int MevcutKademe,
    IReadOnlyList<TarihAraligiDto> HizmetDonemleri,
    IReadOnlyList<TarihAraligiDto>? AskerlikDonemleri,
    bool LiseHazirlik = false,
    bool OlumluSicil = false,
    bool TopluSozlesme = false,
    bool YuksekLisans = false);

/// <summary>Hesaplama sonucu — yeni derece/kademe ve dökümü.</summary>
public sealed record DereceKademeHesaplaSonucDto(
    string MevcutDurum,
    string YeniDurum,
    int ToplamHizmetGunu,
    int ToplamAskerlikGunu,
    int NetGun,
    string NetGunFormatli,
    int KazanilanDerece,
    int KazanilanKademe,
    int EkstraDerece,
    int EkstraKademe,
    string KalanKidem,
    string TerfiTarihi,
    bool TavanaUlasildi,
    string? Uyari);