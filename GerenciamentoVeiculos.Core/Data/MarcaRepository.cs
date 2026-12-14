using GerenciamentoVeiculos.Core.Domain;
using Npgsql;

namespace GerenciamentoVeiculos.Core.Data;

public class MarcaRepository : IMarcaRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public MarcaRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Marca> Listar()
    {
        var marcas = new List<Marca>();
        const string sql = "SELECT codigo, nome FROM marca ORDER BY nome;";

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            marcas.Add(new Marca
            {
                Codigo = reader.GetInt32(0),
                Nome = reader.GetString(1)
            });
        }

        return marcas;
    }

    public int Inserir(Marca marca)
    {
        const string sql = "INSERT INTO marca (nome) VALUES (@nome) RETURNING codigo;";

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nome", marca.Nome);

        var codigoGerado = Convert.ToInt32(cmd.ExecuteScalar());
        marca.Codigo = codigoGerado;
        return codigoGerado;
    }

    public void Alterar(Marca marca)
    {
        const string sql = "UPDATE marca SET nome = @nome WHERE codigo = @codigo;";

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nome", marca.Nome);
        cmd.Parameters.AddWithValue("@codigo", marca.Codigo);

        cmd.ExecuteNonQuery();
    }

    public void Excluir(int codigo)
    {
        const string sql = "DELETE FROM marca WHERE codigo = @codigo;";

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@codigo", codigo);

        cmd.ExecuteNonQuery();
    }
}