namespace ProvaII.Shared;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Senha { get; set; } = "";
    public bool Status { get; set; } = true;
}

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public float Preco { get; set; }
    public bool Status { get; set; } = true;
    public int IdUsuarioCadastro { get; set; }
    public int IdUsuarioUpdate { get; set; }
}

public class LoginRequest
{
    public string Nome { get; set; } = "";
    public string Senha { get; set; } = "";
}
