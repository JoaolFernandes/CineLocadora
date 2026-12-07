using LocadoraFilmes.Domain.Entities;
using LocadoraFilmes.Domain.Interfaces;
using LocadoraFilmes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocadoraFilmes.Infrastructure.Repositories;

public class GeneroRepository : IGeneroRepository
{
    private readonly AppDbContext _context;

    public GeneroRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Genero>> ListarTodosAsync()
    {
        return await _context.Generos
            .OrderByDescending(g => g.AtualizadoEm)
            .ThenByDescending(g => g.Id)
            .ToListAsync();
    }

    public async Task<Genero?> BuscarPorIdAsync(int id)
    {
        return await _context.Generos.FindAsync(id);
    }

    public async Task AdicionarAsync(Genero genero)
    {
        await _context.Generos.AddAsync(genero);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Genero genero)
    {
        _context.Generos.Update(genero);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(int id)
    {
        var genero = await _context.Generos.FindAsync(id);
        if (genero is not null)
        {
            _context.Generos.Remove(genero);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> PossuiFilmesVinculadosAsync(int generoId)
    {
        return await _context.Filmes.AnyAsync(f => f.GeneroId == generoId);
    }
}