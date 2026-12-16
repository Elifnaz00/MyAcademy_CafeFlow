using CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Context;
using CafeFlow.Business.Services.Abstract;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.ChainOfResponsibility.Handlers
{
    public class TableValidationHandler : OrderValidationHandler
    {
        private readonly ITableService _tableService;

        public TableValidationHandler(
            ITableService tableService)
        {
            _tableService = tableService;
        }

        protected override async Task<ResultDto> ValidateAsync(
            OrderValidationContext context)
        {
            var orderType =
                (OrderType)context.OrderRequest.OrderType;

            var qrCode = context.OrderRequest.QrCode;

            context.ValidatedTableId = null;
            context.ValidatedTableNumber = null;

            if (orderType != OrderType.DineIn)
            {
                if (!string.IsNullOrWhiteSpace(qrCode))
                {
                    return new ResultDto
                    {
                        IsSuccess = false,
                        Message = "QR kod yalnızca masa siparişlerinde kullanılabilir."
                    };
                }

                return new ResultDto
                {
                    IsSuccess = true
                };
            }

            if (string.IsNullOrWhiteSpace(qrCode))
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Masa siparişi için QR kod zorunludur."
                };
            }

            var tableResult =
                await _tableService.ValidateQrCodeAsync(qrCode);

            if (!tableResult.IsValid ||
                !tableResult.TableId.HasValue ||
                !tableResult.TableNumber.HasValue)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = tableResult.Message
                        ?? "Geçersiz masa QR kodu."
                };
            }

            context.ValidatedTableId = tableResult.TableId;

            context.ValidatedTableNumber = tableResult.TableNumber;

            return new ResultDto
            {
                IsSuccess = true
            };
        }
    }
}
