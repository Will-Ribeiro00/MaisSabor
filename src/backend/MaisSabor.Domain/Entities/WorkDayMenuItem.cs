namespace MaisSabor.Domain.Entities;

public class WorkDayMenuItem
{
    public int Id { get; set; }
    public int WorkDayId { get; set; }
    public int ProductId { get; set; }
    public DateTime CreatedAt { get; set; }

    public WorkDay WorkDay { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
