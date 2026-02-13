using FourPrime.Domain.Entities;

namespace FourPrime.Application.Abstractions.Repositories;

public interface IMarcaRepository
{
    Task<List<Marca>> GetAllAsync();
    Task<Marca?> GetByIdAsync(int id);
}