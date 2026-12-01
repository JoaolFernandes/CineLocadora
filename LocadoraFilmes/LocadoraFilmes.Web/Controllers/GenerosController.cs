using LocadoraFilmes.Application.Interfaces;
using LocadoraFilmes.Domain.Entities;
using LocadoraFilmes.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraFilmes.Web.Controllers;

public class GenerosController : Controller
{
    private readonly IGeneroService _generoService;

    public GenerosController(IGeneroService generoService)
    {
        _generoService = generoService;
    }

    public async Task<IActionResult> Index()
    {
        var generos = await _generoService.ListarTodosAsync();
        return View(generos);
    }

    public IActionResult Create()
    {
        return View(new Genero { Ativo = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Genero genero)
    {
        try
        {
            await _generoService.AdicionarAsync(genero);
            TempData["Sucesso"] = "Gênero cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(genero);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var genero = await _generoService.BuscarPorIdAsync(id);
        if (genero is null) return NotFound();

        return View(genero);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Genero genero)
    {
        if (id != genero.Id) return BadRequest();

        try
        {
            await _generoService.AtualizarAsync(genero);
            TempData["Sucesso"] = "Gênero atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(genero);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var genero = await _generoService.BuscarPorIdAsync(id);
        if (genero is null) return NotFound();

        return View(genero);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _generoService.RemoverAsync(id);
            TempData["Sucesso"] = "Gênero excluído com sucesso!";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            TempData["Erro"] = ex.Message;
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}