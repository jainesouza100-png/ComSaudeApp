using ComSaudeAppDAL;
using ComSaudeAppDTO;

namespace ComSaudeAppBLL
{
    public class AgendamentoBLL
    {
        AgendamentoDAL agendamentoDAL = new();
        private readonly AgendamentoDAL _agendamentoDAL = new AgendamentoDAL();

        // --- CADASTRAR ---
        public void CadastrarAgendamento(AgendamentoDTO agendamento)
        {
            ValidarAgendamento(agendamento);

            if (agendamento.DataHora < DateTime.Now)
            {
                throw new Exception("Não é possível agendar consultas para o passado.");
            }

            _agendamentoDAL.Cadastrar(agendamento);
        }

        // --- ATUALIZAR ---
        public void AtualizarAgendamento(AgendamentoDTO agendamento)
        {
            if (agendamento.IdAgendamento <= 0)
                throw new Exception("ID do agendamento inválido para atualização.");

            ValidarAgendamento(agendamento);


            _agendamentoDAL.Atualizar(agendamento);
        }

        // --- EXCLUIR ---
        public void ExcluirAgendamento(int idAgendamento)
        {
            if (idAgendamento <= 0)
                throw new Exception("ID do agendamento inválido para exclusão.");


            _agendamentoDAL.Excluir(idAgendamento);
        }

        // --- BUSCAR POR ID ---
        public AgendamentoDTO BuscarPorId(int idAgendamento)
        {
            if (idAgendamento <= 0)
                throw new Exception("ID do agendamento inválido para busca.");

            return _agendamentoDAL.BuscarPorId(idAgendamento);
        }

        // --- LISTAR AGENDAMENTOS ---
        public List<AgendamentoDTO> ListarAgendamentos()
        {

            return _agendamentoDAL.ListarAgendamentos();
        }
        public List<MedicoDTO> GetMedico()
        {
            return agendamentoDAL.GetMedico();
        }

        // Método auxiliar de validação (REGRAS DE NEGÓCIO)
        private void ValidarAgendamento(AgendamentoDTO agendamento)
        {
            if (string.IsNullOrWhiteSpace(agendamento.NomePaciente))
                throw new Exception("O nome do paciente é obrigatório.");
            if (agendamento.MedicoId <= 0)
                throw new Exception("O médico é obrigatório.");
            if (string.IsNullOrWhiteSpace(agendamento.NomeRecepcionista))
                throw new Exception("O nome da recepcionista é obrigatório.");
            if (agendamento.DataHora == DateTime.MinValue)
                throw new Exception("A data e hora do agendamento são inválidos.");
        }
    }

}
