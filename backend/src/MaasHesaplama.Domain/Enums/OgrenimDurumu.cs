namespace MaasHesaplama.Domain.Enums;

/// <summary>
/// 657 sayılı Kanun'un 36. maddesine göre öğrenim durumu seviyeleri.
/// Excel'deki "Derece Tablosu" sekmesindeki sütun başlıklarıyla birebir eşleşir.
/// </summary>
public enum OgrenimDurumu
{
    Ilkokul = 1,
    Ortaokul = 2,
    Lise = 3,
    OnLisans = 4,
    Lisans = 5,
    YuksekLisans = 6,
    Doktora = 7
}

public static class OgrenimDurumuExtensions
{
    // JSON seed dosyasındaki (Excel'den birebir aktarılan) Türkçe anahtarlarla eşleme
    private static readonly Dictionary<OgrenimDurumu, string> _map = new()
    {
        [OgrenimDurumu.Ilkokul] = "İlkokul",
        [OgrenimDurumu.Ortaokul] = "Ortaokul",
        [OgrenimDurumu.Lise] = "Lise",
        [OgrenimDurumu.OnLisans] = "Ön Lisans",
        [OgrenimDurumu.Lisans] = "Lisans",
        [OgrenimDurumu.YuksekLisans] = "Yüksek Lisans",
        [OgrenimDurumu.Doktora] = "Doktora"
    };

    public static string ToSeedKey(this OgrenimDurumu ogrenim) => _map[ogrenim];

    public static OgrenimDurumu FromSeedKey(string key) =>
        _map.First(kv => kv.Value == key).Key;
}
