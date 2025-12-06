using ComSaudeAppDTO;
using Microsoft.Data.SqlClient;

namespace ComSaudeAppDAL
{
    public class TipoUsuarioDAL : Conexao 
    {
        // --- CADASTRAR (Create) ---
        public void Cadastrar(TipoUsuarioDTO tipoUsuario)
        {
            try
            {
                Conectar();
                string query = @"INSERT INTO TipoUsuario (DescricaoTipoUsuario) 
                             VALUES (@DescricaoTipoUsuario)";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@DescricaoTipoUsuario", tipoUsuario.DescricaoTipoUsuario);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao cadastrar tipo de usuário. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- ATUALIZAR (Update) ---
        public void Atualizar(TipoUsuarioDTO tipoUsuario)
        {
            try
            {
                Conectar();
                string query = @"UPDATE TipoUsuario SET 
                                DescricaoTipoUsuario = @DescricaoTipoUsuario
                             WHERE IdTipoUsuario = @IdTipoUsuario";

                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@DescricaoTipoUsuario", tipoUsuario.DescricaoTipoUsuario);
                command.Parameters.AddWithValue("@IdTipoUsuario", tipoUsuario.IdTipoUsuario);

                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao atualizar tipo de usuário. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- EXCLUIR (Delete) ---
        public void Excluir(int idTipoUsuario)
        {
            try
            {
                Conectar();
                string query = "DELETE FROM TipoUsuario WHERE IdTipoUsuario = @IdTipoUsuario";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdTipoUsuario", idTipoUsuario);
                command.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao excluir tipo de usuário. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        // --- BUSCAR POR ID (GetById) ---
        public TipoUsuarioDTO BuscarPorId(int idTipoUsuario)
        {
            TipoUsuarioDTO tipoUsuario = null;
            try
            {
                Conectar();
                string query = "SELECT * FROM TipoUsuario WHERE IdTipoUsuario = @IdTipoUsuario";
                command = new SqlCommand(query, conexao);
                command.Parameters.AddWithValue("@IdTipoUsuario", idTipoUsuario);
                dataReader = command.ExecuteReader();

                if (dataReader.Read())
                {
                    tipoUsuario = MapTipoUsuarioFromReader(dataReader);
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao buscar tipo de usuário por ID. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return tipoUsuario;
        }

        // --- LISTAR TIPOS DE USUARIO (GetAll) ---
        public List<TipoUsuarioDTO> ListarTiposUsuario()
        {
            List<TipoUsuarioDTO> listaTipos = new List<TipoUsuarioDTO>();
            try
            {
                Conectar();
                string query = "SELECT IdTipoUsuario, DescricaoTipoUsuario FROM TipoUsuario ORDER BY DescricaoTipoUsuario";
                command = new SqlCommand(query, conexao);
                dataReader = command.ExecuteReader();

                while (dataReader.Read())
                {
                    listaTipos.Add(MapTipoUsuarioFromReader(dataReader));
                }
            }
            catch (Exception erro)
            {
                throw new Exception($"Erro ao listar tipos de usuário. Detalhes: {erro.Message}");
            }
            finally
            {
                Desconectar();
            }
            return listaTipos;
        }

        // Método auxiliar privado para mapear dados
        private TipoUsuarioDTO MapTipoUsuarioFromReader(SqlDataReader reader)
        {
            return new TipoUsuarioDTO
            {
                IdTipoUsuario = Convert.ToInt32(reader["IdTipoUsuario"]),
                DescricaoTipoUsuario = reader["DescricaoTipoUsuario"].ToString()
            };
        }
    }

}
