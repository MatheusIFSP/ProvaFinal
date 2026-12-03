using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ProvaII.Shared;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5000");
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=prova.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Usuarios.Any())
    {
        db.Usuarios.Add(new Usuario { Nome = "admin", Senha = Hash.Sha256("admin"), Status = true });
        db.SaveChanges();
    }
}

app.MapControllers();
app.Run();

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Produto> Produtos => Set<Produto>();
}

public static class Hash
{
    public static string Sha256(string texto) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(texto)));
}
