namespace GVP.Aplicacao.Dtos.Veiculo
{
    public class VeiculoDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public Guid ProprietarioId { get; set; }
    }
}
