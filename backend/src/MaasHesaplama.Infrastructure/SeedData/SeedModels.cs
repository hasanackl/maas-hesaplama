using System.Text.Json.Serialization;

namespace MaasHesaplama.Infrastructure.SeedData;

// Bu sınıflar sadece JSON deserialize etmek için kullanılır (Infrastructure'a özeldir,
// Domain/Application katmanları bunları görmez — Onion mimarisinin sınır kuralı budur).

public sealed class KadroUnvaniSeed
{
    [JsonPropertyName("sira")] public int Sira { get; set; }
    [JsonPropertyName("unvan")] public string Unvan { get; set; } = default!;
    [JsonPropertyName("asgariOgrenim")] public string AsgariOgrenim { get; set; } = default!;
    [JsonPropertyName("girisDereceKademe")] public Dictionary<string, string?> GirisDereceKademe { get; set; } = new();
    [JsonPropertyName("ekGostergeTablosu")] public Dictionary<string, Dictionary<string, int?>> EkGostergeTablosu { get; set; } = new();
}

public sealed class KatsayilarSeed
{
    [JsonPropertyName("donem")] public string Donem { get; set; } = default!;
    [JsonPropertyName("maasKatsayisi")] public decimal MaasKatsayisi { get; set; }
    [JsonPropertyName("tabanAyligiKatsayisi")] public decimal TabanAyligiKatsayisi { get; set; }
    [JsonPropertyName("yanOdemeKatsayisi")] public decimal YanOdemeKatsayisi { get; set; }
}

public sealed class PuanTablosuSeed
{
    [JsonPropertyName("grup")] public string Grup { get; set; } = default!;
    [JsonPropertyName("ozelHizmetGostergesi")] public int OzelHizmetGostergesi { get; set; }
    [JsonPropertyName("ozelHizmetPuani")] public int OzelHizmetPuani { get; set; }
    [JsonPropertyName("ekOdemeGostergesi")] public int EkOdemeGostergesi { get; set; }
    [JsonPropertyName("ekOdemePuani")] public int EkOdemePuani { get; set; }
    [JsonPropertyName("isGuclugüPuani")] public int IsGuclugüPuani { get; set; }
    [JsonPropertyName("temelMaasGostergePuani")] public int TemelMaasGostergePuani { get; set; }
    [JsonPropertyName("tabanAylikPuani")] public int TabanAylikPuani { get; set; }
    [JsonPropertyName("ilaveOdemePuani")] public int IlaveOdemePuani { get; set; }
    [JsonPropertyName("yemekPuani")] public int YemekPuani { get; set; }
    [JsonPropertyName("makamPuani")] public int MakamPuani { get; set; }
}

public sealed class UnvanPuanGrubuSeed
{
    [JsonPropertyName("unvan")] public string Unvan { get; set; } = default!;
    [JsonPropertyName("grup")] public string Grup { get; set; } = default!;
}
