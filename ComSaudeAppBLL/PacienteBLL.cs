using ComSaudeAppDAL;
using ComSaudeAppDTO;
using System.Text.RegularExpressions;

namespace ComSaudeAppBLL
{
    public class PacienteBLL
    {
        private readonly PacienteDAL _pacienteDAL = new PacienteDAL();

        // --- CADASTRAR ---
        public void CadastrarPaciente(PacienteDTO paciente)
        {
            ValidarPaciente(paciente);

            _pacienteDAL.Cadastrar(paciente);
        }

        // --- ATUALIZAR ---
        public void AtualizarPaciente(PacienteDTO paciente)
        {
            if (paciente.IdPaciente <= 0)
            {
                throw new Exception("ID do paciente inválido para atualização.");
            }
            ValidarPaciente(paciente);

            _pacienteDAL.Atualizar(paciente);
        }

        // --- EXCLUIR ---
        public void ExcluirPaciente(int idPaciente)
        {
            if (idPaciente <= 0)
            {
                throw new Exception("ID do paciente inválido para exclusão.");
            }

            _pacienteDAL.Excluir(idPaciente);
        }

        // --- BUSCAR POR ID ---
        public PacienteDTO BuscarPorId(int idPaciente)
        {
            if (idPaciente <= 0)
            {
                throw new Exception("ID do paciente inválido para busca.");
            }
            return _pacienteDAL.BuscarPorId(idPaciente);
        }

        // --- LISTAR PACIENTES ---
        public List<PacienteDTO> ListarPacientes()
        {
            // Regra de Negócio: Ordenar a lista por nome antes de retornar para a UI
            return _pacienteDAL.ListarPacientes().OrderBy(p => p.Nome).ToList();
        }

        // Método auxiliar de validação (REGRAS DE NEGÓCIO)
        private void ValidarPaciente(PacienteDTO paciente)
        {
            
            
            

        }
    }

}
