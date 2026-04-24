using GVP.Aplicacao.Dtos;
using GVP.Aplicacao.Dtos.Veiculo;

namespace GVP.Aplicacao.AppServices.Interfaces
{
    public interface IVeiculoAppService
    {
        Task<AppResultado<bool>> Adicionar(CreateVeiculoDto veiculoDto);
        Task<AppResultado<bool>> Atualizar(VeiculoDto veiculoDto);
        Task<AppResultado<bool>> Remover(Guid id);
        Task<AppResultado<VeiculoResultDto>> ObterPorId(Guid id);
        Task<AppResultado<IEnumerable<VeiculoDto>>> ObterTodos();
        Task<AppResultado<IEnumerable<VeiculoDto>>> BuscarVeiculos(string? placa, string? modelo, string? proprietario);
    }
}
