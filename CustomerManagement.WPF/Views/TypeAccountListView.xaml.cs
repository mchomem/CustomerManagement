using System.Windows;
using CustomerManagement.Application.Services;
using CustomerManagement.WPF.ViewModels;

namespace CustomerManagement.WPF.Views;

public partial class TypeAccountListView : Window
{
    public TypeAccountListView(TypeAccountService typeAccountService, IServiceProvider serviceProvider)
    {
        InitializeComponent();
        DataContext = new TypeAccountListViewModel(typeAccountService, serviceProvider);
    }
}
