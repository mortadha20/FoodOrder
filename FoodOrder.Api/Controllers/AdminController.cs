using FoodOrder.Api.Services;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Policy = "EstAdmin")]
public class AdminController : ControllerBase
{
    private readonly IAuthService _service;

    public AdminController(IAuthService service)
    {
        _service = service;
    }

    [HttpGet("utilisateurs")]
    [ProducesResponseType(typeof(IReadOnlyList<UtilisateurDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<UtilisateurDto>>> GetUtilisateurs()
    {
        var result = await _service.GetUtilisateursAsync();
        return Ok(result);
    }

    [HttpPut("utilisateurs/{id}/role")]
    [ProducesResponseType(typeof(UtilisateurDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UtilisateurDto>> ChangerRoleUtilisateur(string id, [FromBody] ChangerRoleDto dto)
    {
        var result = await _service.ChangerRoleAsync(id, dto.Role);
        return Ok(result);
    }

    [HttpPut("utilisateurs/{id}/activation")]
    [ProducesResponseType(typeof(UtilisateurDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UtilisateurDto>> ActiverUtilisateur(string id, [FromBody] ActivationDto dto)
    {
        var result = await _service.SetActivationAsync(id, dto.IsActive);
        return Ok(result);
    }

    [HttpGet("statistiques")]
    [ProducesResponseType(typeof(PlatformStatsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PlatformStatsDto>> GetStatistiquesPlateforme()
    {
        var result = await _service.GetStatsAsync();
        return Ok(result);
    }
}
