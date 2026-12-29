using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OrderFlow.Api.Customers;

[Index(nameof(Email), IsUnique = true)]
public record Customer(
    [property: MaxLength(100)] string Name,
    [property: MaxLength(200)] string Email)
{
    public int Id { get; init; }
}
