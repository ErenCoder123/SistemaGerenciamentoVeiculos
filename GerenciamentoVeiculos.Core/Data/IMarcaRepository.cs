using GerenciamentoVeiculos.Core.Domain;

namespace GerenciamentoVeiculos.Core.Data;

public interface IMarcaRepository
{
    List<Marca> Listar();
    int Inserir(Marca marca);
    void Alterar(Marca marca);
    void Excluir(int codigo);
}