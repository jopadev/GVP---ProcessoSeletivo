namespace GVP.Aplicacao.Dtos.Proprietario
{
    public class ProprietarioDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; }
        public string CPF { get; set; }
        public DateTime DataNascimento { get; set; }
    }
}
