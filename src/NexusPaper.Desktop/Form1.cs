using System.Drawing;
using System.Windows.Forms;

namespace NexusPaper.Desktop;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();

        ConfigurarTelaInicial();
    }

    private void ConfigurarTelaInicial()
    {
        Text = "Nexus Paper";
        StartPosition = FormStartPosition.CenterScreen;

        ClientSize = new Size(1000, 600);
        MinimumSize = new Size(800, 500);

        BackColor = Color.FromArgb(11, 18, 32);
        ForeColor = Color.White;

        var painel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = BackColor
        };

        painel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100)
        );

        painel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 45)
        );

        painel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 70)
        );

        painel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 40)
        );

        painel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 55)
        );

        var titulo = new Label
        {
            Text = "NEXUS PAPER",
            Font = new Font(
                "Segoe UI", 32, FontStyle.Bold
            ),
            ForeColor = Color.FromArgb(34, 211, 238),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var subtitulo = new Label
        {
            Text = "Enterprise Management System",
            Font = new Font("Segoe UI", 12),
            ForeColor = Color.FromArgb(148, 163, 184),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        painel.Controls.Add(titulo, 0, 1);
        painel.Controls.Add(subtitulo, 0, 2);

        Controls.Add(painel);
    }
}