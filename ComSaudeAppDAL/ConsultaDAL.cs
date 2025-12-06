using ComSaudeAppDTO;
using Microsoft.Data.SqlClient;


namespace ComSaudeAppDAL
{
    public class ConsultaDAL : Conexao 
    {
        // --- CADASTRAR (Create) ---
        public void Cadastrar(ConsultaDTO consulta)
        {
            try
            {
                Conectar();
                string query = @"INSERT INTO Consulta (AgendamentoId, Diagnostico, Receita, Observacoes) 
                             VALUES (@AgendamentoId, @Diagnostico, @Receita, @Observacoes)";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@AgendamentoId", consulta.AgendamentoId);
                command.Parameters.AddWithValue("@Diagnostico", (object)consulta.Diagnostico ?? DBNull.Value);
                command.Parameters.AddWithValue("@Receita", (object)consulta.Receita ?? DBNull.Value);
                command.Parameters.AddWithValue("@Observacoes", (object)consulta.Observacoes ?? DBNull.Value);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao cadastrar consulta. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- ATUALIZAR (Update) ---
        public void Atualizar(ConsultaDTO consulta)
        {
            try
            {
                Conectar();
                string query = @"UPDATE Consulta SET 
                                Diagnostico = @Diagnostico, Receita = @Receita, Observacoes = @Observacoes
                             WHERE IdConsulta = @IdConsulta";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Diagnostico", (object)consulta.Diagnostico ?? DBNull.Value);
                command.Parameters.AddWithValue("@Receita", (object)consulta.Receita ?? DBNull.Value);
                command.Parameters.AddWithValue("@Observacoes", (object)consulta.Observacoes ?? DBNull.Value);
                command.Parameters.AddWithValue("@IdConsulta", consulta.IdConsulta);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao atualizar consulta. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- EXCLUIR (Delete) ---
        public void Excluir(int idConsulta)
        {
            try
            {
                Conectar();
                string query = "DELETE FROM Consulta WHERE IdConsulta = @IdConsulta";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdConsulta", idConsulta);
                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao excluir consulta. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- BUSCAR POR ID (GetById) ---
        public ConsultaDTO BuscarPorId(int idConsulta)
        {
            ConsultaDTO consulta = null;
            try
            {
                Conectar();
                string query = "SELECT * FROM Consulta WHERE IdConsulta = @IdConsulta";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdConsulta", idConsulta);
                dataReader = command.ExecuteReader();

                if (dataReader.Read())
                {
                    consulta = MapConsultaFromReader(dataReader);
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao buscar consulta por ID. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return consulta;
        }

        // --- LISTAR CONSULTAS (GetAll) ---
        public List<ConsultaDTO> ListarConsultas()
        {
            List<ConsultaDTO> listaConsultas = new List<ConsultaDTO>();
            try
            {
                Conectar();
                string query = "SELECT * FROM Consulta ORDER BY IdConsulta DESC";
                command = new SqlCommand(query, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    listaConsultas.Add(MapConsultaFromReader(dataReader));
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar consultas. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return listaConsultas;
        }

        // Método auxiliar privado para mapear dados
        private ConsultaDTO MapConsultaFromReader(SqlDataReader reader)
        {
            return new ConsultaDTO
            {
                IdConsulta = Convert.ToInt32(reader["IdConsulta"]),
                AgendamentoId = Convert.ToInt32(reader["AgendamentoId"]),
                Diagnostico = reader["Diagnostico"] == DBNull.Value ? null : reader["Diagnostico"].ToString(),
                Receita = reader["Receita"] == DBNull.Value ? null : reader["Receita"].ToString(),
                Observacoes = reader["Observacoes"] == DBNull.Value ? null : reader["Observacoes"].ToString()
            };
        }
        public List<AgendamentoDTO> GetAgendamento()
        {
            List<AgendamentoDTO> agendamentos = new List<AgendamentoDTO>();

            try
            {
                Conectar();

                string sql = "SELECT IdAgendamento, NomePaciente FROM Agendamento";

                command = new SqlCommand(sql, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    agendamentos.Add(new AgendamentoDTO
                    {
                        IdAgendamento = Convert.ToInt32(dataReader["IdAgendamento"]),
                        NomePaciente = dataReader["NomePaciente"].ToString()
                       
                    });
                }

                return agendamentos;
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar medicos: {erro.Message}", erro);
            }
            finally
            {
                Desconectar();
            }
        }
    }

}
