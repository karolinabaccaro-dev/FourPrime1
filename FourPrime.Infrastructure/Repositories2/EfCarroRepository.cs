using Microsoft.EntityFrameworkCore;
using FourPrime.Application.Abstractions.Repositories;
using FourPrime.Application.Filters;
using FourPrime.Domain.Entities;
using FourPrime.Infrastructure.Persistence;

namespace FourPrime.Infrastructure.Repositories2;

public class EfCarroRepository : ICarroRepository
{
    private readonly AppDbContext _context;

    public EfCarroRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Carro>> GetByFilterAsync(CarroFilter filter)
    {
        var query = _context.Carros
            .Include(c => c.Marca)
            .Include(c => c.Categoria)
            .AsQueryable();

        if (!string.IsNullOrEmpty(filter.Modelo))
            query = query.Where(c => c.Modelo.Contains(filter.Modelo));

        if (filter.MarcaId.HasValue)
            query = query.Where(c => c.MarcaId == filter.MarcaId.Value);

        if (filter.CategoriaId.HasValue)
            query = query.Where(c => c.CategoriaId == filter.CategoriaId.Value);

        if (filter.AnoMin.HasValue)
            query = query.Where(c => c.Ano >= filter.AnoMin.Value);

        if (filter.AnoMax.HasValue)
            query = query.Where(c => c.Ano <= filter.AnoMax.Value);

        return await query.ToListAsync();
    }

    public async Task<Carro?> GetByIdAsync(int id)
    {
        return await _context.Carros
            .Include(c => c.Marca)
            .Include(c => c.Categoria)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddAsync(Carro carro)
    {
        await _context.Carros.AddAsync(carro);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Carro carro)
    {
        _context.Carros.Update(carro);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Carro carro)
    {
        _context.Carros.Remove(carro);
        await _context.SaveChangesAsync();
    }
}