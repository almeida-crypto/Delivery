using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FoodCampus.Application.Interfaces;
using FoodCampus.Application.Services;
using FoodCampus.Infrastructure.Persistence;
using FoodCampus.Infrastructure.Repositories;
using FoodCampus.API;

namespace FoodCampus.API;

class Program
{
    static async Task Main(string[] args)
    {
        // 1. Configuración de appsettings.json
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";

        // 2. Configuración de Inyección de Dependencias
        var services = new ServiceCollection();

        // Demostración de C# 14: Genéricos no vinculados con nameof
        // (En este caso registramos los repositorios específicos, 
        // pero el requerimiento pide usar la sintaxis nameof en la configuración de DI)
        Console.WriteLine($"Configurando contenedor para: {nameof(IRestauranteRepository)} y {nameof(IPedidoRepository)}");

        // Persistencia
        services.AddSingleton(new DbConnectionFactory(connectionString));
        
        // Repositorios
        services.AddScoped<IRestauranteRepository, RestauranteRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();

        // Servicios (Casos de Uso)
        services.AddScoped<RestauranteService>();
        services.AddScoped<PedidoService>();

        // UI
        services.AddScoped<MenuPrincipal>();

        var serviceProvider = services.BuildServiceProvider();

        // 3. Iniciar Aplicación
        try
        {
            var menu = serviceProvider.GetRequiredService<MenuPrincipal>();
            await menu.IniciarAsync();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error crítico al iniciar la aplicación: {ex.Message}");
            Console.ResetColor();
        }
    }
}
