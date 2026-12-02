using FoodOrdering.Application.FoodItems.Queries;
using FoodOrdering.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrdering.API.Controllers;

[ApiController]
[Route("api/food-items")]
public class FoodItemsController : ControllerBase
{
    private readonly GetFoodItemsQueryHandler _getFoodItemsHandler;

    public FoodItemsController(GetFoodItemsQueryHandler getFoodItemsHandler)
    {
        _getFoodItemsHandler = getFoodItemsHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FoodItem>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var items = await _getFoodItemsHandler.HandleAsync(new GetFoodItemsQuery(), ct);
        return Ok(items);
    }
}