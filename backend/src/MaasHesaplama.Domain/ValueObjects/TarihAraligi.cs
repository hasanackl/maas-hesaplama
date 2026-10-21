namespace MaasHesaplama.Domain.ValueObjects;

/// <summary>
/// Hizmet veya askerlik süresi gibi bir başlangıç-bitiş tarih aralığını temsil eder.
/// Gün sayısı, her iki tarih de DAHİL edilerek hesaplanır (örn. 01.01.2020-01.01.2020 = 1 gün).
/// </summary>
public sealed record TarihAraligi
{
    public DateOnly Baslangic { get; }
    public DateOnly Bitis { get; }

    public TarihAraligi(DateOnly baslangic, DateOnly bitis)
    {
        if (bitis < baslangic)
            throw new ArgumentException(
                $"Bitiş tarihi ({bitis:dd.MM.yyyy}) başlangıç tarihinden ({baslangic:dd.MM.yyyy}) önce olamaz.");

        Baslangic = baslangic;
        Bitis = bitis;
    }

    public int GunSayisi() => Bitis.DayNumber - Baslangic.DayNumber + 1;
}