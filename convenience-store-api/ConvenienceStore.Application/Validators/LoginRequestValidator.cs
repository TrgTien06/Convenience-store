using FluentValidation;
using ConvenienceStore.Application.DTOs.Auth;

namespace ConvenienceStore.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email khong duoc de trong")
            .EmailAddress().WithMessage("Email khong hop le");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Mat khau khong duoc de trong")
            .MinimumLength(6).WithMessage("Mat khau phai co it nhat 6 ky tu");
    }
}
