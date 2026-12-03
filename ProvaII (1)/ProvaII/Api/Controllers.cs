using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProvaII.Shared;

namespace ProvaII.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<Usuario>> Login(LoginRequest request)
    {
        var senha = Hash.Sha256(request.Senha);
        var u = await db.Usuarios.FirstOrDefaultAsync(x => x.Nome == request.Nome && x.Senha == senha && x.Status);
        if (u == null) return Unauthorized();
        return new Usuario { Id = u.Id, Nome = u.Nome, Status = u.Status };
    }
}

[ApiController]
[Route("api/[controller]")]
public class UsuariosController(AppDbContext db) : ControllerBase
{
    static Usuario SemSenha(Usuario u) => new() { Id = u.Id, Nome = u.Nome, Status = u.Status };

    [HttpGet]
    public async Task<IEnumerable<Usuario>> Get() =>
        await db.Usuarios.Select(u => new Usuario { Id = u.Id, Nome = u.Nome, Status = u.Status }).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Usuario>> Get(int id)
    {
        var u = await db.Usuarios.FindAsync(id);
        return u == null ? NotFound() : SemSenha(u);
    }

    [HttpPost]
    public async Task<ActionResult<Usuario>> Post(Usuario usuario)
    {
        usuario.Id = 0;
        usuario.Senha = Hash.Sha256(usuario.Senha);
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = usuario.Id }, SemSenha(usuario));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Usuario usuario)
    {
        var u = await db.Usuarios.FindAsync(id);
        if (u == null) return NotFound();
        u.Nome = usuario.Nome;
        u.Status = usuario.Status;
        if (!string.IsNullOrEmpty(usuario.Senha)) u.Senha = Hash.Sha256(usuario.Senha);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var u = await db.Usuarios.FindAsync(id);
        if (u == null) return NotFound();
        db.Usuarios.Remove(u);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

[ApiController]
[Route("api/[controller]")]
public class ProdutosController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<Produto>> Get() => await db.Produtos.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Produto>> Get(int id)
    {
        var p = await db.Produtos.FindAsync(id);
        return p == null ? NotFound() : p;
    }

    [HttpPost]
    public async Task<ActionResult<Produto>> Post(Produto produto)
    {
        produto.Id = 0;
        produto.IdUsuarioUpdate = produto.IdUsuarioCadastro;
        db.Produtos.Add(produto);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = produto.Id }, produto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Produto produto)
    {
        var p = await db.Produtos.FindAsync(id);
        if (p == null) return NotFound();
        p.Nome = produto.Nome;
        p.Preco = produto.Preco;
        p.Status = produto.Status;
        p.IdUsuarioUpdate = produto.IdUsuarioUpdate;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await db.Produtos.FindAsync(id);
        if (p == null) return NotFound();
        db.Produtos.Remove(p);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
