namespace MaisSabor.Domain.Entities;

public class WorkDay
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public bool ClosedAutomatically { get; set; }

    public ICollection<WorkDayMenuItem> MenuItems { get; set; } = [];
    public ICollection<Order> Orders { get; set; } = [];
}
