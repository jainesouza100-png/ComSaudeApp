using Microsoft.Data.SqlClient;
using System.Data;
using ComSaudeAppDTO;
using System;
using System.Collections.Generic;

namespace ComSaudeAppDAL
{
    public class RecepcionistaDAL : Conexao // Herda da sua classe base Conexao
    {
        // --- CADASTRAR (Create) ---
        public void Cadastrar(RecepcionistaDTO recepcionista)
        {
            try
            {
                Conectar();
                string query = @"INSERT INTO Recepcionista (Nome, Email, Telefone, DataNascimento, CPF, Sexo, UrlFoto, Turno) 
                             VALUES (@Nome, @Email, @Telefone, @DataNascimento, @CPF, @Sexo, @UrlFoto, @Turno)";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Nome", recepcionista.Nome);
                command.Parameters.AddWithValue("@Email", recepcionista.Email);
                command.Parameters.AddWithValue("@Telefone", (object)recepcionista.Telefone ?? DBNull.Value);
                command.Parameters.AddWithValue("@DataNascimento", recepcionista.DataNascimento);
                command.Parameters.AddWithValue("@CPF", recepcionista.CPF);
                command.Parameters.AddWithValue("@Sexo", recepcionista.Sexo);
                command.Parameters.AddWithValue("@UrlFoto", (object)recepcionista.UrlFoto ?? DBNull.Value);
                command.Parameters.AddWithValue("@Turno", (object)recepcionista.Turno ?? DBNull.Value);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao cadastrar recepcionista. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- ATUALIZAR (Update) ---
        public void Atualizar(RecepcionistaDTO recepcionista)
        {
            try
            {
                Conectar();
                string query = @"UPDATE Recepcionista SET 
                                Nome = @Nome, Email = @Email, Telefone = @Telefone, 
                                DataNascimento = @DataNascimento, CPF = @CPF, Sexo = @Sexo, 
                                UrlFoto = @UrlFoto, Turno = @Turno
                             WHERE IdRecepcionista = @IdRecepcionista";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Nome", recepcionista.Nome);
                command.Parameters.AddWithValue("@Email", recepcionista.Email);
                command.Parameters.AddWithValue("@Telefone", (object)recepcionista.Telefone ?? DBNull.Value);
                command.Parameters.AddWithValue("@DataNascimento", recepcionista.DataNascimento);
                command.Parameters.AddWithValue("@CPF", recepcionista.CPF);
                command.Parameters.AddWithValue("@Sexo", recepcionista.Sexo);
                command.Parameters.AddWithValue("@UrlFoto", (object)recepcionista.UrlFoto ?? DBNull.Value);
                command.Parameters.AddWithValue("@Turno", (object)recepcionista.Turno ?? DBNull.Value);
                command.Parameters.AddWithValue("@IdRecepcionista", recepcionista.IdRecepcionista);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao atualizar recepcionista. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- EXCLUIR (Delete) ---
        public void Excluir(int idRecepcionista)
        {
            try
            {
                Conectar();
                string query = "DELETE FROM Recepcionista WHERE IdRecepcionista = @IdRecepcionista";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdRecepcionista", idRecepcionista);
                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao excluir recepcionista. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- BUSCAR POR ID (GetById) ---
        public RecepcionistaDTO BuscarPorId(int idRecepcionista)
        {
            RecepcionistaDTO recepcionista = null;
            try
            {
                Conectar();
                string query = "SELECT * FROM Recepcionista WHERE IdRecepcionista = @IdRecepcionista";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdRecepcionista", idRecepcionista);
                dataReader = command.ExecuteReader();

                if (dataReader.Read())
                {
                    recepcionista = MapRecepcionistaFromReader(dataReader);
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao buscar recepcionista por ID. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return recepcionista;
        }

        // --- LISTAR RECEPCIONISTAS (GetAll) ---
        public List<RecepcionistaDTO> ListarRecepcionistas()
        {
            List<RecepcionistaDTO> listaRecepcionistas = new List<RecepcionistaDTO>();
            try
            {
                Conectar();
                string query = "SELECT * FROM Recepcionista ORDER BY Nome";
                command = new SqlCommand(query, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    listaRecepcionistas.Add(MapRecepcionistaFromReader(dataReader));
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar recepcionistas. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return listaRecepcionistas;
        }

        // Método auxiliar privado para mapear dados
        private RecepcionistaDTO MapRecepcionistaFromReader(SqlDataReader reader)
        {
            return new RecepcionistaDTO
            {
                IdRecepcionista = Convert.ToInt32(reader["IdRecepcionista"]),
                Nome = reader["Nome"].ToString(),
                Email = reader["Email"].ToString(),
                Telefone = reader["Telefone"] == DBNull.Value ? null : reader["Telefone"].ToString(),
                DataNascimento = Convert.ToDateTime(reader["DataNascimento"]),
                CPF = reader["CPF"].ToString(),
                Sexo = reader["Sexo"].ToString(),
                UrlFoto = reader["UrlFoto"] == DBNull.Value ? null : reader["UrlFoto"].ToString(),
                Turno = reader["Turno"] == DBNull.Value ? null : reader["Turno"].ToString()
            };
        }
    }

}
