using FoodOrder.Api.Services;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Api.Controllers;

[ApiController]
[Route("api/produits")]
public class ProduitsController : ControllerBase
{
    private readonly IProduitService _service;

    public ProduitsController(IProduitService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<ProduitDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PagedResult<ProduitDto>>> GetProduits(
        [FromQuery] string? search,
        [FromQuery] int? categorieId,
        [FromQuery] int? restaurantId,
        [FromQuery] decimal? prixMin,
        [FromQuery] decimal? prixMax,
        [FromQuery] bool? isAvailable,
        [FromQuery] string? sort,
        [FromQuery, Range(1, 100)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 12,
        CancellationToken ct = default)
    {
        var query = new ProduitQueryDto(search, categorieId, restaurantId, prixMin, prixMax, isAvailable, sort, page, pageSize);
        var result = await _service.GetAllAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProduitDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProduitDto>> GetProduit(int id, CancellationToken ct)
    {
        var produit = await _service.GetByIdAsync(id, ct);
        if (produit is null)
        {
            return NotFound();
        }
        return Ok(produit);
    }

    [HttpPost]
    [Authorize(Policy = "PeutGererRestaurant")]
    [ProducesResponseType(typeof(ProduitDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProduitDto>> CreateProduit([FromBody] ProduitCreateDto dto, CancellationToken ct)
    {
        var produit = await _service.CreateAsync(dto, ct);
        return Created($"/api/produits/{produit.Id}", produit);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "PeutGererRestaurant")]
    [ProducesResponseType(typeof(ProduitDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProduitDto>> UpdateProduit(int id, [FromBody] ProduitUpdateDto dto, CancellationToken ct)
    {
        var produit = await _service.UpdateAsync(id, dto, ct);
        return Ok(produit);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "PeutGererRestaurant")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateProduit(int id, CancellationToken ct)
    {
        var supprime = await _service.DeactivateAsync(id, ct);
        if (!supprime)
        {
            return NotFound();
        }
        return NoContent();
    }
}
