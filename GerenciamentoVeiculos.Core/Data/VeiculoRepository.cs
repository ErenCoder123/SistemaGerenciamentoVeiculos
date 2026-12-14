using GerenciamentoVeiculos.Core.Domain;
using Npgsql;

namespace GerenciamentoVeiculos.Core.Data;

public class VeiculoRepository : IVeiculoRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public VeiculoRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Veiculo> Listar()
    {
        var veiculos = new List<Veiculo>();
        const string sql = """
            SELECT v.codigo,
                   v.placa,
                   v.modelo,
                   v.ano,
                   v.marca_codigo,
                   m.nome AS marca_nome,
                   v.tipo_veiculo,
                   v.quantidade_portas,
                   v.cilindradas
              FROM veiculo v
             INNER JOIN marca m ON m.codigo = v.marca_codigo
             ORDER BY v.codigo;
            """;

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            var tipo = reader.GetString(6);

            Veiculo veiculo = tipo == "Moto"
                ? new Moto
                {
                    Cilindradas = reader.IsDBNull(8) ? 0 : reader.GetInt32(8)
                }
                : new Carro
                {
                    QuantidadePortas = reader.IsDBNull(7) ? 0 : reader.GetInt32(7)
                };

            veiculo.Codigo = reader.GetInt32(0);
            veiculo.Placa = reader.GetString(1);
            veiculo.Modelo = reader.GetString(2);
            veiculo.Ano = reader.GetInt32(3);
            veiculo.Marca = new Marca(reader.GetInt32(4), reader.GetString(5));

            veiculos.Add(veiculo);
        }

        return veiculos;
    }

    public int Inserir(Veiculo veiculo)
    {
        const string sql = """
            INSERT INTO veiculo (placa, modelo, ano, marca_codigo, tipo_veiculo, quantidade_portas, cilindradas)
            VALUES (@placa, @modelo, @ano, @marca_codigo, @tipo_veiculo, @quantidade_portas, @cilindradas)
            RETURNING codigo;
            """;

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        PreencherParametros(cmd, veiculo);

        var codigoGerado = Convert.ToInt32(cmd.ExecuteScalar());
        veiculo.Codigo = codigoGerado;
        return codigoGerado;
    }

    public void Alterar(Veiculo veiculo)
    {
        const string sql = """
            UPDATE veiculo
               SET placa = @placa,
                   modelo = @modelo,
                   ano = @ano,
                   marca_codigo = @marca_codigo,
                   tipo_veiculo = @tipo_veiculo,
                   quantidade_portas = @quantidade_portas,
                   cilindradas = @cilindradas
             WHERE codigo = @codigo;
            """;

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        PreencherParametros(cmd, veiculo);
        cmd.Parameters.AddWithValue("@codigo", veiculo.Codigo);

        cmd.ExecuteNonQuery();
    }

    public void Excluir(int codigo)
    {
        const string sql = "DELETE FROM veiculo WHERE codigo = @codigo;";

        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@codigo", codigo);

        cmd.ExecuteNonQuery();
    }

    private static void PreencherParametros(NpgsqlCommand cmd, Veiculo veiculo)
    {
        cmd.Parameters.AddWithValue("@placa", veiculo.Placa);
        cmd.Parameters.AddWithValue("@modelo", veiculo.Modelo);
        cmd.Parameters.AddWithValue("@ano", veiculo.Ano);
        cmd.Parameters.AddWithValue("@marca_codigo", veiculo.Marca.Codigo);
        cmd.Parameters.AddWithValue("@tipo_veiculo", veiculo.TipoVeiculo);

        object portas = veiculo is Carro carro ? carro.QuantidadePortas : DBNull.Value;
        object cilindradas = veiculo is Moto moto ? moto.Cilindradas : DBNull.Value;

        cmd.Parameters.AddWithValue("@quantidade_portas", portas);
        cmd.Parameters.AddWithValue("@cilindradas", cilindradas);
    }
}