using ComSaudeAppDTO;
using Microsoft.Data.SqlClient;

namespace ComSaudeAppDAL
{
    public class EspecialidadeDAL : Conexao 
    {
        // --- CADASTRAR (Create) ---
        public void Cadastrar(EspecialidadeDTO especialidade)
        {
            try
            {
                Conectar();
                string query = @"INSERT INTO Especialidades (Descricao) 
                             VALUES (@Descricao)";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Descricao", especialidade.Descricao);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao cadastrar especialidade. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- ATUALIZAR (Update) ---
        public void Atualizar(EspecialidadeDTO especialidade)
        {
            try
            {
                Conectar();
                string query = @"UPDATE Especialidades SET 
                                Descricao = @Descricao
                             WHERE IdEspecialidade = @IdEspecialidade";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Descricao", especialidade.Descricao);
                command.Parameters.AddWithValue("@IdEspecialidade", especialidade.IdEspecialidade);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao atualizar especialidade. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- EXCLUIR (Delete) ---
        public void Excluir(int idEspecialidade)
        {
            try
            {
                Conectar();
                string query = "DELETE FROM Especialidades WHERE IdEspecialidade = @IdEspecialidade";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdEspecialidade", idEspecialidade);
                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao excluir especialidade. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- BUSCAR POR ID (GetById) ---
        public EspecialidadeDTO BuscarPorId(int idEspecialidade)
        {
            EspecialidadeDTO especialidade = null;
            try
            {
                Conectar();
                string query = "SELECT * FROM Especialidades WHERE IdEspecialidade = @IdEspecialidade";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdEspecialidade", idEspecialidade);
                dataReader = command.ExecuteReader();

                if (dataReader.Read())
                {
                    especialidade = MapEspecialidadeFromReader(dataReader);
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao buscar especialidade por ID. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return especialidade;
        }

        // --- LISTAR ESPECIALIDADES (GetAll) ---
        public List<EspecialidadeDTO> ListarEspecialidades()
        {
            List<EspecialidadeDTO> listaEspecialidades = new List<EspecialidadeDTO>();
            try
            {
                Conectar();
                string query = "SELECT * FROM Especialidades ORDER BY Descricao";
                command = new SqlCommand(query, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    listaEspecialidades.Add(MapEspecialidadeFromReader(dataReader));
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar especialidades. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return listaEspecialidades;
        }

        // Método auxiliar privado para mapear dados
        private EspecialidadeDTO MapEspecialidadeFromReader(SqlDataReader reader)
        {
            return new EspecialidadeDTO
            {
                IdEspecialidade = Convert.ToInt32(reader["IdEspecialidade"]),
                Descricao = reader["Descricao"].ToString()
            };
        }
    }

}
