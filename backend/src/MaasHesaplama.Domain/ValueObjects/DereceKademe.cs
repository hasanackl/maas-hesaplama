namespace MaasHesaplama.Domain.ValueObjects;

/// <summary>
/// "9/1", "6/3" gibi derece/kademe çiftini temsil eden değer nesnesi.
/// Derece: 1 (en yüksek) - 15 (en düşük). Kademe: 1-3 (bazı derecelerde 1-4).
/// </summary>
public sealed record DereceKademe
{
    public int Derece { get; }
    public int Kademe { get; }

    public DereceKademe(int derece, int kademe)
    {
        if (derece is < 1 or > 15)
            throw new ArgumentOutOfRangeException(nameof(derece), "Derece 1-15 aralığında olmalıdır.");
        if (kademe is < 1 or > 4)
            throw new ArgumentOutOfRangeException(nameof(kademe), "Kademe 1-4 aralığında olmalıdır.");

        Derece = derece;
        Kademe = kademe;
    }

    /// <summary>"9/1" formatındaki metni parse eder.</summary>
    public static DereceKademe Parse(string metin)
    {
        var parcalar = metin.Split('/', StringSplitOptions.TrimEntries);
        if (parcalar.Length != 2 || !int.TryParse(parcalar[0], out var derece) || !int.TryParse(parcalar[1], out var kademe))
            throw new FormatException($"'{metin}' geçerli bir derece/kademe formatı değil. Beklenen format: '9/1'.");

        return new DereceKademe(derece, kademe);
    }

    public static bool TryParse(string? metin, out DereceKademe? sonuc)
    {
        sonuc = null;
        if (string.IsNullOrWhiteSpace(metin) || metin == "—") return false;
        try { sonuc = Parse(metin); return true; }
        catch { return false; }
    }

    /// <summary>Ek gösterge tablosunda kullanılan "1D".."8D" anahtarını üretir (derece bandı).</summary>
    public string ToEkGostergeBandKey()
    {
        var bant = Derece switch
        {
            <= 1 => 1,
            _ => Derece <= 8 ? Derece : 8 // 8. dereceden düşük (9-15) dereceler ek gösterge almaz -> 0
        };
        return $"{bant}D";
    }

    public override string ToString() => $"{Derece}/{Kademe}";
}
