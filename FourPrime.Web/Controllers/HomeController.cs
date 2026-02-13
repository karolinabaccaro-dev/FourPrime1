using Microsoft.AspNetCore.Mvc;
using FourPrime.Web.Models;
using FourPrime.Web.Services;

namespace FourPrime.Web.Controllers;

public class HomeController : Controller
{
    private readonly IApiClient _apiClient;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IApiClient apiClient, ILogger<HomeController> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var model = new CatalogViewModel
            {
                Marcas = await _apiClient.GetMarcasAsync(),
                Categorias = await _apiClient.GetCategoriasAsync(),
                Carros = await _apiClient.GetCarrosAsync(new CatalogFilterModel
                {
                    SortBy = "Ano",
                    Desc = true
                })
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao carregar página inicial");
            return View(new CatalogViewModel());
        }
    }

    [HttpPost]
    public async Task<IActionResult> Index(CatalogFilterModel filter)
    {
        try
        {
            var model = new CatalogViewModel
            {
                Carros = await _apiClient.GetCarrosAsync(filter),
                Marcas = await _apiClient.GetMarcasAsync(),
                Categorias = await _apiClient.GetCategoriasAsync(),
                Filter = filter
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao filtrar carros");
            return View(new CatalogViewModel { Filter = filter });
        }
    }

    public IActionResult About()
    {
        return View();
    }

    // ✅ ADICIONE ESTE MÉTODO PARA A PÁGINA DE CONTATO
    public IActionResult Contact()
    {
        return View();
    }

    // ✅ REMOVIDO: [Authorize] - Agora usamos Session
    public async Task<IActionResult> Catalog()
    {
        // ✅ VERIFICAÇÃO MANUAL COM SESSION
        if (HttpContext.Session.GetString("UsuarioLogado") != "true")
        {
            return RedirectToAction("Login", "Auth", new { returnUrl = "/Home/Catalog" });
        }

        try
        {
            var model = new CatalogViewModel
            {
                Carros = await _apiClient.GetCarrosAsync(new CatalogFilterModel()),
                Marcas = await _apiClient.GetMarcasAsync(),
                Categorias = await _apiClient.GetCategoriasAsync()
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao carregar catálogo");
            return View(new CatalogViewModel());
        }
    }

    // ✅ REMOVIDO: [Authorize(Roles = "Admin,Manager")] - Agora usamos Session
    public IActionResult Admin()
    {
        // ✅ VERIFICAÇÃO MANUAL COM SESSION
        if (HttpContext.Session.GetString("UsuarioLogado") != "true")
        {
            return RedirectToAction("Login", "Auth", new { returnUrl = "/Home/Admin" });
        }

        // Verificar role
        var userRole = HttpContext.Session.GetString("UsuarioRole");
        if (userRole != "Admin" && userRole != "Manager")
        {
            return RedirectToAction("AccessDenied", "Auth");
        }

        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }

    // ============================================================
    // GET: Home/Search - Página de resultados de busca
    // ============================================================

    public async Task<IActionResult> Resultados(CatalogFilterModel filter)
    {
        try
        {
            var model = new CatalogViewModel
            {
                Carros = await _apiClient.GetCarrosAsync(filter),
                Marcas = await _apiClient.GetMarcasAsync(),
                Categorias = await _apiClient.GetCategoriasAsync(),
                Filter = filter
            };

            return View("Resultados", model); // ✅ CORRETO
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar carros");
            return View("Resultados", new CatalogViewModel { Filter = filter }); // ✅ CORREÇÃO AQUI
        }
    }

    // ✅ ADICIONE ESTE MÉTODO PARA A FERRARI F8 SPIDER
    public IActionResult FerrariSpider()
    {
        return View("~/Views/Home/Carros/FerrariSpider.cshtml");
    }

    // ✅ ADICIONE ESTE MÉTODO PARA A FERRARI F8 SPIDER
    public IActionResult LAMBORGHINIR()
    {
        return View("~/Views/Home/Carros/LAMBORGHINIR.cshtml");
    }

    // ✅ ADICIONE ESTE MÉTODO PARA A FERRARI F8 SPIDER
    public IActionResult Porsche911V()
    {
        return View("~/Views/Home/Carros/Porsche911V.cshtml");
    }

    // ✅ ADICIONE ESTE MÉTODO PARA A FERRARI F8 SPIDER
    public IActionResult Mustang()
    {
        return View("~/Views/Home/Carros/Mustang.cshtml");
    }

    // ✅ ADICIONE ESTE MÉTODO PARA A FERRARI F8 SPIDER
    public IActionResult MercedezC300()
    {
        return View("~/Views/Home/Carros/MercedezC300.cshtml");
    }

    // ✅ ADICIONE ESTE MÉTODO PARA A FERRARI F8 SPIDER
    public IActionResult BmwM2()
    {
        return View("~/Views/Home/Carros/BmwM2.cshtml");

    }

    // ✅ ADICIONE ESTE MÉTODO PARA A FERRARI F8 SPIDER
    public IActionResult PorscheC()
    {
        return View("~/Views/Home/Carros/PorscheC.cshtml");

    }

    // ✅ ADICIONE ESTE MÉTODO PARA A FERRARI F8 SPIDER
    public IActionResult FerrariPuroS()
    {
        return View("~/Views/Home/Carros/FerrariPuroS.cshtml");

    }

    // ✅ ADICIONE ESTE MÉTODO PARA A FERRARI F8 SPIDER
    public IActionResult Lambourus()
    {
        return View("~/Views/Home/Carros/Lambourus.cshtml");

    }

    // ✅ ADICIONE ESTE MÉTODO PARA A FERRARI F8 SPIDER
    public IActionResult Porsche911A()
    {
        return View("~/Views/Home/Carros/Porsche911A.cshtml");

    }
    public async Task<IActionResult> Detalhes(int id)
    {
        try
        {
            var carro = await _apiClient.GetCarroByIdAsync(id); if (carro == null) return NotFound(); // 🔥 Converte CarroDto → CarroDetalhesDto usando herança
                 var detalhes = new CarroDetalhesDto { Id = carro.Id, Modelo = carro.Modelo, Ano = carro.Ano, Cor = carro.Cor, Preco = carro.Preco, Quilometragem = carro.Quilometragem, Combustivel = carro.Combustivel, ImagemUrl = carro.ImagemUrl, Descricao = carro.Descricao, Marca = carro.Marca, Categoria = carro.Categoria }; return View(detalhes); } catch (Exception ex) { _logger.LogError(ex, "Erro ao obter detalhes do carro id={CarroId}", id); return StatusCode(500); } }

        }
