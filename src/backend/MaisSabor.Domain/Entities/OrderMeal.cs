using MaisSabor.Domain.Enums;

namespace MaisSabor.Domain.Entities;

public class OrderMeal
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public MealSize Size { get; set; }
    public int Quantity { get; set; }
    public decimal BasePrice { get; set; }
    public decimal ExtraProteinPrice { get; set; }
    public DateTime CreatedAt { get; set; }

    public Order Order { get; set; } = null!;
    public ICollection<OrderMealComponent> Components { get; set; } = [];
}
