namespace CustomerManagement.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public DateTime Birthdate { get; private set; }
    public bool Active { get; private set; }
    public Guid TypeAccountId { get; private set; }
    public TypeAccount TypeAccount { get; private set; }

    private Customer()
    {
    }

    public Customer(string name, DateTime birthdate, bool active, Guid typeAccountId) : this()
    {
        Id = Guid.NewGuid();
        SetName(name);
        SetBirthdate(birthdate);
        Active = active;
        TypeAccountId = typeAccountId;
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name cannot be empty.", nameof(name));

        if (name.Length < 3)
            throw new ArgumentException("Customer name must have at least 3 characters.", nameof(name));

        if (name.Length > 100)
            throw new ArgumentException("Customer name cannot exceed 100 characters.", nameof(name));

        Name = name.Trim();
    }

    public void SetBirthdate(DateTime birthdate)
    {
        if (birthdate > DateTime.Now)
            throw new ArgumentException("Birthdate cannot be in the future.", nameof(birthdate));

        var age = DateTime.Now.Year - birthdate.Year;
        if (birthdate > DateTime.Now.AddYears(-age))
            age--;

        if (age < 18)
            throw new ArgumentException("Customer must be at least 18 years old.", nameof(birthdate));

        if (age > 120)
            throw new ArgumentException("Invalid birthdate. Age cannot exceed 120 years.", nameof(birthdate));

        Birthdate = birthdate.Date;
    }

    public void SetActive(bool active)
    {
        Active = active;
    }

    public void SetTypeAccount(Guid typeAccountId)
    {
        if (typeAccountId == Guid.Empty)
            throw new ArgumentException("Type Account is required.", nameof(typeAccountId));

        TypeAccountId = typeAccountId;
    }

    public void Update(string name, DateTime birthdate, bool active, Guid typeAccountId)
    {
        SetName(name);
        SetBirthdate(birthdate);
        SetActive(active);
        SetTypeAccount(typeAccountId);
    }
}
