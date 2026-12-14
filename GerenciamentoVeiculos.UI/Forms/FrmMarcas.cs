using GerenciamentoVeiculos.Core.Domain;
using GerenciamentoVeiculos.Core.Infrastructure;
using GerenciamentoVeiculos.Core.Services;

namespace GerenciamentoVeiculos.UI.Forms;

public partial class FrmMarcas : Form
{
    private readonly MarcaService _marcaService;

    private TextBox _txtCodigo = null!;
    private TextBox _txtNome = null!;
    private DataGridView _dgvMarcas = null!;

    public FrmMarcas(MarcaService marcaService)
    {
        _marcaService = marcaService;

        InitializeComponent();
        ConfigurarInterface();

        Load += (_, _) => CarregarMarcas();
    }

    private void ConfigurarInterface()
    {
        Text = "Cadastro de Marcas";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(640, 440);
        MinimumSize = new Size(600, 420);
        Font = new Font("Segoe UI", 9.5F);

        var lblCodigo = new Label { Text = "Código:", Location = new Point(20, 22), AutoSize = true };
        _txtCodigo = new TextBox
        {
            Location = new Point(20, 44),
            Width = 90,
            ReadOnly = true,
            TabStop = false
        };

        var lblNome = new Label { Text = "Nome da Marca:", Location = new Point(130, 22), AutoSize = true };
        _txtNome = new TextBox
        {
            Location = new Point(130, 44),
            Width = 480,
            MaxLength = 100
        };

        var btnInserir = new Button { Text = "Inserir", Location = new Point(20, 86), Size = new Size(105, 34) };
        var btnAlterar = new Button { Text = "Alterar", Location = new Point(135, 86), Size = new Size(105, 34) };
        var btnExcluir = new Button { Text = "Excluir", Location = new Point(250, 86), Size = new Size(105, 34) };
        var btnLimpar = new Button { Text = "Limpar", Location = new Point(365, 86), Size = new Size(105, 34) };

        btnInserir.Click += (_, _) => InserirMarca();
        btnAlterar.Click += (_, _) => AlterarMarca();
        btnExcluir.Click += (_, _) => ExcluirMarca();
        btnLimpar.Click += (_, _) => LimparCampos();

        _dgvMarcas = new DataGridView
        {
            Location = new Point(20, 136),
            Size = new Size(590, 280),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };
        _dgvMarcas.CellClick += DgvMarcas_CellClick;

        Controls.AddRange(new Control[]
        {
            lblCodigo, _txtCodigo,
            lblNome, _txtNome,
            btnInserir, btnAlterar, btnExcluir, btnLimpar,
            _dgvMarcas
        });
    }

    private void CarregarMarcas()
    {
        try
        {
            var marcas = _marcaService.Listar();
            _dgvMarcas.DataSource = null;
            _dgvMarcas.DataSource = marcas;

            if (_dgvMarcas.Columns["Codigo"] is not null)
            {
                _dgvMarcas.Columns["Codigo"]!.HeaderText = "Código";
                _dgvMarcas.Columns["Codigo"]!.FillWeight = 20;
            }

            if (_dgvMarcas.Columns["Nome"] is not null)
            {
                _dgvMarcas.Columns["Nome"]!.HeaderText = "Nome";
                _dgvMarcas.Columns["Nome"]!.FillWeight = 80;
            }
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            ErrorLogger.Log("FrmMarcas.CarregarMarcas", ex);
            MessageBox.Show("Erro inesperado ao carregar as marcas.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void InserirMarca()
    {
        try
        {
            var marca = new Marca { Nome = _txtNome.Text };
            _marcaService.Inserir(marca);

            MessageBox.Show("Marca inserida com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparCampos();
            CarregarMarcas();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            ErrorLogger.Log("FrmMarcas.InserirMarca", ex);
            MessageBox.Show("Erro inesperado ao inserir a marca.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AlterarMarca()
    {
        try
        {
            if (!int.TryParse(_txtCodigo.Text, out var codigo))
            {
                MessageBox.Show("Clique em uma marca na lista para selecioná-la antes de alterar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var marca = new Marca(codigo, _txtNome.Text);
            _marcaService.Alterar(marca);

            MessageBox.Show("Marca alterada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparCampos();
            CarregarMarcas();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            ErrorLogger.Log("FrmMarcas.AlterarMarca", ex);
            MessageBox.Show("Erro inesperado ao alterar a marca.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExcluirMarca()
    {
        try
        {
            if (!int.TryParse(_txtCodigo.Text, out var codigo))
            {
                MessageBox.Show("Clique em uma marca na lista para selecioná-la antes de excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacao = MessageBox.Show(
                $"Deseja realmente excluir a marca '{_txtNome.Text}'?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao != DialogResult.Yes)
                return;

            _marcaService.Excluir(codigo);

            MessageBox.Show("Marca excluída com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparCampos();
            CarregarMarcas();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            ErrorLogger.Log("FrmMarcas.ExcluirMarca", ex);
            MessageBox.Show("Erro inesperado ao excluir a marca.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvMarcas_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (_dgvMarcas.Rows[e.RowIndex].DataBoundItem is Marca marcaSelecionada)
        {
            _txtCodigo.Text = marcaSelecionada.Codigo.ToString();
            _txtNome.Text = marcaSelecionada.Nome;
        }
    }

    private void LimparCampos()
    {
        _txtCodigo.Clear();
        _txtNome.Clear();
        _txtNome.Focus();
    }
}