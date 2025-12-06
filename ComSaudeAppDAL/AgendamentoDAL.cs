using ComSaudeAppDTO;
using Microsoft.Data.SqlClient;

namespace ComSaudeAppDAL
{
    public class AgendamentoDAL : Conexao // Herda da sua classe base Conexao
    {
        // --- CADASTRAR (Create) ---
        public void Cadastrar(AgendamentoDTO agendamento)
        {
            try
            {
                Conectar();
                string query = @"INSERT INTO Agendamento (NomePaciente, MedicoId, NomeRecepcionista, DataHora, Motivo) 
                             VALUES (@NomePaciente, @MedicoId, @NomeRecepcionista, @DataHora, @Motivo)";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@NomePaciente", agendamento.NomePaciente);
                command.Parameters.AddWithValue("@MedicoId", agendamento.MedicoId);
                command.Parameters.AddWithValue("@NomeRecepcionista", agendamento.NomeRecepcionista);
                command.Parameters.AddWithValue("@DataHora", agendamento.DataHora);
                command.Parameters.AddWithValue("@Motivo", (object)agendamento.Motivo ?? DBNull.Value);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao cadastrar agendamento. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- ATUALIZAR (Update) ---
        public void Atualizar(AgendamentoDTO agendamento)
        {
            try
            {
                Conectar();
                string query = @"UPDATE Agendamento SET 
                                NomePaciente = @NomePaciente, MedicoId = @MedicoId, 
                                NomeRecepcionista = @NomeRecepcionista, DataHora = @DataHora, Motivo = @Motivo
                             WHERE IdAgendamento = @IdAgendamento";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@NomePaciente", agendamento.NomePaciente);
                command.Parameters.AddWithValue("@MedicoId", agendamento.MedicoId);
                command.Parameters.AddWithValue("@NomeRecepcionista", agendamento.NomeRecepcionista);
                command.Parameters.AddWithValue("@DataHora", agendamento.DataHora);
                command.Parameters.AddWithValue("@Motivo", (object)agendamento.Motivo ?? DBNull.Value);
                command.Parameters.AddWithValue("@IdAgendamento", agendamento.IdAgendamento);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao atualizar agendamento. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- EXCLUIR (Delete) ---
        public void Excluir(int idAgendamento)
        {
            try
            {
                Conectar();
                string query = "DELETE FROM Agendamento WHERE IdAgendamento = @IdAgendamento";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdAgendamento", idAgendamento);
                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao excluir agendamento. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- BUSCAR POR ID (GetById) ---
        public AgendamentoDTO BuscarPorId(int idAgendamento)
        {
            AgendamentoDTO agendamento = null;
            try
            {
                Conectar();
                string query = "SELECT * FROM Agendamento WHERE IdAgendamento = @IdAgendamento";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdAgendamento", idAgendamento);
                dataReader = command.ExecuteReader();

                if (dataReader.Read())
                {
                    agendamento = MapAgendamentoFromReader(dataReader);
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao buscar agendamento por ID. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return agendamento;
        }

        // --- LISTAR AGENDAMENTOS (GetAll) ---
        public List<AgendamentoDTO> ListarAgendamentos()
        {
            List<AgendamentoDTO> listaAgendamentos = new List<AgendamentoDTO>();
            try
            {
                Conectar();
                // Ordena por data e hora futura, por exemplo
                string query = "SELECT * FROM Agendamento ORDER BY DataHora DESC";
                command = new SqlCommand(query, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    listaAgendamentos.Add(MapAgendamentoFromReader(dataReader));
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar agendamentos. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return listaAgendamentos;
        }

        // Método auxiliar privado para mapear dados
        private AgendamentoDTO MapAgendamentoFromReader(SqlDataReader reader)
        {
            return new AgendamentoDTO
            {
                IdAgendamento = Convert.ToInt32(reader["IdAgendamento"]),
                NomePaciente = reader["NomePaciente"].ToString(),
                MedicoId = Convert.ToInt32(reader["MedicoId"]),
                NomeRecepcionista = reader["NomeRecepcionista"].ToString(),
                DataHora = Convert.ToDateTime(reader["DataHora"]),
                Motivo = reader["Motivo"] == DBNull.Value ? null : reader["Motivo"].ToString()
            };
        }
        public List<MedicoDTO> GetMedico()
        {
            List<MedicoDTO> medicos = new List<MedicoDTO>();

            try
            {
                Conectar();

                string sql = "SELECT IdMedico, Nome, EspecialidadeId FROM Medico";

                command = new SqlCommand(sql, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    medicos.Add(new MedicoDTO
                    {
                        IdMedico = Convert.ToInt32(dataReader["IdMedico"]),
                        Nome = dataReader["Nome"].ToString(),
                        EspecialidadeId= Convert.ToInt32(dataReader["EspecialidadeId"])
                    });
                }

                return medicos;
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
