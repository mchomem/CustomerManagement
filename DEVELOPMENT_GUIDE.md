# 🔧 Development Guide

## Adding New Features

This guide helps you extend the application following the same patterns already implemented.

---

## 📝 How to Add a New Entity

### 1. Create the Entity in Domain

**File**: `CustomerManagement.Domain/Entities/NewEntity.cs`

```csharp
namespace CustomerManagement.Domain.Entities;

public class NewEntity
{
    public Guid Id { get; private set; }
    public string Property { get; private set; }

    private NewEntity()
    {
    }

    public NewEntity(string property) : this()
    {
        Id = Guid.NewGuid();
        SetProperty(property);
    }

    public void SetProperty(string property)
    {
        if (string.IsNullOrWhiteSpace(property))
            throw new ArgumentException("Property cannot be empty.", nameof(property));

        Property = property.Trim();
    }

    public void Update(string property)
    {
        SetProperty(property);
    }
}
```

### 2. Create the Repository Interface

**File**: `CustomerManagement.Domain/Interfaces/INewEntityRepository.cs`

```csharp
using CustomerManagement.Domain.Entities;

namespace CustomerManagement.Domain.Interfaces;

public interface INewEntityRepository : IRepository<NewEntity>
{
    // Specific methods if needed
}
```

### 3. Create the Service in Application

**File**: `CustomerManagement.Application/Services/NewEntityService.cs`

```csharp
using CustomerManagement.Domain.Entities;
using CustomerManagement.Domain.Interfaces;

namespace CustomerManagement.Application.Services;

public class NewEntityService
{
    private readonly INewEntityRepository _repository;

    public NewEntityService(INewEntityRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<NewEntity>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<NewEntity?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task CreateAsync(string property)
    {
        var entity = new NewEntity(property);
        await _repository.AddAsync(entity);
    }

    public async Task UpdateAsync(Guid id, string property)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            throw new InvalidOperationException("Entity not found.");

        entity.Update(property);
        await _repository.UpdateAsync(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
```

### 4. Configure in DbContext

**File**: `CustomerManagement.Infrastructure/Data/ApplicationDbContext.cs`

Add:
```csharp
public DbSet<NewEntity> NewEntities { get; set; }
```

And in `OnModelCreating`:
```csharp
modelBuilder.Entity<NewEntity>(entity =>
{
    entity.HasKey(e => e.Id);
    entity.Property(e => e.Property).IsRequired().HasMaxLength(100);
});
```

### 5. Create the Repository

**File**: `CustomerManagement.Infrastructure/Repositories/NewEntityRepository.cs`

```csharp
using CustomerManagement.Domain.Entities;
using CustomerManagement.Domain.Interfaces;
using CustomerManagement.Infrastructure.Data;

namespace CustomerManagement.Infrastructure.Repositories;

public class NewEntityRepository : Repository<NewEntity>, INewEntityRepository
{
    public NewEntityRepository(ApplicationDbContext context) : base(context)
    {
    }
}
```

### 6. Register in DependencyInjection

**File**: `CustomerManagement.Infrastructure/DependencyInjection.cs`

Add:
```csharp
services.AddScoped<INewEntityRepository, NewEntityRepository>();
services.AddScoped<NewEntityService>();
```

### 7. Create the List ViewModel

**File**: `CustomerManagement.WPF/ViewModels/NewEntityListViewModel.cs`

```csharp
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using CustomerManagement.WPF.Commands;
using CustomerManagement.WPF.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerManagement.WPF.ViewModels;

public class NewEntityListViewModel : ViewModelBase
{
    private readonly NewEntityService _service;
    private readonly IServiceProvider _serviceProvider;
    private ObservableCollection<NewEntity> _items;

    public ObservableCollection<NewEntity> Items
    {
        get => _items;
        set => SetProperty(ref _items, value);
    }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }

    public NewEntityListViewModel(NewEntityService service, IServiceProvider serviceProvider)
    {
        _service = service;
        _serviceProvider = serviceProvider;
        _items = new ObservableCollection<NewEntity>();

        AddCommand = new RelayCommand(_ => Add());
        EditCommand = new RelayCommand(Edit, CanEditOrDelete);
        DeleteCommand = new RelayCommand(Delete, CanEditOrDelete);
        RefreshCommand = new RelayCommand(_ => LoadAsync());

        LoadAsync();
    }

    private async void LoadAsync()
    {
        try
        {
            var items = await _service.GetAllAsync();
            Items = new ObservableCollection<NewEntity>(items);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Add()
    {
        var formView = _serviceProvider.GetRequiredService<NewEntityFormView>();
        if (formView.ShowDialog() == true)
        {
            LoadAsync();
        }
    }

    private void Edit(object? parameter)
    {
        if (parameter is NewEntity item)
        {
            var formView = _serviceProvider.GetRequiredService<NewEntityFormView>();
            formView.SetItem(item);
            if (formView.ShowDialog() == true)
            {
                LoadAsync();
            }
        }
    }

    private async void Delete(object? parameter)
    {
        if (parameter is NewEntity item)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete '{item.Property}'?",
                "Confirm Deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _service.DeleteAsync(item.Id);
                    LoadAsync();
                    MessageBox.Show("Deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    private bool CanEditOrDelete(object? parameter)
    {
        return parameter is NewEntity;
    }
}
```

### 8. Create the List View

**File**: `CustomerManagement.WPF/Views/NewEntityListView.xaml`

```xaml
<Window x:Class="CustomerManagement.WPF.Views.NewEntityListView"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Entity List" Height="600" Width="800"
        WindowStartupLocation="CenterScreen">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>

        <Border Grid.Row="0" Background="#2196F3" Padding="15">
            <Grid>
                <TextBlock Text="Entity List"
                           FontSize="24" 
                           FontWeight="Bold" 
                           Foreground="White"
                           VerticalAlignment="Center"/>
                <StackPanel Orientation="Horizontal" HorizontalAlignment="Right">
                    <Button Content="Add" 
                            Command="{Binding AddCommand}"
                            Margin="5" Padding="15,8"
                            Background="White" Foreground="#2196F3"
                            BorderThickness="0" FontWeight="Bold" Cursor="Hand"/>
                    <Button Content="Refresh" 
                            Command="{Binding RefreshCommand}"
                            Margin="5" Padding="15,8"
                            Background="White" Foreground="#2196F3"
                            BorderThickness="0" FontWeight="Bold" Cursor="Hand"/>
                </StackPanel>
            </Grid>
        </Border>

        <DataGrid Grid.Row="1" 
                  ItemsSource="{Binding Items}"
                  AutoGenerateColumns="False"
                  CanUserAddRows="False"
                  IsReadOnly="True"
                  Margin="10">
            <DataGrid.Columns>
                <DataGridTextColumn Header="Property" Binding="{Binding Property}" Width="*"/>
                <DataGridTemplateColumn Header="Actions" Width="120">
                    <DataGridTemplateColumn.CellTemplate>
                        <DataTemplate>
                            <StackPanel Orientation="Horizontal" HorizontalAlignment="Center">
                                <Button Content="✏"
                                        Command="{Binding DataContext.EditCommand, RelativeSource={RelativeSource AncestorType=DataGrid}}"
                                        CommandParameter="{Binding}"
                                        Width="35" Height="35" Margin="2"
                                        Background="#2196F3" Foreground="White"
                                        BorderThickness="0" FontSize="16"
                                        ToolTip="Edit" Cursor="Hand"/>
                                <Button Content="🗑"
                                        Command="{Binding DataContext.DeleteCommand, RelativeSource={RelativeSource AncestorType=DataGrid}}"
                                        CommandParameter="{Binding}"
                                        Width="35" Height="35" Margin="2"
                                        Background="#f44336" Foreground="White"
                                        BorderThickness="0" FontSize="16"
                                        ToolTip="Delete" Cursor="Hand"/>
                            </StackPanel>
                        </DataTemplate>
                    </DataGridTemplateColumn.CellTemplate>
                </DataGridTemplateColumn>
            </DataGrid.Columns>
        </DataGrid>
    </Grid>
</Window>
```

---

## 🎨 Color Customization

### Current Color Scheme

```csharp
// Green - Customers
Background="#4CAF50"
Hover="#45a049"

// Blue - Account Types
Background="#2196F3"
Hover="#0b7dda"

// Red - Delete
Background="#f44336"
Hover="#da190b"

// Gray - Cancel
Background="#757575"
Hover="#616161"
```

---

## 🔍 Debugging

### Points of Attention

1. **Always use async/await** for database operations
2. **Validate in domain** before saving
3. **Use try/catch** in ViewModels to catch errors
4. **Invoke OnPropertyChanged** when changing properties

### Useful Tools

- **Entity Framework Profiler**: To monitor SQL queries
- **DB Browser for SQLite**: To view the database
- **Snoop WPF**: For WPF visual debugging

---

## 📚 Additional Resources

### Official Documentation
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [WPF](https://docs.microsoft.com/dotnet/desktop/wpf/)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)

### Patterns
- [MVVM Pattern](https://docs.microsoft.com/archive/msdn-magazine/2009/february/patterns-wpf-apps-with-the-model-view-viewmodel-design-pattern)
- [Repository Pattern](https://docs.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design)

---

*Keep the code clean and follow the established patterns!* ✨
