
using GVP.Aplicacao.Dtos.Proprietario;
using GVP.Aplicacao.Dtos.Veiculo;

namespace GVP.Aplicacao.Dtos
{
    public static class DtoExtensions
    {
        public static VeiculoDto ParseToVeiculoDto(this CreateVeiculoDto createVeiculoDto)
        {
            return new VeiculoDto
            {
                Placa = createVeiculoDto.placa,
                Modelo = createVeiculoDto.modelo,
                Ano = createVeiculoDto.ano,
                ProprietarioId = createVeiculoDto.proprietarioId,
            };
        }


        public static ProprietarioDto ParseToProprietarioDto(this CreateProprietarioDto createProprietarioDto)
        {
            return new ProprietarioDto
            {
                Nome = createProprietarioDto.nome,
                CPF = createProprietarioDto.cpf,
                DataNascimento = createProprietarioDto.datanascimento
            };
        }
    }
}
