using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using CustomerManagement.WPF.Commands;

namespace CustomerManagement.WPF.ViewModels;

public class CustomerFormViewModel : ViewModelBase
{
    private readonly CustomerService _customerService;
    private readonly TypeAccountService _typeAccountService;
    private Guid? _customerId;
    private string _name = string.Empty;
    private DateTime _birthdate = DateTime.Now.AddYears(-18);
    private bool _active = true;
    private TypeAccount? _selectedTypeAccount;
    private ObservableCollection<TypeAccount> _typeAccounts;

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public DateTime Birthdate
    {
        get => _birthdate;
        set => SetProperty(ref _birthdate, value);
    }

    public bool Active
    {
        get => _active;
        set => SetProperty(ref _active, value);
    }

    public TypeAccount? SelectedTypeAccount
    {
        get => _selectedTypeAccount;
        set => SetProperty(ref _selectedTypeAccount, value);
    }

    public ObservableCollection<TypeAccount> TypeAccounts
    {
        get => _typeAccounts;
        set => SetProperty(ref _typeAccounts, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public event EventHandler<bool>? RequestClose;

    public CustomerFormViewModel(CustomerService customerService, TypeAccountService typeAccountService)
    {
        _customerService = customerService;
        _typeAccountService = typeAccountService;
        _typeAccounts = new ObservableCollection<TypeAccount>();

        SaveCommand = new RelayCommand(_ => SaveAsync());
        CancelCommand = new RelayCommand(_ => Cancel());

        LoadTypeAccountsAsync();
    }

    private async void LoadTypeAccountsAsync()
    {
        try
        {
            var typeAccounts = await _typeAccountService.GetAllTypeAccountsAsync();
            TypeAccounts = new ObservableCollection<TypeAccount>(typeAccounts);
            
            if (TypeAccounts.Any() && SelectedTypeAccount == null)
            {
                SelectedTypeAccount = TypeAccounts.First();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading type accounts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public void SetCustomer(Customer customer)
    {
        _customerId = customer.Id;
        Name = customer.Name;
        Birthdate = customer.Birthdate;
        Active = customer.Active;
        
        SelectedTypeAccount = TypeAccounts.FirstOrDefault(t => t.Id == customer.TypeAccountId);
    }

    private async void SaveAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Name is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedTypeAccount == null)
            {
                MessageBox.Show("Type Account is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_customerId.HasValue)
            {
                await _customerService.UpdateCustomerAsync(_customerId.Value, Name, Birthdate, Active, SelectedTypeAccount.Id);
                MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                await _customerService.CreateCustomerAsync(Name, Birthdate, Active, SelectedTypeAccount.Id);
                MessageBox.Show("Customer created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            RequestClose?.Invoke(this, true);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving customer: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Cancel()
    {
        RequestClose?.Invoke(this, false);
    }
}
