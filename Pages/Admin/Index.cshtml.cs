using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using APalavra.Web.Data;
using APalavra.Web.Models;

namespace APalavra.Web.Pages.Admin;

/// <summary>
/// Painel de administração: cadastro de palavras/reflexões.
/// Protegido pelo atributo [Authorize] — requer login via cookie.
/// </summary>
[Authorize]
public class AdminModel : PageModel
{
    private readonly AppDbContext _context;

    public AdminModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string Titulo { get; set; } = string.Empty;

    [BindProperty]
    public string Conteudo { get; set; } = string.Empty;

    [BindProperty]
    public int CategoriaId { get; set; }

    /// <summary>Categorias ordenadas por nome para exibição no formulário.</summary>
    public List<Categoria> Categorias { get; set; } = new();

    public async Task OnGetAsync()
    {
        Categorias = await CarregarCategoriasAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Validação delegada ao modelo — AdminModel não repete regras
        var palavra = new APalavra.Web.Models.Palavra
        {
            Titulo      = Titulo,
            Conteudo    = Conteudo,
            CategoriaId = CategoriaId,
            DataCriacao = DateTime.UtcNow
        };

        // Valida via DataAnnotations do modelo Palavra
        var validacao = new System.ComponentModel.DataAnnotations.ValidationContext(palavra);
        var erros     = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        bool valido   = System.ComponentModel.DataAnnotations.Validator
            .TryValidateObject(palavra, validacao, erros, true);

        if (!valido)
        {
            foreach (var e in erros)
                ModelState.AddModelError(string.Empty, e.ErrorMessage ?? "Erro de validação.");

            Categorias = await CarregarCategoriasAsync();
            return Page();
        }

        _context.Palavras.Add(palavra);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Palavra salva com sucesso!";
        return RedirectToPage("/Palavra/Index");
    }

    /// <summary>Extrai a consulta de categorias para evitar repetição (DRY).</summary>
    private async Task<List<Categoria>> CarregarCategoriasAsync()
        => await _context.Categorias
            .OrderBy(c => c.Nome)
            .ToListAsync();
}
