using System.Windows;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using CustomerManagement.WPF.ViewModels;

namespace CustomerManagement.WPF.Views;

public partial class TypeAccountFormView : Window
{
    private readonly TypeAccountFormViewModel _viewModel;

    public TypeAccountFormView(TypeAccountService typeAccountService)
    {
        InitializeComponent();
        _viewModel = new TypeAccountFormViewModel(typeAccountService);
        _viewModel.RequestClose += OnRequestClose;
        DataContext = _viewModel;
    }

    public void SetTypeAccount(TypeAccount typeAccount)
    {
        _viewModel.SetTypeAccount(typeAccount);
    }

    private void OnRequestClose(object? sender, bool dialogResult)
    {
        DialogResult = dialogResult;
        Close();
    }
}
