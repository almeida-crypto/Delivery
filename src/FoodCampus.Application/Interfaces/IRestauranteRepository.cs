using System.Collections.Generic;
using System.Threading.Tasks;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Interfaces;

public interface IRestauranteRepository
{
    Task<int> AddAsync(Restaurante restaurante);
    Task<IEnumerable<Restaurante>> GetAllAsync();
    Task<Restaurante?> GetByIdAsync(int id);
}
