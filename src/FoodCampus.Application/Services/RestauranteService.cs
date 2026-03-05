using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FoodCampus.Application.DTOs;
using FoodCampus.Application.Interfaces;
using FoodCampus.Application.Mappers;

namespace FoodCampus.Application.Services;

public class RestauranteService
{
    private readonly IRestauranteRepository _repository;

    public RestauranteService(IRestauranteRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> RegistrarAsync(RegistrarRestauranteDto dto)
    {
        var restaurante = dto.ToEntity();
        return await _repository.AddAsync(restaurante);
    }

    public async Task<IEnumerable<RestauranteDto>> ListarTodosAsync()
    {
        var restaurantes = await _repository.GetAllAsync();
        return restaurantes.Select(r => r.ToDto());
    }
}
