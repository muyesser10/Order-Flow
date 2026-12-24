using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Products;

namespace OrderFlow.Api.Orders;

public class OrderItem
{
    public int Id { get; init; }                         
    public int OrderId { get; set; }                    
    public int ProductId { get; set; }                
    public Product Product { get; set; } = null!;       
    public int Quantity { get; set; }                    
    [Precision(18, 2)]
    public decimal UnitPrice { get; set; }             
}