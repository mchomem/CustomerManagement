using CustomerManagement.Domain.Entities;
using CustomerManagement.Domain.Interfaces;

namespace CustomerManagement.Application.Services;

public class TypeAccountService
{
    private readonly ITypeAccountRepository _typeAccountRepository;

    public TypeAccountService(ITypeAccountRepository typeAccountRepository)
    {
        _typeAccountRepository = typeAccountRepository;
    }

    public async Task<IEnumerable<TypeAccount>> GetAllTypeAccountsAsync()
    {
        return await _typeAccountRepository.GetAllAsync();
    }

    public async Task<TypeAccount?> GetTypeAccountByIdAsync(Guid id)
    {
        return await _typeAccountRepository.GetByIdAsync(id);
    }

    public async Task CreateTypeAccountAsync(string name)
    {
        var typeAccount = new TypeAccount(name);
        await _typeAccountRepository.AddAsync(typeAccount);
    }

    public async Task UpdateTypeAccountAsync(Guid id, string name)
    {
        var typeAccount = await _typeAccountRepository.GetByIdAsync(id);
        if (typeAccount == null)
            throw new InvalidOperationException("Type Account not found.");

        typeAccount.Update(name);
        await _typeAccountRepository.UpdateAsync(typeAccount);
    }

    public async Task DeleteTypeAccountAsync(Guid id)
    {
        await _typeAccountRepository.DeleteAsync(id);
    }
}
