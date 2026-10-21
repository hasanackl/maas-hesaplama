using MaasHesaplama.Domain.Entities;
using MaasHesaplama.Domain.Enums;

namespace MaasHesaplama.Application.Interfaces;

public interface IKadroUnvaniRepository
{
    Task<IReadOnlyList<KadroUnvani>> GetAllAsync();
    Task<KadroUnvani?> GetByAdAsync(string unvanAdi);
}

public interface IKatsayilarRepository
{
    /// <summary>En güncel dönemin katsayılarını döndürür (bu projede tek dönem seed edilmiştir).</summary>
    Task<Katsayilar> GetGuncelAsync();
}

public interface IPuanRepository
{
    Task<PuanTablosu> GetByGrupAsync(PuanGrubu grup);

    /// <summary>Unvan adına göre hangi puan grubuna dahil olduğunu döndürür.</summary>
    Task<PuanGrubu> GetGrupByUnvanAsync(string unvanAdi);
}
