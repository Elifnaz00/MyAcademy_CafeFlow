using CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Dto.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility.Handlers
{
    public class ProductValidationHandler : OrderValidationHandler
    {
        private readonly IProductRepository _productRepository;

        public ProductValidationHandler(
            IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        protected override async Task<ResultDto> ValidateAsync(
            OrderValidationContext context)
        {
            var productIds = context.Cart.Items
                .Select(x => x.ProductId)
                .Distinct()
                .ToList();

            foreach (var productId in productIds)
            {
                var product = await _productRepository
                    .GetProductWithDetailsAsync(productId);

                if (product == null)
                {
                    var cartItem = context.Cart.Items
                        .First(x => x.ProductId == productId);

                    return new ResultDto
                    {
                        IsSuccess = false,
                        Message = $"{cartItem.ProductName} artık satışa uygun değil."
                    };
                }
            }

            return new ResultDto
            {
                IsSuccess = true
            };
        }
    }
}
