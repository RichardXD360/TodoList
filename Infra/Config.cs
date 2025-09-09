using Application;
using Microsoft.Data.Sqlite;
using ModelsDTO.Model;

namespace Infra
{
    public class Config: IConfig
    {
        public SqliteConnection DB_CriarConexao()
        {
            SqliteConnection connection = new SqliteConnection("Data Source=todolist.db; Cache=Shared");
            return connection;
        }
        public void CriarTabela()
        {
            try
            {
                using var connection = DB_CriarConexao();
                connection.Open();
                using var cmd = connection.CreateCommand();
                cmd.CommandText = $@"
                CREATE TABLE IF NOT EXISTS TAREFAS
                (ID INTEGER PRIMARY KEY AUTOINCREMENT, 
                TITULO VARCHAR(3200), 
                DESCRICAO VARCHAR(3200), 
                STATUS INTEGER, 
                DATAABERTURA DATE, 
                DATAFINALIZACAO DATE)
            ";}
            catch
            {
                throw;
            }
        }
        public void DB_Insert(TarefaDTO tarefa)
        {
            CriarTabela();
            try
            {
                using var connection = DB_CriarConexao();
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = @$"
                    INSERT INTO TAREFAS(TITULO, DESCRICAO, STATUS, DATAABERTURA) 
                    VALUES            (@titulo, @descricao, @status, DATETIME('NOW', '-3 hours'))
                ";
                cmd.Parameters.AddWithValue("@titulo", tarefa.Titulo);
                cmd.Parameters.AddWithValue("@descricao", tarefa.Descricao);
                cmd.Parameters.AddWithValue("@status", tarefa.Status);
                cmd.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
        }
        public List<string> DB_Select_All_Tasks()
        {
            using var connection = DB_CriarConexao();
            connection.Open();
            using var cmd = connection.CreateCommand();

            cmd.CommandText = $@"
                SELECT ID, TITULO
                FROM TAREFAS
            ";
            List<string> tasks = [];
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string id = reader.GetString(reader.GetOrdinal("ID"));
                string titulo = reader.GetString(reader.GetOrdinal("TITULO"));
                tasks.Add(id);
                tasks.Add(titulo);
            }
            return tasks;
        }

        public void DB_Delete_Task(int id)
        {
            try
            {
                using var connection = DB_CriarConexao();
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = $@"
                DELETE FROM TAREFAS
                WHERE ID = @id
                ";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            catch
            {
                throw;
            }
        }
    }
}
