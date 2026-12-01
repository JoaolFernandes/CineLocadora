using LocadoraFilmes.Domain.Entities;

namespace LocadoraFilmes.Application.Interfaces;

public interface IGeneroService
{
    Task<IEnumerable<Genero>> ListarTodosAsync();
    Task<Genero?> BuscarPorIdAsync(int id);
    Task AdicionarAsync(Genero genero);
    Task AtualizarAsync(Genero genero);
    Task RemoverAsync(int id);
}