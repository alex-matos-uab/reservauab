using System.IO;
using Microsoft.Data.Sqlite;
using ReservaUAB.Modelos;

namespace ReservaUAB.Dados;

public enum ResultadoInsercao { Ok, TurnoOcupado, Erro }

public class ReservaRepositorio
{
    private readonly string _connString;

    public ReservaRepositorio()
    {
        var caminho = Path.Combine(AppContext.BaseDirectory, "reservas.db");
        _connString = $"Data Source={caminho}";
    }

    public void GarantirBanco()
    {
        using var conn = new SqliteConnection(_connString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS reservas (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                data TEXT NOT NULL,
                turno INTEGER NOT NULL,
                nome TEXT NOT NULL,
                finalidade TEXT,
                atendente TEXT,
                grupo_id TEXT,
                recorrente INTEGER NOT NULL DEFAULT 0,
                criado_em TEXT NOT NULL,
                UNIQUE(data, turno)
            );
            CREATE UNIQUE INDEX IF NOT EXISTS idx_reservas_data_turno ON reservas(data, turno);
            """;
        cmd.ExecuteNonQuery();
    }

    public List<Reserva> ListarPorData(string data)
    {
        var lista = new List<Reserva>();
        using var conn = new SqliteConnection(_connString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT id, data, turno, nome, finalidade, atendente, grupo_id, recorrente, criado_em
            FROM reservas WHERE data = $data ORDER BY turno
            """;
        cmd.Parameters.AddWithValue("$data", data);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Reserva
            {
                Id = reader.GetInt64(0),
                Data = reader.GetString(1),
                Turno = (int)reader.GetInt64(2),
                Nome = reader.GetString(3),
                Finalidade = reader.IsDBNull(4) ? "" : reader.GetString(4),
                Atendente = reader.IsDBNull(5) ? "" : reader.GetString(5),
                GrupoId = reader.IsDBNull(6) ? null : reader.GetString(6),
                Recorrente = reader.GetInt64(7) == 1,
                CriadoEm = reader.GetString(8)
            });
        }
        return lista;
    }

    public (int inseridos, List<string> falhas) InserirLote(List<Reserva> reservas)
    {
        int inseridos = 0;
        var falhas = new List<string>();
        using var conn = new SqliteConnection(_connString);
        conn.Open();
        using var tx = conn.BeginTransaction();
        foreach (var r in reservas)
        {
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = """
                    INSERT INTO reservas (data, turno, nome, finalidade, atendente, grupo_id, recorrente, criado_em)
                    VALUES ($data, $turno, $nome, $finalidade, $atendente, $grupo, $rec, $criado)
                    """;
                cmd.Parameters.AddWithValue("$data", r.Data);
                cmd.Parameters.AddWithValue("$turno", r.Turno);
                cmd.Parameters.AddWithValue("$nome", r.Nome);
                cmd.Parameters.AddWithValue("$finalidade", r.Finalidade);
                cmd.Parameters.AddWithValue("$atendente", r.Atendente);
                cmd.Parameters.AddWithValue("$grupo", (object?)r.GrupoId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("$rec", r.Recorrente ? 1 : 0);
                cmd.Parameters.AddWithValue("$criado", r.CriadoEm);
                cmd.ExecuteNonQuery();
                inseridos++;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                falhas.Add(r.Data);
            }
        }
        tx.Commit();
        return (inseridos, falhas);
    }

    public bool Apagar(long id)
    {
        try
        {
            using var conn = new SqliteConnection(_connString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM reservas WHERE id = $id";
            cmd.Parameters.AddWithValue("$id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
        catch { return false; }
    }
}