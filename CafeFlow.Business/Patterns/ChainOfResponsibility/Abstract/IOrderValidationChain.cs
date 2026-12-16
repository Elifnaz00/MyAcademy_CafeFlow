using CafeFlow.Business.Patterns.ChainOfResponsibility.Context;
using CafeFlow.Dto.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract
{
    public interface IOrderValidationChain
    {
        Task<ResultDto> ValidateAsync(
            OrderValidationContext context);
    }
}
