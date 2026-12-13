using FoodOrder.Api.Services;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Api.Controllers;

[ApiController]
[Route("api/commandes")]
public class CommandesController : ControllerBase
{
    private readonly ICommandeService _service;

    public CommandesController(ICommandeService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(Policy = "PeutCommander")]
    [ProducesResponseType(typeof(CommandeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CommandeDto>> CreateCommande([FromBody] CommandeCreateDto dto, CancellationToken ct)
    {
        var commande = await _service.CreateAsync(dto, ct);
        return Created($"/api/commandes/{commande.Id}", commande);
    }

    [HttpGet("moi")]
    [Authorize(Policy = "PeutCommander")]
    [ProducesResponseType(typeof(IReadOnlyList<CommandeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<CommandeDto>>> GetMesCommandes(CancellationToken ct)
    {
        var result = await _service.GetMineAsync(ct);
        return Ok(result);
    }

    [HttpGet("restaurant")]
    [Authorize(Policy = "PeutGererRestaurant")]
    [ProducesResponseType(typeof(IReadOnlyList<CommandeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<CommandeDto>>> GetCommandesRestaurant(CancellationToken ct)
    {
        var result = await _service.GetForRestaurantAsync(ct);
        return Ok(result);
    }

    [HttpGet("statistiques")]
    [Authorize(Policy = "PeutGererRestaurant")]
    [ProducesResponseType(typeof(RestaurantStatsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<RestaurantStatsDto>> GetStatsRestaurant(CancellationToken ct)
    {
        var result = await _service.GetRestaurantStatsAsync(ct);
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = "EstAdmin")]
    [ProducesResponseType(typeof(PagedResult<CommandeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResult<CommandeDto>>> GetAllCommandes(
        [FromQuery] StatutCommande? statut,
        [FromQuery] int? restaurantId,
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo,
        [FromQuery, Range(1, 100)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new CommandeQueryDto(statut, restaurantId, dateFrom, dateTo, page, pageSize);
        var result = await _service.GetAllAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = "PeutCommander")]
    [ProducesResponseType(typeof(CommandeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CommandeDto>> GetCommande(int id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return Ok(result);
    }

    [HttpPut("{id:int}/statut")]
    [Authorize(Policy = "PeutGererRestaurant")]
    [ProducesResponseType(typeof(CommandeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CommandeDto>> UpdateStatutCommande(int id, [FromBody] CommandeStatutUpdateDto dto, CancellationToken ct)
    {
        var result = await _service.UpdateStatutAsync(id, dto, ct);
        return Ok(result);
    }

    [HttpPost("{id:int}/annuler")]
    [Authorize(Policy = "PeutCommander")]
    [ProducesResponseType(typeof(CommandeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CommandeDto>> AnnulerCommande(int id, CancellationToken ct)
    {
        var result = await _service.CancelAsync(id, ct);
        return Ok(result);
    }
}
