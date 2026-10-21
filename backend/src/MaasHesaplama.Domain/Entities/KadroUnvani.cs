using MaasHesaplama.Domain.Enums;
using MaasHesaplama.Domain.ValueObjects;

namespace MaasHesaplama.Domain.Entities;

/// <summary>
/// "Kadro Unvanlarına Göre Öğrenim Durumu / Giriş Derece-Kademe Tablosu" excel'inden
/// bire bir aktarılan bir kadro unvanı kaydı.
/// </summary>
public sealed class KadroUnvani
{
    public int Sira { get; init; }
    public required string UnvanAdi { get; init; }
    public OgrenimDurumu AsgariOgrenim { get; init; }

    /// <summary>Her öğrenim seviyesi için memuriyete giriş derece/kademesi (o seviye asgari şartı karşılamıyorsa null).</summary>
    public required IReadOnlyDictionary<OgrenimDurumu, DereceKademe?> GirisDereceKademeleri { get; init; }

    /// <summary>
    /// Öğrenim seviyesi -> (derece bandı "1D".."8D" -> ek gösterge puanı).
    /// Kademenin ek göstergeye etkisi yoktur (aynı derecedeki 3-4 kademe aynı ek göstergeyi paylaşır).
    /// </summary>
    public required IReadOnlyDictionary<OgrenimDurumu, IReadOnlyDictionary<string, int?>> EkGostergeTablosu { get; init; }

    /// <summary>Verilen öğrenim seviyesiyle bu unvana atanabilir mi?</summary>
    public bool OgrenimUygunMu(OgrenimDurumu ogrenim) =>
        GirisDereceKademeleri.TryGetValue(ogrenim, out var dk) && dk is not null;

    /// <summary>Seçilen öğrenim seviyesi için memuriyete giriş derece/kademesi (bu, seçilebilecek EN DÜŞÜK derece/kademedir; kişi kıdemliyse daha yüksek derece/kademe seçilebilir).</summary>
    public DereceKademe? GirisDereceKademesi(OgrenimDurumu ogrenim) =>
        GirisDereceKademeleri.TryGetValue(ogrenim, out var dk) ? dk : null;

    /// <summary>Belirli bir derece için ek gösterge puanını döndürür (kademeden bağımsız). Kayıt yoksa 0.</summary>
    public int EkGostergePuani(OgrenimDurumu ogrenim, DereceKademe dereceKademe)
    {
        if (!EkGostergeTablosu.TryGetValue(ogrenim, out var bandTablosu)) return 0;
        var bandKey = dereceKademe.ToEkGostergeBandKey();
        return bandTablosu.TryGetValue(bandKey, out var puan) ? puan ?? 0 : 0;
    }
}
