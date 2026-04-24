using GVP.Dominio.Entidades;
using GVP.Dominio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GVP.Infraestrutura.Data.Repositories
{
    public class ProprietarioRepository : Repository<Proprietario>, IProprietarioRepository
    {

        private readonly GVPContexto _gvpContexto;
        public ProprietarioRepository(GVPContexto gvpContexto) : base(gvpContexto)
        {
            _gvpContexto = gvpContexto;
        }

        public async Task<bool> ExisteVeiculoAssociado(Guid proprietarioId)
        {
            return await _gvpContexto.Set<Veiculo>().AnyAsync(x=>x.Proprietario.Id == proprietarioId);
        }

    }
}
