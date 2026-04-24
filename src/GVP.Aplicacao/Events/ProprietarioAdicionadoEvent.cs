using GVP.Aplicacao.Interfaces;

namespace GVP.Aplicacao.Events
{
    public class ProprietarioAdicionadoEvent : IEvent
    {
        public DateTime DataOcorrencia => DateTime.Now;
        public string Mensagem => "O proprietário foi adicionado com sucesso.";
    }   
}