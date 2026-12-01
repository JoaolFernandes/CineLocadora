using LocadoraFilmes.Domain.Entities;

namespace LocadoraFilmes.Domain.Interfaces;

public interface IFilmeRepository
{
    Task<IEnumerable<Filme>> ListarTodosAsync();
    Task<Filme?> BuscarPorIdAsync(int id);
    Task AdicionarAsync(Filme filme);
    Task AtualizarAsync(Filme filme);
    Task RemoverAsync(int id);
}