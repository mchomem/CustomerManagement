using CustomerManagement.Domain.Entities;
using CustomerManagement.Domain.Interfaces;
using CustomerManagement.Infrastructure.Data;

namespace CustomerManagement.Infrastructure.Repositories;

public class TypeAccountRepository : Repository<TypeAccount>, ITypeAccountRepository
{
    public TypeAccountRepository(ApplicationDbContext context) : base(context)
    {
    }
}
