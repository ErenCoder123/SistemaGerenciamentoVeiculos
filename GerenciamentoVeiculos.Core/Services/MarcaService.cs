using GerenciamentoVeiculos.Core.Data;
using GerenciamentoVeiculos.Core.Domain;

namespace GerenciamentoVeiculos.Core.Services;

public class MarcaService
{
    private readonly IMarcaRepository _repository;

    public MarcaService(IMarcaRepository repository)
    {
        _repository = repository;
    }

    public List<Marca> Listar()
    {
        try
        {
            return _repository.Listar();
        }
        catch (Exception ex) when (ex is not BusinessException)
        {
            throw PostgresExceptionTranslator.Traduzir("MarcaService.Listar", ex);
        }
    }

    public int Inserir(Marca marca)
    {
        Validar(marca);

        try
        {
            marca.Nome = marca.Nome.Trim();
            return _repository.Inserir(marca);
        }
        catch (Exception ex) when (ex is not BusinessException)
        {
            throw PostgresExceptionTranslator.Traduzir("MarcaService.Inserir", ex);
        }
    }

    public void Alterar(Marca marca)
    {
        if (marca.Codigo <= 0)
            throw new BusinessException("Selecione uma marca válida para alterar.");

        Validar(marca);

        try
        {
            marca.Nome = marca.Nome.Trim();
            _repository.Alterar(marca);
        }
        catch (Exception ex) when (ex is not BusinessException)
        {
            throw PostgresExceptionTranslator.Traduzir("MarcaService.Alterar", ex);
        }
    }

    public void Excluir(int codigo)
    {
        if (codigo <= 0)
            throw new BusinessException("Selecione uma marca válida para excluir.");

        try
        {
            _repository.Excluir(codigo);
        }
        catch (Exception ex) when (ex is not BusinessException)
        {
            throw PostgresExceptionTranslator.Traduzir("MarcaService.Excluir", ex);
        }
    }

    private static void Validar(Marca marca)
    {
        if (marca is null)
            throw new BusinessException("Os dados da marca são obrigatórios.");

        if (string.IsNullOrWhiteSpace(marca.Nome))
            throw new BusinessException("O nome da marca é obrigatório.");
    }
}