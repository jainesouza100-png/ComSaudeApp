using ComSaudeAppDTO;
using Microsoft.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ComSaudeAppDAL
{
    public class UsuarioDAL : Conexao
    {
        // --- CADASTRAR (Create) ---
        public void Cadastrar(UsuarioDTO usuario)
        {
            try
            {
                Conectar();
                string query = @"INSERT INTO Usuario (Nome, Email, Telefone, DataNascimento, CPF, Sexo, UrlFoto, Senha, TipoUsuarioId) 
                             VALUES (@Nome, @Email, @Telefone, @DataNascimento, @CPF, @Sexo, @UrlFoto, @Senha, @TipoUsuarioId)";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Nome", usuario.Nome);
                command.Parameters.AddWithValue("@Email", usuario.Email);
                command.Parameters.AddWithValue("@Telefone", (object)usuario.Telefone ?? DBNull.Value);
                command.Parameters.AddWithValue("@DataNascimento", usuario.DataNascimento);
                command.Parameters.AddWithValue("@CPF", usuario.CPF);
                command.Parameters.AddWithValue("@Sexo", usuario.Sexo);
                command.Parameters.AddWithValue("@UrlFoto", (object)usuario.UrlFoto ?? DBNull.Value);
                command.Parameters.AddWithValue("@Senha", usuario.Senha);
                command.Parameters.AddWithValue("@TipoUsuarioId", usuario.TipoUsuarioId);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao cadastrar usuário. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- ATUALIZAR (Update) ---
        public void Atualizar(UsuarioDTO usuario)
        {
            try
            {
                Conectar();
                string query = @"UPDATE Usuario SET 
                                Nome = @Nome, Email = @Email, Telefone = @Telefone, 
                                DataNascimento = @DataNascimento, CPF = @CPF, Sexo = @Sexo, 
                                UrlFoto = @UrlFoto, Senha = @Senha, TipoUsuarioId = @TipoUsuarioId
                             WHERE IdUsuario = @IdUsuario";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@Nome", usuario.Nome);
                command.Parameters.AddWithValue("@Email", usuario.Email);
                command.Parameters.AddWithValue("@Telefone", (object)usuario.Telefone ?? DBNull.Value);
                command.Parameters.AddWithValue("@DataNascimento", usuario.DataNascimento);
                command.Parameters.AddWithValue("@CPF", usuario.CPF);
                command.Parameters.AddWithValue("@Sexo", usuario.Sexo);
                command.Parameters.AddWithValue("@UrlFoto", (object)usuario.UrlFoto ?? DBNull.Value);
                command.Parameters.AddWithValue("@Senha", usuario.Senha);
                command.Parameters.AddWithValue("@TipoUsuarioId", usuario.TipoUsuarioId);
                command.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao atualizar usuário. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- EXCLUIR (Delete) ---
        public void Excluir(int idUsuario)
        {
            try
            {
                Conectar();
                string query = "DELETE FROM Usuario WHERE IdUsuario = @IdUsuario";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdUsuario", idUsuario);
                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao excluir usuário. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- BUSCAR POR ID (GetById) ---
        public UsuarioDTO BuscarPorId(int idUsuario)
        {
            UsuarioDTO usuario = null;
            try
            {
                Conectar();
                string query = "SELECT * FROM Usuario WHERE IdUsuario = @IdUsuario";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdUsuario", idUsuario);
                dataReader = command.ExecuteReader();

                if (dataReader.Read())
                {
                    usuario = MapUsuarioFromReader(dataReader);
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao buscar usuário por ID. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return usuario;
        }

        // --- LISTAR USUARIOS (GetAll) ---
        public List<UsuarioDTO> ListarUsuarios()
        {
            List<UsuarioDTO> listaUsuarios = new List<UsuarioDTO>();
            try
            {
                Conectar();
                string query = "SELECT * FROM Usuario ORDER BY Nome";
                command = new SqlCommand(query, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    listaUsuarios.Add(MapUsuarioFromReader(dataReader));
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar usuários. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return listaUsuarios;
        }

        // --- LOGIN (Autenticar por Email) ---
        public UsuarioDTO Autenticar(string email, string senha)
        {
            try
            {
                Conectar();
                command = new SqlCommand(
        "SELECT * FROM Usuario WHERE Email = @Email AND Senha = @Senha", conexao);

                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Senha", senha);
                dataReader = command.ExecuteReader();

                UsuarioDTO usuario = null;
                if (dataReader.Read())
                {
                    {
                        usuario = new UsuarioDTO();
                        usuario.Email = dataReader["Email"].ToString();
                        usuario.Senha = dataReader["Senha"].ToString();
                        usuario.TipoUsuarioId = (int)dataReader["TipoUsuarioId"];
                    }
                }
                return usuario;

            }
            catch (Exception erro)
            {

                throw new Exception(erro.Message);
            }
        }

        // Método auxiliar privado para mapear dados
        private UsuarioDTO MapUsuarioFromReader(SqlDataReader reader)
        {
            return new UsuarioDTO
            {
                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                Nome = reader["Nome"].ToString(),
                Email = reader["Email"].ToString(),
                Telefone = reader["Telefone"] == DBNull.Value ? null : reader["Telefone"].ToString(),
                DataNascimento = Convert.ToDateTime(reader["DataNascimento"]),
                CPF = reader["CPF"].ToString(),
                Sexo = reader["Sexo"].ToString(),
                UrlFoto = reader["UrlFoto"] == DBNull.Value ? null : reader["UrlFoto"].ToString(),
                Senha = reader["Senha"].ToString(), // Lembre-se que isto é o HASH da senha
                TipoUsuarioId = Convert.ToInt32(reader["TipoUsuarioId"])
            };
        }


        public bool UsuarioExiste(string email, string cpf)
        {
            try
            {
                Conectar();

                string query = @"SELECT COUNT(*) 
                         FROM Usuario
                         WHERE Email = @Email OR CPF = @CPF";

                using (SqlCommand cmd = new SqlCommand(query, conexao))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@CPF", cpf);

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao verificar se o usuário já existe: " + ex.Message);
            }
            finally
            {
                Desconectar();
            }
        }
        public List<TipoUsuarioDTO> GetTipoUsuario()
        {
            List<TipoUsuarioDTO> tipos = new List<TipoUsuarioDTO>();

            try
            {
                Conectar();
                string sql = "SELECT IdTipoUsuario, DescricaoTipoUsuario FROM TipoUsuario";
                command = new SqlCommand(sql, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    tipos.Add(new TipoUsuarioDTO
                    {
                        IdTipoUsuario = Convert.ToInt32(dataReader["IdTipoUsuario"]),
                        DescricaoTipoUsuario = dataReader["DescricaoTipoUsuario"].ToString()
                    });
                }

                return tipos;
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar tipos de usuário: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }




    }


}
