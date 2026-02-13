using System.Windows;
using System.Windows.Input;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using CustomerManagement.WPF.Commands;

namespace CustomerManagement.WPF.ViewModels;

public class TypeAccountFormViewModel : ViewModelBase
{
    private readonly TypeAccountService _typeAccountService;
    private Guid? _typeAccountId;
    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public event EventHandler<bool>? RequestClose;

    public TypeAccountFormViewModel(TypeAccountService typeAccountService)
    {
        _typeAccountService = typeAccountService;

        SaveCommand = new RelayCommand(_ => SaveAsync());
        CancelCommand = new RelayCommand(_ => Cancel());
    }

    public void SetTypeAccount(TypeAccount typeAccount)
    {
        _typeAccountId = typeAccount.Id;
        Name = typeAccount.Name;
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

            if (_typeAccountId.HasValue)
            {
                await _typeAccountService.UpdateTypeAccountAsync(_typeAccountId.Value, Name);
                MessageBox.Show("Type Account updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                await _typeAccountService.CreateTypeAccountAsync(Name);
                MessageBox.Show("Type Account created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            RequestClose?.Invoke(this, true);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving type account: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Cancel()
    {
        RequestClose?.Invoke(this, false);
    }
}
