using MaasHesaplama.Application.DTOs;
using MaasHesaplama.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MaasHesaplama.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DereceKademeController : ControllerBase
{
    private readonly IDereceKademeHesaplamaService _service;
    public DereceKademeController(IDereceKademeHesaplamaService service) => _service = service;

    /// <summary>POST /api/dereceKademe/hesapla — hizmet/askerlik tarihlerine göre derece/kademe ilerlemesini hesaplar.</summary>
    [HttpPost("hesapla")]
    public IActionResult Hesapla([FromBody] DereceKademeHesaplaRequest request)
    {
        try
        {
            return Ok(_service.Hesapla(request));
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException)
        {
            // Geçersiz derece/kademe (constructor doğrulaması), geçersiz tarih aralığı
            // (bitiş < başlangıç) veya boş hizmet listesi buradan 400 olarak döner.
            return BadRequest(new { message = ex.Message });
        }
    }
}