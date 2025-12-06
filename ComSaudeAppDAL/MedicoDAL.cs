using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using ComSaudeAppDTO;

namespace ComSaudeAppDAL
{
    public class MedicoDAL : Conexao // Herda da sua classe base Conexao
    {
        // --- CADASTRAR (Create) ---
        public void Cadastrar(MedicoDTO medico)
        {
            try
            {
                Conectar();
                string query = @"INSERT INTO Medico (Nome, Email, Telefone, DataNascimento, CPF, Sexo, UrlFoto, EspecialidadeId) 
                                 VALUES (@Nome, @Email, @Telefone, @DataNascimento, @CPF, @Sexo, @UrlFoto, @EspecialidadeId)";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Nome", medico.Nome);
                command.Parameters.AddWithValue("@Email", medico.Email);
                command.Parameters.AddWithValue("@Telefone", (object)medico.Telefone ?? DBNull.Value);
                command.Parameters.AddWithValue("@DataNascimento", medico.DataNascimento);
                command.Parameters.AddWithValue("@CPF", medico.CPF);
                command.Parameters.AddWithValue("@Sexo", medico.Sexo);
                command.Parameters.AddWithValue("@UrlFoto", (object)medico.UrlFoto ?? DBNull.Value);
                command.Parameters.AddWithValue("@EspecialidadeId", medico.EspecialidadeId);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao cadastrar médico. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- ATUALIZAR (Update) ---
        public void Atualizar(MedicoDTO medico)
        {
            try
            {
                Conectar();
                string query = @"UPDATE Medico SET 
                                    Nome = @Nome, Email = @Email, Telefone = @Telefone, 
                                    DataNascimento = @DataNascimento, CPF = @CPF, Sexo = @Sexo, 
                                    UrlFoto = @UrlFoto, EspecialidadeId = @EspecialidadeId
                                 WHERE IdMedico = @IdMedico";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Nome", medico.Nome);
                command.Parameters.AddWithValue("@Email", medico.Email);
                command.Parameters.AddWithValue("@Telefone", (object)medico.Telefone ?? DBNull.Value);
                command.Parameters.AddWithValue("@DataNascimento", medico.DataNascimento);
                command.Parameters.AddWithValue("@CPF", medico.CPF);
                command.Parameters.AddWithValue("@Sexo", medico.Sexo);
                command.Parameters.AddWithValue("@UrlFoto", (object)medico.UrlFoto ?? DBNull.Value);
                command.Parameters.AddWithValue("@EspecialidadeId", medico.EspecialidadeId);
                command.Parameters.AddWithValue("@IdMedico", medico.IdMedico);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao atualizar médico. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- EXCLUIR (Delete) ---
        public void Excluir(int idMedico)
        {
            try
            {
                Conectar();
                string query = "DELETE FROM Medico WHERE IdMedico = @IdMedico";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdMedico", idMedico);
                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao excluir médico. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- BUSCAR POR ID (GetById) ---
        public MedicoDTO BuscarPorId(int idMedico)
        {
            MedicoDTO medico = null;
            try
            {
                Conectar();
                string query = "SELECT * FROM Medico WHERE IdMedico = @IdMedico";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdMedico", idMedico);
                dataReader = command.ExecuteReader();

                if (dataReader.Read())
                {
                    medico = MapMedicoFromReader(dataReader);
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao buscar médico por ID. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return medico;
        }

        // --- LISTAR TODOS OS MÉDICOS (GetAll) ---
        public List<MedicoDTO> ListarTodos()
        {
            List<MedicoDTO> listaMedicos = new List<MedicoDTO>();
            try
            {
                Conectar();
                string query = "SELECT IdMedico, Nome, Email, Telefone, DataNascimento, CPF, Sexo, UrlFoto, EspecialidadeId FROM Medico ORDER BY Nome";
                command = new SqlCommand(query, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    listaMedicos.Add(MapMedicoFromReader(dataReader));
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar médicos. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return listaMedicos;
        }

        // Método auxiliar privado para mapear dados
        private MedicoDTO MapMedicoFromReader(SqlDataReader reader)
        {
            return new MedicoDTO
            {
                IdMedico = Convert.ToInt32(reader["IdMedico"]),
                Nome = reader["Nome"]?.ToString(),
                Email = reader["Email"]?.ToString(),
                Telefone = reader["Telefone"] == DBNull.Value ? null : reader["Telefone"].ToString(),
                DataNascimento = reader["DataNascimento"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["DataNascimento"]),
                CPF = reader["CPF"]?.ToString(),
                Sexo = reader["Sexo"]?.ToString(),
                UrlFoto = reader["UrlFoto"] == DBNull.Value ? null : reader["UrlFoto"].ToString(),
                EspecialidadeId = reader["EspecialidadeId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["EspecialidadeId"])
            };
        }
        public List<EspecialidadeDTO> GetEspecialidade()
        {
            List<EspecialidadeDTO> especialidades = new List<EspecialidadeDTO>();

            try
            {
                Conectar();

                string sql = "SELECT IdEspecialidade, Descricao FROM Especialidade";

                command = new SqlCommand(sql, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    especialidades.Add(new EspecialidadeDTO
                    {
                        IdEspecialidade = Convert.ToInt32(dataReader["IdEspecialidade"]),
                        Descricao = dataReader["Descricao"].ToString()
                    });
                }

                return especialidades;
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar especialidades: {erro.Message}", erro);
            }
            finally
            {
                Desconectar();
            }
        }

    }
}
