using GVP.Dominio.Entidades;
using GVP.Dominio.Interfaces.Repositories;
using GVP.Dominio.Interfaces.Services;

namespace GVP.Dominio.Services
{
    public class VeiculoService : ServiceBase<Veiculo>, IVeiculoService
    {
        private readonly IVeiculoRepository _veiculoRepository;
        public VeiculoService(IVeiculoRepository veiculoRepository) : base(veiculoRepository)
        {
            _veiculoRepository = veiculoRepository;
        }

        public new async Task<Veiculo> ObterPorId(Guid id)
        {
            return await _veiculoRepository.ObterPorId(id);
        }

        public async Task<IEnumerable<Veiculo>> BuscarVeiculos(string? placa, string? modelo, string? proprietario)
        {
            return await _veiculoRepository.BuscarVeiculos(placa, modelo, proprietario);
        }
    }

}
