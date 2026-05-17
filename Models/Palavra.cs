using System.ComponentModel.DataAnnotations;

namespace APalavra.Web.Models;

/// <summary>
/// Representa uma palavra/reflexão espiritual publicada no site.
/// </summary>
public class Palavra
{
    public int Id { get; set; }

    /// <summary>Título da palavra (exibido no card).</summary>
    [Required(ErrorMessage = "O título é obrigatório.")]
    [MaxLength(200, ErrorMessage = "O título pode ter no máximo 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>
    /// Conteúdo/texto da reflexão.
    /// Limite de 5.000 caracteres — suficiente para reflexões profundas sem sobrecarga.
    /// </summary>
    [Required(ErrorMessage = "O conteúdo é obrigatório.")]
    [MaxLength(5000, ErrorMessage = "O conteúdo pode ter no máximo 5.000 caracteres.")]
    public string Conteudo { get; set; } = string.Empty;

    /// <summary>Data de criação armazenada em UTC para consistência em produção.</summary>
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public int CategoriaId { get; set; }

    /// <summary>Navegação virtual para compatibilidade com EF Core / Pomelo.</summary>
    public virtual Categoria? Categoria { get; set; }
}
