using FoodOrder.Api.Services;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Api.Controllers;

[ApiController]
[Route("api/paiements")]
public class PaiementsController : ControllerBase
{
    private readonly IPaiementService _service;

    public PaiementsController(IPaiementService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(Policy = "PeutCommander")]
    [ProducesResponseType(typeof(PaiementDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PaiementDto>> CreatePaiement([FromBody] PaiementCreateDto dto, CancellationToken ct)
    {
        var paiement = await _service.CreateAsync(dto, ct);
        return Created($"/api/paiements/commande/{paiement.CommandeId}", paiement);
    }

    [HttpGet("{commandeId:int}")]
    [Authorize(Policy = "PeutCommander")]
    [ProducesResponseType(typeof(PaiementDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaiementDto>> GetPaiementCommande(int commandeId, CancellationToken ct)
    {
        var result = await _service.GetByCommandeAsync(commandeId, ct);
        return Ok(result);
    }
}
