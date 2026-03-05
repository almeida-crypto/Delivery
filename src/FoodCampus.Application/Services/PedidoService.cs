using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FoodCampus.Application.DTOs;
using FoodCampus.Application.Interfaces;
using FoodCampus.Application.Mappers;

namespace FoodCampus.Application.Services;

public class PedidoService
{
    private readonly IPedidoRepository _pedidoRepository;

    public PedidoService(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<int> RegistrarAsync(RegistrarPedidoDto dto)
    {
        var pedido = dto.ToEntity();
        return await _pedidoRepository.AddAsync(pedido);
    }

    public async Task<IEnumerable<PedidoDto>> ConsultarPorUsuarioAsync(int idUsuario)
    {
        var pedidos = await _pedidoRepository.GetByUsuarioAsync(idUsuario);
        return pedidos.Select(p => p.ToDto());
    }
}
