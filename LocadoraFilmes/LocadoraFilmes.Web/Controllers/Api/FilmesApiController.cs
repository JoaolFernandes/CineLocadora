using LocadoraFilmes.Application.Interfaces;
using LocadoraFilmes.Domain.Entities;
using LocadoraFilmes.Domain.Exceptions;
using LocadoraFilmes.Web.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraFilmes.Web.Controllers.Api;

[ApiController]
[Route("api/filmes")]
public class FilmesApiController : ControllerBase
{
    private readonly IFilmeService _filmeService;

    public FilmesApiController(IFilmeService filmeService)
    {
        _filmeService = filmeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var filmes = await _filmeService.ListarTodosAsync();
        return Ok(filmes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var filme = await _filmeService.BuscarPorIdAsync(id);
        if (filme is null) return NotFound();

        return Ok(filme);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] FilmeDto dto)
    {
        try
        {
            var filme = new Filme
            {
                Titulo = dto.Titulo,
                AnoLancamento = dto.AnoLancamento,
                ValorDiaria = dto.ValorDiaria,
                EstoqueDisponivel = dto.EstoqueDisponivel,
                GeneroId = dto.GeneroId
            };

            await _filmeService.AdicionarAsync(filme);
            return CreatedAtAction(nameof(GetById), new { id = filme.Id }, filme);
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] FilmeDto dto)
    {
        try
        {
            var filmeExistente = await _filmeService.BuscarPorIdAsync(id);
            if (filmeExistente is null) return NotFound();

            filmeExistente.Titulo = dto.Titulo;
            filmeExistente.AnoLancamento = dto.AnoLancamento;
            filmeExistente.ValorDiaria = dto.ValorDiaria;
            filmeExistente.EstoqueDisponivel = dto.EstoqueDisponivel;
            filmeExistente.GeneroId = dto.GeneroId;

            await _filmeService.AtualizarAsync(filmeExistente);
            return Ok(filmeExistente);
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var filme = await _filmeService.BuscarPorIdAsync(id);
        if (filme is null) return NotFound();

        await _filmeService.RemoverAsync(id);
        return NoContent();
    }
}