using GerenciamentoVeiculos.Core.Services;

namespace GerenciamentoVeiculos.UI.Forms;

public partial class FrmPrincipal : Form
{
    private readonly MarcaService _marcaService;
    private readonly VeiculoService _veiculoService;

    public FrmPrincipal(MarcaService marcaService, VeiculoService veiculoService)
    {
        _marcaService = marcaService;
        _veiculoService = veiculoService;

        InitializeComponent();
        ConfigurarInterface();
    }

    private void ConfigurarInterface()
    {
        Text = "Gerenciamento de Veículos";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        ClientSize = new Size(460, 260);
        Font = new Font("Segoe UI", 10F);

        var lblTitulo = new Label
        {
            Text = "Sistema de Gerenciamento de Veículos",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 70
        };

        var btnMarcas = new Button
        {
            Text = "Cadastro de Marcas",
            Size = new Size(260, 48),
            Location = new Point(100, 95),
            Cursor = Cursors.Hand
        };
        btnMarcas.Click += (_, _) =>
        {
            using var frm = new FrmMarcas(_marcaService);
            frm.ShowDialog(this);
        };

        var btnVeiculos = new Button
        {
            Text = "Cadastro de Veículos",
            Size = new Size(260, 48),
            Location = new Point(100, 160),
            Cursor = Cursors.Hand
        };
        btnVeiculos.Click += (_, _) =>
        {
            using var frm = new FrmVeiculos(_veiculoService, _marcaService);
            frm.ShowDialog(this);
        };

        Controls.Add(lblTitulo);
        Controls.Add(btnMarcas);
        Controls.Add(btnVeiculos);
    }
}