using FoodOrdering.Domain.Entities;
using FoodOrdering.Domain.Interfaces;

namespace FoodOrdering.Infrastructure.Repositories;

public class InMemoryFoodItemRepository : IFoodItemRepository
{
    // Dữ liệu giả lập lưu trên RAM (dùng static để giữ trạng thái trong phạm vi bài tập Ch03)
    private static readonly List<FoodItem> _foodItems = new()
    {
        FoodItem.Create("Phở Bò Đặc Biệt", 55000m),
        FoodItem.Create("Cơm Sườn Nướng Mật Ngọt", 45000m),
        FoodItem.Create("Trà Sữa Trân Châu Trắng", 30000m)
    };

    private static readonly object _lock = new();

    public Task<IEnumerable<FoodItem>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            IEnumerable<FoodItem> items = _foodItems;
            return Task.FromResult(items);
        }
    }

    public Task<FoodItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var item = _foodItems.FirstOrDefault(f => f.Id == id);
            return Task.FromResult(item);
        }
    }

    public Task AddAsync(FoodItem foodItem, CancellationToken ct = default)
    {
        lock (_lock)
        {
            _foodItems.Add(foodItem);
        }
        return Task.CompletedTask;
    }
}