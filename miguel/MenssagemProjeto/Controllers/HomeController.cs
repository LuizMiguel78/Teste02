using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MenssagemProjeto.Models;

namespace MenssagemProjeto.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult Vendas()
    {
        return View();
    }
    public IActionResult Cadastrar()
    {
        return View();
    }
    public IActionResult Registrar()
    {
        return View();
    }
    public IActionResult Oi()
    {
        return View();
    }
    public IActionResult Miguel()
    {
        return View();
    }
    public IActionResult Luiz()
    {
        return View();
    }
    public IActionResult Mob()
    {
        return View();
    }
    public IActionResult Vibes()
    {
        return View();
    }
    public IActionResult Alan()
    {
        return View();
    }
    public IActionResult Zoka()
    {
        return View();
    }
    public IActionResult Dez()
    {
        return View();
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
