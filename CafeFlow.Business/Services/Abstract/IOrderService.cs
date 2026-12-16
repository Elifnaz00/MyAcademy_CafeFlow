using CafeFlow.Dto.CommonDtos;
using CafeFlow.Dto.OrderDtos;

namespace CafeFlow.Business.Services.Abstract
{
    public interface IOrderService
    {
        Task<ResultDto<OrderCreatedResultDto>> CreateOrderAsync(
            CreateOrderDto dto);

        Task<List<OrderListDto>> GetOrdersAsync(
            int? status = null,
            int? orderType = null);

        Task<ResultDto<OrderDetailDto>> GetOrderDetailAsync(
            int id);

        Task<ResultDto> UpdateOrderStatusAsync(
            UpdateOrderStatusDto dto,
            Guid? changedByUserId = null);
    }
}