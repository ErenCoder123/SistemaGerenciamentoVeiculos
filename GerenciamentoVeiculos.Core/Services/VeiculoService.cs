using GerenciamentoVeiculos.Core.Data;
using GerenciamentoVeiculos.Core.Domain;

namespace GerenciamentoVeiculos.Core.Services;

public class VeiculoService
{
    private readonly IVeiculoRepository _repository;

    public VeiculoService(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    public List<Veiculo> Listar()
    {
        try
        {
            return _repository.Listar();
        }
        catch (Exception ex) when (ex is not BusinessException)
        {
            throw PostgresExceptionTranslator.Traduzir("VeiculoService.Listar", ex);
        }
    }

    public int Inserir(Veiculo veiculo)
    {
        Validar(veiculo);

        try
        {
            Normalizar(veiculo);
            return _repository.Inserir(veiculo);
        }
        catch (Exception ex) when (ex is not BusinessException)
        {
            throw PostgresExceptionTranslator.Traduzir("VeiculoService.Inserir", ex);
        }
    }

    public void Alterar(Veiculo veiculo)
    {
        if (veiculo.Codigo <= 0)
            throw new BusinessException("Selecione um veículo válido para alterar.");

        Validar(veiculo);

        try
        {
            Normalizar(veiculo);
            _repository.Alterar(veiculo);
        }
        catch (Exception ex) when (ex is not BusinessException)
        {
            throw PostgresExceptionTranslator.Traduzir("VeiculoService.Alterar", ex);
        }
    }

    public void Excluir(int codigo)
    {
        if (codigo <= 0)
            throw new BusinessException("Selecione um veículo válido para excluir.");

        try
        {
            _repository.Excluir(codigo);
        }
        catch (Exception ex) when (ex is not BusinessException)
        {
            throw PostgresExceptionTranslator.Traduzir("VeiculoService.Excluir", ex);
        }
    }

    private static void Normalizar(Veiculo veiculo)
    {
        veiculo.Placa = veiculo.Placa.Trim().ToUpperInvariant();
        veiculo.Modelo = veiculo.Modelo.Trim();
    }

    public static void Validar(Veiculo veiculo)
    {
        if (veiculo is null)
            throw new BusinessException("Os dados do veículo são obrigatórios.");

        if (string.IsNullOrWhiteSpace(veiculo.Placa))
            throw new BusinessException("A placa do veículo é obrigatória.");

        if (string.IsNullOrWhiteSpace(veiculo.Modelo))
            throw new BusinessException("O modelo do veículo é obrigatório.");

        var anoAtual = DateTime.Now.Year;
        if (veiculo.Ano < 1950 || veiculo.Ano > anoAtual)
            throw new BusinessException($"O ano do veículo deve estar entre 1950 e {anoAtual}.");

        if (veiculo.Marca is null || veiculo.Marca.Codigo <= 0)
            throw new BusinessException("O veículo deve possuir uma marca selecionada.");

        if (veiculo is Carro carro && carro.QuantidadePortas <= 0)
            throw new BusinessException("A quantidade de portas do carro deve ser maior que zero.");

        if (veiculo is Moto moto && moto.Cilindradas <= 0)
            throw new BusinessException("As cilindradas da moto devem ser maiores que zero.");
    }
}