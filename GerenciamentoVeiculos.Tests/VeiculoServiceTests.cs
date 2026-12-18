using GerenciamentoVeiculos.Core.Data;
using GerenciamentoVeiculos.Core.Domain;
using GerenciamentoVeiculos.Core.Services;

namespace GerenciamentoVeiculos.Tests;

public class VeiculoServiceTests
{
  
    /// regra validada: O ano do veículo deve estar entre 1950 e o ano atual.

    [Fact]
    public void Inserir_DeveLancarBusinessException_QuandoAnoForMenorQue1950()
    {

        var repositoryFake = new VeiculoRepositoryFake();
        var service = new VeiculoService(repositoryFake);

        var carroInvalido = new Carro
        {
            Placa = "ABC1D23",
            Modelo = "Fusca",
            Ano = 1949,
            Marca = new Marca(1, "Volkswagen"),
            QuantidadePortas = 2
        };

        var ex = Assert.Throws<BusinessException>(() => service.Inserir(carroInvalido));
        Assert.Contains("1950", ex.Message);
        Assert.False(repositoryFake.InseriuNoBanco);
    }

    /// regra validada: Todo veículo deve possuir uma marca vinculada.
    [Fact]
    public void Inserir_DeveLancarBusinessException_QuandoVeiculoNaoPossuirMarca()
    {
        var repositoryFake = new VeiculoRepositoryFake();
        var service = new VeiculoService(repositoryFake);

        var motoSemMarca = new Moto
        {
            Placa = "XYZ9K88",
            Modelo = "CG 160",
            Ano = DateTime.Now.Year,
            Marca = new Marca(),
            Cilindradas = 160
        };

        var ex = Assert.Throws<BusinessException>(() => service.Inserir(motoSemMarca));
        Assert.Contains("marca", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.False(repositoryFake.InseriuNoBanco);
    }

    private class VeiculoRepositoryFake : IVeiculoRepository
    {
        public bool InseriuNoBanco { get; private set; }

        public List<Veiculo> Listar() => new();

        public int Inserir(Veiculo veiculo)
        {
            InseriuNoBanco = true;
            return 1;
        }

        public void Alterar(Veiculo veiculo) { }
        public void Excluir(int codigo) { }
    }
}