using FluentValidation;
using GVP.Aplicacao.Dtos.Veiculo;
using GVP.Dominio.Interfaces.Services;

namespace GVP.Aplicacao.Validators
{
    public class VeiculoValidator : AbstractValidator<VeiculoDto>
    {
        private readonly IProprietarioService _proprietarioService;
        public VeiculoValidator(IProprietarioService proprietarioService)
        {
            RuleFor(x => x.Placa)
                   .NotEmpty().WithMessage("É obrigatório o preenchimento da Placa.");

            RuleFor(x => x.Placa)
                   .MaximumLength(8)
                   .WithMessage("A Placa deve ter 8 caracteres.");


            RuleFor(x => x.Modelo)
                .NotEmpty().WithMessage("O modelo do veículo é obrigatório.");

            RuleFor(x => x.Ano)
                .NotEmpty().WithMessage("O ano do veículo é obrigatório.")
                .GreaterThan(1980).WithMessage("O ano do veículo deve ser maior que 1980.");

            RuleFor(x => x.ProprietarioId)
                .MustAsync(async (id, ct) => await proprietarioService.Existe(id))
                .WithMessage("Proprietário não encontrado.");
        }
    }
}
