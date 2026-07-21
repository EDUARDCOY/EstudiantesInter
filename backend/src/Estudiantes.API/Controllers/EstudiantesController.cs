using Estudiantes.Application.DTOs.Estudiantes;
using Estudiantes.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Estudiantes.API.Controllers;

[ApiController]
[Route("api/estudiantes")]
[Authorize]
public class EstudiantesController : ControllerBase
{
    private readonly IEstudianteService _estudianteService;

    public EstudiantesController(IEstudianteService estudianteService)
    {
        _estudianteService = estudianteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        if (User.IsInRole("Estudiante"))
        {
            var estudianteId = GetEstudianteIdFromClaims();
            if (!estudianteId.HasValue)
            {
                return Forbid();
            }

            var own = await _estudianteService.GetByIdAsync(estudianteId.Value, cancellationToken);
            return Ok(new[]
            {
                new EstudianteListadoDto
                {
                    Id = own.Id,
                    Documento = own.Documento,
                    NombreCompleto = $"{own.Nombres} {own.Apellidos}".Trim(),
                    Email = own.Email,
                    ProgramaCredito = own.ProgramaCredito
                }
            });
        }

        var result = await _estudianteService.GetAllAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        if (User.IsInRole("Estudiante"))
        {
            var estudianteId = GetEstudianteIdFromClaims();
            if (!estudianteId.HasValue || estudianteId.Value != id)
            {
                return Forbid();
            }
        }

        var result = await _estudianteService.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] EstudianteCreateDto request, CancellationToken cancellationToken)
    {
        var result = await _estudianteService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] EstudianteUpdateDto request, CancellationToken cancellationToken)
    {
        var result = await _estudianteService.UpdateAsync(id, request, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _estudianteService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:int}/companeros")]
    public async Task<IActionResult> GetCompanerosPorMateria([FromRoute] int id, CancellationToken cancellationToken)
    {
        if (User.IsInRole("Estudiante"))
        {
            var estudianteId = GetEstudianteIdFromClaims();
            if (!estudianteId.HasValue || estudianteId.Value != id)
            {
                return Forbid();
            }
        }

        var result = await _estudianteService.GetCompanerosPorMateriaAsync(id, cancellationToken);
        return Ok(result);
    }

    private int? GetEstudianteIdFromClaims()
    {
        var claimValue = User.FindFirstValue("estudianteId");
        return int.TryParse(claimValue, out var parsed) ? parsed : null;
    }
}