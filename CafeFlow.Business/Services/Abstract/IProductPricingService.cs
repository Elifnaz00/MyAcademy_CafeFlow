using CafeFlow.Dto.CartDtos;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Dto.ProductDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Services.Abstract
{
    public interface IProductPricingService
    {
        Task<ResultDto<ProductPricingResultDto>> CalculatePriceAsync(
            AddToCartDto dto);
    }
}
