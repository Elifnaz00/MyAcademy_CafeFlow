using CafeFlow.Dto.CartDtos;
using FluentValidation;

namespace CafeFlow.Business.Validators.CartValidators
{
    public class RemoveCartItemDtoValidator
        : AbstractValidator<RemoveCartItemDto>
    {
        public RemoveCartItemDtoValidator()
        {
            RuleFor(x => x.CartItemId)
                .NotEmpty()
                .WithMessage("Geçersiz sepet satırı.");
        }
    }
}