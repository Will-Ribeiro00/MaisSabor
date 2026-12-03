using MaisSabor.Domain.Enums;

namespace MaisSabor.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ProductCategory Category { get; set; }
    public decimal? Price { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<WorkDayMenuItem> MenuItems { get; set; } = [];
    public ICollection<OrderMealComponent> MealComponents { get; set; } = [];
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}
