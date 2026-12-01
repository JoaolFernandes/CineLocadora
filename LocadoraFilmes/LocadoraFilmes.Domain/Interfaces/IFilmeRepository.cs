using LocadoraFilmes.Domain.Entities;

namespace LocadoraFilmes.Domain.Interfaces;

public interface IGeneroRepository
{
    Task<IEnumerable<Genero>> ListarTodosAsync();
    Task<Genero?> BuscarPorIdAsync(int id);
    Task<bool> PossuiFilmesVinculadosAsync(int generoId);
    Task AdicionarAsync(Genero genero);
    Task AtualizarAsync(Genero genero);
    Task RemoverAsync(int id);
}