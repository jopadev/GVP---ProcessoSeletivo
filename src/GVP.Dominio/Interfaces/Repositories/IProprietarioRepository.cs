using GVP.Dominio.Entidades;

namespace GVP.Dominio.Interfaces.Repositories
{
    public interface IProprietarioRepository : IRepository<Proprietario>
    {
        Task<bool> ExisteVeiculoAssociado(Guid proprietarioId);
    }
}
