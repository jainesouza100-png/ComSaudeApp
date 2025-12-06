using ComSaudeAppDAL;
using ComSaudeAppDTO;
using System.Text.RegularExpressions;

namespace ComSaudeAppBLL
{
    public class UsuarioBLL
    {
        UsuarioDAL usuarioDAL = new();
        private readonly UsuarioDAL _usuarioDAL = new UsuarioDAL();

        // --- CADASTRAR ---
        public void CadastrarUsuario(UsuarioDTO usuario)
        {
            // 1. Validação básica (nome, email etc.)
            ValidarUsuario(usuario);

            // 2. Verificação de duplicidade (email ou CPF já cadastrados)
            if (_usuarioDAL.UsuarioExiste(usuario.Email, usuario.CPF))
                throw new Exception("Já existe um usuário cadastrado com este e-mail ou CPF.");

            // 3. Se chegou aqui, pode cadastrar
            _usuarioDAL.Cadastrar(usuario);
        }

        // --- ATUALIZAR ---
        public void AtualizarUsuario(UsuarioDTO usuario)
        {
            if (usuario.IdUsuario <= 0)
                throw new Exception("ID do usuário inválido para atualização.");

            _usuarioDAL.Atualizar(usuario);
        }

        // --- EXCLUIR ---
        public void ExcluirUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
                throw new Exception("ID do usuário inválido para exclusão.");

            _usuarioDAL.Excluir(idUsuario);
        }
        public List<TipoUsuarioDTO> GetTipoUsuario()
        {
            return usuarioDAL.GetTipoUsuario();
        }
        // --- BUSCAR POR ID ---
        public UsuarioDTO BuscarPorId(int idUsuario)
        {
            if (idUsuario <= 0)
                throw new Exception("ID do usuário inválido para busca.");

            return _usuarioDAL.BuscarPorId(idUsuario);
        }

        // --- LISTAR USUÁRIOS ---
        public List<UsuarioDTO> ListarUsuarios()
        {
            return _usuarioDAL.ListarUsuarios();
        }

        // --- LOGIN ---
        public UsuarioDTO Login(string email, string senha)
        {
            return _usuarioDAL.Autenticar(email, senha);
        }

        // --- VALIDAÇÃO ---
        private void ValidarUsuario(UsuarioDTO usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nome))
                throw new Exception("O nome do usuário é obrigatório.");

            if (string.IsNullOrWhiteSpace(usuario.Email))
                throw new Exception("O e-mail do usuário é obrigatório.");

            

            if (string.IsNullOrWhiteSpace(usuario.CPF))
                throw new Exception("O CPF do usuário é obrigatório.");

            
        }
    }
}
