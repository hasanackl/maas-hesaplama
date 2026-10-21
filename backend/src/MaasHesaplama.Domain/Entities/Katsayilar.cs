namespace MaasHesaplama.Domain.Entities;

/// <summary>
/// Fotoğraftaki "2026 Yılı Memur Bileşen Hesaplama Tablosu" başlığındaki dönemsel katsayılar.
/// Her yıl/dönem (Ocak/Temmuz zam dönemleri) için ayrı bir kayıt tutulur.
/// </summary>
public sealed class Katsayilar
{
    public required string Donem { get; init; } // örn. "2026 Temmuz"
    public decimal MaasKatsayisi { get; init; }        // örn. 1,575512
    public decimal TabanAyligiKatsayisi { get; init; }  // örn. 25,794915
    public decimal YanOdemeKatsayisi { get; init; }     // örn. 0,499649
}
