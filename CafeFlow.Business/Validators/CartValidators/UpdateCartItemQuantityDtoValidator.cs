using CafeFlow.Dto.CartDtos;
using FluentValidation;

namespace CafeFlow.Business.Validators.CartValidators
{
    public class UpdateCartItemQuantityDtoValidator
        : AbstractValidator<UpdateCartItemQuantityDto>
    {
        public UpdateCartItemQuantityDtoValidator()
        {
            RuleFor(x => x.CartItemId)
                .NotEmpty()
                .WithMessage("Geçersiz sepet satırı.");

            RuleFor(x => x.Quantity)
                .InclusiveBetween(1, 20)
                .WithMessage("Ürün adedi 1 ile 20 arasında olmalıdır.");
        }
    }
}