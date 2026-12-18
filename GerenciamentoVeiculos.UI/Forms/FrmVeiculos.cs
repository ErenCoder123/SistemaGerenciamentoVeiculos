using GerenciamentoVeiculos.Core.Domain;
using GerenciamentoVeiculos.Core.Infrastructure;
using GerenciamentoVeiculos.Core.Services;

namespace GerenciamentoVeiculos.UI.Forms;

// teste

public partial class FrmVeiculos : Form
{
    private readonly VeiculoService _veiculoService;
    private readonly MarcaService _marcaService;

    private TextBox _txtCodigo = null!;
    private TextBox _txtPlaca = null!;
    private TextBox _txtModelo = null!;
    private NumericUpDown _nudAno = null!;
    private ComboBox _cmbMarca = null!;
    private ComboBox _cmbTipo = null!;
    private Label _lblEspecifico = null!;
    private NumericUpDown _nudEspecifico = null!;
    private DataGridView _dgvVeiculos = null!;

    public FrmVeiculos(VeiculoService veiculoService, MarcaService marcaService)
    {
        _veiculoService = veiculoService;
        _marcaService = marcaService;

        InitializeComponent();
        ConfigurarInterface();

        Load += (_, _) =>
        {
            CarregarMarcas();
            CarregarVeiculos();
        };
    }

    private void ConfigurarInterface()
    {
        Text = "Cadastro de Veículos";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(860, 540);
        MinimumSize = new Size(820, 500);
        Font = new Font("Segoe UI", 9.5F);

        var lblCodigo = new Label { Text = "Código:", Location = new Point(20, 20), AutoSize = true };
        _txtCodigo = new TextBox
        {
            Location = new Point(20, 42),
            Width = 80,
            ReadOnly = true,
            TabStop = false
        };

        var lblTipo = new Label { Text = "Tipo:", Location = new Point(115, 20), AutoSize = true };
        _cmbTipo = new ComboBox
        {
            Location = new Point(115, 42),
            Width = 120,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cmbTipo.Items.AddRange(new object[] { "Carro", "Moto" });
        _cmbTipo.SelectedIndexChanged += (_, _) => AtualizarCampoEspecifico();

        var lblPlaca = new Label { Text = "Placa:", Location = new Point(250, 20), AutoSize = true };
        _txtPlaca = new TextBox
        {
            Location = new Point(250, 42),
            Width = 130,
            MaxLength = 10,
            CharacterCasing = CharacterCasing.Upper
        };

        var lblModelo = new Label { Text = "Modelo:", Location = new Point(395, 20), AutoSize = true };
        _txtModelo = new TextBox
        {
            Location = new Point(395, 42),
            Width = 260,
            MaxLength = 100
        };

        var lblAno = new Label { Text = "Ano:", Location = new Point(670, 20), AutoSize = true };
        _nudAno = new NumericUpDown
        {
            Location = new Point(670, 42),
            Width = 170,
            Minimum = 0,
            Maximum = 9999,
            Value = DateTime.Now.Year
        };

        var lblMarca = new Label { Text = "Marca:", Location = new Point(20, 82), AutoSize = true };
        _cmbMarca = new ComboBox
        {
            Location = new Point(20, 104),
            Width = 360,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        _lblEspecifico = new Label { Text = "Qtd. Portas:", Location = new Point(395, 82), AutoSize = true };
        _nudEspecifico = new NumericUpDown
        {
            Location = new Point(395, 104),
            Width = 140,
            Minimum = 0,
            Maximum = 5000,
            Value = 4
        };

        var btnInserir = new Button { Text = "Inserir", Location = new Point(20, 150), Size = new Size(105, 34) };
        var btnAlterar = new Button { Text = "Alterar", Location = new Point(135, 150), Size = new Size(105, 34) };
        var btnExcluir = new Button { Text = "Excluir", Location = new Point(250, 150), Size = new Size(105, 34) };
        var btnLimpar = new Button { Text = "Limpar", Location = new Point(365, 150), Size = new Size(105, 34) };

        btnInserir.Click += (_, _) => InserirVeiculo();
        btnAlterar.Click += (_, _) => AlterarVeiculo();
        btnExcluir.Click += (_, _) => ExcluirVeiculo();
        btnLimpar.Click += (_, _) => LimparCampos();

        _dgvVeiculos = new DataGridView
        {
            Location = new Point(20, 200),
            Size = new Size(820, 320),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };
        _dgvVeiculos.CellClick += DgvVeiculos_CellClick;

        _cmbTipo.SelectedIndex = 0;

        Controls.AddRange(new Control[]
        {
            lblCodigo, _txtCodigo,
            lblTipo, _cmbTipo,
            lblPlaca, _txtPlaca,
            lblModelo, _txtModelo,
            lblAno, _nudAno,
            lblMarca, _cmbMarca,
            _lblEspecifico, _nudEspecifico,
            btnInserir, btnAlterar, btnExcluir, btnLimpar,
            _dgvVeiculos
        });
    }

    private void AtualizarCampoEspecifico()
    {
        if (_cmbTipo.SelectedItem?.ToString() == "Moto")
        {
            _lblEspecifico.Text = "Cilindradas (cc):";
            if (_nudEspecifico.Value <= 10)
                _nudEspecifico.Value = 150;
        }
        else
        {
            _lblEspecifico.Text = "Qtd. Portas:";
            if (_nudEspecifico.Value == 0 || _nudEspecifico.Value > 10)
                _nudEspecifico.Value = 4;
        }
    }

    private void CarregarMarcas()
    {
        try
        {
            var marcas = _marcaService.Listar();
            _cmbMarca.DataSource = null;
            _cmbMarca.DisplayMember = "Nome";
            _cmbMarca.ValueMember = "Codigo";
            _cmbMarca.DataSource = marcas;
            _cmbMarca.SelectedIndex = -1;
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            ErrorLogger.Log("FrmVeiculos.CarregarMarcas", ex);
            MessageBox.Show("Erro inesperado ao carregar as marcas.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CarregarVeiculos()
    {
        try
        {
            var veiculos = _veiculoService.Listar();
            _dgvVeiculos.DataSource = null;
            _dgvVeiculos.DataSource = veiculos;

            ConfigurarColunasGrid();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            ErrorLogger.Log("FrmVeiculos.CarregarVeiculos", ex);
            MessageBox.Show("Erro inesperado ao carregar os veículos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConfigurarColunasGrid()
    {
        if (_dgvVeiculos.Columns["Marca"] is not null)
            _dgvVeiculos.Columns["Marca"]!.Visible = false;

        if (_dgvVeiculos.Columns["Codigo"] is not null)
        {
            _dgvVeiculos.Columns["Codigo"]!.HeaderText = "Código";
            _dgvVeiculos.Columns["Codigo"]!.DisplayIndex = 0;
            _dgvVeiculos.Columns["Codigo"]!.FillWeight = 10;
        }

        if (_dgvVeiculos.Columns["TipoVeiculo"] is not null)
        {
            _dgvVeiculos.Columns["TipoVeiculo"]!.HeaderText = "Tipo";
            _dgvVeiculos.Columns["TipoVeiculo"]!.DisplayIndex = 1;
            _dgvVeiculos.Columns["TipoVeiculo"]!.FillWeight = 12;
        }

        if (_dgvVeiculos.Columns["Placa"] is not null)
        {
            _dgvVeiculos.Columns["Placa"]!.HeaderText = "Placa";
            _dgvVeiculos.Columns["Placa"]!.DisplayIndex = 2;
            _dgvVeiculos.Columns["Placa"]!.FillWeight = 15;
        }

        if (_dgvVeiculos.Columns["Modelo"] is not null)
        {
            _dgvVeiculos.Columns["Modelo"]!.HeaderText = "Modelo";
            _dgvVeiculos.Columns["Modelo"]!.DisplayIndex = 3;
            _dgvVeiculos.Columns["Modelo"]!.FillWeight = 23;
        }

        if (_dgvVeiculos.Columns["Ano"] is not null)
        {
            _dgvVeiculos.Columns["Ano"]!.HeaderText = "Ano";
            _dgvVeiculos.Columns["Ano"]!.DisplayIndex = 4;
            _dgvVeiculos.Columns["Ano"]!.FillWeight = 10;
        }

        if (_dgvVeiculos.Columns["NomeMarca"] is not null)
        {
            _dgvVeiculos.Columns["NomeMarca"]!.HeaderText = "Marca";
            _dgvVeiculos.Columns["NomeMarca"]!.DisplayIndex = 5;
            _dgvVeiculos.Columns["NomeMarca"]!.FillWeight = 15;
        }

        if (_dgvVeiculos.Columns["Detalhes"] is not null)
        {
            _dgvVeiculos.Columns["Detalhes"]!.HeaderText = "Detalhes";
            _dgvVeiculos.Columns["Detalhes"]!.DisplayIndex = 6;
            _dgvVeiculos.Columns["Detalhes"]!.FillWeight = 15;
        }
    }

    private Veiculo ConstruirVeiculoDoFormulario(int codigo = 0)
    {
        var marcaSelecionada = _cmbMarca.SelectedItem as Marca ?? new Marca();
        var tipo = _cmbTipo.SelectedItem?.ToString();
        var valorEspecifico = (int)_nudEspecifico.Value;

        Veiculo veiculo = tipo == "Moto"
            ? new Moto { Cilindradas = valorEspecifico }
            : new Carro { QuantidadePortas = valorEspecifico };

        veiculo.Codigo = codigo;
        veiculo.Placa = _txtPlaca.Text;
        veiculo.Modelo = _txtModelo.Text;
        veiculo.Ano = (int)_nudAno.Value;
        veiculo.Marca = marcaSelecionada;

        return veiculo;
    }

    private void InserirVeiculo()
    {
        try
        {
            var veiculo = ConstruirVeiculoDoFormulario();
            _veiculoService.Inserir(veiculo);

            MessageBox.Show("Veículo inserido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparCampos();
            CarregarVeiculos();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            ErrorLogger.Log("FrmVeiculos.InserirVeiculo", ex);
            MessageBox.Show("Erro inesperado ao inserir o veículo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AlterarVeiculo()
    {
        try
        {
            if (!int.TryParse(_txtCodigo.Text, out var codigo))
            {
                MessageBox.Show("Clique em um veículo na lista para selecioná-lo antes de alterar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var veiculo = ConstruirVeiculoDoFormulario(codigo);
            _veiculoService.Alterar(veiculo);

            MessageBox.Show("Veículo alterado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparCampos();
            CarregarVeiculos();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            ErrorLogger.Log("FrmVeiculos.AlterarVeiculo", ex);
            MessageBox.Show("Erro inesperado ao alterar o veículo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExcluirVeiculo()
    {
        try
        {
            if (!int.TryParse(_txtCodigo.Text, out var codigo))
            {
                MessageBox.Show("Clique em um veículo na lista para selecioná-lo antes de excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacao = MessageBox.Show(
                $"Deseja realmente excluir o veículo de placa '{_txtPlaca.Text}'?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao != DialogResult.Yes)
                return;

            _veiculoService.Excluir(codigo);

            MessageBox.Show("Veículo excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparCampos();
            CarregarVeiculos();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            ErrorLogger.Log("FrmVeiculos.ExcluirVeiculo", ex);
            MessageBox.Show("Erro inesperado ao excluir o veículo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvVeiculos_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (_dgvVeiculos.Rows[e.RowIndex].DataBoundItem is Veiculo v)
        {
            _txtCodigo.Text = v.Codigo.ToString();
            _txtPlaca.Text = v.Placa;
            _txtModelo.Text = v.Modelo;
            _nudAno.Value = Math.Clamp(v.Ano, (int)_nudAno.Minimum, (int)_nudAno.Maximum);
            _cmbMarca.SelectedValue = v.Marca.Codigo;
            _cmbTipo.SelectedItem = v.TipoVeiculo;

            if (v is Carro carro)
                _nudEspecifico.Value = carro.QuantidadePortas;
            else if (v is Moto moto)
                _nudEspecifico.Value = moto.Cilindradas;
        }
    }

    private void LimparCampos()
    {
        _txtCodigo.Clear();
        _txtPlaca.Clear();
        _txtModelo.Clear();
        _nudAno.Value = DateTime.Now.Year;
        _cmbMarca.SelectedIndex = -1;
        _cmbTipo.SelectedIndex = 0;
        _nudEspecifico.Value = 4;
        _txtPlaca.Focus();
    }
}