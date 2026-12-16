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
    public class OrderTypeValidationHandler : OrderValidationHandler
    {
        protected override Task<ResultDto> ValidateAsync(
            OrderValidationContext context)
        {
            var orderType = context.OrderRequest.OrderType;

            if (!Enum.IsDefined(typeof(OrderType), orderType))
            {
                return Task.FromResult(new ResultDto
                {
                    IsSuccess = false,
                    Message = "Geçersiz sipariş türü."
                });
            }

            if (context.Cart.OrderType != orderType)
            {
                return Task.FromResult(new ResultDto
                {
                    IsSuccess = false,
                    Message = "Sipariş türü sepetinizdeki sipariş türüyle uyuşmuyor."
                });
            }

            return Task.FromResult(new ResultDto
            {
                IsSuccess = true
            });
        }
    }
}
