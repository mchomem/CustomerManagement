using CustomerManagement.Domain.Entities;

namespace CustomerManagement.Domain.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<IEnumerable<Customer>> GetAllWithTypeAccountAsync();
}
