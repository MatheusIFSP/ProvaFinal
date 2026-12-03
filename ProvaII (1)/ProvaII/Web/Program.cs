using Microsoft.AspNetCore.Authentication.Cookies;
using ProvaII.Shared;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5001");
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<ApiClient>(c => c.BaseAddress = new Uri("http://localhost:5000"));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o => o.LoginPath = "/Account/Login");

var app = builder.Build();

app.UseRequestLocalization(o => o
    .SetDefaultCulture("pt-BR")
    .AddSupportedCultures("pt-BR")
    .AddSupportedUICultures("pt-BR"));
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Produtos}/{action=Index}/{id?}");
app.Run();

public class ApiClient(HttpClient http)
{
    public async Task<(Usuario? Usuario, bool ApiOnline)> Login(string nome, string senha)
    {
        try
        {
            var r = await http.PostAsJsonAsync("api/auth/login", new LoginRequest { Nome = nome, Senha = senha });
            var u = r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<Usuario>() : null;
            return (u, true);
        }
        catch (HttpRequestException)
        {
            return (null, false);
        }
    }

    public async Task<List<Produto>> Listar() =>
        await http.GetFromJsonAsync<List<Produto>>("api/produtos") ?? [];

    public async Task<Produto?> Obter(int id)
    {
        var r = await http.GetAsync($"api/produtos/{id}");
        return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<Produto>() : null;
    }

    public Task Criar(Produto p) => http.PostAsJsonAsync("api/produtos", p);

    public Task Atualizar(Produto p) => http.PutAsJsonAsync($"api/produtos/{p.Id}", p);

    public Task Excluir(int id) => http.DeleteAsync($"api/produtos/{id}");
}
