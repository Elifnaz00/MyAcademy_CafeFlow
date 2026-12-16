using CafeFlow.Dto.CategoryDtos;
using FluentValidation;

namespace CafeFlow.Business.Validators.CategoryValidators
{
    public class UpdateCategoryDtoValidator
        : AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryDtoValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Geçersiz kategori ID.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Kategori adı boş olamaz.")
                .MaximumLength(100)
                .WithMessage("Kategori adı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Açıklama en fazla 500 karakter olabilir.");

            RuleFor(x => x.ImageUrl)
                .MaximumLength(500)
                .WithMessage("Görsel adresi en fazla 500 karakter olabilir.");

            RuleFor(x => x.Icon)
                .MaximumLength(100)
                .WithMessage("İkon bilgisi en fazla 100 karakter olabilir.");

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Görüntülenme sırası negatif olamaz.");
        }
    }
}