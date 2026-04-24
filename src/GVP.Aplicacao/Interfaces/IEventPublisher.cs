using GVP.Aplicacao.Interfaces;

namespace GerenciamentoVeiculos.Core.Application.Events
{
    public interface IEventPublisher
    {
        Task<bool> PublicarEvento<TEvent>(TEvent @event) where TEvent : IEvent;
    }
}
