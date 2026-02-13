using FourPrime.Domain.Entities;

namespace FourPrime.Application.Abstractions.Repositories;

public interface ICategoriaRepository
{
    Task<List<Categoria>> GetAllAsync();
    Task<Categoria?> GetByIdAsync(int id);
}