using CafeFlow.Dto.OrderDtos;
using CafeFlow.Entities.Enums;
using CafeFlow.Business.Validators.CustomerValidators;
using FluentValidation;

namespace CafeFlow.Business.Validators.OrderValidators
{
    public class CreateOrderDtoValidator
        : AbstractValidator<CreateOrderDto>
    {
        public CreateOrderDtoValidator()
        {
            RuleFor(x => x.OrderType)
                .Must(value =>
                    Enum.IsDefined(typeof(OrderType), value))
                .WithMessage("Geçersiz sipariş türü.");

            RuleFor(x => x.Customer)
                .SetValidator(new CreateCustomerDtoValidator()!)
                .When(x => x.Customer != null);

            RuleFor(x => x.DeliveryAddress)
                .MaximumLength(1000)
                .WithMessage("Teslimat adresi en fazla 1000 karakter olabilir.");

            RuleFor(x => x.QrCode)
                .MaximumLength(100)
                .WithMessage("QR kod uzunluğu geçersiz.");

            RuleFor(x => x.Note)
                .MaximumLength(500)
                .WithMessage("Sipariş notu en fazla 500 karakter olabilir.");


            RuleFor(x => x.PickupTime)
    .Must(time => !time.HasValue ||
        time.Value > DateTime.UtcNow)
    .WithMessage("Teslim alma zamanı geçmişte olamaz.")
    .When(x => x.OrderType == (int)OrderType.Pickup);

            RuleFor(x => x.PickupTime)
                .Null()
                .WithMessage("Teslim alma zamanı yalnızca Gel-Al siparişlerinde kullanılabilir.")
                .When(x => x.OrderType != (int)OrderType.Pickup);
        }
    }
}