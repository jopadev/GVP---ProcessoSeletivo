using GVP.Aplicacao.Interfaces;

namespace GVP.Aplicacao.Events
{
    public class ProprietarioRemovidoEvent : IEvent
    {
        public DateTime DataOcorrencia => DateTime.Now;
        public string Mensagem => "O proprietário foi removido com sucesso.";
    }
}