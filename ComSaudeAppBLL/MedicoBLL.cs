using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ComSaudeAppDAL;
using ComSaudeAppDTO;

namespace ComSaudeAppBLL
{
    /// <summary>
    /// Camada de negócio (Business Logic) para operações relacionadas a médicos.
    /// Valida dados e delega persistência para o DAL.
    /// </summary>
    public class MedicoBLL
    {
        MedicoDAL medicoDAL = new();
        private readonly MedicoDAL _medicoDAL = new MedicoDAL();

        // --- CADASTRAR ---
        public void CadastrarMedico(MedicoDTO medico)
        {
            ValidarMedico(medico);
            _medicoDAL.Cadastrar(medico);
        }

        // --- ATUALIZAR ---
        public void AtualizarMedico(MedicoDTO medico)
        {
            if (medico == null)
                throw new ArgumentNullException(nameof(medico));

            if (medico.IdMedico <= 0)
                throw new ArgumentException("ID do médico inválido para atualização.", nameof(medico.IdMedico));

            ValidarMedico(medico);
            _medicoDAL.Atualizar(medico);
        }

        // --- EXCLUIR ---
        public void ExcluirMedico(int idMedico)
        {
            if (idMedico <= 0)
                throw new ArgumentException("ID do médico inválido para exclusão.", nameof(idMedico));

            _medicoDAL.Excluir(idMedico);
        }

        // --- BUSCAR POR ID ---
        public MedicoDTO BuscarPorId(int idMedico)
        {
            if (idMedico <= 0)
                throw new ArgumentException("ID do médico inválido para busca.", nameof(idMedico));

            return _medicoDAL.BuscarPorId(idMedico);
        }

        // --- LISTAR (regra de negócio: ordenar por nome) ---
        public List<MedicoDTO> ListarMedicos()
        {
            var lista = _medicoDAL.ListarTodos() ?? new List<MedicoDTO>();
            return lista.OrderBy(m => m.Nome).ToList();
        }
        public List<EspecialidadeDTO> GetEspecialidade()
        {
            return medicoDAL.GetEspecialidade();
        }

        // --- VALIDAÇÕES (regras de negócio) ---
        private void ValidarMedico(MedicoDTO medico)
        {
            if (medico == null)
                throw new ArgumentNullException(nameof(medico));

            if (string.IsNullOrWhiteSpace(medico.Nome))
                throw new Exception("O nome do médico é obrigatório.");

            if (string.IsNullOrWhiteSpace(medico.Email))
                throw new Exception("O e-mail do médico é obrigatório.");

            if (!Regex.IsMatch(medico.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception("O formato do e-mail é inválido.");

            if (string.IsNullOrWhiteSpace(medico.CPF))
                throw new Exception("O CPF do médico é obrigatório.");

            if (medico.EspecialidadeId <= 0)
                throw new Exception("A especialidade do médico é obrigatória.");

            // validações adicionais que você quiser colocar:
            // - checar tamanho máximo de strings
            // - validar DataNascimento (se aplicável)
            // - validar formato do CPF com função específica
        }
    }
}
