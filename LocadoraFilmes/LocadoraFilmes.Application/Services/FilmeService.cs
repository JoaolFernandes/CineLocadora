using LocadoraFilmes.Application.Interfaces;
using LocadoraFilmes.Domain.Entities;
using LocadoraFilmes.Domain.Exceptions;
using LocadoraFilmes.Domain.Interfaces;

namespace LocadoraFilmes.Application.Services;

public class FilmeService : IFilmeService
{
    private readonly IFilmeRepository _filmeRepository;
    private readonly IGeneroRepository _generoRepository;

    public FilmeService(IFilmeRepository filmeRepository, IGeneroRepository generoRepository)
    {
        _filmeRepository = filmeRepository;
        _generoRepository = generoRepository;
    }

    public async Task<IEnumerable<Filme>> ListarTodosAsync()
    {
        return await _filmeRepository.ListarTodosAsync();
    }

    public async Task<Filme?> BuscarPorIdAsync(int id)
    {
        return await _filmeRepository.BuscarPorIdAsync(id);
    }

    public async Task AdicionarAsync(Filme filme)
    {
        await ValidarFilmeAsync(filme);
        await _filmeRepository.AdicionarAsync(filme);
    }

    public async Task AtualizarAsync(Filme filme)
    {
        await ValidarFilmeAsync(filme);
        await _filmeRepository.AtualizarAsync(filme);
    }

    public async Task RemoverAsync(int id)
    {
        await _filmeRepository.RemoverAsync(id);
    }

    private async Task ValidarFilmeAsync(Filme filme)
    {
        if (string.IsNullOrWhiteSpace(filme.Titulo))
        {
            throw new RegraNegocioException("O título do filme é obrigatório.");
        }

        if (filme.ValorDiaria <= 0)
        {
            throw new RegraNegocioException("O valor da diária deve ser maior que zero.");
        }

        if (filme.EstoqueDisponivel < 0)
        {
            throw new RegraNegocioException("O estoque disponível não pode ser negativo.");
        }

        var anoAtual = DateTime.Now.Year;
        if (filme.AnoLancamento < 1888 || filme.AnoLancamento > anoAtual)
        {
            throw new RegraNegocioException(
                $"O ano de lançamento deve estar entre 1888 e {anoAtual}.");
        }

        var genero = await _generoRepository.BuscarPorIdAsync(filme.GeneroId);
        if (genero is null)
        {
            throw new RegraNegocioException("O gênero selecionado não existe.");
        }
    }
}