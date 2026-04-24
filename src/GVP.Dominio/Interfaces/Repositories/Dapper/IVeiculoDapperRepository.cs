using GVP.Dominio.Entidades;

namespace GVP.Dominio.Interfaces.Repositories.Dapper
{
    public interface IVeiculoDapperRepositorio
    {
        Task<IEnumerable<Veiculo>> ObterTodos();
        Task<IEnumerable<Veiculo>> BuscarVeiculos(string? placa, string? modelo, string? proprietario);
    }
}
