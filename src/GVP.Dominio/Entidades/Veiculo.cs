namespace GVP.Dominio.Entidades
{
    public class Veiculo
    {
        public Guid Id { get; set; }
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public Guid ProprietarioId { get; set; }
        public virtual Proprietario Proprietario { get; set; }
    }

}
