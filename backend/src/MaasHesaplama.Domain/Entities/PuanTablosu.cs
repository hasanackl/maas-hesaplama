using MaasHesaplama.Domain.Enums;

namespace MaasHesaplama.Domain.Entities;

/// <summary>
/// Fotoğraftaki hesaplama tablolarının her birinde geçen "Puan" değerlerini
/// PuanGrubu bazında tutar. Bu değerler ilgili yılın "Memur ve Diğer Kamu Görevlilerine
/// Yapılacak Ek Ödemelerin Ödenmesine Dair Kararname" eki cetvellerinden alınır;
/// bu projede TEMSİLİ (örnek) değerlerle seed edilmiştir — canlıya almadan önce
/// güncel resmi cetvelle değiştirilmelidir.
/// </summary>
public sealed class PuanTablosu
{
    public PuanGrubu Grup { get; init; }

    public int OzelHizmetGostergesi { get; init; }   // genelde 9500 (sabit)
    public int OzelHizmetPuani { get; init; }         // Özel Hizmet Tazminatı Hesaplama > Puan
    public int EkOdemeGostergesi { get; init; }       // genelde 9500 (sabit)
    public int EkOdemePuani { get; init; }            // Ek Ödeme Hesaplama > Puan
    public int IsGuclugüPuani { get; init; }          // İş Güçlüğü Hesaplama > Puan
    public int TemelMaasGostergePuani { get; init; }  // Temel Maaş (Maaş) Hesaplama > Puan (derece/kademe gösterge tablosu)
    public int TabanAylikPuani { get; init; } = 1000; // Taban Aylık Hesaplama > Puan (genelde sabit 1000)
    public int IlaveOdemePuani { get; init; }         // İlave Ödeme Hesaplama > Puan
    public int YemekPuani { get; init; } = 2100;      // Yemek Parası Hesaplama > Puan
    public int MakamPuani { get; init; }              // Makam Tazminatı Hesaplama > Puan (çoğu unvanda 0)
}
