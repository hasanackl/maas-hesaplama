using MaasHesaplama.Application.DTOs;

namespace MaasHesaplama.Application.Interfaces;

public interface IMaasHesaplamaService
{
    Task<IReadOnlyList<KadroUnvaniListDto>> GetUnvanlarAsync();

    /// <summary>Seçilen unvana göre uygun (asgari şartı karşılayan) öğrenim durumu seçeneklerini döndürür.</summary>
    Task<IReadOnlyList<OgrenimSecenekDto>> GetOgrenimSecenekleriAsync(string unvanAdi);

    /// <summary>Seçilen unvan + öğrenim durumuna göre seçilebilecek derece/kademe seçeneklerini döndürür
    /// (giriş derece/kademesinden 1. dereceye kadar, kıdem ilerleyişini simüle eder).</summary>
    Task<IReadOnlyList<DereceKademeSecenekDto>> GetDereceKademeSecenekleriAsync(string unvanAdi, string ogrenimDurumu);

    Task<MaasHesaplaSonucDto> HesaplaAsync(MaasHesaplaRequest request);
}
