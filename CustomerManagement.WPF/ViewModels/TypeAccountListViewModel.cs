using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using CustomerManagement.WPF.Commands;
using CustomerManagement.WPF.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerManagement.WPF.ViewModels;

public class TypeAccountListViewModel : ViewModelBase
{
    private readonly TypeAccountService _typeAccountService;
    private readonly IServiceProvider _serviceProvider;
    private ObservableCollection<TypeAccount> _typeAccounts;

    public ObservableCollection<TypeAccount> TypeAccounts
    {
        get => _typeAccounts;
        set => SetProperty(ref _typeAccounts, value);
    }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }

    public TypeAccountListViewModel(TypeAccountService typeAccountService, IServiceProvider serviceProvider)
    {
        _typeAccountService = typeAccountService;
        _serviceProvider = serviceProvider;
        _typeAccounts = new ObservableCollection<TypeAccount>();

        AddCommand = new RelayCommand(_ => AddTypeAccount());
        EditCommand = new RelayCommand(EditTypeAccount, CanEditOrDelete);
        DeleteCommand = new RelayCommand(DeleteTypeAccount, CanEditOrDelete);
        RefreshCommand = new RelayCommand(_ => LoadTypeAccountsAsync());

        LoadTypeAccountsAsync();
    }

    private async void LoadTypeAccountsAsync()
    {
        try
        {
            var typeAccounts = await _typeAccountService.GetAllTypeAccountsAsync();
            TypeAccounts = new ObservableCollection<TypeAccount>(typeAccounts);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading type accounts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddTypeAccount()
    {
        var formView = _serviceProvider.GetRequiredService<TypeAccountFormView>();
        if (formView.ShowDialog() == true)
        {
            LoadTypeAccountsAsync();
        }
    }

    private void EditTypeAccount(object? parameter)
    {
        if (parameter is TypeAccount typeAccount)
        {
            var formView = _serviceProvider.GetRequiredService<TypeAccountFormView>();
            formView.SetTypeAccount(typeAccount);
            if (formView.ShowDialog() == true)
            {
                LoadTypeAccountsAsync();
            }
        }
    }

    private async void DeleteTypeAccount(object? parameter)
    {
        if (parameter is TypeAccount typeAccount)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete type account '{typeAccount.Name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _typeAccountService.DeleteTypeAccountAsync(typeAccount.Id);
                    LoadTypeAccountsAsync();
                    MessageBox.Show("Type Account deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting type account: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    private bool CanEditOrDelete(object? parameter)
    {
        return parameter is TypeAccount;
    }
}
