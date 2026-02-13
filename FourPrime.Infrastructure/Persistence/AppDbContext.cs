using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FourPrime.Infrastructure.Entities;
using FourPrime.Domain.Entities;

namespace FourPrime.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // DbSets para entidades de domínio
    public DbSet<Marca> Marcas { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Carro> Carros { get; set; }
    public DbSet<TipoUsuario> TiposUsuario { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ✅ CONFIGURAÇÃO ApplicationUser
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.Ativo)
                  .IsRequired()
                  .HasDefaultValue(true);

            entity.Property(e => e.NomeCompleto)
                  .HasMaxLength(200);

            // ADICIONAR: Relacionamento com TipoUsuario
            entity.HasOne(u => u.TipoUsuario)
                .WithMany()
                .HasForeignKey(u => u.TipoUsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ✅ CONFIGURAÇÃO Marca
        builder.Entity<Marca>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Nome).IsRequired().HasMaxLength(100);
            entity.Property(m => m.PaisOrigem).IsRequired().HasMaxLength(50);

            // Relacionamento 1:N com Carro
            entity.HasMany(m => m.Carros)
                .WithOne(c => c.Marca)
                .HasForeignKey(c => c.MarcaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ✅ CONFIGURAÇÃO Categoria
        builder.Entity<Categoria>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Descricao).HasMaxLength(500);

            // Relacionamento 1:N com Carro
            entity.HasMany(c => c.Carros)
                .WithOne(c => c.Categoria)
                .HasForeignKey(c => c.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ✅ CONFIGURAÇÃO Carro
        builder.Entity<Carro>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Modelo).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Cor).IsRequired().HasMaxLength(50);
            entity.Property(c => c.Combustivel).IsRequired().HasMaxLength(30);
            entity.Property(c => c.ImagemUrl).HasMaxLength(500);
            entity.Property(c => c.Descricao).HasMaxLength(1000);
            entity.Property(c => c.Preco).HasColumnType("decimal(18,2)");

            // Relacionamentos
            entity.HasOne(c => c.Marca)
                .WithMany(m => m.Carros)
                .HasForeignKey(c => c.MarcaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Categoria)
                .WithMany(cat => cat.Carros)
                .HasForeignKey(c => c.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Índices para performance
            entity.HasIndex(c => c.Ano);
            entity.HasIndex(c => c.Preco);
            entity.HasIndex(c => c.MarcaId);
            entity.HasIndex(c => c.CategoriaId);
        });

        // ✅ CONFIGURAÇÃO TipoUsuario
        builder.Entity<TipoUsuario>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Nome).IsRequired().HasMaxLength(50);
            entity.Property(t => t.Descricao).HasMaxLength(200);
        });
    }
}