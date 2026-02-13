using FourPrime.Web.Models;

namespace FourPrime.Web.Services;

public interface IApiClient
{
    Task<List<CarroDto>> GetCarrosAsync(CatalogFilterModel filter);
    Task<CarroDto?> GetCarroByIdAsync(int id);
    Task<List<MarcaDto>> GetMarcasAsync();
    Task<List<CategoriaDto>> GetCategoriasAsync();
}