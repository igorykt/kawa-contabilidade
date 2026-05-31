using FluentValidation;

namespace Kawa.Application.Commands.RegisterNewClient;

public sealed class RegisterNewClientCommandValidator : AbstractValidator<RegisterNewClientCommand>
{
    public RegisterNewClientCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().Matches(@"^\d{10,11}$").WithMessage("Telefone inválido.");
        RuleFor(x => x.Cpf).NotEmpty().Length(11).Matches(@"^\d{11}$").WithMessage("CPF inválido.");
        RuleFor(x => x.DesiredBusinessType).IsInEnum();
        RuleFor(x => x.DesiredBusinessName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MainActivity).NotEmpty().MaximumLength(500);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().Length(2);
        RuleFor(x => x.SelectedPlan).NotEmpty();
    }
}
