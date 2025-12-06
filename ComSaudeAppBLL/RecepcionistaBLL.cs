using ComSaudeAppDAL;
using ComSaudeAppDTO;
using System.Text.RegularExpressions;


namespace ComSaudeAppBLL
{
    public class RecepcionistaBLL
    {
        private readonly RecepcionistaDAL _recepcionistaDAL = new RecepcionistaDAL();

        // --- CADASTRAR ---
        public void CadastrarRecepcionista(RecepcionistaDTO recepcionista)
        {
            ValidarRecepcionista(recepcionista);


            _recepcionistaDAL.Cadastrar(recepcionista);
        }

        // --- ATUALIZAR ---
        public void AtualizarRecepcionista(RecepcionistaDTO recepcionista)
        {
            if (recepcionista.IdRecepcionista <= 0)
            {
                throw new Exception("ID da recepcionista inválido para atualização.");
            }
            ValidarRecepcionista(recepcionista);

            _recepcionistaDAL.Atualizar(recepcionista);
        }

        // --- EXCLUIR ---
        public void ExcluirRecepcionista(int idRecepcionista)
        {
            if (idRecepcionista <= 0)
            {
                throw new Exception("ID da recepcionista inválido para exclusão.");
            }

            _recepcionistaDAL.Excluir(idRecepcionista);
        }

        // --- BUSCAR POR ID ---
        public RecepcionistaDTO BuscarPorId(int idRecepcionista)
        {
            if (idRecepcionista <= 0)
            {
                throw new Exception("ID da recepcionista inválido para busca.");
            }
            return _recepcionistaDAL.BuscarPorId(idRecepcionista);
        }

        // --- LISTAR RECEPCIONISTAS ---
        public List<RecepcionistaDTO> ListarRecepcionistas()
        {
            return _recepcionistaDAL.ListarRecepcionistas().OrderBy(r => r.Nome).ToList();
        }

        // Método auxiliar de validação (REGRAS DE NEGÓCIO)
        private void ValidarRecepcionista(RecepcionistaDTO recepcionista)
        {
            if (string.IsNullOrWhiteSpace(recepcionista.Nome))
                throw new Exception("O nome da recepcionista é obrigatório.");
            if (string.IsNullOrWhiteSpace(recepcionista.Email))
                throw new Exception("O e-mail da recepcionista é obrigatório.");
           
            if (string.IsNullOrWhiteSpace(recepcionista.CPF))
                throw new Exception("O CPF da recepcionista é obrigatório.");

        }
    }

}
