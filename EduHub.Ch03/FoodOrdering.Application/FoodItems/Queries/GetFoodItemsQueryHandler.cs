using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodOrdering.Domain.Entities;
using FoodOrdering.Domain.Interfaces;

namespace FoodOrdering.Application.FoodItems.Queries;

public class GetFoodItemsQueryHandler
{
    private readonly IFoodItemRepository _repository;

    public GetFoodItemsQueryHandler(IFoodItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<FoodItem>> HandleAsync(GetFoodItemsQuery query, CancellationToken ct = default)
    {
        return await _repository.GetAllAsync(ct);
    }
}