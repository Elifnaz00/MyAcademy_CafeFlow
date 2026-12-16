using CafeFlow.Dto.OrderDtos;
using CafeFlow.Entities.Enums;
using FluentValidation;

namespace CafeFlow.Business.Validators.OrderValidators
{
    public class UpdateOrderStatusDtoValidator
        : AbstractValidator<UpdateOrderStatusDto>
    {
        public UpdateOrderStatusDtoValidator()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0)
                .WithMessage("Geçersiz sipariş ID.");

            RuleFor(x => x.NewStatus)
                .Must(value =>
                    Enum.IsDefined(typeof(OrderStatus), value))
                .WithMessage("Geçersiz sipariş durumu.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Açıklama en fazla 500 karakter olabilir.");
        }
    }
}