using System.Text.Json;
using MaasHesaplama.Domain.Entities;
using MaasHesaplama.Domain.Enums;
using MaasHesaplama.Domain.ValueObjects;

namespace MaasHesaplama.Infrastructure.SeedData;

/// <summary>
/// JSON seed dosyalarını (Excel'den üretilmiştir, bkz. /tools/excel_to_json.py) uygulama
/// ayağa kalkarken bir kez okuyup bellekte tutan basit bir "in-memory veri kaynağı".
/// Gerçek bir veritabanına geçilecekse (EF Core + SQL Server/PostgreSQL), bu sınıfın
/// yerini bir DbContext + Migration alır; Application katmanındaki interface'ler
/// (IKadroUnvaniRepository vb.) DEĞİŞMEDEN kalır — Onion mimarisinin sağladığı esneklik budur.
/// </summary>
public sealed class SeedDataStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public IReadOnlyList<KadroUnvani> KadroUnvanlari { get; }
    public Katsayilar Katsayilar { get; }
    public IReadOnlyDictionary<PuanGrubu, PuanTablosu> PuanTablolari { get; }
    public IReadOnlyDictionary<string, PuanGrubu> UnvanPuanGruplari { get; }

    public SeedDataStore(string seedKlasoru)
    {
        KadroUnvanlari = YukleKadroUnvanlari(Path.Combine(seedKlasoru, "kadro_unvanlari_seed.json"));
        Katsayilar = YukleKatsayilar(Path.Combine(seedKlasoru, "katsayilar_seed.json"));
        PuanTablolari = YuklePuanTablolari(Path.Combine(seedKlasoru, "puan_tablosu_seed.json"));
        UnvanPuanGruplari = YukleUnvanPuanGruplari(Path.Combine(seedKlasoru, "unvan_puan_grubu_seed.json"));
    }

    private static List<KadroUnvani> YukleKadroUnvanlari(string yol)
    {
        var raw = JsonSerializer.Deserialize<List<KadroUnvaniSeed>>(File.ReadAllText(yol), JsonOptions)!;

        return raw.Select(r =>
        {
            var giris = new Dictionary<OgrenimDurumu, DereceKademe?>();
            foreach (var (key, val) in r.GirisDereceKademe)
            {
                var ogrenim = OgrenimDurumuExtensions.FromSeedKey(key);
                giris[ogrenim] = DereceKademe.TryParse(val, out var dk) ? dk : null;
            }

            var ekGosterge = new Dictionary<OgrenimDurumu, IReadOnlyDictionary<string, int?>> ();
            foreach (var (key, bandTablosu) in r.EkGostergeTablosu)
            {
                var ogrenim = OgrenimDurumuExtensions.FromSeedKey(key);
                ekGosterge[ogrenim] = bandTablosu;
            }

            return new KadroUnvani
            {
                Sira = r.Sira,
                UnvanAdi = r.Unvan,
                AsgariOgrenim = OgrenimDurumuExtensions.FromSeedKey(r.AsgariOgrenim),
                GirisDereceKademeleri = giris,
                EkGostergeTablosu = ekGosterge
            };
        }).ToList();
    }

    private static Katsayilar YukleKatsayilar(string yol)
    {
        var raw = JsonSerializer.Deserialize<KatsayilarSeed>(File.ReadAllText(yol), JsonOptions)!;
        return new Katsayilar
        {
            Donem = raw.Donem,
            MaasKatsayisi = raw.MaasKatsayisi,
            TabanAyligiKatsayisi = raw.TabanAyligiKatsayisi,
            YanOdemeKatsayisi = raw.YanOdemeKatsayisi
        };
    }

    private static Dictionary<PuanGrubu, PuanTablosu> YuklePuanTablolari(string yol)
    {
        var raw = JsonSerializer.Deserialize<List<PuanTablosuSeed>>(File.ReadAllText(yol), JsonOptions)!;
        return raw.ToDictionary(
            r => Enum.Parse<PuanGrubu>(r.Grup),
            r => new PuanTablosu
            {
                Grup = Enum.Parse<PuanGrubu>(r.Grup),
                OzelHizmetGostergesi = r.OzelHizmetGostergesi,
                OzelHizmetPuani = r.OzelHizmetPuani,
                EkOdemeGostergesi = r.EkOdemeGostergesi,
                EkOdemePuani = r.EkOdemePuani,
                IsGuclugüPuani = r.IsGuclugüPuani,
                TemelMaasGostergePuani = r.TemelMaasGostergePuani,
                TabanAylikPuani = r.TabanAylikPuani,
                IlaveOdemePuani = r.IlaveOdemePuani,
                YemekPuani = r.YemekPuani,
                MakamPuani = r.MakamPuani
            });
    }

    private static Dictionary<string, PuanGrubu> YukleUnvanPuanGruplari(string yol)
    {
        var raw = JsonSerializer.Deserialize<List<UnvanPuanGrubuSeed>>(File.ReadAllText(yol), JsonOptions)!;
        return raw.ToDictionary(r => r.Unvan, r => Enum.Parse<PuanGrubu>(r.Grup));
    }
}
