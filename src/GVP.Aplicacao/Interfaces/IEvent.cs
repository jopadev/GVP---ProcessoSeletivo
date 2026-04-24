namespace GVP.Aplicacao.Interfaces
{
    public interface IEvent
    {
        DateTime DataOcorrencia { get; }
        string Mensagem { get; }
    }
}
