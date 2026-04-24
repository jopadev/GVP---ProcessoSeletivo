
using GVP.Dominio.Entidades;

namespace GVP.Dominio.Interfaces.Services
{
    public interface IProprietarioService : IServiceBase<Proprietario> {
        Task<bool> ExisteVeiculoAssociado(Guid proprietarioId);
    }
    

}
