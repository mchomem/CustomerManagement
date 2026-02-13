using System.Windows;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using CustomerManagement.WPF.ViewModels;

namespace CustomerManagement.WPF.Views;

public partial class CustomerListView : Window
{
    public CustomerListView(CustomerService customerService, IServiceProvider serviceProvider)
    {
        InitializeComponent();
        DataContext = new CustomerListViewModel(customerService, serviceProvider);
    }
}
