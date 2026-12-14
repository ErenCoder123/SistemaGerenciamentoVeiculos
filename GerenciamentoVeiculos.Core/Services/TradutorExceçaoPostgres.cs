using GerenciamentoVeiculos.Core.Domain;
using GerenciamentoVeiculos.Core.Infrastructure;
using Npgsql;

namespace GerenciamentoVeiculos.Core.Services;

public static class PostgresExceptionTranslator
{
    public static BusinessException Traduzir(string contexto, Exception ex)
    {
        if (ex is PostgresException pgEx)
        {
            var mensagem = pgEx.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => pgEx.ConstraintName switch
                {
                    "uq_marca_nome" => "Já existe uma marca cadastrada com este nome.",
                    "uq_veiculo_placa" => "Já existe um veículo cadastrado com esta placa.",
                    _ => "Já existe um registro com este valor único cadastrado."
                },
                PostgresErrorCodes.ForeignKeyViolation => pgEx.ConstraintName switch
                {
                    "fk_veiculo_marca" when contexto.Contains("Excluir", StringComparison.OrdinalIgnoreCase)
                        => "Não é possível excluir esta marca porque existem veículos vinculados a ela.",
                    "fk_veiculo_marca"
                        => "A marca selecionada não existe no banco de dados.",
                    _ => "Operação bloqueada por vínculo entre registros no banco de dados."
                },
                PostgresErrorCodes.CheckViolation => pgEx.ConstraintName switch
                {
                    "ck_veiculo_ano" => $"O ano do veículo deve estar entre 1950 e {DateTime.Now.Year}.",
                    "ck_marca_nome_nao_vazio" => "O nome da marca é obrigatório.",
                    "ck_veiculo_placa_nao_vazia" => "A placa do veículo é obrigatória.",
                    "ck_veiculo_modelo_nao_vazio" => "O modelo do veículo é obrigatório.",
                    _ => "Um ou mais campos não atendem às regras de validação do banco de dados."
                },
                PostgresErrorCodes.NotNullViolation => "Preencha todos os campos obrigatórios.",
                _ => "Ocorreu um erro ao executar a operação no banco de dados."
            };

            ErrorLogger.Log(contexto, pgEx);
            return new BusinessException(mensagem, pgEx);
        }

        if (ex is NpgsqlException)
        {
            ErrorLogger.Log(contexto, ex);
            return new BusinessException(
                "Não foi possível conectar ao PostgreSQL. Verifique se o banco está ativo e confira o appsettings.json.",
                ex);
        }

        ErrorLogger.Log(contexto, ex);
        return new BusinessException("Ocorreu um erro inesperado. Os detalhes foram registrados no log da aplicação.", ex);
    }
}