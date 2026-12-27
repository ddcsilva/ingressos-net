using IngressosNet.Data;
using IngressosNet.Models;
using Microsoft.EntityFrameworkCore;

namespace IngressosNet.Controllers;

public class AtoresController(IngressosNetContext context) : PessoasController<Ator>(context)
{
    protected override IQueryable<Ator> Consulta =>
        Db.Atores.Include(a => a.AtoresFilmes).ThenInclude(af => af.Filme);

    protected override IEnumerable<Filme> Filmes(Ator pessoa) => pessoa.AtoresFilmes.Select(af => af.Filme);
}
