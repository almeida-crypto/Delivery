using System.Collections.Generic;
using System.Threading.Tasks;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Interfaces;

public interface IPedidoRepository
{
    Task<int> AddAsync(Pedido pedido);
    Task<IEnumerable<Pedido>> GetByUsuarioAsync(int idUsuario);
}
