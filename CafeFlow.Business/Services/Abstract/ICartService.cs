using CafeFlow.Dto.CartDtos;
using CafeFlow.Dto.CommonDtos;

namespace CafeFlow.Business.Services.Abstract
{
    public interface ICartService
    {
        Task<CartDto> GetCartAsync();

        Task<ResultDto<CartDto>> AddToCartAsync(
            AddToCartDto dto);

        Task<ResultDto<CartDto>> UpdateQuantityAsync(
            UpdateCartItemQuantityDto dto);

        Task<ResultDto<CartDto>> RemoveItemAsync(
            RemoveCartItemDto dto);

        Task<ResultDto<CartDto>> UpdateOrderTypeAsync(
            UpdateCartOrderTypeDto dto);

        Task ClearCartAsync();
    }
}