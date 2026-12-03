namespace OrderFlow.Api.Customers;

public interface ICustomerDirectory
{
    IReadOnlyList<Customer> GetAll();
}
