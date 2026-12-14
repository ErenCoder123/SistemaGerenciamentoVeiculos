using GerenciamentoVeiculos.Core.Domain;

namespace GerenciamentoVeiculos.Core.Data;

public interface IVeiculoRepository
{
    List<Veiculo> Listar();
    int Inserir(Veiculo veiculo);
    void Alterar(Veiculo veiculo);
    void Excluir(int codigo);
}