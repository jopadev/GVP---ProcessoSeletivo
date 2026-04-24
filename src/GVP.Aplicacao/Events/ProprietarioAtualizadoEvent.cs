using GVP.Aplicacao.Interfaces;

namespace GVP.Aplicacao.Events
{
    public class ProprietarioAtualizadoEvent : IEvent
    {
        public DateTime DataOcorrencia => DateTime.Now;
        public string Mensagem => "O proprietário foi atualizado com sucesso.";
    }
}