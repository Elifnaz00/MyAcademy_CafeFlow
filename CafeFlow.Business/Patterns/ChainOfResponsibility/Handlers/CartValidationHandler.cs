using CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Context;
using CafeFlow.Dto.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility.Handlers
{
    public class CartValidationHandler : OrderValidationHandler
    {
        protected override Task<ResultDto> ValidateAsync(
            OrderValidationContext context)
        {
            if (!context.Cart.Items.Any())
            {
                return Task.FromResult(new ResultDto
                {
                    IsSuccess = false,
                    Message = "Sepetiniz boş."
                });
            }

            if (context.Cart.Items.Any(x =>
                x.Quantity < 1 || x.Quantity > 20))
            {
                return Task.FromResult(new ResultDto
                {
                    IsSuccess = false,
                    Message = "Ürün adedi 1 ile 20 arasında olmalıdır."
                });
            }

            return Task.FromResult(new ResultDto
            {
                IsSuccess = true
            });
        }
    }
}
