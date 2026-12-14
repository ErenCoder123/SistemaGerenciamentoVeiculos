namespace GerenciamentoVeiculos.Core.Domain;

public class Carro : Veiculo
{
    public int QuantidadePortas { get; set; }

    public override string TipoVeiculo => "Carro";

    public override string ObterDetalhesEspecificos()
    {
        return $"{QuantidadePortas} portas";
    }
}