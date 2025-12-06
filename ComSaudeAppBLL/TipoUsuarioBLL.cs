using ComSaudeAppDAL;
using ComSaudeAppDTO;

namespace ComSaudeAppBLL
{
    public class TipoUsuarioBLL
    {
        private readonly TipoUsuarioDAL _tipoUsuarioDAL = new TipoUsuarioDAL();

        // --- CADASTRAR ---
        public void CadastrarTipoUsuario(TipoUsuarioDTO tipoUsuario)
        {
            ValidarTipoUsuario(tipoUsuario);

            // Lógica de Negócio: Verificar unicidade da descrição
            var listaExistente = _tipoUsuarioDAL.ListarTiposUsuario();
            if (listaExistente.Any(t => t.DescricaoTipoUsuario.Equals(tipoUsuario.DescricaoTipoUsuario, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception($"O tipo de usuário '{tipoUsuario.DescricaoTipoUsuario}' já existe.");
            }

            _tipoUsuarioDAL.Cadastrar(tipoUsuario);
        }

        // --- ATUALIZAR ---
        public void AtualizarTipoUsuario(TipoUsuarioDTO tipoUsuario)
        {
            if (tipoUsuario.IdTipoUsuario <= 0)
            {
                throw new Exception("ID do tipo de usuário inválido para atualização.");
            }
            ValidarTipoUsuario(tipoUsuario);

            // Lógica de Negócio: Verificar unicidade, excluindo o próprio item da checagem
            var listaExistente = _tipoUsuarioDAL.ListarTiposUsuario();
            if (listaExistente.Any(t => t.DescricaoTipoUsuario.Equals(tipoUsuario.DescricaoTipoUsuario, StringComparison.OrdinalIgnoreCase) && t.IdTipoUsuario != tipoUsuario.IdTipoUsuario))
            {
                throw new Exception($"O tipo de usuário '{tipoUsuario.DescricaoTipoUsuario}' já existe.");
            }

            _tipoUsuarioDAL.Atualizar(tipoUsuario);
        }

        // --- EXCLUIR ---
        public void ExcluirTipoUsuario(int idTipoUsuario)
        {
            if (idTipoUsuario <= 0)
            {
                throw new Exception("ID do tipo de usuário inválido para exclusão.");
            }
            _tipoUsuarioDAL.Excluir(idTipoUsuario);
        }

        // --- BUSCAR POR ID ---
        public TipoUsuarioDTO BuscarPorId(int idTipoUsuario)
        {
            if (idTipoUsuario <= 0)
            {
                throw new Exception("ID do tipo de usuário inválido para busca.");
            }
            return _tipoUsuarioDAL.BuscarPorId(idTipoUsuario);
        }

        // --- LISTAR TIPOS DE USUARIO ---
        public List<TipoUsuarioDTO> ListarTiposUsuario()
        {
            return _tipoUsuarioDAL.ListarTiposUsuario();
        }

        // Método auxiliar de validação (REGRAS DE NEGÓCIO)
        private void ValidarTipoUsuario(TipoUsuarioDTO tipoUsuario)
        {
            if (string.IsNullOrWhiteSpace(tipoUsuario.DescricaoTipoUsuario))
                throw new Exception("A descrição do tipo de usuário é obrigatória.");
        }
    }

}
