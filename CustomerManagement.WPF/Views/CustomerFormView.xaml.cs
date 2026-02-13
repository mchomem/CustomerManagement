using System.Windows;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using CustomerManagement.WPF.ViewModels;

namespace CustomerManagement.WPF.Views;

public partial class CustomerFormView : Window
{
    private readonly CustomerFormViewModel _viewModel;

    public CustomerFormView(CustomerService customerService, TypeAccountService typeAccountService)
    {
        InitializeComponent();
        _viewModel = new CustomerFormViewModel(customerService, typeAccountService);
        _viewModel.RequestClose += OnRequestClose;
        DataContext = _viewModel;
    }

    public void SetCustomer(Customer customer)
    {
        _viewModel.SetCustomer(customer);
    }

    private void OnRequestClose(object? sender, bool dialogResult)
    {
        DialogResult = dialogResult;
        Close();
    }
}
