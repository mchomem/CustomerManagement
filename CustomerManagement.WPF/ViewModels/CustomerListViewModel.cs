using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using CustomerManagement.WPF.Commands;
using CustomerManagement.WPF.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerManagement.WPF.ViewModels;

public class CustomerListViewModel : ViewModelBase
{
    private readonly CustomerService _customerService;
    private readonly IServiceProvider _serviceProvider;
    private ObservableCollection<Customer> _customers;

    public ObservableCollection<Customer> Customers
    {
        get => _customers;
        set => SetProperty(ref _customers, value);
    }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }

    public CustomerListViewModel(CustomerService customerService, IServiceProvider serviceProvider)
    {
        _customerService = customerService;
        _serviceProvider = serviceProvider;
        _customers = new ObservableCollection<Customer>();

        AddCommand = new RelayCommand(_ => AddCustomer());
        EditCommand = new RelayCommand(EditCustomer, CanEditOrDelete);
        DeleteCommand = new RelayCommand(DeleteCustomer, CanEditOrDelete);
        RefreshCommand = new RelayCommand(_ => LoadCustomersAsync());

        LoadCustomersAsync();
    }

    private async void LoadCustomersAsync()
    {
        try
        {
            var customers = await _customerService.GetAllCustomersAsync();
            Customers = new ObservableCollection<Customer>(customers);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading customers: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddCustomer()
    {
        var formView = _serviceProvider.GetRequiredService<CustomerFormView>();
        if (formView.ShowDialog() == true)
        {
            LoadCustomersAsync();
        }
    }

    private void EditCustomer(object? parameter)
    {
        if (parameter is Customer customer)
        {
            var formView = _serviceProvider.GetRequiredService<CustomerFormView>();
            formView.SetCustomer(customer);
            if (formView.ShowDialog() == true)
            {
                LoadCustomersAsync();
            }
        }
    }

    private async void DeleteCustomer(object? parameter)
    {
        if (parameter is Customer customer)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete customer '{customer.Name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _customerService.DeleteCustomerAsync(customer.Id);
                    LoadCustomersAsync();
                    MessageBox.Show("Customer deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting customer: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    private bool CanEditOrDelete(object? parameter)
    {
        return parameter is Customer;
    }
}
