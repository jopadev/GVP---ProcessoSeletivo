using AutoMapper;
using FluentValidation;
using GerenciamentoVeiculos.Core.Application.Events;
using GVP.Aplicacao.AppServices.Interfaces;
using GVP.Aplicacao.Dtos;
using GVP.Aplicacao.Dtos.Proprietario;
using GVP.Aplicacao.Dtos.Veiculo;
using GVP.Aplicacao.Events;
using GVP.Aplicacao.Validators;
using GVP.Dominio.Entidades;
using GVP.Dominio.Interfaces.Services;

namespace GVP.Aplicacao.AppServices
{
    public class ProprietarioAppService : IProprietarioAppService
    {
        private readonly IProprietarioService _proprietarioService;
        private readonly IMapper _mapper;
        private readonly ProprietarioValidator _proprietarioValidator;
        private IEventPublisher _eventPublisher;

        public ProprietarioAppService(IProprietarioService proprietarioService, IMapper mapper, IEventPublisher eventPublisher)
        {
            _proprietarioService = proprietarioService;
            _mapper = mapper;
            _proprietarioValidator = new ProprietarioValidator();
            _eventPublisher = eventPublisher;
        }

        public async Task<AppResultado<bool>> Adicionar(CreateProprietarioDto createProprietarioDto)
        {
            var oProprietarioDto = createProprietarioDto.ParseToProprietarioDto();

            var oValidator = await _proprietarioValidator.ValidateAsync(oProprietarioDto);

            if (!oValidator.IsValid)
                return AppResultado<bool>.Falha("Erro de validação", oValidator.Errors.Select(e => e.ErrorMessage).ToArray());

            var oProprietario = _mapper.Map<ProprietarioDto, Proprietario>(oProprietarioDto);

            var bResultado = await _proprietarioService.Adicionar(oProprietario);

            await _eventPublisher.PublicarEvento(new ProprietarioAdicionadoEvent());
            
            return new AppResultado<bool> { Sucesso = bResultado };
        }

        public async Task<AppResultado<bool>> Atualizar(ProprietarioDto proprietarioDto)
        {
            var oValidator = await _proprietarioValidator.ValidateAsync(proprietarioDto);

            if (!oValidator.IsValid)
                return AppResultado<bool>.Falha("Erro de validação", oValidator.Errors.Select(e => e.ErrorMessage).ToArray());

            var oProprietario = _mapper.Map<ProprietarioDto, Proprietario>(proprietarioDto);

            var oAppResultado = new AppResultado<ProprietarioDto>();

            var bResultado = await _proprietarioService.Atualizar(oProprietario);

            await _eventPublisher.PublicarEvento(new ProprietarioAtualizadoEvent());

            return new AppResultado<bool> { Sucesso = bResultado };
        }

        public async Task<AppResultado<ProprietarioDto>> ObterPorId(Guid id)
        {
            var oProprietarioDto = _mapper.Map<Proprietario, ProprietarioDto>(await _proprietarioService.ObterPorId(id));

            return AppResultado<ProprietarioDto>.Ok(oProprietarioDto);
        }

        public async Task<AppResultado<IEnumerable<ProprietarioDto>>> ObterPorTodos()
        {
            var oProprietarioDtoList = _mapper.Map<IEnumerable<Proprietario>, IEnumerable<ProprietarioDto>>(await _proprietarioService.ObterTodos());

            return AppResultado<IEnumerable<ProprietarioDto>>.Ok(oProprietarioDtoList);
        }

        public async Task<AppResultado<bool>> Remover(Guid id)
        {
            var bExisteVeiculoAssociado = await _proprietarioService.ExisteVeiculoAssociado(id);

            if (bExisteVeiculoAssociado)
                return AppResultado<bool>.Falha("Não é possível excluir o proprietário, pois existem veículos associados a ele.");

            var oAppResultado = new AppResultado<bool>();

            var bResultado = await _proprietarioService.Excluir(id);

            await _eventPublisher.PublicarEvento(new ProprietarioRemovidoEvent());

            return new AppResultado<bool> { Sucesso = bResultado };
        }
    }
}
