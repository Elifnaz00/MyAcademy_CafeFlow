using CafeFlow.Dto.CartDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Abstractions
{
    public interface ICartStorage
    {
        Task<CartDto> GetCartAsync();

        Task SaveCartAsync(CartDto cart);

        Task ClearCartAsync();
    }
}
