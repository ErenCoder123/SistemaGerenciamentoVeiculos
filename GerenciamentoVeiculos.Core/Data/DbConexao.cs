using System.Text.Json;
using Npgsql;

namespace GerenciamentoVeiculos.Core.Data;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(string? connectionString = null)
    {
        _connectionString = string.IsNullOrWhiteSpace(connectionString)
            ? CarregarConnectionString()
            : connectionString;
    }

    public NpgsqlConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }

    private static string CarregarConnectionString()
    {
        var caminho = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        if (!File.Exists(caminho))
        {
            throw new FileNotFoundException(
                "Arquivo de configuração 'appsettings.json' não encontrado na pasta da aplicação.",
                caminho);
        }

        using var doc = JsonDocument.Parse(File.ReadAllText(caminho));

        if (doc.RootElement.TryGetProperty("ConnectionStrings", out var section) &&
            section.TryGetProperty("DefaultConnection", out var conn) &&
            !string.IsNullOrWhiteSpace(conn.GetString()))
        {
            return conn.GetString()!;
        }

        throw new InvalidOperationException(
            "A chave 'ConnectionStrings:DefaultConnection' não foi configurada no appsettings.json.");
    }
}