using FluentValidation;
using ConvenienceStore.Application.DTOs.Auth;

namespace ConvenienceStore.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Ho ten khong duoc de trong")
            .MaximumLength(100);

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("So dien thoai khong duoc de trong")
            .Matches(@"^0\d{9}$").WithMessage("So dien thoai khong hop le");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Email khong hop le");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Mat khau khong duoc de trong")
            .MinimumLength(6).WithMessage("Mat khau phai co it nhat 6 ky tu");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Xac nhan mat khau khong khop");
    }
}
