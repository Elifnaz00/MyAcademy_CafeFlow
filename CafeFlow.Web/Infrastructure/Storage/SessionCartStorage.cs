using System.Text.Json;
using CafeFlow.Business.Abstractions;
using CafeFlow.Dto.CartDtos;

namespace CafeFlow.Web.Infrastructure.Storage
{
    public class SessionCartStorage : ICartStorage
    {
        private const string CartKey = "CafeFlow_Cart";

        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionCartStorage(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session =>
            _httpContextAccessor.HttpContext?.Session
            ?? throw new InvalidOperationException(
                "Session bilgisine erişilemedi.");

        public async Task<CartDto> GetCartAsync()
        {
            await Session.LoadAsync();

            var cartJson = Session.GetString(CartKey);

            if (string.IsNullOrWhiteSpace(cartJson))
                return new CartDto();

            return JsonSerializer.Deserialize<CartDto>(cartJson)
                   ?? new CartDto();
        }

        public async Task SaveCartAsync(CartDto cart)
        {
            await Session.LoadAsync();

            var cartJson = JsonSerializer.Serialize(cart);

            Session.SetString(CartKey, cartJson);
        }

        public async Task ClearCartAsync()
        {
            await Session.LoadAsync();

            Session.Remove(CartKey);
        }
    }
}