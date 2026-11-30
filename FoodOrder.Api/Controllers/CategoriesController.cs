using FoodOrder.Api.Services;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategorieService _service;

    public CategoriesController(ICategorieService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CategorieDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategorieDto>>> GetCategories(CancellationToken ct)
    {
        var result = await _service.GetAllAsync(ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CategorieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategorieDto>> GetCategorie(int id, CancellationToken ct)
    {
        var categorie = await _service.GetByIdAsync(id, ct);
        if (categorie is null)
        {
            return NotFound();
        }
        return Ok(categorie);
    }

    [HttpPost]
    [Authorize(Policy = "PeutGererPlateforme")]
    [ProducesResponseType(typeof(CategorieDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategorieDto>> CreateCategorie([FromBody] CategorieCreateDto dto, CancellationToken ct)
    {
        var categorie = await _service.CreateAsync(dto, ct);
        return Created($"/api/categories/{categorie.Id}", categorie);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "PeutGererPlateforme")]
    [ProducesResponseType(typeof(CategorieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategorieDto>> UpdateCategorie(int id, [FromBody] CategorieUpdateDto dto, CancellationToken ct)
    {
        var categorie = await _service.UpdateAsync(id, dto, ct);
        return Ok(categorie);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "EstAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteCategorie(int id, CancellationToken ct)
    {
        var supprimee = await _service.DeleteAsync(id, ct);
        if (!supprimee)
        {
            return NotFound();
        }
        return NoContent();
    }
}
