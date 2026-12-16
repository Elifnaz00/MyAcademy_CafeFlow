using CafeFlow.Dto.CartDtos;
using FluentValidation;

namespace CafeFlow.Business.Validators.CartValidators
{
    public class AddToCartDtoValidator
        : AbstractValidator<AddToCartDto>
    {
        public AddToCartDtoValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("Geçersiz ürün ID.");

            RuleFor(x => x.ProductSizeId)
                .GreaterThan(0)
                .WithMessage("Geçerli bir ürün boyutu seçiniz.");

            RuleFor(x => x.Quantity)
                .InclusiveBetween(1, 20)
                .WithMessage("Ürün adedi 1 ile 20 arasında olmalıdır.");

            RuleFor(x => x.Note)
                .MaximumLength(500)
                .WithMessage("Ürün notu en fazla 500 karakter olabilir.");

            RuleFor(x => x.ProductOptionIds)
                .NotNull()
                .WithMessage("Ürün seçenekleri null olamaz.")
                .Must(ids => ids == null ||
                    ids.Count == ids.Distinct().Count())
                .WithMessage("Aynı ek malzeme birden fazla seçilemez.");

            RuleForEach(x => x.ProductOptionIds)
                .GreaterThan(0)
                .WithMessage("Geçersiz ek malzeme ID.");
        }
    }
}