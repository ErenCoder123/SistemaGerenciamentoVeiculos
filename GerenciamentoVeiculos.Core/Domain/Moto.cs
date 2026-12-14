namespace GerenciamentoVeiculos.Core.Domain;

public class Moto : Veiculo
{
    public int Cilindradas { get; set; }

    public override string TipoVeiculo => "Moto";

    public override string ObterDetalhesEspecificos()
    {
        return $"{Cilindradas} cc";
    }
}