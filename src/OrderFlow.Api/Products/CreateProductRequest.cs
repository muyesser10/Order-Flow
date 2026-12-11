using System.ComponentModel.DataAnnotations;

namespace OrderFlow.Api.Products;

public record CreateProductRequest(
    [property: Required(ErrorMessage = "Name is required."),
               MaxLength(100, ErrorMessage = "Name must be at most 100 characters.")]
    string Name,

    [property: Range(0.01, 1_000_000, ErrorMessage = "Price must be greater than zero and at most 1,000,000.")]
    decimal Price);