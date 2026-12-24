using OrderFlow.Api.Customers;

namespace OrderFlow.Api.Orders;

public class Order
{
    public int Id { get; init; }                           // A
    public int CustomerId { get; set; }                    // B
    public Customer Customer { get; set; } = null!;        // C
    public DateTime CreatedAt { get; set; }                // D
    public List<OrderItem> Items { get; set; } = new();    // E
}