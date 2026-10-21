using MaasHesaplama.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MaasHesaplama.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UnvanlarController : ControllerBase
{
    private readonly IMaasHesaplamaService _service;
    public UnvanlarController(IMaasHesaplamaService service) => _service = service;

    /// <summary>GET /api/unvanlar — panelin "Unvan" dropdown'ı için tüm kadro unvanlarını döndürür.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetUnvanlarAsync());

    /// <summary>GET /api/unvanlar/{unvanAdi}/ogrenim-secenekleri — unvan seçilince "Mezuniyet Durumu" dropdown'ı için.</summary>
    [HttpGet("{unvanAdi}/ogrenim-secenekleri")]
    public async Task<IActionResult> GetOgrenimSecenekleri(string unvanAdi)
    {
        try { return Ok(await _service.GetOgrenimSecenekleriAsync(unvanAdi)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>GET /api/unvanlar/{unvanAdi}/derece-kademe-secenekleri?ogrenim=Lisans — unvan + mezuniyet seçilince "Derece/Kademe" dropdown'ı için.</summary>
    [HttpGet("{unvanAdi}/derece-kademe-secenekleri")]
    public async Task<IActionResult> GetDereceKademeSecenekleri(string unvanAdi, [FromQuery] string ogrenim)
    {
        try { return Ok(await _service.GetDereceKademeSecenekleriAsync(unvanAdi, ogrenim)); }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
