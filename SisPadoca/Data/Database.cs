using Microsoft.Data.Sqlite;

namespace SisPadoca.Data;

public static class Database
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SisPadoca");
    private static readonly string DbPath = Path.Combine(Folder, "sispadoca.db");
    private static string ConnectionString => new SqliteConnectionStringBuilder
    {
        DataSource = DbPath,
        ForeignKeys = true,
        Mode = SqliteOpenMode.ReadWriteCreate
    }.ToString();

    public static SqliteConnection Open()
    {
        Directory.CreateDirectory(Folder);
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;";
        command.ExecuteNonQuery();
        return connection;
    }

    public static void Initialize()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
        CREATE TABLE IF NOT EXISTS estados (
            id INTEGER PRIMARY KEY,
            sigla TEXT NOT NULL UNIQUE,
            nome TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS municipios (
            id INTEGER PRIMARY KEY,
            estado_id INTEGER NOT NULL,
            nome TEXT NOT NULL,
            ibge_id INTEGER,
            UNIQUE(estado_id, nome),
            FOREIGN KEY(estado_id) REFERENCES estados(id)
        );
        CREATE TABLE IF NOT EXISTS clientes (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            cpf TEXT NOT NULL UNIQUE,
            nome TEXT NOT NULL,
            sexo TEXT NOT NULL DEFAULT '',
            data_nasc TEXT,
            celular TEXT NOT NULL DEFAULT '',
            email TEXT NOT NULL DEFAULT '',
            cep TEXT NOT NULL DEFAULT '',
            municipio_id INTEGER,
            endereco TEXT NOT NULL DEFAULT '',
            numero TEXT NOT NULL DEFAULT '',
            bairro TEXT NOT NULL DEFAULT '',
            FOREIGN KEY(municipio_id) REFERENCES municipios(id)
        );
        CREATE TABLE IF NOT EXISTS produtos (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            codigo TEXT NOT NULL UNIQUE,
            descricao TEXT NOT NULL,
            categoria TEXT NOT NULL DEFAULT 'Alimentos',
            unidade TEXT NOT NULL DEFAULT 'un',
            lote TEXT NOT NULL DEFAULT '',
            validade TEXT,
            quantidade REAL NOT NULL DEFAULT 0 CHECK(quantidade >= 0),
            estoque_minimo REAL NOT NULL DEFAULT 0 CHECK(estoque_minimo >= 0)
        );
        CREATE TABLE IF NOT EXISTS distribuicoes (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            cliente_id INTEGER NOT NULL,
            produto_id INTEGER NOT NULL,
            quantidade REAL NOT NULL CHECK(quantidade > 0),
            data_hora TEXT NOT NULL,
            responsavel TEXT NOT NULL DEFAULT '',
            observacao TEXT NOT NULL DEFAULT '',
            FOREIGN KEY(cliente_id) REFERENCES clientes(id),
            FOREIGN KEY(produto_id) REFERENCES produtos(id)
        );
        CREATE INDEX IF NOT EXISTS idx_clientes_nome ON clientes(nome);
        CREATE INDEX IF NOT EXISTS idx_produtos_descricao ON produtos(descricao);
        CREATE INDEX IF NOT EXISTS idx_distribuicoes_data ON distribuicoes(data_hora);
        """;
        command.ExecuteNonQuery();
        SeedStates(connection);
    }

    private static void SeedStates(SqliteConnection connection)
    {
        var states = new (string Uf, string Name)[]
        {
            ("AC","Acre"),("AL","Alagoas"),("AP","Amapá"),("AM","Amazonas"),
            ("BA","Bahia"),("CE","Ceará"),("DF","Distrito Federal"),("ES","Espírito Santo"),
            ("GO","Goiás"),("MA","Maranhão"),("MT","Mato Grosso"),("MS","Mato Grosso do Sul"),
            ("MG","Minas Gerais"),("PA","Pará"),("PB","Paraíba"),("PR","Paraná"),
            ("PE","Pernambuco"),("PI","Piauí"),("RJ","Rio de Janeiro"),("RN","Rio Grande do Norte"),
            ("RS","Rio Grande do Sul"),("RO","Rondônia"),("RR","Roraima"),("SC","Santa Catarina"),
            ("SP","São Paulo"),("SE","Sergipe"),("TO","Tocantins")
        };
        foreach (var state in states)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT OR IGNORE INTO estados(sigla,nome) VALUES($uf,$nome)";
            cmd.Parameters.AddWithValue("$uf", state.Uf);
            cmd.Parameters.AddWithValue("$nome", state.Name);
            cmd.ExecuteNonQuery();
        }
    }
}
