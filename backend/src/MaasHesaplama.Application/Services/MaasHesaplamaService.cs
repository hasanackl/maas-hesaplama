using MaasHesaplama.Application.DTOs;
using MaasHesaplama.Application.Interfaces;
using MaasHesaplama.Domain.Enums;
using MaasHesaplama.Domain.ValueObjects;

namespace MaasHesaplama.Application.Services;

/// <summary>
/// "2026 Yılı Memur Bileşen Hesaplama Tablosu" fotoğrafındaki formülleri uygular.
/// Her bileşen Gösterge/Puan x Katsayı (x /100) şeklindedir; detaylar için README'deki
/// "Hesaplama Mantığı" bölümüne bakınız.
/// </summary>
public sealed class MaasHesaplamaService : IMaasHesaplamaService
{
    private readonly IKadroUnvaniRepository _unvanRepo;
    private readonly IKatsayilarRepository _katsayiRepo;
    private readonly IPuanRepository _puanRepo;

    public MaasHesaplamaService(
        IKadroUnvaniRepository unvanRepo,
        IKatsayilarRepository katsayiRepo,
        IPuanRepository puanRepo)
    {
        _unvanRepo = unvanRepo;
        _katsayiRepo = katsayiRepo;
        _puanRepo = puanRepo;
    }

    public async Task<IReadOnlyList<KadroUnvaniListDto>> GetUnvanlarAsync()
    {
        var unvanlar = await _unvanRepo.GetAllAsync();
        return unvanlar
            .OrderBy(u => u.UnvanAdi)
            .Select(u => new KadroUnvaniListDto(u.Sira, u.UnvanAdi, u.AsgariOgrenim.ToSeedKey()))
            .ToList();
    }

    public async Task<IReadOnlyList<OgrenimSecenekDto>> GetOgrenimSecenekleriAsync(string unvanAdi)
    {
        var unvan = await _unvanRepo.GetByAdAsync(unvanAdi)
            ?? throw new KeyNotFoundException($"'{unvanAdi}' adında bir kadro unvanı bulunamadı.");

        return unvan.GirisDereceKademeleri
            .Where(kv => kv.Value is not null)
            .Select(kv => new OgrenimSecenekDto(kv.Key.ToSeedKey(), kv.Key.ToSeedKey()))
            .ToList();
    }

    public async Task<IReadOnlyList<DereceKademeSecenekDto>> GetDereceKademeSecenekleriAsync(string unvanAdi, string ogrenimDurumu)
    {
        var unvan = await _unvanRepo.GetByAdAsync(unvanAdi)
            ?? throw new KeyNotFoundException($"'{unvanAdi}' adında bir kadro unvanı bulunamadı.");

        var ogrenim = OgrenimDurumuExtensions.FromSeedKey(ogrenimDurumu);
        var giris = unvan.GirisDereceKademesi(ogrenim)
            ?? throw new InvalidOperationException($"'{unvanAdi}' unvanı için '{ogrenimDurumu}' öğrenim seviyesiyle atama yapılamaz.");

        // Giriş derece/kademesinden 1. dereceye kadar tüm kombinasyonları üret (kıdem ilerleyişi).
        var secenekler = new List<DereceKademeSecenekDto>();
        for (var derece = giris.Derece; derece >= 1; derece--)
        {
            var maxKademe = derece == giris.Derece ? giris.Kademe : 4;
            for (var kademe = (derece == giris.Derece ? giris.Kademe : 1); kademe <= (derece == giris.Derece ? maxKademe : 4); kademe++)
            {
                var dk = new DereceKademe(derece, kademe);
                var varsayilan = derece == giris.Derece && kademe == giris.Kademe;
                secenekler.Add(new DereceKademeSecenekDto(dk.ToString(), dk.ToString(), varsayilan));
            }
        }
        // Basit senaryo: giriş noktasından itibaren her kademeyi de listele (1 derece = 3-4 kademe)
        if (secenekler.Count == 1)
        {
            for (var k = giris.Kademe + 1; k <= 4; k++)
                secenekler.Add(new DereceKademeSecenekDto($"{giris.Derece}/{k}", $"{giris.Derece}/{k}", false));
        }

        return secenekler.OrderBy(s => s.Value).ToList();
    }

    public async Task<MaasHesaplaSonucDto> HesaplaAsync(MaasHesaplaRequest request)
    {
        var unvan = await _unvanRepo.GetByAdAsync(request.UnvanAdi)
            ?? throw new KeyNotFoundException($"'{request.UnvanAdi}' adında bir kadro unvanı bulunamadı.");

        var ogrenim = OgrenimDurumuExtensions.FromSeedKey(request.OgrenimDurumu);
        if (!unvan.OgrenimUygunMu(ogrenim))
            throw new InvalidOperationException($"'{request.UnvanAdi}' unvanı için '{request.OgrenimDurumu}' öğrenim seviyesi asgari şartı karşılamaz.");

        var dereceKademe = DereceKademe.Parse(request.DereceKademe);

        var katsayi = await _katsayiRepo.GetGuncelAsync();
        var grup = await _puanRepo.GetGrupByUnvanAsync(request.UnvanAdi);
        var puan = await _puanRepo.GetByGrupAsync(grup);

        var mk = katsayi.MaasKatsayisi;
        var tk = katsayi.TabanAyligiKatsayisi;
        var yk = katsayi.YanOdemeKatsayisi;

        var kalemler = new List<HesaplamaKalemiDto>();

        // 1) Temel Maaş = Gösterge Puanı x Maaş Katsayısı
        var temelMaas = puan.TemelMaasGostergePuani * mk;
        kalemler.Add(new HesaplamaKalemiDto("Temel Maaş", $"{puan.TemelMaasGostergePuani} x {mk}", temelMaas));

        // 2) Taban Aylık = Puan(1000) x Taban Aylığı Katsayısı
        var tabanAylik = puan.TabanAylikPuani * tk;
        kalemler.Add(new HesaplamaKalemiDto("Taban Aylık", $"{puan.TabanAylikPuani} x {tk}", tabanAylik));

        // 3) Ek Gösterge = Ek Gösterge Puanı (Excel, derece bazlı) x Maaş Katsayısı
        var ekGostergePuani = unvan.EkGostergePuani(ogrenim, dereceKademe);
        var ekGosterge = ekGostergePuani * mk;
        kalemler.Add(new HesaplamaKalemiDto("Ek Gösterge", $"{ekGostergePuani} x {mk}", ekGosterge));

        // 4) Özel Hizmet Tazminatı = Gösterge x Maaş Katsayısı / 100 x Puan
        var ozelHizmet = puan.OzelHizmetGostergesi * mk / 100m * puan.OzelHizmetPuani;
        kalemler.Add(new HesaplamaKalemiDto("Özel Hizmet Tazminatı", $"{puan.OzelHizmetGostergesi} x {mk} / 100 x {puan.OzelHizmetPuani}", ozelHizmet));

        // 5) Ek Ödeme = Gösterge x Maaş Katsayısı / 100 x Puan
        var ekOdeme = puan.EkOdemeGostergesi * mk / 100m * puan.EkOdemePuani;
        kalemler.Add(new HesaplamaKalemiDto("Ek Ödeme", $"{puan.EkOdemeGostergesi} x {mk} / 100 x {puan.EkOdemePuani}", ekOdeme));

        // 6) İş Güçlüğü = Puan x Yan Ödeme Katsayısı
        var isGuclugu = puan.IsGuclugüPuani * yk;
        kalemler.Add(new HesaplamaKalemiDto("İş Güçlüğü", $"{puan.IsGuclugüPuani} x {yk}", isGuclugu));

        // 7) İlave Ödeme = Puan x Maaş Katsayısı
        var ilaveOdeme = puan.IlaveOdemePuani * mk;
        kalemler.Add(new HesaplamaKalemiDto("İlave Ödeme", $"{puan.IlaveOdemePuani} x {mk}", ilaveOdeme));

        // 8) Yemek Parası = Puan(2100) x Maaş Katsayısı
        var yemekParasi = puan.YemekPuani * mk;
        kalemler.Add(new HesaplamaKalemiDto("Yemek Parası", $"{puan.YemekPuani} x {mk}", yemekParasi));

        // 9) Aile Yardımı (evliyse) = Puan(2273) x Taban Aylığı Katsayısı
        if (request.Evli)
        {
            const int aileYardimPuani = 2273;
            var aileYardimi = aileYardimPuani * mk;
            kalemler.Add(new HesaplamaKalemiDto("Aile Yardımı", $"{aileYardimPuani} x {mk}", aileYardimi));
        }

        // 10) Çocuk Parası (çocuk başına) = Puan(250) x Maaş Katsayısı x çocuk sayısı
        if (request.CocukSayisi > 0)
        {
            const int cocukPuani = 250;
            var cocukParasi = cocukPuani * mk * request.CocukSayisi;
            kalemler.Add(new HesaplamaKalemiDto($"Çocuk Parası ({request.CocukSayisi} çocuk)", $"{cocukPuani} x {mk} x {request.CocukSayisi}", cocukParasi));
        }

        // 11) Makam Tazminatı = Puan x Maaş Katsayısı (çoğu unvanda 0)
        if (puan.MakamPuani > 0)
        {
            var makamTazminati = puan.MakamPuani * mk;
            kalemler.Add(new HesaplamaKalemiDto("Makam Tazminatı", $"{puan.MakamPuani} x {mk}", makamTazminati));
        }

        var toplam = kalemler.Sum(k => k.Tutar);

        return new MaasHesaplaSonucDto(
            request.AdSoyad,
            request.UnvanAdi,
            request.OgrenimDurumu,
            request.DereceKademe,
            katsayi.Donem,
            kalemler,
            Math.Round(toplam, 2));
    }
}
