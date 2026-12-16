using CafeFlow.Business.Patterns.ChainOfResponsibility.Context;
using CafeFlow.Dto.CommonDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract
{
    public abstract class OrderValidationHandler
        : IOrderValidationHandler
    {
        private IOrderValidationHandler? _nextHandler;

        public IOrderValidationHandler SetNext(
            IOrderValidationHandler handler)
        {
            _nextHandler = handler;

            return handler;
        }

        public async Task<ResultDto> HandleAsync(
            OrderValidationContext context)
        {
            var result = await ValidateAsync(context);

            if (!result.IsSuccess)
                return result;

            if (_nextHandler != null)
                return await _nextHandler.HandleAsync(context);

            return result;
        }

        protected abstract Task<ResultDto> ValidateAsync(
            OrderValidationContext context);
    }
}
