using AutoMapper;
using FluentValidation;
using GVP.Aplicacao.AppServices.Interfaces;
using GVP.Aplicacao.Dtos;
using GVP.Aplicacao.Dtos.Veiculo;
using GVP.Aplicacao.Validators;
using GVP.Dominio.Entidades;
using GVP.Dominio.Interfaces.Services;
using GVP.Infraestrutura.Comuns;

namespace GVP.Aplicacao.AppServices
{
    public class VeiculoAppService : IVeiculoAppService
    {
        private readonly IVeiculoService _veiculoService;
        private readonly IProprietarioService _proprietarioService;
        private readonly IMapper _mapper;
        private readonly VeiculoValidator _veiculoValidator;
        public VeiculoAppService(IVeiculoService veiculoService, IMapper mapper, IProprietarioService proprietarioService)
        {
            _veiculoService = veiculoService;
            _proprietarioService = proprietarioService;
            _mapper = mapper;
            _veiculoValidator = new VeiculoValidator(_proprietarioService);
        }

        public async Task<AppResultado<bool>> Adicionar(CreateVeiculoDto createVeiculoDto)
        {
            var oVeiculoDto = createVeiculoDto.ParseToVeiculoDto();

            var oValidator = await _veiculoValidator.ValidateAsync(oVeiculoDto);

            if (!oValidator.IsValid)
                return AppResultado<bool>.Falha("Erro de validação", oValidator.Errors.Select(e => e.ErrorMessage).ToArray());

            var oVeiculo = _mapper.Map<VeiculoDto, Veiculo>(oVeiculoDto);

            var oAppResultado = new AppResultado<VeiculoDto>();

            var bResultado = await _veiculoService.Adicionar(oVeiculo);

            return new AppResultado<bool> { Sucesso = bResultado };
        }

        public async Task<AppResultado<bool>> Atualizar(VeiculoDto veiculoDto)
        {
            var oValidator = await _veiculoValidator.ValidateAsync(veiculoDto);

            if (oValidator.IsValid)
                return AppResultado<bool>.Falha("Erro de validação", oValidator.Errors.Select(e => e.ErrorMessage).ToArray());

            var oVeiculo = _mapper.Map<VeiculoDto, Veiculo>(veiculoDto);

            var oAppResultado = new AppResultado<VeiculoDto>();

            var bResultado = await _veiculoService.Atualizar(oVeiculo);

            return new AppResultado<bool> { Sucesso = bResultado };
        }

        public async Task<AppResultado<VeiculoResultDto?>> ObterPorId(Guid id)
        {
            var oVeiculo = await _veiculoService.ObterPorId(id);

            if (oVeiculo is null)
                return AppResultado<VeiculoResultDto?>.Falha("Registro Não Encontrado");

            return AppResultado<VeiculoResultDto?>.Ok(new VeiculoResultDto(oVeiculo.Id, oVeiculo.Placa, oVeiculo.Modelo, oVeiculo.Ano, oVeiculo.Proprietario.Nome));
        }

        public async Task<AppResultado<IEnumerable<VeiculoDto>>> ObterTodos()
        {
            var oVeiculoDtoList = _mapper.Map<IEnumerable<Veiculo>, IEnumerable<VeiculoDto>>(await _veiculoService.ObterTodos());

            return AppResultado<IEnumerable<VeiculoDto>>.Ok(oVeiculoDtoList);
        }

        public async Task<AppResultado<bool>> Remover(Guid id)
        {
            var bResultado = await _veiculoService.Excluir(id);

            return new AppResultado<bool> { Sucesso = bResultado };
        }

        public async Task<AppResultado<IEnumerable<VeiculoDto>>> BuscarVeiculos(string? placa, string? modelo, string? proprietario)
        {
            if (string.IsNullOrEmpty(placa) && string.IsNullOrEmpty(modelo) && string.IsNullOrEmpty(proprietario))
                return AppResultado<IEnumerable<VeiculoDto>>.Falha("Pelo menos um critério de busca deve ser fornecido.");

            var oVeiculoList = await _veiculoService.BuscarVeiculos(placa, modelo, proprietario);

            return AppResultado<IEnumerable<VeiculoDto>>.Ok(_mapper.Map<IEnumerable<Veiculo>, IEnumerable<VeiculoDto>>(oVeiculoList));
        }
    }
}
