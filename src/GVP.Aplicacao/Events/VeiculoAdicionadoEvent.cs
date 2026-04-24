using GVP.Aplicacao.Interfaces;

namespace GVP.Aplicacao.Events
{
    public class VeiculoAdicionadoEvent : IEvent
    {
        public DateTime DataOcorrencia => DateTime.Now;
        public string Mensagem => "O veículo foi adicionado com sucesso.";
    }
}