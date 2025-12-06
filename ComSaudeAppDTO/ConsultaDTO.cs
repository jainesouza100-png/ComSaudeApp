namespace ComSaudeAppDTO
{
    public class ConsultaDTO
    {
        public int IdConsulta { get; set; }
        public int AgendamentoId { get; set; }
        public virtual AgendamentoDTO? Agendamento { get; set; } // Ignorado no ADO.NET puro
        public string Diagnostico { get; set; }
        public string Receita { get; set; }
        public string Observacoes { get; set; }
    }
}
