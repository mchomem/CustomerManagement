using CustomerManagement.Domain.Entities;
using CustomerManagement.Domain.Interfaces;

namespace CustomerManagement.Application.Services;

public class CustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        return await _customerRepository.GetAllWithTypeAccountAsync();
    }

    public async Task<Customer?> GetCustomerByIdAsync(Guid id)
    {
        return await _customerRepository.GetByIdAsync(id);
    }

    public async Task CreateCustomerAsync(string name, DateTime birthdate, bool active, Guid typeAccountId)
    {
        var customer = new Customer(name, birthdate, active, typeAccountId);
        await _customerRepository.AddAsync(customer);
    }

    public async Task UpdateCustomerAsync(Guid id, string name, DateTime birthdate, bool active, Guid typeAccountId)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer == null)
            throw new InvalidOperationException("Customer not found.");

        customer.Update(name, birthdate, active, typeAccountId);
        await _customerRepository.UpdateAsync(customer);
    }

    public async Task DeleteCustomerAsync(Guid id)
    {
        await _customerRepository.DeleteAsync(id);
    }
}
