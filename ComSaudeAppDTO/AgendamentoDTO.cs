namespace ComSaudeAppDTO
{
    public class AgendamentoDTO
    {
        public int IdAgendamento { get; set; }
        public string NomePaciente { get; set; }
        public int MedicoId { get; set; }
        public virtual MedicoDTO? Medico { get; set; } // Propriedade virtual ignorada no ADO.NET puro
        public string NomeRecepcionista { get; set; } 
        public DateTime DataHora { get; set; }
        public string Motivo { get; set; }
    }
}
