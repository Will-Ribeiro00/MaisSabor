using MaisSabor.Domain.Enums;

namespace MaisSabor.Communication.Responses;

public class ResponseProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ProductCategory Category { get; set; }
    public decimal? Price { get; set; }
}
