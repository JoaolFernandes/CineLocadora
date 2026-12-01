using LocadoraFilmes.Application.Interfaces;
using LocadoraFilmes.Domain.Entities;
using LocadoraFilmes.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LocadoraFilmes.Web.Controllers;

public class FilmesController : Controller
{
    private readonly IFilmeService _filmeService;
    private readonly IGeneroService _generoService;

    public FilmesController(IFilmeService filmeService, IGeneroService generoService)
    {
        _filmeService = filmeService;
        _generoService = generoService;
    }

    public async Task<IActionResult> Index()
    {
        var filmes = await _filmeService.ListarTodosAsync();
        return View(filmes);
    }

    public async Task<IActionResult> Create()
    {
        await CarregarGenerosAsync();
        return View(new Filme { AnoLancamento = DateTime.Now.Year });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Filme filme)
    {
        try
        {
            await _filmeService.AdicionarAsync(filme);
            TempData["Sucesso"] = "Filme cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarGenerosAsync(filme.GeneroId);
            return View(filme);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var filme = await _filmeService.BuscarPorIdAsync(id);
        if (filme is null) return NotFound();

        await CarregarGenerosAsync(filme.GeneroId);
        return View(filme);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Filme filme)
    {
        if (id != filme.Id) return BadRequest();

        try
        {
            await _filmeService.AtualizarAsync(filme);
            TempData["Sucesso"] = "Filme atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarGenerosAsync(filme.GeneroId);
            return View(filme);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var filme = await _filmeService.BuscarPorIdAsync(id);
        if (filme is null) return NotFound();

        return View(filme);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _filmeService.RemoverAsync(id);
        TempData["Sucesso"] = "Filme excluído com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarGenerosAsync(int? generoSelecionado = null)
    {
        var generos = await _generoService.ListarTodosAsync();
        ViewBag.Generos = new SelectList(generos, "Id", "Nome", generoSelecionado);
    }
}