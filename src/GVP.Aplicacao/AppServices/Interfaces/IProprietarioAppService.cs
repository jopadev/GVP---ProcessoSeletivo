
using GVP.Aplicacao.Dtos;
using GVP.Aplicacao.Dtos.Proprietario;

namespace GVP.Aplicacao.AppServices.Interfaces
{
    public interface IProprietarioAppService
    {
        Task<AppResultado<bool>> Adicionar(CreateProprietarioDto proprietario);
        Task<AppResultado<bool>> Atualizar(ProprietarioDto proprietario);
        Task<AppResultado<bool>> Remover(Guid id);
        Task<AppResultado<ProprietarioDto>> ObterPorId(Guid id);
        Task<AppResultado<IEnumerable<ProprietarioDto>>> ObterPorTodos();
    }
}
