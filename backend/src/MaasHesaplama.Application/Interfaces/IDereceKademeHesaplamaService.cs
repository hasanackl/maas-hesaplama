using MaasHesaplama.Application.DTOs;

namespace MaasHesaplama.Application.Interfaces;

/// <summary>
/// Hiçbir repository'ye ihtiyaç duymaz (saf hesaplama), bu yüzden metotları senkrondur —
/// diğer servislerdeki Task&lt;T&gt; deseniyle karışmasın diye bilinçli bir tercihtir.
/// </summary>
public interface IDereceKademeHesaplamaService
{
    DereceKademeHesaplaSonucDto Hesapla(DereceKademeHesaplaRequest request);
}