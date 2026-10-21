using MaasHesaplama.Application.DTOs;
using MaasHesaplama.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MaasHesaplama.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HesaplamaController : ControllerBase
{
    private readonly IMaasHesaplamaService _service;
    public HesaplamaController(IMaasHesaplamaService service) => _service = service;

    /// <summary>POST /api/hesaplama — panelin "Hesapla" butonuna basınca çağrılır.</summary>
    [HttpPost]
    public async Task<IActionResult> Hesapla([FromBody] MaasHesaplaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.AdSoyad))
            return BadRequest(new { message = "Ad Soyad zorunludur." });

        try
        {
            var sonuc = await _service.HesaplaAsync(request);
            return Ok(sonuc);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        catch (FormatException ex) { return BadRequest(new { message = ex.Message }); }
    }
}
