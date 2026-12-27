using IngressosNet.Data;
using IngressosNet.Models;
using Microsoft.EntityFrameworkCore;

namespace IngressosNet.Controllers;

public class ProdutoresController(IngressosNetContext context) : PessoasController<Produtor>(context)
{
    protected override IQueryable<Produtor> Consulta => Db.Produtores.Include(p => p.Filmes);
    protected override IEnumerable<Filme> Filmes(Produtor pessoa) => pessoa.Filmes;
}
