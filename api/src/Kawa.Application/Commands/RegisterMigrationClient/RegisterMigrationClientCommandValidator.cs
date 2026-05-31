using FluentValidation;

namespace Kawa.Application.Commands.RegisterMigrationClient;

public sealed class RegisterMigrationClientCommandValidator : AbstractValidator<RegisterMigrationClientCommand>
{
    public RegisterMigrationClientCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().Matches(@"^\d{10,11}$").WithMessage("Telefone inválido.");
        RuleFor(x => x.Cpf).NotEmpty().Length(11).Matches(@"^\d{11}$").WithMessage("CPF inválido.");
        RuleFor(x => x.Cnpj).NotEmpty().Length(14).Matches(@"^\d{14}$").WithMessage("CNPJ inválido.");
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CurrentTaxRegime).IsInEnum();
        RuleFor(x => x.CurrentAccountant).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EmployeeCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SelectedPlan).NotEmpty();
    }
}
