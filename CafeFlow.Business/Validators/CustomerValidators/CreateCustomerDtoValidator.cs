using CafeFlow.Dto.CustomerDtos;
using FluentValidation;

namespace CafeFlow.Business.Validators.CustomerValidators
{
    public class CreateCustomerDtoValidator
        : AbstractValidator<CreateCustomerDto>
    {
        public CreateCustomerDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("Müşteri adı boş olamaz.")
                .MaximumLength(100);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Müşteri soyadı boş olamaz.")
                .MaximumLength(100);

            RuleFor(x => x.PhoneNumber)
                .MaximumLength(20)
                .WithMessage("Telefon numarası en fazla 20 karakter olabilir.");

            RuleFor(x => x.Email)
                .MaximumLength(256)
                .EmailAddress()
                .WithMessage("Geçerli bir e-posta adresi giriniz.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));
        }
    }
}