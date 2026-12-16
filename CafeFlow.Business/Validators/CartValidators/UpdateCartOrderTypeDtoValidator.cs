using CafeFlow.Dto.CartDtos;
using CafeFlow.Entities.Enums;
using FluentValidation;

namespace CafeFlow.Business.Validators.CartValidators
{
    public class UpdateCartOrderTypeDtoValidator
        : AbstractValidator<UpdateCartOrderTypeDto>
    {
        public UpdateCartOrderTypeDtoValidator()
        {
            RuleFor(x => x.OrderType)
                .Must(value =>
                    Enum.IsDefined(typeof(OrderType), value))
                .WithMessage("Geçersiz sipariş türü.");
        }
    }
}