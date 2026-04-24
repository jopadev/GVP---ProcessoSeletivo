
using GVP.Dominio.Entidades;

namespace GVP.Dominio.Interfaces.Services
{
    public interface IVeiculoService : IServiceBase<Veiculo> 
    {
        new Task<Veiculo> ObterPorId(Guid id);
        Task<IEnumerable<Veiculo>> BuscarVeiculos(string? placa, string? modelo, string? proprietario);
    }
}
