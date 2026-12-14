namespace GerenciamentoVeiculos.Core.Domain;

public class Marca
{
    public int Codigo { get; set; }
    public string Nome { get; set; } = string.Empty;

    public Marca() { }

    public Marca(int codigo, string nome)
    {
        Codigo = codigo;
        Nome = nome;
    }

    public override string ToString() => Nome;
}