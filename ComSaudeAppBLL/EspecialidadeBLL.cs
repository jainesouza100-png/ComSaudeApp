using ComSaudeAppDAL;
using ComSaudeAppDTO;

namespace ComSaudeAppBLL
{

    public class EspecialidadeBLL
    {
        private readonly EspecialidadeDAL _especialidadeDAL = new EspecialidadeDAL();

        // --- CADASTRAR ---
        public void CadastrarEspecialidade(EspecialidadeDTO especialidade)
        {
            ValidarEspecialidade(especialidade);

            // Lógica de Negócio: Verificar se a descrição já existe para evitar duplicatas
            var listaExistente = _especialidadeDAL.ListarEspecialidades();
            if (listaExistente.Any(e => e.Descricao.Equals(especialidade.Descricao, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception($"A especialidade '{especialidade.Descricao}' já existe.");
            }

            _especialidadeDAL.Cadastrar(especialidade);
        }

        // --- ATUALIZAR ---
        public void AtualizarEspecialidade(EspecialidadeDTO especialidade)
        {
            if (especialidade.IdEspecialidade <= 0)
            {
                throw new Exception("ID da especialidade inválido para atualização.");
            }
            ValidarEspecialidade(especialidade);

            // Lógica de Negócio: Verificar duplicidade, excluindo o próprio item da checagem
            var listaExistente = _especialidadeDAL.ListarEspecialidades();
            if (listaExistente.Any(e => e.Descricao.Equals(especialidade.Descricao, StringComparison.OrdinalIgnoreCase) && e.IdEspecialidade != especialidade.IdEspecialidade))
            {
                throw new Exception($"A especialidade '{especialidade.Descricao}' já existe.");
            }

            _especialidadeDAL.Atualizar(especialidade);
        }

        // --- EXCLUIR ---
        public void ExcluirEspecialidade(int idEspecialidade)
        {
            if (idEspecialidade <= 0)
            {
                throw new Exception("ID da especialidade inválido para exclusão.");
            }

            _especialidadeDAL.Excluir(idEspecialidade);
        }

        // --- BUSCAR POR ID ---
        public EspecialidadeDTO BuscarPorId(int idEspecialidade)
        {
            if (idEspecialidade <= 0)
            {
                throw new Exception("ID da especialidade inválido para busca.");
            }
            return _especialidadeDAL.BuscarPorId(idEspecialidade);
        }

        // --- LISTAR ESPECIALIDADES ---
        public List<EspecialidadeDTO> ListarEspecialidades()
        {
            return _especialidadeDAL.ListarEspecialidades();
        }

        // Método auxiliar de validação (REGRAS DE NEGÓCIO)
        private void ValidarEspecialidade(EspecialidadeDTO especialidade)
        {
            if (string.IsNullOrWhiteSpace(especialidade.Descricao))
                throw new Exception("A descrição da especialidade é obrigatória.");

            if (especialidade.Descricao.Length > 100)
                throw new Exception("A descrição deve ter no máximo 100 caracteres.");
        }
    }

}
