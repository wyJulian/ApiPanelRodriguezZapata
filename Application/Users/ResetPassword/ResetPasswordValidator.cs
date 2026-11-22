using FluentValidation;

namespace Application.Users.ResetPassword
{
    public class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
            RuleFor(x => x.Id).NotEqual(x => x.CurrentUserId).WithMessage("Para tu propia cuenta usa «Cambiar contraseña».");
            RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.").MaximumLength(100);
        }
    }
}
