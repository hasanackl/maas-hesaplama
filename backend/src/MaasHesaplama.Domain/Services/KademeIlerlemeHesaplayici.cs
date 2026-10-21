using MaasHesaplama.Domain.ValueObjects;

namespace MaasHesaplama.Domain.Services;

/// <summary>
/// Hizmet süresine göre derece/kademe ilerlemesini hesaplayan saf iş kuralı motoru.
/// Hiçbir dış bağımlılığı (repository, I/O) yoktur; bu yüzden Domain katmanında yaşar.
/// </summary>
public static class KademeIlerlemeHesaplayici
{
    /// <summary>Kamu personel mevzuatında bir hizmet yılı 360 gün kabul edilir.</summary>
    public const int GunYil = 360;

    /// <summary>Bir hizmet ayı 30 gün kabul edilir.</summary>
    public const int GunAy = 30;

    /// <summary>Her 3 kademe artışı 1 derece düşürür.</summary>
    private const int DereceBasinaKademe = 3;

    /// <summary>1. derece en yüksek derecedir; bunun altına inilemez.</summary>
    private const int MinDerece = 1;

    /// <summary>1. derecede kademe bu sınırı aşamaz; taşan kademeler bu değere sabitlenir.</summary>
    private const int TavanKademeSiniri = 4;

    public static KademeIlerlemeSonucu Hesapla(
        DereceKademe mevcutDurum,
        IReadOnlyList<TarihAraligi> hizmetDonemleri,
        IReadOnlyList<TarihAraligi> askerlikDonemleri,
        bool liseHazirlik,
        bool olumluSicil,
        bool topluSozlesme,
        bool yuksekLisans,
        DateOnly hesaplamaTarihi)
    {
        ArgumentNullException.ThrowIfNull(mevcutDurum);
        ArgumentNullException.ThrowIfNull(hizmetDonemleri);
        ArgumentNullException.ThrowIfNull(askerlikDonemleri);

        if (hizmetDonemleri.Count == 0)
            throw new ArgumentException("En az bir hizmet dönemi girilmelidir.", nameof(hizmetDonemleri));

        // 1) Net gün: askerlik günü hizmet gününü aşarsa 0'da sabitlenir (negatif kıdem oluşmaz).
        var hizmetGunu = hizmetDonemleri.Sum(d => d.GunSayisi());
        var askerlikGunu = askerlikDonemleri.Sum(d => d.GunSayisi());
        var netGun = hizmetGunu + askerlikGunu;

        // 2) Net gün -> tam yıl + kalan gün. Tam yıl 3'e bölünerek derece/kademeye çevrilir.
        var tamYil = netGun / GunYil;
        var kalanGun = netGun % GunYil;

        var kazanilanDerece = tamYil / DereceBasinaKademe;
        var kazanilanKademe = tamYil % DereceBasinaKademe;

        // 3) Ekstra kazanımlar toplama eklenir.
        var ekstraKademe = (liseHazirlik ? 1 : 0) + (olumluSicil ? 1 : 0) + (yuksekLisans ? 1 : 0);
        var ekstraDerece = topluSozlesme ? 1 : 0;

        var toplamKademe = mevcutDurum.Kademe + kazanilanKademe + ekstraKademe;
        var toplamDerece = mevcutDurum.Derece - kazanilanDerece - ekstraDerece;

        // 4) Dönüşüm kuralı: her 3 kademe artışı 1 derece düşürür (derece 1'e doğru küçülür).
        //    Derece 1'e ulaşılırsa döngü durur; taşan kademeler adım 5'te sınırlanır.
        var tavanaUlasildi = false;
        while (toplamKademe > DereceBasinaKademe)
        {
            if (toplamDerece - 1 < MinDerece)
            {
                tavanaUlasildi = true;
                break;
            }
            toplamKademe -= DereceBasinaKademe;
            toplamDerece -= 1;
        }

        // 5) Edge case: derece 1'in altına düşemez; kademe de 1. derecede TavanKademeSiniri'ni aşamaz.
        if (toplamDerece < MinDerece)
        {
            toplamDerece = MinDerece;
            tavanaUlasildi = true;
        }
        if (tavanaUlasildi && toplamKademe > TavanKademeSiniri)
            toplamKademe = TavanKademeSiniri;

        var yeniDurum = new DereceKademe(toplamDerece, toplamKademe);

        // 6) Kalan (3'e bölünemeyen / tam yıla ulaşmayan) günler kıdem ay/günü olarak saklanır.
        var kalanAy = kalanGun / GunAy;
        var kalanGunSonuc = kalanGun % GunAy;

        // 7) Terfi tarihi: kalan gün tam 1 hizmet yılına (360 gün) tamamlanınca bir sonraki
        //    kademe kazanılır; bu yüzden eksik kalan gün kadar bugünün üzerine eklenir.
        var terfiyeKalanGunToplam = GunYil - kalanGun;
        var terfiTarihi = hesaplamaTarihi.AddDays(terfiyeKalanGunToplam);
        var terfiyeKalanAy = terfiyeKalanGunToplam / GunAy;
        var terfiyeKalanGunSonuc = terfiyeKalanGunToplam % GunAy;

        return new KademeIlerlemeSonucu(
            mevcutDurum,
            yeniDurum,
            hizmetGunu,
            askerlikGunu,
            netGun,
            tamYil,
            kazanilanDerece,
            kazanilanKademe,
            ekstraDerece,
            ekstraKademe,
            kalanAy,
            kalanGunSonuc,
            terfiyeKalanAy,
            terfiyeKalanGunSonuc,
            terfiTarihi,
            tavanaUlasildi);
    }
}