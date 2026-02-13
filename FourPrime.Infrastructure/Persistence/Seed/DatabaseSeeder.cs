using Microsoft.Extensions.DependencyInjection;
using FourPrime.Domain.Entities;
using FourPrime.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FourPrime.Infrastructure.Persistence.Seed;

public class DataBaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Garantir que o banco está criado
        await context.Database.EnsureCreatedAsync();

        // Seed TiposUsuario
        await SeedTiposUsuarioAsync(context);

        // Seed Marcas, Categorias e Carros (SEM usuários Identity)
        await SeedMarcasAsync(context);
        await SeedCategoriasAsync(context);
        await SeedCarrosAsync(context);

        Console.WriteLine("✅ Seed básico concluído (sem usuários Identity)");
    }

    private static async Task SeedTiposUsuarioAsync(AppDbContext context)
    {
        if (!await context.TiposUsuario.AnyAsync())
        {
            var tiposUsuario = new List<TipoUsuario>
            {
                new() { Nome = "Administrador", Descricao = "Acesso completo ao sistema" },
                new() { Nome = "Gerente", Descricao = "Pode gerenciar conteúdo mas não usuários" },
                new() { Nome = "Usuário", Descricao = "Acesso básico ao catálogo" }
            };

            await context.TiposUsuario.AddRangeAsync(tiposUsuario);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedMarcasAsync(AppDbContext context)
    {
        if (!await context.Marcas.AnyAsync())
        {
            var marcas = new List<Marca>
            {
                new() { Nome = "Toyota", PaisOrigem = "Japão", AnoFundacao = 1937 },
                new() { Nome = "Ford", PaisOrigem = "EUA", AnoFundacao = 1903 },
                new() { Nome = "Volkswagen", PaisOrigem = "Alemanha", AnoFundacao = 1937 },
                new() { Nome = "Chevrolet", PaisOrigem = "EUA", AnoFundacao = 1911 },
                new() { Nome = "Honda", PaisOrigem = "Japão", AnoFundacao = 1948 },
                new() { Nome = "BMW", PaisOrigem = "Alemanha", AnoFundacao = 1916 },
                new() { Nome = "Mercedes-Benz", PaisOrigem = "Alemanha", AnoFundacao = 1926 },
                new() { Nome = "Audi", PaisOrigem = "Alemanha", AnoFundacao = 1909 }
            };

            await context.Marcas.AddRangeAsync(marcas);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedCategoriasAsync(AppDbContext context)
    {
        if (!await context.Categorias.AnyAsync())
        {
            var categorias = new List<Categoria>
            {
                new() { Nome = "Sedan", Descricao = "Carros de porte médio com porta-malas separado" },
                new() { Nome = "SUV", Descricao = "Utilitários esportivos com tração elevada" },
                new() { Nome = "Hatch", Descricao = "Carros compactos com porta-malas integrado" },
                new() { Nome = "Pickup", Descricao = "Caminhonetes com caçamba" },
                new() { Nome = "Esportivo", Descricao = "Carros de alta performance" },
                new() { Nome = "Luxo", Descricao = "Carros de luxo e executivos" },
                new() { Nome = "Compacto", Descricao = "Carros pequenos para cidade" },
                new() { Nome = "Minivan", Descricao = "Veículos familiares com grande espaço" }
            };

            await context.Categorias.AddRangeAsync(categorias);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedCarrosAsync(AppDbContext context)
    {
        if (!await context.Carros.AnyAsync())
        {
            var marcas = await context.Marcas.ToListAsync();
            var categorias = await context.Categorias.ToListAsync();

            var carros = new List<Carro>
            {
                new()
                {
                    Modelo = "Corolla",
                    Ano = 2023,
                    Cor = "Prata",
                    Preco = 120000m,
                    Quilometragem = 0,
                    Combustivel = "Flex",
                    ImagemUrl = "/images/corolla.jpg",
                    Descricao = "Toyota Corolla 2023, completo, automático, ar-condicionado, vidros elétricos",
                    MarcaId = marcas.First(m => m.Nome == "Toyota").Id,
                    CategoriaId = categorias.First(c => c.Nome == "Sedan").Id
                },
                new()
                {
                    Modelo = "F-150",
                    Ano = 2023,
                    Cor = "Preto",
                    Preco = 250000m,
                    Quilometragem = 0,
                    Combustivel = "Diesel",
                    ImagemUrl = "/images/f150.jpg",
                    Descricao = "Ford F-150 2023, 4x4, cabine dupla, turbo diesel",
                    MarcaId = marcas.First(m => m.Nome == "Ford").Id,
                    CategoriaId = categorias.First(c => c.Nome == "Pickup").Id
                },
                new()
                {
                    Modelo = "Golf GTI",
                    Ano = 2023,
                    Cor = "Vermelho",
                    Preco = 180000m,
                    Quilometragem = 0,
                    Combustivel = "Gasolina",
                    ImagemUrl = "/images/golfgti.jpg",
                    Descricao = "Volkswagen Golf GTI 2023, esportivo, turbo, câmbio automático",
                    MarcaId = marcas.First(m => m.Nome == "Volkswagen").Id,
                    CategoriaId = categorias.First(c => c.Nome == "Hatch").Id
                },
                new()
                {
                    Modelo = "Civic",
                    Ano = 2023,
                    Cor = "Branco",
                    Preco = 110000m,
                    Quilometragem = 0,
                    Combustivel = "Flex",
                    ImagemUrl = "/images/civic.jpg",
                    Descricao = "Honda Civic 2023, sedã, automático, completo",
                    MarcaId = marcas.First(m => m.Nome == "Honda").Id,
                    CategoriaId = categorias.First(c => c.Nome == "Sedan").Id
                },
                new()
                {
                    Modelo = "X5",
                    Ano = 2023,
                    Cor = "Azul",
                    Preco = 350000m,
                    Quilometragem = 0,
                    Combustivel = "Gasolina",
                    ImagemUrl = "/images/x5.jpg",
                    Descricao = "BMW X5 2023, SUV de luxo, tração integral, interior em couro",
                    MarcaId = marcas.First(m => m.Nome == "BMW").Id,
                    CategoriaId = categorias.First(c => c.Nome == "SUV").Id
                }
            };

            await context.Carros.AddRangeAsync(carros);
            await context.SaveChangesAsync();
        }
    }
}