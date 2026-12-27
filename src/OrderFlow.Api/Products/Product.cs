using System.ComponentModel.DataAnnotations;                 
using Microsoft.EntityFrameworkCore;   

namespace OrderFlow.Api.Products;

[Index(nameof(Sku), IsUnique = true)] 
public record Product(
    [property: MaxLength(20)] string Sku, 
    [property: MaxLength(100)] string Name, 
    [property: Precision(18, 2)] decimal Price)

{
    public int Id { get; init; } 
    public bool IsActive { get; set; } = true;
}
