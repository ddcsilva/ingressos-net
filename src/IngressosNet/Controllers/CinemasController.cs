using IngressosNet.Data;
using IngressosNet.Models;
using Microsoft.EntityFrameworkCore;

namespace IngressosNet.Controllers;

public class CinemasController(IngressosNetContext context) : CadastroController<Cinema>(context)
{
    protected override IQueryable<Cinema> Consulta => Db.Cinemas.Include(c => c.Filmes);

    protected override Ficha Ler(Cinema item) => new()
    {
        Id = item.Id, Nome = item.Nome, Descricao = item.Descricao, Filmes = item.Filmes
    };

    protected override void Aplicar(Cinema item, Ficha dados)
    {
        item.Nome = dados.Nome.Trim();
        item.Descricao = dados.Descricao.Trim();
    }
}
