namespace ComSaudeAppDTO
{
    public class RecepcionistaDTO
    {
        public int IdRecepcionista { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public DateTime DataNascimento { get; set; }
        public string CPF { get; set; }
        public string Sexo { get; set; }
        public string? UrlFoto { get; set; }
        public string Turno { get; set; }
    }
}
