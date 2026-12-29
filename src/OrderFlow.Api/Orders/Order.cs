using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Customers;

namespace OrderFlow.Api.Orders;

public class Order
{
    public int Id { get; init; }                          
    public int CustomerId { get; set; } 

    [DeleteBehavior(DeleteBehavior.Restrict)]                       
    public Customer Customer { get; set; } = null!;   

    public DateTime CreatedAt { get; set; }      
              
    public List<OrderItem> Items { get; set; } = new();    
}