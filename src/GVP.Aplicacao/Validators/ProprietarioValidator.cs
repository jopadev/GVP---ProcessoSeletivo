using FluentValidation;
using GVP.Aplicacao.Dtos.Proprietario;

namespace GVP.Aplicacao.Validators
{
    public class ProprietarioValidator : AbstractValidator<ProprietarioDto>
    {
        public ProprietarioValidator()
        {
            RuleFor(x => x.Nome)
                   .NotEmpty().WithMessage("É obrigatório o preenchimento do Nome.");

            RuleFor(x=>x.Nome)
                   .Length(3, 100)
                   .WithMessage("O Nome deve ter entre 3 e 100 caracteres.");

            RuleFor(x => x.DataNascimento)
                   .LessThan(DateTime.Now)
                   .WithMessage("A Data de Nascimento não pode ser no futuro");
        }
    }
}
