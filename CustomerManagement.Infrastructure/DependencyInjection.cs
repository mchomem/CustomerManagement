using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CustomerManagement.Domain.Interfaces;
using CustomerManagement.Infrastructure.Data;
using CustomerManagement.Infrastructure.Repositories;
using CustomerManagement.Application.Services;
using System.IO;

namespace CustomerManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        var executablePath = AppDomain.CurrentDomain.BaseDirectory;
        var databasePath = Path.Combine(executablePath, "CustomerManagement.db");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath}"));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ITypeAccountRepository, TypeAccountRepository>();

        services.AddScoped<CustomerService>();
        services.AddScoped<TypeAccountService>();

        return services;
    }

    public static void InitializeDatabase(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();
    }
}
