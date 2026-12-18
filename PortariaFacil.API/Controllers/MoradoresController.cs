
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortariaFacil.API.Services;

namespace PortariaFacil.API.Controllers;

[ApiController]
[Route("api/moradores")]
[Authorize(Roles = "PortariaSindico,Portaria,Funcionario")]
public class MoradoresController : ControllerBase
{
    private readonly UnidadeService _service;

    public MoradoresController(UnidadeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var moradores = await _service.ListarMoradoresAsync();

        return Ok(moradores);
    }
}
