using GVP.Dominio.Entidades;
using GVP.Dominio.Interfaces.Repositories;
using GVP.Dominio.Interfaces.Services;

namespace GVP.Dominio.Services
{
    public class ProprietarioService : ServiceBase<Proprietario>, IProprietarioService
    {
        private readonly IProprietarioRepository _propretarioRepository;

        public ProprietarioService(IProprietarioRepository propretarioRepository) : base(propretarioRepository)
        {
            _propretarioRepository = propretarioRepository;
        }

        public async Task<bool> ExisteVeiculoAssociado(Guid proprietarioId)
        {
            return await _propretarioRepository.ExisteVeiculoAssociado(proprietarioId);
        }
    }

}
