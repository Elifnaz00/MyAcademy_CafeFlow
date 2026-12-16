using CafeFlow.Business.Patterns.State.Abstract;
using CafeFlow.Business.Patterns.State.Resolvers;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;

namespace CafeFlow.Business.Patterns.State.Context
{
    public class OrderStateContext
    {
        private readonly Order _order;
        private readonly IOrderStateResolver _stateResolver;

        private IOrderState _currentState;

        public OrderStateContext(
            Order order,
            IOrderStateResolver stateResolver)
        {
            _order = order;
            _stateResolver = stateResolver;

            _currentState = _stateResolver.Resolve(
                order.OrderStatus);
        }

        public IReadOnlyCollection<OrderStatus>
            GetAllowedNextStatuses()
        {
            return _currentState.GetAllowedNextStatuses();
        }

        public ResultDto ChangeState(OrderStatus nextStatus)
        {
            if (!_currentState.CanTransitionTo(nextStatus))
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = $"{_currentState.Status} durumundan " +
                              $"{nextStatus} durumuna geçilemez."
                };
            }

            var nextState = _stateResolver.Resolve(nextStatus);

            _order.OrderStatus = nextStatus;
            _order.UpdatedAt = DateTime.UtcNow;

            _currentState = nextState;

            return new ResultDto
            {
                IsSuccess = true,
                Message = "Sipariş durumu güncellendi."
            };
        }
    }
}