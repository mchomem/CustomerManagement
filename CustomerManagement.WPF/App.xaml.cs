using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CustomerManagement.Infrastructure;
using CustomerManagement.WPF.Views;

namespace CustomerManagement.WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        services.AddInfrastructure();

        services.AddTransient<MainWindow>();
        services.AddTransient<CustomerListView>();
        services.AddTransient<CustomerFormView>();
        services.AddTransient<TypeAccountListView>();
        services.AddTransient<TypeAccountFormView>();

        _serviceProvider = services.BuildServiceProvider();

        DependencyInjection.InitializeDatabase(_serviceProvider);

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}

