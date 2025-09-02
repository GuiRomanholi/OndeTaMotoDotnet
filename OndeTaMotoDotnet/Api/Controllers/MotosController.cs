using Microsoft.AspNetCore.Mvc;
using OndeTaMotoDotnet.Application.Motos;
using OndeTaMotoDotnet.Application.Users.Dtos;

namespace OndeTaMotoDotnet.Api.Controllers;

[ApiController]
[Route("api/motos")]
public class MotosController : ControllerBase
{
    private readonly MotoService _service;
    public MotosController(MotoService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<MotoResponse>> Create([FromBody] MotoCreateRequest req, CancellationToken ct)
    {
        var result = await _service.CreateAsync(req, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MotoResponse>> GetById(Guid id, CancellationToken ct)
    {
        // Para simplificar, vamos usar o service via repositório direto depois (opcional).
        return StatusCode(501, "Endpoint de consulta simples pode ser feito via repositório/novo método.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}