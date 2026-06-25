using FluentValidation;
using ConvenienceStore.Application.DTOs.Orders;

namespace ConvenienceStore.Application.Validators;

public class CreateOrderValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.StoreId)
            .GreaterThan(0).WithMessage("Cua hang khong hop le");

        RuleFor(x => x.OrderType)
            .Must(t => t is "ONLINE" or "OFFLINE" or "CLICK_COLLECT")
            .WithMessage("Loai don hang khong hop le");

        RuleFor(x => x.DeliveryAddressId)
            .NotNull().When(x => x.OrderType == "ONLINE")
            .WithMessage("Don hang online phai co dia chi giao hang");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Don hang phai co it nhat 1 san pham");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).GreaterThan(0);
            item.RuleFor(i => i.Quantity).GreaterThan(0)
                .WithMessage("So luong phai lon hon 0");
        });
    }
}
