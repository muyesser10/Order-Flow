namespace OrderFlow.Api.Store;

public class StoreOptions
{
    public string Name { get; set; } = "";
    public decimal FreeShippingThreshold { get; set; }
}