using IngressosNet.Data;
using IngressosNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IngressosNet.Controllers;

public abstract class CadastroController<T>(IngressosNetContext db) : Controller where T : Entity, new()
{
    protected IngressosNetContext Db { get; } = db;
    protected abstract IQueryable<T> Consulta { get; }
    protected abstract Ficha Ler(T item);
    protected abstract void Aplicar(T item, Ficha dados);

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var itens = await Consulta.AsNoTracking().ToListAsync();
        return View("Lista", itens.Select(Ler).OrderBy(f => f.Nome).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Detalhes(int id) => await Exibir(id, "DetalhesFicha");

    [HttpGet]
    public IActionResult Criar() => View("Ficha", new Ficha());

    [HttpGet]
    public async Task<IActionResult> Editar(int id) => await Exibir(id, "Ficha");

    [HttpGet]
    public async Task<IActionResult> Remover(int id) => await Exibir(id, "Confirmar");

    private async Task<IActionResult> Exibir(int id, string view)
    {
        var item = await Consulta.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : View(view, Ler(item));
    }

    [HttpPost]
    public Task<IActionResult> Criar([Bind("Nome,Descricao,FotoDoPerfil")] Ficha dados) =>
        Salvar(null, dados);

    [HttpPost]
    public Task<IActionResult> Editar([FromRoute] int id, [Bind("Nome,Descricao,FotoDoPerfil")] Ficha dados) =>
        Salvar(id, dados);

    private async Task<IActionResult> Salvar(int? id, Ficha dados)
    {
        var item = id == null ? new T() : await Db.Set<T>().FindAsync(id.Value);
        if (item is null) return NotFound();
        dados.Id = item.Id;
        if (!ModelState.IsValid) return View("Ficha", dados);
        Aplicar(item, dados);
        if (id == null) Db.Add(item);
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Detalhes), new { item.Id });
    }

    [HttpPost, ActionName(nameof(Remover))]
    public async Task<IActionResult> Confirmar([FromRoute] int id)
    {
        var item = await Consulta.SingleOrDefaultAsync(x => x.Id == id);
        if (item is null) return NotFound();
        var ficha = Ler(item);
        if (ficha.Filmes.Count > 0)
        {
            ModelState.AddModelError("", "Desvincule os filmes antes de remover este cadastro.");
            return View("Confirmar", ficha);
        }
        Db.Remove(item);
        await Db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

public abstract class PessoasController<T>(IngressosNetContext db) : CadastroController<T>(db)
    where T : Pessoa, new()
{
    protected abstract IEnumerable<Filme> Filmes(T pessoa);

    protected override Ficha Ler(T item) => new()
    {
        Id = item.Id, Nome = item.NomeCompleto, Descricao = item.Biografia,
        FotoDoPerfil = item.FotoDoPerfil, Filmes = Filmes(item).ToList()
    };

    protected override void Aplicar(T item, Ficha dados)
    {
        item.NomeCompleto = dados.Nome.Trim();
        item.Biografia = dados.Descricao.Trim();
        item.FotoDoPerfil = dados.FotoDoPerfil;
    }
}
