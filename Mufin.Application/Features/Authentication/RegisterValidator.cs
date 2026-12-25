using FluentValidation;

namespace Mufin.Application.Features.Authentication
{
    public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterValidator()
        {
            RuleFor(p => p.FirstName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("İsim alanı boş olamaz.")
                .MaximumLength(20).WithMessage("İsim alanı en fazla 20 karakter olabilir.");

            RuleFor(p => p.LastName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Soyisim alanı boş olamaz.")
                .MaximumLength(20).WithMessage("Soyisim alanı en fazla 20 karakter olabilir.");

            RuleFor(p => p.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email alanı boş olamaz.")
                .MaximumLength(100).WithMessage("Email alanı en fazla 100 karakter olabilir.")
                .EmailAddress().WithMessage("Geçerli bir eposta adresi giriniz.");

            RuleFor(p => p.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Parola alanı boş olamaz.")
                .MinimumLength(8).WithMessage("Parola alanı en az 8 karakter olabilir.")
                .MaximumLength(12).WithMessage("Parola alanı en fazla 12 karakter olabilir");

        }
    }
}
