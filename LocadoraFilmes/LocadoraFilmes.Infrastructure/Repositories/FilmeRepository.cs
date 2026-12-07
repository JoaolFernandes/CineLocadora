using LocadoraFilmes.Domain.Entities;
using LocadoraFilmes.Domain.Interfaces;
using LocadoraFilmes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocadoraFilmes.Infrastructure.Repositories;

public class FilmeRepository : IFilmeRepository
{
    private readonly AppDbContext _context;

    public FilmeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Filme>> ListarTodosAsync()
    {
        return await _context.Filmes
            .Include(f => f.Genero)
            .OrderByDescending(f => f.AtualizadoEm)
            .ThenByDescending(f => f.Id)
            .ToListAsync();
    }

    public async Task<Filme?> BuscarPorIdAsync(int id)
    {
        return await _context.Filmes
            .Include(f => f.Genero)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task AdicionarAsync(Filme filme)
    {
        await _context.Filmes.AddAsync(filme);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Filme filme)
    {
        _context.Filmes.Update(filme);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(int id)
    {
        var filme = await _context.Filmes.FindAsync(id);
        if (filme is not null)
        {
            _context.Filmes.Remove(filme);
            await _context.SaveChangesAsync();
        }
    }
}