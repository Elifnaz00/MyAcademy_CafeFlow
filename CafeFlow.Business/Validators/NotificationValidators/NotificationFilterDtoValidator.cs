using CafeFlow.Dto.NotificationDtos;
using CafeFlow.Entities.Enums;
using FluentValidation;

namespace CafeFlow.Business.Validators.NotificationValidators
{
    public class NotificationFilterDtoValidator
        : AbstractValidator<NotificationFilterDto>
    {
        public NotificationFilterDtoValidator()
        {
            RuleFor(x => x.NotificationType)
                .Must(value =>
                    !value.HasValue ||
                    Enum.IsDefined(
                        typeof(NotificationType), value.Value))
                .WithMessage("Geçersiz bildirim türü.");
        }
    }
}