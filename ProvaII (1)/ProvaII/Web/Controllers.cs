using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProvaII.Shared;

namespace ProvaII.Web.Controllers;

public class AccountController(ApiClient api) : Controller
{
    [HttpGet]
    public IActionResult Login() => View(new LoginRequest());

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequest model)
    {
        var (u, online) = await api.Login(model.Nome, model.Senha);
        if (u == null)
        {
            ViewData["Erro"] = online
                ? "Usuário ou senha inválidos, ou usuário inativo."
                : "API indisponível. Inicie o projeto Api antes de entrar.";
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new(ClaimTypes.Name, u.Nome)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Produtos");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}

[Authorize]
public class ProdutosController(ApiClient api) : Controller
{
    int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await api.Listar());
        }
        catch (HttpRequestException)
        {
            ViewData["Erro"] = "API indisponível. Inicie o projeto Api.";
            return View(new List<Produto>());
        }
    }

    public IActionResult Create() => View("Form", new Produto());

    [HttpPost]
    public async Task<IActionResult> Create(Produto produto)
    {
        if (!ModelState.IsValid) return View("Form", produto);
        produto.IdUsuarioCadastro = UsuarioId;
        produto.IdUsuarioUpdate = UsuarioId;
        await api.Criar(produto);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await api.Obter(id);
        return p == null ? NotFound() : View("Form", p);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Produto produto)
    {
        if (!ModelState.IsValid) return View("Form", produto);
        produto.IdUsuarioUpdate = UsuarioId;
        await api.Atualizar(produto);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var p = await api.Obter(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await api.Excluir(id);
        return RedirectToAction(nameof(Index));
    }
}
