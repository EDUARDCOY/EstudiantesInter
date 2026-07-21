using Estudiantes.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estudiantes.API.Controllers;

[ApiController]
[Route("api/catalogo")]
[AllowAnonymous]
public class CatalogoController : ControllerBase
{
    private readonly ICatalogoService _catalogoService;

    public CatalogoController(ICatalogoService catalogoService)
    {
        _catalogoService = catalogoService;
    }

    [HttpGet("programas")]
    public async Task<IActionResult> GetProgramas(CancellationToken cancellationToken)
    {
        var result = await _catalogoService.GetProgramasAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("profesores")]
    public async Task<IActionResult> GetProfesores(CancellationToken cancellationToken)
    {
        var result = await _catalogoService.GetProfesoresAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("materias")]
    public async Task<IActionResult> GetMaterias(CancellationToken cancellationToken)
    {
        var result = await _catalogoService.GetMateriasAsync(cancellationToken);
        return Ok(result);
    }
}