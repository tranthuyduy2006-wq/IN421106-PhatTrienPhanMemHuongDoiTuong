using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodOrdering.Domain.Entities;

namespace FoodOrdering.Domain.Interfaces;

public interface IFoodItemRepository
{
    Task<IEnumerable<FoodItem>> GetAllAsync(CancellationToken ct = default);
    Task<FoodItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(FoodItem foodItem, CancellationToken ct = default);
}