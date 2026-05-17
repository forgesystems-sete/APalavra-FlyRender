using Microsoft.EntityFrameworkCore;
using APalavra.Web.Models;

namespace APalavra.Web.Data;

/// <summary>
/// Contexto EF Core principal.
/// Suporta SQLite (dev) e MariaDB/MySQL (prod) via DatabaseProvider em appsettings.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Palavra>   Palavras   => Set<Palavra>();
    public DbSet<Categoria> Categorias => Set<Categoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ⚠️ Obrigatório para Pomelo/EF Core — sem isso as migrations falham
        base.OnModelCreating(modelBuilder);

        // Índice na FK para otimizar agrupamento por categoria
        modelBuilder.Entity<Palavra>()
            .HasIndex(p => p.CategoriaId);

        // Índice na data para ordenação cronológica eficiente
        modelBuilder.Entity<Palavra>()
            .HasIndex(p => p.DataCriacao);

        // Relação Categoria → Palavras com deleção restrita
        // (não apaga categoria que tenha palavras vinculadas)
        modelBuilder.Entity<Categoria>()
            .HasMany(c => c.Palavras)
            .WithOne(p => p.Categoria)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
