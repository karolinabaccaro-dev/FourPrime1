using Microsoft.AspNetCore.Mvc;
using FourPrime.Web.Models;

namespace FourPrime.Web.Controllers;

public class AuthController : Controller
{
    private readonly ILogger<AuthController> _logger;

    public AuthController(ILogger<AuthController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        // Se já está logado, redireciona
        if (HttpContext.Session.GetString("UsuarioLogado") == "true")
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (ModelState.IsValid)
        {
            // ✅ AUTENTICAÇÃO SIMPLES - Verificar email/senha fixos
            if (IsValidUser(model.Email, model.Password))
            {
                // Salvar dados na session
                HttpContext.Session.SetString("UsuarioLogado", "true");
                HttpContext.Session.SetString("UsuarioEmail", model.Email);
                HttpContext.Session.SetString("UsuarioRole", GetUserRole(model.Email));

                _logger.LogInformation("Usuário {Email} logou com sucesso.", model.Email);

                // ✅ REDIRECIONAR PARA ADMIN SE FOR ADMIN
                if (IsAdminUser(model.Email))
                {
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Email ou senha inválidos.");
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        _logger.LogInformation("Usuário deslogou.");
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    // ✅ MÉTODOS AUXILIARES
    private bool IsValidUser(string email, string password)
    {
        // Usuários fixos - pode mudar depois para buscar do banco
        var users = new Dictionary<string, string>
        {
            { "admin@fourprime.com", "Admin@123" },
            { "gerente@fourprime.com", "Gerente@123" },
            { "usuario@fourprime.com", "Usuario@123" }
        };

        return users.ContainsKey(email) && users[email] == password;
    }

    private string GetUserRole(string email)
    {
        return email switch
        {
            "admin@fourprime.com" => "Admin",
            "gerente@fourprime.com" => "Manager",
            "usuario@fourprime.com" => "User",
            _ => "User"
        };
    }

    private bool IsAdminUser(string email)
    {
        return GetUserRole(email) == "Admin";
    }
}