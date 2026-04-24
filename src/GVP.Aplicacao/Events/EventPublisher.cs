using GerenciamentoVeiculos.Core.Application.Events;
using GVP.Aplicacao.Interfaces;

namespace GVP.Aplicacao.Events
{
    public class EventPublisher : IEventPublisher
    {
        public async Task<bool> PublicarEvento<TEvent>(TEvent @event) where TEvent : IEvent
        {
            try
            {
                // - enviar para fila (RabbitMQ, Kafka,ServiceBus)

                Console.WriteLine($"Evento publicado: {typeof(TEvent).Name}");

                return await Task.FromResult(true);

            }
            catch (Exception ex)
            {
                return await Task.FromResult(false);
            }
        }
    }
}
