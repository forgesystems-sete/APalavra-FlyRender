using System.ComponentModel.DataAnnotations;

namespace APalavra.Web.Models;

/// <summary>
/// Categoria que agrupa palavras (ex: Conhecimento, Sabedoria).
/// </summary>
public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// ICollection virtual para compatibilidade com lazy loading do EF Core.
    /// </summary>
    public virtual ICollection<Palavra> Palavras { get; set; } = new List<Palavra>();
}
