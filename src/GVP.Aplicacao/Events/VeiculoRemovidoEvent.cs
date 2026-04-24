using GVP.Aplicacao.Interfaces;

namespace GVP.Aplicacao.Events
{
    public class VeiculoRemovidoEvent : IEvent
    {
        public DateTime DataOcorrencia => DateTime.Now;
        public string Mensagem => "O veículo foi removido com sucesso.";
    }
}