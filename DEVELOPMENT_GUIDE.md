# 🔧 Guia de Desenvolvimento

## Adicionando Novas Funcionalidades

Este guia ajuda você a estender a aplicação seguindo os mesmos padrões já implementados.

---

## 📝 Como Adicionar uma Nova Entidade

### 1. Criar a Entidade no Domain

**Arquivo**: `CustomerManagement.Domain/Entities/NovaEntidade.cs`

```csharp
namespace CustomerManagement.Domain.Entities;

public class NovaEntidade
{
    public Guid Id { get; private set; }
    public string Propriedade { get; private set; }

    private NovaEntidade()
    {
    }

    public NovaEntidade(string propriedade) : this()
    {
        Id = Guid.NewGuid();
        SetPropriedade(propriedade);
    }

    public void SetPropriedade(string propriedade)
    {
        if (string.IsNullOrWhiteSpace(propriedade))
            throw new ArgumentException("Propriedade não pode ser vazia.", nameof(propriedade));
        
        Propriedade = propriedade.Trim();
    }

    public void Update(string propriedade)
    {
        SetPropriedade(propriedade);
    }
}
```

### 2. Criar a Interface do Repositório

**Arquivo**: `CustomerManagement.Domain/Interfaces/INovaEntidadeRepository.cs`

```csharp
using CustomerManagement.Domain.Entities;

namespace CustomerManagement.Domain.Interfaces;

public interface INovaEntidadeRepository : IRepository<NovaEntidade>
{
    // Métodos específicos se necessário
}
```

### 3. Criar o Serviço na Application

**Arquivo**: `CustomerManagement.Application/Services/NovaEntidadeService.cs`

```csharp
using CustomerManagement.Domain.Entities;
using CustomerManagement.Domain.Interfaces;

namespace CustomerManagement.Application.Services;

public class NovaEntidadeService
{
    private readonly INovaEntidadeRepository _repository;

    public NovaEntidadeService(INovaEntidadeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<NovaEntidade>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<NovaEntidade?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task CreateAsync(string propriedade)
    {
        var entidade = new NovaEntidade(propriedade);
        await _repository.AddAsync(entidade);
    }

    public async Task UpdateAsync(Guid id, string propriedade)
    {
        var entidade = await _repository.GetByIdAsync(id);
        if (entidade == null)
            throw new InvalidOperationException("Entidade não encontrada.");

        entidade.Update(propriedade);
        await _repository.UpdateAsync(entidade);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
```

### 4. Configurar no DbContext

**Arquivo**: `CustomerManagement.Infrastructure/Data/ApplicationDbContext.cs`

Adicionar:
```csharp
public DbSet<NovaEntidade> NovasEntidades { get; set; }
```

E no `OnModelCreating`:
```csharp
modelBuilder.Entity<NovaEntidade>(entity =>
{
    entity.HasKey(e => e.Id);
    entity.Property(e => e.Propriedade).IsRequired().HasMaxLength(100);
});
```

### 5. Criar o Repositório

**Arquivo**: `CustomerManagement.Infrastructure/Repositories/NovaEntidadeRepository.cs`

```csharp
using CustomerManagement.Domain.Entities;
using CustomerManagement.Domain.Interfaces;
using CustomerManagement.Infrastructure.Data;

namespace CustomerManagement.Infrastructure.Repositories;

public class NovaEntidadeRepository : Repository<NovaEntidade>, INovaEntidadeRepository
{
    public NovaEntidadeRepository(ApplicationDbContext context) : base(context)
    {
    }
}
```

### 6. Registrar no DependencyInjection

**Arquivo**: `CustomerManagement.Infrastructure/DependencyInjection.cs`

Adicionar:
```csharp
services.AddScoped<INovaEntidadeRepository, NovaEntidadeRepository>();
services.AddScoped<NovaEntidadeService>();
```

### 7. Criar o ViewModel de Lista

**Arquivo**: `CustomerManagement.WPF/ViewModels/NovaEntidadeListViewModel.cs`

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

public class NovaEntidadeListViewModel : ViewModelBase
{
    private readonly NovaEntidadeService _service;
    private readonly IServiceProvider _serviceProvider;
    private ObservableCollection<NovaEntidade> _items;

    public ObservableCollection<NovaEntidade> Items
    {
        get => _items;
        set => SetProperty(ref _items, value);
    }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }

    public NovaEntidadeListViewModel(NovaEntidadeService service, IServiceProvider serviceProvider)
    {
        _service = service;
        _serviceProvider = serviceProvider;
        _items = new ObservableCollection<NovaEntidade>();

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
            Items = new ObservableCollection<NovaEntidade>(items);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Add()
    {
        var formView = _serviceProvider.GetRequiredService<NovaEntidadeFormView>();
        if (formView.ShowDialog() == true)
        {
            LoadAsync();
        }
    }

    private void Edit(object? parameter)
    {
        if (parameter is NovaEntidade item)
        {
            var formView = _serviceProvider.GetRequiredService<NovaEntidadeFormView>();
            formView.SetItem(item);
            if (formView.ShowDialog() == true)
            {
                LoadAsync();
            }
        }
    }

    private async void Delete(object? parameter)
    {
        if (parameter is NovaEntidade item)
        {
            var result = MessageBox.Show(
                $"Tem certeza que deseja excluir '{item.Propriedade}'?",
                "Confirmar Exclusão",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _service.DeleteAsync(item.Id);
                    LoadAsync();
                    MessageBox.Show("Excluído com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    private bool CanEditOrDelete(object? parameter)
    {
        return parameter is NovaEntidade;
    }
}
```

### 8. Criar a View de Lista

**Arquivo**: `CustomerManagement.WPF/Views/NovaEntidadeListView.xaml`

```xaml
<Window x:Class="CustomerManagement.WPF.Views.NovaEntidadeListView"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Lista de Entidades" Height="600" Width="800"
        WindowStartupLocation="CenterScreen">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>

        <Border Grid.Row="0" Background="#2196F3" Padding="15">
            <Grid>
                <TextBlock Text="Lista de Entidades" 
                           FontSize="24" 
                           FontWeight="Bold" 
                           Foreground="White"
                           VerticalAlignment="Center"/>
                <StackPanel Orientation="Horizontal" HorizontalAlignment="Right">
                    <Button Content="Adicionar" 
                            Command="{Binding AddCommand}"
                            Margin="5" Padding="15,8"
                            Background="White" Foreground="#2196F3"
                            BorderThickness="0" FontWeight="Bold" Cursor="Hand"/>
                    <Button Content="Atualizar" 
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
                <DataGridTextColumn Header="Propriedade" Binding="{Binding Propriedade}" Width="*"/>
                <DataGridTemplateColumn Header="Ações" Width="120">
                    <DataGridTemplateColumn.CellTemplate>
                        <DataTemplate>
                            <StackPanel Orientation="Horizontal" HorizontalAlignment="Center">
                                <Button Content="✏" 
                                        Command="{Binding DataContext.EditCommand, RelativeSource={RelativeSource AncestorType=DataGrid}}"
                                        CommandParameter="{Binding}"
                                        Width="35" Height="35" Margin="2"
                                        Background="#2196F3" Foreground="White"
                                        BorderThickness="0" FontSize="16"
                                        ToolTip="Editar" Cursor="Hand"/>
                                <Button Content="🗑" 
                                        Command="{Binding DataContext.DeleteCommand, RelativeSource={RelativeSource AncestorType=DataGrid}}"
                                        CommandParameter="{Binding}"
                                        Width="35" Height="35" Margin="2"
                                        Background="#f44336" Foreground="White"
                                        BorderThickness="0" FontSize="16"
                                        ToolTip="Excluir" Cursor="Hand"/>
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

## 🎨 Customização de Cores

### Esquema de Cores Atual

```csharp
// Verde - Clientes
Background="#4CAF50"
Hover="#45a049"

// Azul - Tipos de Conta
Background="#2196F3"
Hover="#0b7dda"

// Vermelho - Excluir
Background="#f44336"
Hover="#da190b"

// Cinza - Cancelar
Background="#757575"
Hover="#616161"
```

---

## 🔍 Debugging

### Pontos de Atenção

1. **Sempre usar async/await** para operações de banco de dados
2. **Validar no domínio** antes de salvar
3. **Usar try/catch** nos ViewModels para capturar erros
4. **Invocar OnPropertyChanged** ao alterar propriedades

### Ferramentas Úteis

- **Entity Framework Profiler**: Para monitorar queries SQL
- **DB Browser for SQLite**: Para visualizar o banco de dados
- **Snoop WPF**: Para debug visual de WPF

---

## 📚 Recursos Adicionais

### Documentação Oficial
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [WPF](https://docs.microsoft.com/dotnet/desktop/wpf/)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)

### Padrões
- [MVVM Pattern](https://docs.microsoft.com/archive/msdn-magazine/2009/february/patterns-wpf-apps-with-the-model-view-viewmodel-design-pattern)
- [Repository Pattern](https://docs.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design)

---

*Mantenha o código limpo e siga os padrões estabelecidos!* ✨
