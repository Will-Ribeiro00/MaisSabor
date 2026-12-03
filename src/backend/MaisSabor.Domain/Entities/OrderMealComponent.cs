using MaisSabor.Domain.Enums;

namespace MaisSabor.Domain.Entities;

public class OrderMealComponent
{
    public int Id { get; set; }
    public int OrderMealId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public ProductCategory Category { get; set; }
    public DateTime CreatedAt { get; set; }

    public OrderMeal OrderMeal { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
