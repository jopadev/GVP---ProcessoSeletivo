using GVP.Dominio.Entidades;

namespace GVP.Dominio.Interfaces.Repositories
{
    public interface IVeiculoRepository : IRepository<Veiculo>
    {
        new Task<Veiculo> ObterPorId(Guid id);
        Task<IEnumerable<Veiculo>> BuscarVeiculos(string? placa, string? modelo, string? proprietario);
    }
}
