using Microsoft.EntityFrameworkCore;
using CustomerManagement.Domain.Entities;
using CustomerManagement.Domain.Interfaces;
using CustomerManagement.Infrastructure.Data;

namespace CustomerManagement.Infrastructure.Repositories;

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Customer>> GetAllWithTypeAccountAsync()
    {
        return await _dbSet.Include(c => c.TypeAccount).ToListAsync();
    }
}
