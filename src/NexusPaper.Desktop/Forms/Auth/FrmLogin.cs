using System.Drawing;
using System.Windows.Forms;
using NexusPaper.Application.Services;
using NexusPaper.Desktop.Theme;

namespace NexusPaper.Desktop.Forms.Auth;

internal sealed class FrmLogin : Form
{
    private readonly AuthService _auth;
    private readonly TextBox _email = new();
    private readonly TextBox _senha = new();
    private readonly CheckBox _mostrar = new();
    private readonly Button _entrar = new();
    private readonly Label _mensagem = new();
    private bool _ocupado;
    internal bool Autenticado { get; private set; }

    internal FrmLogin(AuthService auth)
    {
        _auth = auth;
        Text = "Nexus Paper | Login";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 600);
        MinimumSize = new Size(800, 530);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 10F);
        BackColor = NexusColors.Background;
        ForeColor = NexusColors.Text;
        MaximizeBox = false;
        MontarLayout();
        AcceptButton = _entrar;
        Shown += (_, _) => _email.Focus();
        FormClosing += (_, e) => { if (_ocupado) e.Cancel = true; };
        _entrar.Click += EntrarAsync;
        _mostrar.CheckedChanged += (_, _) => _senha.UseSystemPasswordChar = !_mostrar.Checked;
    }

    private static Label Rotulo(string texto, float tamanho = 10, bool negrito = false, Color? cor = null) => new()
    {
        Text = texto, Font = new Font("Segoe UI", tamanho, negrito ? FontStyle.Bold : FontStyle.Regular),
        ForeColor = cor ?? NexusColors.Text, AutoSize = true,
        Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 0, 5)
    };

    private static void EstilizarCampo(TextBox campo)
    {
        campo.Dock = DockStyle.Fill;
        campo.Margin = new Padding(0, 0, 0, 9);
        campo.Font = new Font("Segoe UI", 12F);
        campo.BackColor = NexusColors.Surface;
        campo.ForeColor = NexusColors.Text;
        campo.BorderStyle = BorderStyle.FixedSingle;
    }

    private void MontarLayout()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        var marca = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = NexusColors.Sidebar,
            ColumnCount = 1, RowCount = 6, Padding = new Padding(30), Margin = Padding.Empty };
        marca.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        marca.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        marca.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        marca.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        marca.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        marca.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        marca.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        marca.Controls.Add(Rotulo("NEXUS PAPER", 24, true, NexusColors.Accent), 0, 0);
        marca.Controls.Add(Rotulo("ENTERPRISE MANAGEMENT SYSTEM", 9, false, NexusColors.Muted), 0, 1);
        var chamada = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false,
            AutoSize = true, Dock = DockStyle.Fill, Margin = Padding.Empty };
        chamada.Controls.Add(Rotulo("Gestão inteligente.", 19, true));
        chamada.Controls.Add(Rotulo("Sua papelaria em um só lugar.", 11, false, NexusColors.Muted));
        marca.Controls.Add(chamada, 0, 3);
        marca.Controls.Add(Rotulo("Nexus Paper  |  Projeto acadêmico", 9, false, NexusColors.Muted), 0, 5);
        layout.Controls.Add(marca, 0, 0);

        var area = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
            Padding = new Padding(38, 16, 38, 16), Margin = Padding.Empty, AutoScroll = true };
        area.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        area.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        area.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        area.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        var campos = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top, ColumnCount = 1, RowCount = 10, Margin = Padding.Empty };
        campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 10; i++) campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var titulo = Rotulo("Bem-vindo", 25, true);
        var subtitulo = Rotulo("Acesse sua conta para continuar.", 11, false, NexusColors.Muted);
        subtitulo.Margin = new Padding(0, 0, 0, 27);
        campos.Controls.Add(titulo, 0, 0);
        campos.Controls.Add(subtitulo, 0, 1);
        campos.Controls.Add(Rotulo("E-mail"), 0, 2);
        EstilizarCampo(_email);
        _email.PlaceholderText = "usuario@exemplo.com";
        _email.AccessibleName = "E-mail";
        campos.Controls.Add(_email, 0, 3);
        campos.Controls.Add(Rotulo("Senha"), 0, 4);
        EstilizarCampo(_senha);
        _senha.UseSystemPasswordChar = true;
        _senha.AccessibleName = "Senha";
        campos.Controls.Add(_senha, 0, 5);
        _mostrar.Text = "Mostrar senha";
        _mostrar.AutoSize = true;
        _mostrar.ForeColor = NexusColors.Muted;
        _mostrar.Margin = new Padding(0, 0, 0, 15);
        campos.Controls.Add(_mostrar, 0, 6);
        _entrar.Text = "ENTRAR";
        _entrar.Height = 44;
        _entrar.Dock = DockStyle.Top;
        _entrar.BackColor = NexusColors.Primary;
        _entrar.ForeColor = Color.White;
        _entrar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        _entrar.FlatStyle = FlatStyle.Flat;
        _entrar.FlatAppearance.BorderSize = 0;
        _entrar.UseVisualStyleBackColor = false;
        _entrar.Margin = new Padding(0, 0, 0, 10);
        campos.Controls.Add(_entrar, 0, 7);
        _mensagem.ForeColor = NexusColors.Error;
        _mensagem.AutoSize = true;
        _mensagem.Dock = DockStyle.Top;
        _mensagem.Margin = Padding.Empty;
        _mensagem.MinimumSize = new Size(0, 42);
        campos.Controls.Add(_mensagem, 0, 8);
        campos.Controls.Add(Rotulo("Acesso restrito a usuários autorizados.", 9, false, NexusColors.Muted), 0, 9);
        campos.SizeChanged += (_, _) => _mensagem.MaximumSize = new Size(Math.Max(100, campos.ClientSize.Width), 0);
        area.Controls.Add(campos, 0, 1);
        layout.Controls.Add(area, 1, 0);
    }

    private async void EntrarAsync(object? sender, EventArgs e)
    {
        if (_ocupado) return;
        _ocupado = true;
        _entrar.Enabled = _email.Enabled = _senha.Enabled = _mostrar.Enabled = false;
        _entrar.Text = "VALIDANDO...";
        _mensagem.Text = string.Empty;
        try
        {
            var usuario = await _auth.AutenticarAsync(_email.Text, _senha.Text);
            if (usuario is null)
                _mensagem.Text = "E-mail ou senha inválidos, ou acesso indisponível.";
            else Autenticado = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceWarning("Falha de autenticação: {0}", ex.GetType().Name);
            _mensagem.Text = "Não foi possível concluir o acesso. Confira a conexão e tente novamente.";
        }
        finally
        {
            _senha.Clear();
            _mostrar.Checked = false;
            _ocupado = false;
            _entrar.Enabled = _email.Enabled = _senha.Enabled = _mostrar.Enabled = true;
            _entrar.Text = "ENTRAR";
        }
        if (Autenticado) Close();
        else _senha.Focus();
    }
}
