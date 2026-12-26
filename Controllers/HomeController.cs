using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;
using MovieDataBase.Models;
using MovieDataBase.Services;

namespace MovieDataBase.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    [Route("Home/Error")]
    public IActionResult Error()
    {
        var exception = HttpContext.Features.Get<IExceptionHandlerPathFeature>()?.Error;
        var message = exception switch
        {
            TmdbConfigurationException => "A chave da API TMDB não está configurada. Define Tmdb:ApiKey ou Tmdb:BearerToken no appsettings.json.",
            TmdbApiException tmdbException => tmdbException.Message,
            _ => "Não foi possível concluir o pedido. Tenta novamente dentro de momentos."
        };

        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View(new ErrorViewModel
        {
            RequestId = HttpContext.TraceIdentifier,
            Message = message
        });
    }
}
