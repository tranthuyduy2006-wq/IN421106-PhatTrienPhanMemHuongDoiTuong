using FoodOrdering.Application.FoodItems.Queries;
using FoodOrdering.Domain.Entities;
using FoodOrdering.Domain.Interfaces;
using Moq;
using Xunit;

namespace FoodOrdering.Tests.FoodItems;

public class GetFoodItemsQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenItemsExist_ReturnsAllFoodItems()
    {
        // Arrange (Chuẩn bị mock repo và dữ liệu mẫu)
        var mockRepo = new Mock<IFoodItemRepository>();
        var sampleItems = new List<FoodItem>
        {
            FoodItem.Create("Bánh Mì Chảo", 35000m),
            FoodItem.Create("Mì Xào Hải Sản", 50000m)
        };

        mockRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(sampleItems);

        var handler = new GetFoodItemsQueryHandler(mockRepo.Object);

        // Act (Thực thi)
        var result = await handler.HandleAsync(new GetFoodItemsQuery());

        // Assert (Kiểm tra kết quả)
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        mockRepo.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}