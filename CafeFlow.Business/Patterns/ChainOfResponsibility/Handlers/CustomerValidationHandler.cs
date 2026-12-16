using CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Context;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Dto.CustomerDtos;
using CafeFlow.Entities.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility.Handlers
{
    public class CustomerValidationHandler : OrderValidationHandler
    {
        private readonly IValidator<CreateCustomerDto> _customerValidator;

        public CustomerValidationHandler(
            IValidator<CreateCustomerDto> customerValidator)
        {
            _customerValidator = customerValidator;
        }

        protected override async Task<ResultDto> ValidateAsync(
            OrderValidationContext context)
        {
            var orderType = (OrderType)context.OrderRequest.OrderType;

            var customer = context.OrderRequest.Customer;

            // Delivery ve Pickup için müşteri bilgileri zorunlu
            if (customer == null)
            {
                if (orderType == OrderType.DineIn)
                {
                    return new ResultDto
                    {
                        IsSuccess = true
                    };
                }

                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Müşteri bilgileri zorunludur."
                };
            }

            // Müşteri bilgileri gönderilmişse doğrula
            var validationResult =
                await _customerValidator.ValidateAsync(customer);

            if (!validationResult.IsValid)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Müşteri bilgileri geçersiz.",
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }

            return new ResultDto
            {
                IsSuccess = true
            };
        }
    }
}
