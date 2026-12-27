using IngressosNet.Data;
using IngressosNet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace IngressosNet.Controllers;

public class CarrinhoController(IngressosNetContext db, Carrinho carrinho) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await carrinho.ConferirAsync(HttpContext.Session));

    [HttpPost]
    public async Task<IActionResult> Alterar(int id, [BindRequired] int quantidade)
    {
        if (!ModelState.IsValid || quantidade is < 0 or > Carrinho.Limite) return BadRequest();
        var itens = Carrinho.Ler(HttpContext.Session);
        if (quantidade == 0) itens.Remove(id);
        else
        {
            var filme = await db.Filmes.FindAsync(id);
            if (filme == null) return NotFound();
            if (!filme.EmCartaz(DateTime.Today)) return BadRequest();
            itens[id] = quantidade;
        }
        Carrinho.Salvar(HttpContext.Session, itens);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Finalizar()
    {
        var itens = await carrinho.ConferirAsync(HttpContext.Session);
        if (itens.Count > 0)
        {
            TempData["Confirmacao"] = $"Simulação concluída. Total de {itens.Sum(i => i.Subtotal):C}. Nenhuma cobrança foi feita.";
            Carrinho.Salvar(HttpContext.Session, []);
        }
        return RedirectToAction(nameof(Index));
    }
}
