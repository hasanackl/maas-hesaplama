using MaasHesaplama.Application.Interfaces;
using MaasHesaplama.Domain.Entities;
using MaasHesaplama.Domain.Enums;
using MaasHesaplama.Infrastructure.SeedData;

namespace MaasHesaplama.Infrastructure.Repositories;

public sealed class SeedKadroUnvaniRepository : IKadroUnvaniRepository
{
    private readonly SeedDataStore _store;
    public SeedKadroUnvaniRepository(SeedDataStore store) => _store = store;

    public Task<IReadOnlyList<KadroUnvani>> GetAllAsync() =>
        Task.FromResult(_store.KadroUnvanlari);

    public Task<KadroUnvani?> GetByAdAsync(string unvanAdi) =>
        Task.FromResult(_store.KadroUnvanlari.FirstOrDefault(u =>
            string.Equals(u.UnvanAdi, unvanAdi, StringComparison.OrdinalIgnoreCase)));
}

public sealed class SeedKatsayilarRepository : IKatsayilarRepository
{
    private readonly SeedDataStore _store;
    public SeedKatsayilarRepository(SeedDataStore store) => _store = store;

    public Task<Katsayilar> GetGuncelAsync() => Task.FromResult(_store.Katsayilar);
}

public sealed class SeedPuanRepository : IPuanRepository
{
    private readonly SeedDataStore _store;
    public SeedPuanRepository(SeedDataStore store) => _store = store;

    public Task<PuanTablosu> GetByGrupAsync(PuanGrubu grup) =>
        Task.FromResult(_store.PuanTablolari[grup]);

    public Task<PuanGrubu> GetGrupByUnvanAsync(string unvanAdi) =>
        Task.FromResult(_store.UnvanPuanGruplari.TryGetValue(unvanAdi, out var grup) ? grup : PuanGrubu.Memur);
}
