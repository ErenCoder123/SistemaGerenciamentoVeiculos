namespace GerenciamentoVeiculos.Core.Domain;

public abstract class Veiculo
{
    public int Codigo { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Ano { get; set; }
    public Marca Marca { get; set; } = new();

    public abstract string TipoVeiculo { get; }
    public abstract string ObterDetalhesEspecificos();

    public string NomeMarca => Marca?.Nome ?? string.Empty;
    public string Detalhes => ObterDetalhesEspecificos();
}