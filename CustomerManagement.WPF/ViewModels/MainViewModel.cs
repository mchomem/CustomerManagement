using System.Windows;
using System.Windows.Input;
using CustomerManagement.Application.Services;
using CustomerManagement.WPF.Commands;
using CustomerManagement.WPF.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerManagement.WPF.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IServiceProvider _serviceProvider;

    public ICommand NavigateToCustomersCommand { get; }
    public ICommand NavigateToTypeAccountsCommand { get; }

    public MainViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;

        NavigateToCustomersCommand = new RelayCommand(_ => NavigateToCustomers());
        NavigateToTypeAccountsCommand = new RelayCommand(_ => NavigateToTypeAccounts());
    }

    private void NavigateToCustomers()
    {
        var customerListView = _serviceProvider.GetRequiredService<CustomerListView>();
        customerListView.ShowDialog();
    }

    private void NavigateToTypeAccounts()
    {
        var typeAccountListView = _serviceProvider.GetRequiredService<TypeAccountListView>();
        typeAccountListView.ShowDialog();
    }
}
