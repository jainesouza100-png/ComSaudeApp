using ComSaudeAppDTO;
using Microsoft.Data.SqlClient;

namespace ComSaudeAppDAL
{
    public class PacienteDAL : Conexao 
    {
        // --- CADASTRAR (Create) ---
        public void Cadastrar(PacienteDTO paciente)
        {
            try
            {
                Conectar();
                string query = @"INSERT INTO Paciente (Nome, Email, Telefone, DataNascimento, CPF, Sexo, UrlFoto) 
                             VALUES (@Nome, @Email, @Telefone, @DataNascimento, @CPF, @Sexo, @UrlFoto)";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Nome", paciente.Nome);
                command.Parameters.AddWithValue("@Email", paciente.Email);
                command.Parameters.AddWithValue("@Telefone", (object)paciente.Telefone ?? DBNull.Value);
                command.Parameters.AddWithValue("@DataNascimento", paciente.DataNascimento);
                command.Parameters.AddWithValue("@CPF", paciente.CPF);
                command.Parameters.AddWithValue("@Sexo", paciente.Sexo);
                command.Parameters.AddWithValue("@UrlFoto", (object)paciente.UrlFoto ?? DBNull.Value);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao cadastrar paciente. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- ATUALIZAR (Update) ---
        public void Atualizar(PacienteDTO paciente)
        {
            try
            {
                Conectar();
                string query = @"UPDATE Paciente SET 
                                Nome = @Nome, Email = @Email, Telefone = @Telefone, 
                                DataNascimento = @DataNascimento, CPF = @CPF, Sexo = @Sexo, 
                                UrlFoto = @UrlFoto
                             WHERE IdPaciente = @IdPaciente";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Nome", paciente.Nome);
                command.Parameters.AddWithValue("@Email", paciente.Email);
                command.Parameters.AddWithValue("@Telefone", (object)paciente.Telefone ?? DBNull.Value);
                command.Parameters.AddWithValue("@DataNascimento", paciente.DataNascimento);
                command.Parameters.AddWithValue("@CPF", paciente.CPF);
                command.Parameters.AddWithValue("@Sexo", paciente.Sexo);
                command.Parameters.AddWithValue("@UrlFoto", (object)paciente.UrlFoto ?? DBNull.Value);
                command.Parameters.AddWithValue("@IdPaciente", paciente.IdPaciente);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao atualizar paciente. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- EXCLUIR (Delete) ---
        public void Excluir(int idPaciente)
        {
            try
            {
                Conectar();
                string query = "DELETE FROM Paciente WHERE IdPaciente = @IdPaciente";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdPaciente", idPaciente);
                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao excluir paciente. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- BUSCAR POR ID (GetById) ---
        public PacienteDTO BuscarPorId(int idPaciente)
        {
            PacienteDTO paciente = null;
            try
            {
                Conectar();
                string query = "SELECT * FROM Paciente WHERE IdPaciente = @IdPaciente";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdPaciente", idPaciente);
                dataReader = command.ExecuteReader();

                if (dataReader.Read())
                {
                    paciente = MapPacienteFromReader(dataReader);
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao buscar paciente por ID. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return paciente;
        }

        // --- LISTAR PACIENTES (GetAll) ---
        public List<PacienteDTO> ListarPacientes()
        {
            List<PacienteDTO> listaPacientes = new List<PacienteDTO>();
            try
            {
                Conectar();
                string query = "SELECT * FROM Paciente ORDER BY Nome";
                command = new SqlCommand(query, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    listaPacientes.Add(MapPacienteFromReader(dataReader));
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar pacientes. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return listaPacientes;
        }

        // Método auxiliar privado para mapear dados
        private PacienteDTO MapPacienteFromReader(SqlDataReader reader)
        {
            return new PacienteDTO
            {
                IdPaciente = Convert.ToInt32(reader["IdPaciente"]),
                Nome = reader["Nome"].ToString(),
                Email = reader["Email"].ToString(),
                Telefone = reader["Telefone"] == DBNull.Value ? null : reader["Telefone"].ToString(),
                DataNascimento = Convert.ToDateTime(reader["DataNascimento"]),
                CPF = reader["CPF"].ToString(),
                Sexo = reader["Sexo"].ToString(),
                UrlFoto = reader["UrlFoto"] == DBNull.Value ? null : reader["UrlFoto"].ToString()
            };
        }
    }

}
