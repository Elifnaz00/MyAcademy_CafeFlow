using CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Context;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility.Handlers
{
    public class DeliveryAddressValidationHandler
        : OrderValidationHandler
    {
        protected override Task<ResultDto> ValidateAsync(
            OrderValidationContext context)
        {
            var orderType =
                (OrderType)context.OrderRequest.OrderType;

            var address = context.OrderRequest.DeliveryAddress;

            if (orderType == OrderType.Delivery)
            {
                if (string.IsNullOrWhiteSpace(address))
                {
                    return Task.FromResult(new ResultDto
                    {
                        IsSuccess = false,
                        Message = "Teslimat adresi zorunludur."
                    });
                }

                if (address.Length > 1000)
                {
                    return Task.FromResult(new ResultDto
                    {
                        IsSuccess = false,
                        Message = "Teslimat adresi 1000 karakterden uzun olamaz."
                    });
                }
            }
            else if (!string.IsNullOrWhiteSpace(address))
            {
                return Task.FromResult(new ResultDto
                {
                    IsSuccess = false,
                    Message = "Teslimat adresi yalnızca Delivery siparişlerinde kullanılabilir."
                });
            }

            return Task.FromResult(new ResultDto
            {
                IsSuccess = true
            });
        }
    }
}
