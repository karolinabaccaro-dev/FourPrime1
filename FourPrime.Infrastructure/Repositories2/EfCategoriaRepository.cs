using Microsoft.EntityFrameworkCore;
using FourPrime.Application.Abstractions.Repositories;
using FourPrime.Domain.Entities;
using FourPrime.Infrastructure.Persistence;

namespace FourPrime.Infrastructure.Repositories2;

public class EfCategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public EfCategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Categoria>> GetAllAsync()
    {
        return await _context.Categorias.ToListAsync();
    }

    public async Task<Categoria?> GetByIdAsync(int id)
    {
        return await _context.Categorias.FindAsync(id);
    }
}