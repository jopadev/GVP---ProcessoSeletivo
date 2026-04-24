using GVP.Dominio.Entidades;
using GVP.Dominio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GVP.Infraestrutura.Data.Repositories
{
    public class VeiculoRepository : Repository<Veiculo>, IVeiculoRepository
    {
        private readonly GVPContexto _gvpContext;

        public VeiculoRepository(GVPContexto gvpContexto) : base(gvpContexto)
        {
            _gvpContext = gvpContexto;
        }

        public async Task<Veiculo> ObterPorId(Guid id)
        {
            return await _gvpContext.Set<Veiculo>().Include(x => x.Proprietario).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Veiculo>> BuscarVeiculos(string? placa, string? modelo, string? proprietario)
        {
            return await _gvpContext.Set<Veiculo>().Where(
                x => x.Placa.Equals(placa) ||
                x.Modelo.Equals(placa) ||
                x.Proprietario.Nome.Equals(proprietario)).AsNoTracking().ToListAsync();
        }
    }
}
