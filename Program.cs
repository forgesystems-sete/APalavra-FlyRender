using APalavra.Web.Data;
using APalavra.Web.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Razor Pages ──────────────────────────────────────────────────────────
builder.Services.AddRazorPages();

// ── Banco de dados (SQLite dev / MariaDB prod via DatabaseProvider) ───────
var provider  = builder.Configuration["DatabaseProvider"] ?? "SQLite";
var connStr   = builder.Configuration.GetConnectionString("Default")
                ?? "Data Source=apalavra.db";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (provider.Equals("MariaDB", StringComparison.OrdinalIgnoreCase))
    {
        // Pomelo — versão do servidor lida do connection string em prod
        var version = ServerVersion.AutoDetect(connStr);
        options.UseMySql(connStr, version);
    }
    else
    {
        options.UseSqlite(connStr);
    }
});

// ── Autenticação via cookie (substitui o middleware inline x-admin-key) ───
// Senha vem EXCLUSIVAMENTE da variável de ambiente Admin__Senha
// Jamais armazenada em appsettings.json
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath        = "/Admin/Login";
        options.LogoutPath       = "/Admin/Logout";
        options.AccessDeniedPath = "/Admin/Login";
        options.Cookie.HttpOnly  = true;
        options.Cookie.SameSite  = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.ExpireTimeSpan   = TimeSpan.FromHours(4);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// ── Data Protection (para cookie seguro em produção) ─────────────────────
builder.Services.AddDataProtection()
    .SetApplicationName("APalavra");

var app = builder.Build();

// ── Forwarded Headers (Nginx, Render, etc.) ──────────────────────────────
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// ── Tratamento de erros ───────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// ── Cabeçalhos de segurança ───────────────────────────────────────────────
// Sem rastreadores, sem CDN externo, sem scripts de terceiros
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"]  = "nosniff";
    headers["Referrer-Policy"]          = "no-referrer";
    headers["Permissions-Policy"]       = "camera=(), microphone=(), geolocation=()";
    headers["X-Frame-Options"]          = "SAMEORIGIN";
    await next();
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

// ── Porta configurável via ENV (Render / MonsterASP / Oracle Cloud) ───────
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Urls.Add($"http://0.0.0.0:{port}");

// ── Seed inicial ──────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // EnsureCreated cria o schema sem precisar de migrations — adequado para SQLite
    // Em produção com MariaDB, prefira: db.Database.Migrate()
    db.Database.EnsureCreated();

    if (!db.Categorias.Any())
    {
        db.Categorias.AddRange(
            new Categoria { Nome = "Conhecimento" },
            new Categoria { Nome = "Sabedoria"    }
        );
        db.SaveChanges();
    }
}

app.Run();
