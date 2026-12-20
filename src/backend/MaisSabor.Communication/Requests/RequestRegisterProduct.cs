using MaisSabor.Domain.Enums;

namespace MaisSabor.Communication.Requests;

public class RequestRegisterProduct
{
    public string Name { get; set; } = string.Empty;
    public ProductCategory Category { get; set; }
    public decimal? Price { get; set; }
}
