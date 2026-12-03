namespace MaisSabor.Domain.Entities;

public class Settings
{
    public int Id { get; set; }
    public decimal SmallMealPrice { get; set; }
    public decimal MediumMealPrice { get; set; }
    public decimal ExtraProteinPrice { get; set; }
    public string BackupFolder { get; set; } = string.Empty;
    public int BackupCopiesToKeep { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
