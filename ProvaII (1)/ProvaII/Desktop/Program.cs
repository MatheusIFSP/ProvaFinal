using System.Net.Http.Json;
using ProvaII.Shared;

namespace ProvaII.Desktop;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

public class MainForm : Form
{
    readonly HttpClient http = new() { BaseAddress = new Uri("http://localhost:5000/") };
    readonly DataGridView grid = new()
    {
        Left = 10,
        Top = 10,
        Width = 460,
        Height = 220,
        ReadOnly = true,
        AllowUserToAddRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    readonly TextBox txtNome = new() { Left = 80, Top = 245, Width = 200 };
    readonly TextBox txtSenha = new() { Left = 80, Top = 275, Width = 200, UseSystemPasswordChar = true };
    readonly CheckBox chkAtivo = new() { Left = 80, Top = 305, Text = "Ativo", Checked = true };
    readonly Button btnNovo = new() { Left = 10, Top = 340, Width = 90, Text = "Novo" };
    readonly Button btnSalvar = new() { Left = 110, Top = 340, Width = 90, Text = "Salvar" };
    readonly Button btnExcluir = new() { Left = 210, Top = 340, Width = 90, Text = "Excluir" };
    int? idSelecionado;

    public MainForm()
    {
        Text = "Gestão de Usuários";
        ClientSize = new Size(480, 385);
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(grid);
        Controls.Add(new Label { Left = 10, Top = 248, Width = 60, Text = "Nome" });
        Controls.Add(txtNome);
        Controls.Add(new Label { Left = 10, Top = 278, Width = 60, Text = "Senha" });
        Controls.Add(txtSenha);
        Controls.Add(chkAtivo);
        Controls.Add(btnNovo);
        Controls.Add(btnSalvar);
        Controls.Add(btnExcluir);

        grid.SelectionChanged += (_, _) => Selecionar();
        btnNovo.Click += (_, _) => Limpar();
        btnSalvar.Click += async (_, _) => await Salvar();
        btnExcluir.Click += async (_, _) => await Excluir();
        Load += async (_, _) => await Carregar();
    }

    async Task Carregar()
    {
        try
        {
            var usuarios = await http.GetFromJsonAsync<List<Usuario>>("api/usuarios") ?? [];
            grid.DataSource = usuarios.Select(u => new { u.Id, u.Nome, u.Status }).ToList();
            Limpar();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    void Selecionar()
    {
        if (grid.SelectedRows.Count == 0) return;
        var row = grid.SelectedRows[0];
        idSelecionado = (int)row.Cells["Id"].Value;
        txtNome.Text = (string)row.Cells["Nome"].Value;
        chkAtivo.Checked = (bool)row.Cells["Status"].Value;
        txtSenha.Clear();
    }

    void Limpar()
    {
        idSelecionado = null;
        txtNome.Clear();
        txtSenha.Clear();
        chkAtivo.Checked = true;
        grid.ClearSelection();
    }

    async Task Salvar()
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text) || (idSelecionado == null && string.IsNullOrEmpty(txtSenha.Text)))
        {
            MessageBox.Show("Preencha nome e senha.");
            return;
        }

        var usuario = new Usuario
        {
            Id = idSelecionado ?? 0,
            Nome = txtNome.Text.Trim(),
            Senha = txtSenha.Text,
            Status = chkAtivo.Checked
        };

        try
        {
            var r = idSelecionado == null
                ? await http.PostAsJsonAsync("api/usuarios", usuario)
                : await http.PutAsJsonAsync($"api/usuarios/{usuario.Id}", usuario);
            r.EnsureSuccessStatusCode();
            await Carregar();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    async Task Excluir()
    {
        if (idSelecionado == null) return;
        if (MessageBox.Show("Excluir o usuário selecionado?", "Confirmação", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

        try
        {
            var r = await http.DeleteAsync($"api/usuarios/{idSelecionado}");
            r.EnsureSuccessStatusCode();
            await Carregar();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
