using FoodOrdering.Application.FoodItems.Queries;
using FoodOrdering.Domain.Interfaces;
using FoodOrdering.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký các Controller
builder.Services.AddControllers();

// Đăng ký Swagger gọn gàng không gây lỗi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Đăng ký DI cho Repository và Handler (Clean Architecture)
builder.Services.AddScoped<IFoodItemRepository, InMemoryFoodItemRepository>();
builder.Services.AddScoped<GetFoodItemsQueryHandler>();

var app = builder.Build();

// Cấu hình Middleware Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FoodOrdering API v1");
        c.RoutePrefix = string.Empty; // Hiển thị giao diện Swagger ngay tại trang chủ localhost
    });
}

app.UseAuthorization();
app.MapControllers();

app.Run();