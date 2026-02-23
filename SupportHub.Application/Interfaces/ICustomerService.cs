using SupportHub.Domain.Entities;

public interface ICustomerService
{
    Task<Customer> CreateAsync(Customer customer);
    Task<Customer?> GetByIdAsync(int id);
    Task<IEnumerable<Ticket>> GetTicketsAsync(int customerId);
    Task<Customer> UpdateAsync(int id, Customer customer);
    Task DeleteAsync(int id);
}