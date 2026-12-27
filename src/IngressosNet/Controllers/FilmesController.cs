using System.Globalization;
using IngressosNet.Data;
using IngressosNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IngressosNet.Controllers;

public class FilmesController(IngressosNetContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? filtro, string? busca)
    {
        var hoje = DateTime.Today;
        var inicio = filtro == null && string.IsNullOrWhiteSpace(busca);
        busca = busca?.Trim();
        filtro = filtro is "breve" or "encerrados" or "cartaz" or "todos"
            ? filtro : string.IsNullOrEmpty(busca) ? "cartaz" : "todos";

        var consulta = db.Filmes.AsNoTracking().Include(f => f.Cinema).AsQueryable();
        consulta = filtro switch
        {
            "cartaz" => consulta.Where(f => f.DataDeLancamento <= hoje && f.DataDeEncerramento >= hoje),
            "breve" => consulta.Where(f => f.DataDeLancamento > hoje),
            "encerrados" => consulta.Where(f => f.DataDeEncerramento < hoje),
            _ => consulta
        };
        var filmes = await consulta.OrderByDescending(f => f.DataDeLancamento).ThenBy(f => f.Nome).ToListAsync();
        if (inicio && filmes.Count == 0)
            return RedirectToAction(nameof(Index), new { filtro = "todos" });
        if (!string.IsNullOrEmpty(busca))
        {
            var comparar = CultureInfo.GetCultureInfo("pt-BR").CompareInfo;
            filmes = filmes.Where(f => comparar.IndexOf(f.Nome, busca,
                CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0).ToList();
        }
        return View(new Programacao(filmes, filtro, busca));
    }

    [HttpGet]
    public async Task<IActionResult> Detalhes(int id)
    {
        var filme = await db.Filmes.AsNoTracking().Include(f => f.Cinema).Include(f => f.Produtor)
            .Include(f => f.AtoresFilmes).ThenInclude(af => af.Ator).SingleOrDefaultAsync(f => f.Id == id);
        return filme == null ? NotFound() : View(filme);
    }

    private async Task<IActionResult> Formulario(FilmeForm dados)
    {
        dados.Cinemas = new SelectList(await db.Cinemas.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome");
        dados.Produtores = new SelectList(await db.Produtores.OrderBy(p => p.NomeCompleto).ToListAsync(), "Id", "NomeCompleto");
        dados.Atores = await db.Atores.OrderBy(a => a.NomeCompleto).ToListAsync();
        return View("Formulario", dados);
    }

    [HttpGet]
    public Task<IActionResult> Criar() => Formulario(new FilmeForm());

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var filme = await db.Filmes.Include(f => f.AtoresFilmes).SingleOrDefaultAsync(f => f.Id == id);
        if (filme == null) return NotFound();
        return await Formulario(new FilmeForm
        {
            Id = id, Nome = filme.Nome, Sinopse = filme.Sinopse, Categoria = filme.Categoria,
            UrlDaImagem = filme.UrlDaImagem, Preco = filme.Preco.ToString("F2"),
            Inicio = filme.DataDeLancamento, Fim = filme.DataDeEncerramento,
            CinemaId = filme.CinemaId, ProdutorId = filme.ProdutorId,
            Elenco = filme.AtoresFilmes.Select(a => a.AtorId).ToArray()
        });
    }

    [HttpPost]
    public Task<IActionResult> Criar(FilmeForm dados) => Salvar(null, dados);

    [HttpPost]
    public Task<IActionResult> Editar([FromRoute] int id, FilmeForm dados) => Salvar(id, dados);

    private async Task<IActionResult> Salvar(int? id, FilmeForm dados)
    {
        var filme = id == null ? new Filme() : await db.Filmes.Include(f => f.AtoresFilmes)
            .SingleOrDefaultAsync(f => f.Id == id);
        if (filme == null) return NotFound();
        dados.Id = filme.Id;
        if (dados.Fim.Date < dados.Inicio.Date)
            ModelState.AddModelError("", "O encerramento deve ocorrer na estreia ou depois dela.");
        if (!Enum.IsDefined(dados.Categoria)) ModelState.AddModelError("", "Selecione uma categoria.");
        if (!await db.Cinemas.AnyAsync(c => c.Id == dados.CinemaId)) ModelState.AddModelError("", "Escolha um cinema.");
        if (!await db.Produtores.AnyAsync(p => p.Id == dados.ProdutorId)) ModelState.AddModelError("", "Escolha um produtor.");
        var atores = dados.Elenco.Distinct().ToArray();
        if (await db.Atores.CountAsync(a => atores.Contains(a.Id)) != atores.Length)
            ModelState.AddModelError("", "Confira o elenco selecionado.");
        if (!decimal.TryParse(dados.Preco?.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var preco) || preco <= 0)
            ModelState.AddModelError("", "Informe um preço maior que zero.");
        if (!ModelState.IsValid) return await Formulario(dados);

        filme.Nome = dados.Nome.Trim();
        filme.Sinopse = dados.Sinopse.Trim();
        filme.UrlDaImagem = dados.UrlDaImagem ?? "/cartazes/padrao.svg";
        filme.Categoria = dados.Categoria;
        filme.Preco = preco;
        filme.DataDeLancamento = dados.Inicio.Date;
        filme.DataDeEncerramento = dados.Fim.Date;
        filme.CinemaId = dados.CinemaId;
        filme.ProdutorId = dados.ProdutorId;
        filme.AtoresFilmes.RemoveAll(af => !atores.Contains(af.AtorId));
        foreach (var atorId in atores.Except(filme.AtoresFilmes.Select(a => a.AtorId)).ToArray())
            filme.AtoresFilmes.Add(new AtorFilme { AtorId = atorId });
        if (id == null) db.Add(filme);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Detalhes), new { filme.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Remover(int id)
    {
        var filme = await db.Filmes.FindAsync(id);
        return filme == null ? NotFound() : View("Confirmar", new Ficha { Id = id, Nome = filme.Nome });
    }

    [HttpPost, ActionName(nameof(Remover))]
    public async Task<IActionResult> Confirmar([FromRoute] int id)
    {
        var filme = await db.Filmes.FindAsync(id);
        if (filme == null) return NotFound();
        db.Remove(filme);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { filtro = "todos" });
    }
}
