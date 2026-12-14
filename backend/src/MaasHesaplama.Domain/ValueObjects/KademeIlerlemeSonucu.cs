namespace MaasHesaplama.Domain.ValueObjects;

/// <summary>
/// KademeIlerlemeHesaplayici'nin ürettiği, tüm ara adımları da içeren sonuç.
/// Application katmanı bunu kullanıcıya sunulacak DTO'ya dönüştürür.
/// </summary>
public sealed record KademeIlerlemeSonucu(
    DereceKademe MevcutDurum,
    DereceKademe YeniDurum,
    int ToplamHizmetGunu,
    int ToplamAskerlikGunu,
    int NetGun,
    int NetGunYil,
    int KazanilanDerece,
    int KazanilanKademe,
    int EkstraDerece,
    int EkstraKademe,
    int KalanAy,
    int KalanGun,
    int TerfiyeKalanAy,
    int TerfiyeKalanGun,
    DateOnly TerfiTarihi,
    bool TavanaUlasildi);