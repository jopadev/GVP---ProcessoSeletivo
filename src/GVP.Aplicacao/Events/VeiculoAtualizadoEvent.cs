using GVP.Aplicacao.Interfaces;

namespace GVP.Aplicacao.Events
{
    public class VeiculoAtualizadoEvent : IEvent
    {
        public DateTime DataOcorrencia => DateTime.Now;
        public string Mensagem => "O veículo foi atualizado com sucesso.";
    }
}