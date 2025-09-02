using Microsoft.AspNetCore.Mvc;
using OndeTaMotoDotnet.Application.Users;
using OndeTaMotoDotnet.Application.Users.Dtos;

namespace OndeTaMotoDotnet.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _service;
    public UsuariosController(UsuarioService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<UsuarioResponse>> Create([FromBody] UsuarioCreateRequest req, CancellationToken ct)
    {
        var result = await _service.CreateAsync(req, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UsuarioResponse>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{id:guid}/nome")]
    public async Task<ActionResult<UsuarioResponse>> UpdateNome(Guid id, [FromBody] string novoNome, CancellationToken ct)
    {
        var result = await _service.UpdateNomeAsync(id, novoNome, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}