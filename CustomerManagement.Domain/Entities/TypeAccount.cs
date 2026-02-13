namespace CustomerManagement.Domain.Entities;

public class TypeAccount
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public ICollection<Customer> Customers { get; private set; }

    private TypeAccount()
    {
        Customers = new List<Customer>();
    }

    public TypeAccount(string name) : this()
    {
        Id = Guid.NewGuid();
        SetName(name);
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Type Account name cannot be empty.", nameof(name));

        if (name.Length < 2)
            throw new ArgumentException("Type Account name must have at least 2 characters.", nameof(name));

        if (name.Length > 50)
            throw new ArgumentException("Type Account name cannot exceed 50 characters.", nameof(name));

        Name = name.Trim();
    }

    public void Update(string name)
    {
        SetName(name);
    }
}
