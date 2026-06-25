using FluentValidation;
using ConvenienceStore.Application.DTOs.Products;

namespace ConvenienceStore.Application.Validators;

public class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("Ma SKU khong duoc de trong")
            .MaximumLength(50);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ten san pham khong duoc de trong")
            .MaximumLength(200);

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Danh muc khong hop le");

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0).WithMessage("Gia ban phai lon hon 0");

        RuleFor(x => x.CostPrice)
            .GreaterThan(0).When(x => x.CostPrice.HasValue)
            .WithMessage("Gia von phai lon hon 0");
    }
}
