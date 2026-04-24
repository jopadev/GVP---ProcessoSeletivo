using AutoMapper;
using GVP.Aplicacao.Dtos.Proprietario;
using GVP.Aplicacao.Dtos.Veiculo;
using GVP.Dominio.Entidades;
using GVP.Infraestrutura.Comuns;

namespace GVP.Aplicacao.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<ProprietarioDto, Proprietario>()
                .ForMember(x => x.CPF, opt => opt.MapFrom(src => src.CPF.FormatarCPF()))
                .ReverseMap();

            CreateMap<VeiculoDto, Veiculo>()
                .ForMember(x => x.Placa, opt => opt.MapFrom(src => src.Placa.FormatarPlacaPadraoAntigo()))
                .ReverseMap();

        }
    }
}
