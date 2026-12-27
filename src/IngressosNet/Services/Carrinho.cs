using System.Text.Json;
using IngressosNet.Data;
using IngressosNet.Models;
using Microsoft.EntityFrameworkCore;

namespace IngressosNet.Services;

public record Item(Filme Filme, int Quantidade)
{
    public decimal Subtotal => Filme.Preco * Quantidade;
}

public class Carrinho(IngressosNetContext db)
{
    public const int Limite = 10;
    private const string Chave = "ingressos";

    public static Dictionary<int, int> Ler(ISession sessao) =>
        JsonSerializer.Deserialize<Dictionary<int, int>>(sessao.GetString(Chave) ?? "{}")!;

    public static void Salvar(ISession sessao, Dictionary<int, int> itens) =>
        sessao.SetString(Chave, JsonSerializer.Serialize(itens));

    public async Task<List<Item>> ConferirAsync(ISession sessao)
    {
        var itens = Ler(sessao);
        if (itens.Count == 0) return [];
        var ids = itens.Keys.ToArray();
        var filmes = await db.Filmes.AsNoTracking().Include(f => f.Cinema)
            .Where(f => ids.Contains(f.Id)).ToListAsync();
        var atuais = filmes.Where(f => f.EmCartaz(DateTime.Today)).Select(f => new Item(f, itens[f.Id])).ToList();
        if (atuais.Count != itens.Count)
            Salvar(sessao, atuais.ToDictionary(i => i.Filme.Id, i => i.Quantidade));
        return atuais;
    }
}
