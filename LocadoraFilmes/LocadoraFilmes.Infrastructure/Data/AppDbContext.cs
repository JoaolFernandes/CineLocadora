using LocadoraFilmes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LocadoraFilmes.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Genero> Generos { get; set; }
    public DbSet<Filme> Filmes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.ToTable("Generos");
            entity.HasKey(g => g.Id);

            entity.Property(g => g.Nome)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(g => g.Descricao)
                .HasMaxLength(500);

            entity.Property(g => g.Ativo)
                .IsRequired();
        });

        modelBuilder.Entity<Filme>(entity =>
        {
            entity.ToTable("Filmes");
            entity.HasKey(f => f.Id);

            entity.Property(f => f.Titulo)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(f => f.AnoLancamento)
                .IsRequired();

            entity.Property(f => f.ValorDiaria)
                .HasPrecision(10, 2)
                .IsRequired();

            entity.Property(f => f.EstoqueDisponivel)
                .IsRequired();

            entity.HasOne(f => f.Genero)
                .WithMany(g => g.Filmes)
                .HasForeignKey(f => f.GeneroId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}