using MaisSabor.Domain.Enums;

namespace MaisSabor.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public int WorkDayId { get; set; }
    public int Number { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Note { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Pix;
    public decimal? DeliveryFee { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public WorkDay WorkDay { get; set; } = null!;
    public ICollection<OrderMeal> Meals { get; set; } = [];
    public ICollection<OrderItem> Items { get; set; } = [];
}
