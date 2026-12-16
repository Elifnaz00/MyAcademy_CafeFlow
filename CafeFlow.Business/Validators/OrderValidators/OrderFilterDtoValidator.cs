using CafeFlow.Dto.OrderDtos;
using CafeFlow.Entities.Enums;
using FluentValidation;

namespace CafeFlow.Business.Validators.OrderValidators
{
    public class OrderFilterDtoValidator
        : AbstractValidator<OrderFilterDto>
    {
        public OrderFilterDtoValidator()
        {
            RuleFor(x => x.SearchTerm)
                .MaximumLength(100);

            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage("Sayfa numarası sıfırdan büyük olmalıdır.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Sayfa boyutu 1 ile 100 arasında olmalıdır.");

            RuleFor(x => x.OrderType)
                .Must(value =>
                    !value.HasValue ||
                    Enum.IsDefined(typeof(OrderType), value.Value))
                .WithMessage("Geçersiz sipariş türü.");

            RuleFor(x => x.OrderStatus)
                .Must(value =>
                    !value.HasValue ||
                    Enum.IsDefined(typeof(OrderStatus), value.Value))
                .WithMessage("Geçersiz sipariş durumu.");

            RuleFor(x => x.EndDate)
                .Must((dto, endDate) =>
                    !dto.StartDate.HasValue ||
                    !endDate.HasValue ||
                    endDate.Value.Date >= dto.StartDate.Value.Date)
                .WithMessage("Bitiş tarihi başlangıç tarihinden önce olamaz.");
        }
    }
}