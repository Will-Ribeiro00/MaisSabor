using MaisSabor.Domain.Enums;

namespace MaisSabor.Communication.Requests;

public class RequestGetProducts
{
    public bool IsActive { get; set; } = true;
    public ProductCategory? Category { get; set; }
}
