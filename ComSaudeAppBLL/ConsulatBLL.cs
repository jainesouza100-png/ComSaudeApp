using ComSaudeAppDAL;
using ComSaudeAppDTO;

namespace ComSaudeAppBLL
{
   public class ConsultaBLL
    {
        ConsultaDAL consultaDAL = new();
       
        private readonly ConsultaDAL _consultaDAL = new ConsultaDAL();
       
        // --- CADASTRAR ---
        public void CadastrarConsulta(ConsultaDTO consulta)
        {
            ValidarConsulta(consulta);
            _consultaDAL.Cadastrar(consulta);
        }

        // --- ATUALIZAR ---
        public void AtualizarConsulta(ConsultaDTO consulta)
        {
            if (consulta.IdConsulta <= 0)
                throw new Exception("ID da consulta inválido para atualização.");

            _consultaDAL.Atualizar(consulta);
        }

        // --- EXCLUIR ---
        public void ExcluirConsulta(int idConsulta)
        {
            if (idConsulta <= 0)
                throw new Exception("ID da consulta inválido para exclusão.");
            _consultaDAL.Excluir(idConsulta);
        }

        // --- BUSCAR POR ID ---
        public ConsultaDTO BuscarPorId(int idConsulta)
        {
            if (idConsulta <= 0)
                throw new Exception("ID da consulta inválido para buscaR.");

            return _consultaDAL.BuscarPorId(idConsulta);
        }

        // --- LISTAR CONSULTAS ---
        public List<ConsultaDTO> ListarConsultas()
        { 
            return _consultaDAL.ListarConsultas();
        }
        public List<AgendamentoDTO> GetAgendamento()
        {
            return consultaDAL.GetAgendamento();
        }
        // Método auxiliar de validação (REGRAS DE NEGÓCIO)
        private void ValidarConsulta(ConsultaDTO consulta)
        {
            if (consulta.AgendamentoId <= 0)
                throw new Exception("O agendamento relacionado à consulta é obrigatório.");
        }
    }

}
