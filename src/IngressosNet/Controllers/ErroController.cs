using Microsoft.AspNetCore.Mvc;

namespace IngressosNet.Controllers;

public class ErroController : Controller
{
    [Route("/Erro/{status:int?}")]
    [IgnoreAntiforgeryToken]
    public IActionResult Index(int status = 500)
    {
        Response.StatusCode = status is >= 400 and <= 599 ? status : 500;
        return View("Error", Response.StatusCode);
    }
}
