namespace MaasHesaplama.Application.DTOs;

/// <summary>Panelde "Unvan" dropdown'ını doldurmak için.</summary>
public sealed record KadroUnvaniListDto(int Sira, string UnvanAdi, string AsgariOgrenim);

/// <summary>Unvan seçildikten sonra "Mezuniyet Durumu" dropdown'ını doldurmak için (o unvana uygun olmayan seviyeler elenir).</summary>
public sealed record OgrenimSecenekDto(string Value, string Label);

/// <summary>Unvan + öğrenim durumu seçildikten sonra "Derece/Kademe" dropdown'ını doldurmak için.</summary>
public sealed record DereceKademeSecenekDto(string Value, string Label, bool VarsayilanGiris);
