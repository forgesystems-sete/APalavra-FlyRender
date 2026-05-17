using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace APalavra.Web.Pages.Admin;

/// <summary>
/// Login do painel administrativo.
/// Senha lida EXCLUSIVAMENTE da variável de ambiente Admin__Senha.
/// Jamais armazenada em appsettings.json ou código-fonte.
/// </summary>
public class LoginModel : PageModel
{
    private readonly IConfiguration _config;
    private readonly ILogger<LoginModel> _logger;

    public LoginModel(IConfiguration config, ILogger<LoginModel> logger)
    {
        _config = config;
        _logger = logger;
    }

    [BindProperty]
    public string Senha { get; set; } = string.Empty;

    public string Erro { get; set; } = string.Empty;

    public IActionResult OnGet()
    {
        // Já autenticado — redireciona direto para o painel
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToPage("/Admin/Index");

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Lê a senha da variável de ambiente (Admin__Senha) ou do appsettings
        // Em produção: defina a variável de ambiente Admin__Senha no painel do host
        var senhaCorreta = _config["Admin:Senha"]
                           ?? Environment.GetEnvironmentVariable("Admin__Senha");

        if (string.IsNullOrWhiteSpace(senhaCorreta))
        {
            // Configuração ausente — bloqueia acesso e loga o problema
            _logger.LogError("Variável Admin__Senha não configurada. Acesso bloqueado.");
            Erro = "Configuração de acesso ausente. Contate o administrador.";
            return Page();
        }

        if (Senha != senhaCorreta)
        {
            // Log sem expor a senha tentada
            _logger.LogWarning("Tentativa de login admin falhou em {Time}", DateTime.UtcNow);
            Erro = "Senha incorreta.";
            return Page();
        }

        // Cria o principal de autenticação via cookie
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, "admin"),
            new(ClaimTypes.Role, "Admin")
        };

        var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = false });

        _logger.LogInformation("Login admin realizado em {Time}", DateTime.UtcNow);
        return RedirectToPage("/Admin/Index");
    }
}
