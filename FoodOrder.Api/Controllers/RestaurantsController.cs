using FoodOrder.Api.Services;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Api.Controllers;

[ApiController]
[Route("api/restaurants")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _service;

    public RestaurantsController(IRestaurantService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<RestaurantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<RestaurantDto>>> GetRestaurants(
        [FromQuery] string? search,
        [FromQuery] string? ville,
        [FromQuery] string? sort,
        [FromQuery, Range(1, 100)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 12,
        CancellationToken ct = default)
    {
        var query = new RestaurantQueryDto(search, ville, sort, page, pageSize);
        var result = await _service.GetAllAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> GetRestaurant(int id, CancellationToken ct)
    {
        var restaurant = await _service.GetByIdAsync(id, ct);
        if (restaurant is null)
        {
            return NotFound();
        }
        return Ok(restaurant);
    }

    [HttpPost]
    [Authorize(Policy = "PeutGererRestaurant")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<RestaurantDto>> CreateRestaurant([FromBody] RestaurantCreateDto dto, CancellationToken ct)
    {
        var restaurant = await _service.CreateAsync(dto, ct);
        return Created($"/api/restaurants/{restaurant.Id}", restaurant);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "PeutGererRestaurant")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> UpdateRestaurant(int id, [FromBody] RestaurantUpdateDto dto, CancellationToken ct)
    {
        var restaurant = await _service.UpdateAsync(id, dto, ct);
        return Ok(restaurant);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "EstAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateRestaurant(int id, CancellationToken ct)
    {
        var supprime = await _service.DeactivateAsync(id, ct);
        if (!supprime)
        {
            return NotFound();
        }
        return NoContent();
    }
}
