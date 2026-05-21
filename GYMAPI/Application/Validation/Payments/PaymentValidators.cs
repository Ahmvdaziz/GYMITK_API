using FluentValidation;
using GYMAPI.Application.DTOs.Payments;

namespace GYMAPI.Application.Validation.Payments;

public sealed class CreatePaymentDtoValidator : AbstractValidator<CreatePaymentDto>
{
    public CreatePaymentDtoValidator()
    {
        RuleFor(payment => payment.MemberId).GreaterThan(0);
        RuleFor(payment => payment.MembershipId).GreaterThan(0).When(payment => payment.MembershipId.HasValue);
        RuleFor(payment => payment.Amount).GreaterThan(0);
        RuleFor(payment => payment.PaymentDateUtc).NotEmpty();
        RuleFor(payment => payment.Method).IsInEnum();
        RuleFor(payment => payment.Status).IsInEnum();
        RuleFor(payment => payment.TransactionReference).MaximumLength(120);
        RuleFor(payment => payment.Notes).MaximumLength(500);
    }
}

public sealed class UpdatePaymentDtoValidator : AbstractValidator<UpdatePaymentDto>
{
    public UpdatePaymentDtoValidator()
    {
        RuleFor(payment => payment.MemberId).GreaterThan(0);
        RuleFor(payment => payment.MembershipId).GreaterThan(0).When(payment => payment.MembershipId.HasValue);
        RuleFor(payment => payment.Amount).GreaterThan(0);
        RuleFor(payment => payment.PaymentDateUtc).NotEmpty();
        RuleFor(payment => payment.Method).IsInEnum();
        RuleFor(payment => payment.Status).IsInEnum();
        RuleFor(payment => payment.TransactionReference).MaximumLength(120);
        RuleFor(payment => payment.Notes).MaximumLength(500);
    }
}
