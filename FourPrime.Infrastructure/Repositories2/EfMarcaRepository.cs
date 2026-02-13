using Microsoft.EntityFrameworkCore;
using FourPrime.Application.Abstractions.Repositories;
using FourPrime.Domain.Entities;
using FourPrime.Infrastructure.Persistence;

namespace FourPrime.Infrastructure.Repositories2;

public class EfMarcaRepository : IMarcaRepository
{
    private readonly AppDbContext _context;

    public EfMarcaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Marca>> GetAllAsync()
    {
        return await _context.Marcas.ToListAsync();
    }

    public async Task<Marca?> GetByIdAsync(int id)
    {
        return await _context.Marcas.FindAsync(id);
    }
}