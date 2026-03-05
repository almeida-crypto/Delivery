using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FoodCampus.Application.DTOs;
using FoodCampus.Application.Services;

namespace FoodCampus.API;

public class MenuPrincipal
{
    private readonly RestauranteService _restauranteService;
    private readonly PedidoService _pedidoService;

    public MenuPrincipal(RestauranteService restauranteService, PedidoService pedidoService)
    {
        _restauranteService = restauranteService;
        _pedidoService = pedidoService;
    }

    public async Task IniciarAsync()
    {
        bool salir = false;
        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("=== FoodCampus: Sistema de Delivery Universitario ===");
            Console.WriteLine("1. Registrar Restaurante");
            Console.WriteLine("2. Consultar Restaurantes");
            Console.WriteLine("3. Registrar Pedido (Maestro-Detalle)");
            Console.WriteLine("4. Consultar Pedidos por Usuario");
            Console.WriteLine("5. Salir");
            Console.Write("\nSeleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out int opcion))
            {
                MostrarError("Opción inválida. Por favor, ingrese un número.");
                continue;
            }

            try
            {
                switch (opcion)
                {
                    case 1: await RegistrarRestaurante(); break;
                    case 2: await ConsultarRestaurantes(); break;
                    case 3: await RegistrarPedido(); break;
                    case 4: await ConsultarPedidos(); break;
                    case 5: salir = true; break;
                    default: MostrarError("Opción no válida."); break;
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error inesperado: {ex.Message}");
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

    private async Task RegistrarRestaurante()
    {
        Console.WriteLine("\n--- Registrar Restaurante ---");
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine() ?? "";
        Console.Write("Especialidad: ");
        string especialidad = Console.ReadLine() ?? "";
        
        Console.Write("Horario Apertura (HH:mm): ");
        if (!TimeOnly.TryParse(Console.ReadLine(), out var apertura)) 
        { MostrarError("Formato de hora inválido."); return; }

        Console.Write("Horario Cierre (HH:mm): ");
        if (!TimeOnly.TryParse(Console.ReadLine(), out var cierre)) 
        { MostrarError("Formato de hora inválido."); return; }

        var dto = new RegistrarRestauranteDto(nombre, especialidad, apertura, cierre);
        int id = await _restauranteService.RegistrarAsync(dto);
        Console.WriteLine($"Restaurante registrado con ID: {id}");
    }

    private async Task ConsultarRestaurantes()
    {
        Console.WriteLine("\n--- Lista de Restaurantes ---");
        var lista = await _restauranteService.ListarTodosAsync();
        foreach (var r in lista)
        {
            Console.WriteLine($"[{r.Id}] {r.Nombre} - {r.Especialidad} ({r.HorarioApertura} - {r.HorarioCierre})");
        }
    }

    private async Task RegistrarPedido()
    {
        Console.WriteLine("\n--- Registrar Pedido ---");
        Console.Write("ID Usuario: ");
        if (!int.TryParse(Console.ReadLine(), out int idUsuario)) { MostrarError("ID Usuario inválido."); return; }

        Console.Write("Costo Envío: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal costoEnvio)) { MostrarError("Costo inválido."); return; }

        var detalles = new List<RegistrarDetallePedidoDto>();
        bool agregarMas = true;

        while (agregarMas)
        {
            Console.WriteLine("\n- Agregar Detalle -");
            Console.Write("ID Platillo: ");
            if (!int.TryParse(Console.ReadLine(), out int idPlatillo)) { MostrarError("ID Platillo inválido."); return; }
            Console.Write("Cantidad: ");
            if (!int.TryParse(Console.ReadLine(), out int cantidad)) { MostrarError("Cantidad inválida."); return; }
            Console.Write("Precio Unitario: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal precio)) { MostrarError("Precio inválido."); return; }

            detalles.Add(new RegistrarDetallePedidoDto(idPlatillo, cantidad, cantidad * precio));

            Console.Write("¿Desea agregar otro platillo? (S/N): ");
            agregarMas = Console.ReadLine()?.ToUpper() == "S";
        }

        var dto = new RegistrarPedidoDto(idUsuario, costoEnvio, detalles);
        int idPedido = await _pedidoService.RegistrarAsync(dto);
        Console.WriteLine($"Pedido registrado exitosamente con ID: {idPedido}");
    }

    private async Task ConsultarPedidos()
    {
        Console.Write("\nIngrese ID de Usuario: ");
        if (!int.TryParse(Console.ReadLine(), out int idUsuario)) { MostrarError("ID Usuario inválido."); return; }

        var pedidos = await _pedidoService.ConsultarPorUsuarioAsync(idUsuario);
        foreach (var p in pedidos)
        {
            Console.WriteLine($"\nPedido ID: {p.IdPedido} | Fecha: {p.FechaHora} | Envío: {p.CostoEnvio:C}");
            foreach (var d in p.Detalles)
            {
                Console.WriteLine($"  -> Platillo {d.IdPlatillo} | Cant: {d.Cantidad} | Subtotal: {d.Subtotal:C}");
            }
        }
    }

    private void MostrarError(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n[ERROR] {mensaje}");
        Console.ResetColor();
    }
}
