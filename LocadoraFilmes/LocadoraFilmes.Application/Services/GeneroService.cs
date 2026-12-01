using LocadoraFilmes.Application.Interfaces;
using LocadoraFilmes.Domain.Entities;
using LocadoraFilmes.Domain.Exceptions;
using LocadoraFilmes.Domain.Interfaces;

namespace LocadoraFilmes.Application.Services;

public class GeneroService : IGeneroService
{
    private readonly IGeneroRepository _generoRepository;

    public GeneroService(IGeneroRepository generoRepository)
    {
        _generoRepository = generoRepository;
    }

    public async Task<IEnumerable<Genero>> ListarTodosAsync()
    {
        return await _generoRepository.ListarTodosAsync();
    }

    public async Task<Genero?> BuscarPorIdAsync(int id)
    {
        return await _generoRepository.BuscarPorIdAsync(id);
    }

    public async Task AdicionarAsync(Genero genero)
    {
        ValidarGenero(genero);
        await _generoRepository.AdicionarAsync(genero);
    }

    public async Task AtualizarAsync(Genero genero)
    {
        ValidarGenero(genero);
        await _generoRepository.AtualizarAsync(genero);
    }

    public async Task RemoverAsync(int id)
    {
        var possuiFilmes = await _generoRepository.PossuiFilmesVinculadosAsync(id);
        if (possuiFilmes)
        {
            throw new RegraNegocioException(
                "Não é possível excluir este gênero pois existem filmes vinculados a ele.");
        }

        await _generoRepository.RemoverAsync(id);
    }

    private static void ValidarGenero(Genero genero)
    {
        if (string.IsNullOrWhiteSpace(genero.Nome))
        {
            throw new RegraNegocioException("O nome do gênero é obrigatório.");
        }
    }
}