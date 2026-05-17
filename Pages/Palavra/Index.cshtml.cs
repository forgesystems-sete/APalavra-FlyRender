using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using APalavra.Web.Models;
using APalavra.Web.Data;

namespace APalavra.Web.Pages.Palavra;

/// <summary>
/// Page model da listagem pública de palavras, agrupadas por categoria.
/// Consulta extraída para método privado (SRP / DRY).
/// </summary>
public class PalavraIndexModel : PageModel
{
    private readonly AppDbContext _context;

    public PalavraIndexModel(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Palavras agrupadas pelo nome da categoria para exibição.</summary>
    public ILookup<string, Models.Palavra> Agrupado { get; set; }
        = Enumerable.Empty<Models.Palavra>().ToLookup(_ => string.Empty);

    public async Task OnGetAsync()
    {
        Agrupado = await CarregarAgrupadoAsync();
    }

    /// <summary>
    /// Extrai a consulta para um método privado — evita repetição e facilita testes.
    /// </summary>
    private async Task<ILookup<string, Models.Palavra>> CarregarAgrupadoAsync()
    {
        var palavras = await _context.Palavras
            .Include(p => p.Categoria)
            .OrderBy(p => p.CategoriaId)
            .ThenByDescending(p => p.DataCriacao)
            .ToListAsync();

        // Categoria nula tratada explicitamente — evita NullReferenceException
        return palavras.ToLookup(p => p.Categoria?.Nome ?? "Sem Categoria");
    }
}
