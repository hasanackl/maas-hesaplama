namespace MaasHesaplama.Application.DTOs;

/// <summary>Panelden "Hesapla" butonuna basınca gönderilen istek.</summary>
public sealed record MaasHesaplaRequest(
    string AdSoyad,
    string UnvanAdi,
    string OgrenimDurumu,   // "Lisans" gibi seed anahtarı
    string DereceKademe,    // "9/1" formatında
    bool Evli = false,
    int CocukSayisi = 0,
    bool TabipIseYeriHekimiEkGorevi = false // opsiyonel özel bileşenler için örnek bayrak
);

/// <summary>Tek bir bileşenin (Ek Gösterge, Özel Hizmet Tazminatı vb.) döküm satırı.</summary>
public sealed record HesaplamaKalemiDto(string Ad, string Formul, decimal Tutar);

/// <summary>"Hesapla" sonucu — resmi hesaplama tablosuyla birebir örtüşen döküm + toplam.</summary>
public sealed record MaasHesaplaSonucDto(
    string AdSoyad,
    string UnvanAdi,
    string OgrenimDurumu,
    string DereceKademe,
    string Donem,
    IReadOnlyList<HesaplamaKalemiDto> Kalemler,
    decimal ToplamMaas
);
