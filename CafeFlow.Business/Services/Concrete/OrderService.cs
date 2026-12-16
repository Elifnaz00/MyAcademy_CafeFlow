using CafeFlow.Business.Abstractions;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Context;
using CafeFlow.Business.Patterns.FactoryMethod.Context;
using CafeFlow.Business.Patterns.FactoryMethod.Resolvers;
using CafeFlow.Business.Patterns.Observer.Abstract;
using CafeFlow.Business.Patterns.State.Context;
using CafeFlow.Business.Patterns.State.Resolvers;
using CafeFlow.Business.Services.Abstract;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.DataAccess.UnitOfWork;
using CafeFlow.Dto.CommonDtos;
using CafeFlow.Dto.CustomerDtos;
using CafeFlow.Dto.OrderDtos;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using FluentValidation;
using Mapster;
using Microsoft.Extensions.Logging;

namespace CafeFlow.Business.Services.Concrete
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderStatusHistoryRepository _historyRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICartService _cartService;
        private readonly ICartStorage _cartStorage;
        private readonly IOrderValidationChain _validationChain;
        private readonly IOrderFactoryResolver _factoryResolver;
        private readonly IValidator<CreateOrderDto> _validator;
        private readonly IValidator<UpdateOrderStatusDto> _statusValidator;
        private readonly IOrderSubject _orderSubject;
        private readonly IOrderStateResolver _stateResolver;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IOrderRepository orderRepository,
            ICustomerRepository customerRepository,
            IOrderStatusHistoryRepository historyRepository,
            IUnitOfWork unitOfWork,
            ICartService cartService,
            ICartStorage cartStorage,
            IOrderValidationChain validationChain,
            IOrderFactoryResolver factoryResolver,
            IValidator<CreateOrderDto> validator,
            IValidator<UpdateOrderStatusDto> statusValidator,
            IOrderSubject orderSubject,
            IOrderStateResolver stateResolver,
            ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _historyRepository = historyRepository;
            _unitOfWork = unitOfWork;
            _cartService = cartService;
            _cartStorage = cartStorage;
            _validationChain = validationChain;
            _factoryResolver = factoryResolver;
            _validator = validator;
            _statusValidator = statusValidator;
            _orderSubject = orderSubject;
            _stateResolver = stateResolver;
            _logger = logger;
        }

        // SİPARİŞ OLUŞTURMA
        public async Task<ResultDto<OrderCreatedResultDto>>
            CreateOrderAsync(CreateOrderDto dto)
        {
            var validationResult =
                await _validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ResultDto<OrderCreatedResultDto>
                {
                    IsSuccess = false,
                    Message = "Sipariş bilgileri geçersiz.",
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }

            var cart = await _cartStorage.GetCartAsync();

            // Chain of Responsibility
            var validationContext =
                new OrderValidationContext(dto, cart);

            var chainResult =
                await _validationChain.ValidateAsync(
                    validationContext);

            if (!chainResult.IsSuccess)
            {
                if (validationContext.ValidatedCart != null)
                {
                    await _cartStorage.SaveCartAsync(
                        validationContext.ValidatedCart);
                }

                return new ResultDto<OrderCreatedResultDto>
                {
                    IsSuccess = false,
                    Message = chainResult.Message,
                    Errors = chainResult.Errors
                };
            }

            var validatedCart =
                validationContext.ValidatedCart;

            if (validatedCart == null)
            {
                return Failure<OrderCreatedResultDto>(
                    "Sepet doğrulanamadı.");
            }

            Order order;

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                int? customerId = null;

                if (dto.Customer != null)
                {
                    var customer =
                        dto.Customer.Adapt<Customer>();

                    customer.FirstName =
                        customer.FirstName.Trim();

                    customer.LastName =
                        customer.LastName.Trim();

                    await _customerRepository.AddAsync(customer);

                    await _unitOfWork.SaveChangesAsync();

                    customerId = customer.Id;
                }

                var orderNumber =
                    await GenerateOrderNumberAsync();

                var creationContext =
                    new OrderCreationContext(
                        dto,
                        validatedCart,
                        orderNumber,
                        customerId,
                        validationContext.ValidatedTableId);

                // Factory Method
                var factory = _factoryResolver.Resolve(
                    (OrderType)dto.OrderType);

                order = factory.CreateOrder(creationContext);

                await _orderRepository.AddAsync(order);

                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();

                _logger.LogError(
                    ex,
                    "Sipariş oluşturulurken hata meydana geldi.");

                return Failure<OrderCreatedResultDto>(
                    "Sipariş oluşturulamadı.");
            }

            // Observer Pattern
            try
            {
                await _orderSubject.NotifyAsync(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "{OrderNumber} bildirimleri oluşturulamadı.",
                    order.OrderNumber);
            }

            try
            {
                await _cartService.ClearCartAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "{OrderNumber} sonrası sepet temizlenemedi.",
                    order.OrderNumber);
            }

            return new ResultDto<OrderCreatedResultDto>
            {
                IsSuccess = true,
                Message = "Siparişiniz başarıyla oluşturuldu.",

                Data = new OrderCreatedResultDto
                {
                    OrderId = order.Id,
                    OrderNumber = order.OrderNumber,
                    OrderType = (int)order.OrderType,
                    OrderStatus = (int)order.OrderStatus,
                    TotalPrice = order.TotalPrice,
                    OrderDate = order.OrderDate
                }
            };
        }

        // SİPARİŞ LİSTELEME
        public async Task<List<OrderListDto>> GetOrdersAsync(
            int? status = null,
            int? orderType = null)
        {
            var orders = await _orderRepository.GetOrdersAsync(
                status.HasValue
                    ? (OrderStatus?)status.Value
                    : null,

                orderType.HasValue
                    ? (OrderType?)orderType.Value
                    : null);

            return orders.Select(order => new OrderListDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,

                CustomerName = order.Customer == null
                    ? null
                    : $"{order.Customer.FirstName} " +
                      $"{order.Customer.LastName}",

                OrderType = (int)order.OrderType,
                OrderTypeName = order.OrderType.ToString(),

                OrderStatus = (int)order.OrderStatus,
                OrderStatusName = order.OrderStatus.ToString(),

                OrderDate = order.OrderDate,
                TotalPrice = order.TotalPrice,
                TableNumber = order.Table?.TableNumber

            }).ToList();
        }

        // SİPARİŞ DETAYI
        public async Task<ResultDto<OrderDetailDto>>
            GetOrderDetailAsync(int id)
        {
            var order =
                await _orderRepository.GetOrderWithDetailsAsync(id);

            if (order == null)
            {
                return Failure<OrderDetailDto>(
                    "Sipariş bulunamadı.");
            }

            // State Pattern
            var stateContext =
                new OrderStateContext(order, _stateResolver);

            var allowedStatuses = stateContext
                .GetAllowedNextStatuses()
                .Select(x => (int)x)
                .ToList();

            var histories =
                await _historyRepository.GetByOrderIdAsync(id);

            var detail = new OrderDetailDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,

                OrderType = (int)order.OrderType,
                OrderTypeName = order.OrderType.ToString(),

                OrderStatus = (int)order.OrderStatus,
                OrderStatusName = order.OrderStatus.ToString(),

                OrderDate = order.OrderDate,

                Customer = order.Customer == null
                    ? null
                    : order.Customer.Adapt<CustomerDto>(),

                DeliveryAddress = order.DeliveryAddress,
                PickupTime = order.PickupTime,
                TableNumber = order.Table?.TableNumber,
                Note = order.Note,

                SubTotal = order.SubTotal,
                DeliveryFee = order.DeliveryFee,
                TotalPrice = order.TotalPrice,

                AllowedNextStatuses = allowedStatuses,

                Items = order.OrderDetails.Select(item =>
                    new OrderItemDto
                    {
                        Id = item.Id,
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,

                        SizeType = (int)item.SizeType,
                        SizeName = item.SizeType.ToString(),

                        Quantity = item.Quantity,
                        BasePrice = item.BasePrice,
                        SizeAdditionalPrice = item.SizeAdditionalPrice,
                        OptionsTotalPrice = item.OptionsTotalPrice,
                        UnitPrice = item.UnitPrice,
                        LineTotal = item.LineTotal,
                        Note = item.Note,

                        Options = item.OrderDetailOptions
                            .Select(option => new OrderDetailOptionDto
                            {
                                Id = option.Id,
                                OptionName = option.OptionName,
                                OptionType = (int)option.OptionType,
                                OptionTypeName =
                                    option.OptionType.ToString(),

                                AdditionalPrice =
                                    option.AdditionalPrice
                            }).ToList()

                    }).ToList(),

                StatusHistories = histories.Select(history =>
                    new OrderStatusHistoryDto
                    {
                        Id = history.Id,

                        OldStatus = history.OldStatus.HasValue
                            ? (int?)history.OldStatus.Value
                            : null,

                        OldStatusName =
                            history.OldStatus?.ToString(),

                        NewStatus = (int)history.NewStatus,
                        NewStatusName = history.NewStatus.ToString(),

                        Description = history.Description,

                        ChangedByUserName =
                            history.ChangedByUser == null
                                ? null
                                : $"{history.ChangedByUser.FirstName} " +
                                  $"{history.ChangedByUser.LastName}",

                        CreatedAt = history.CreatedAt

                    }).ToList()
            };

            return new ResultDto<OrderDetailDto>
            {
                IsSuccess = true,
                Data = detail
            };
        }

        // SİPARİŞ DURUMU GÜNCELLEME
        public async Task<ResultDto> UpdateOrderStatusAsync(
            UpdateOrderStatusDto dto,
            Guid? changedByUserId = null)
        {
            // 1. DTO doğrulaması
            var validationResult =
                await _statusValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Geçersiz durum bilgisi.",
                    Errors = validationResult.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
                };
            }

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // 2. Siparişi getir
                var order =
                    await _orderRepository.GetByIdAsync(dto.OrderId);

                if (order == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();

                    return new ResultDto
                    {
                        IsSuccess = false,
                        Message = "Sipariş bulunamadı."
                    };
                }

                // 3. Eski ve yeni durum
                var oldStatus = order.OrderStatus;
                var newStatus = (OrderStatus)dto.NewStatus;

                // 4. State Pattern
                var stateContext =
                    new OrderStateContext(order, _stateResolver);

                var stateResult =
                    stateContext.ChangeState(newStatus);

                // 5. Geçiş geçersizse işlemi durdur
                if (!stateResult.IsSuccess)
                {
                    await _unitOfWork.RollbackTransactionAsync();

                    return stateResult;
                }

                // 6. Sipariş durum geçmişini oluştur
                var history = new OrderStatusHistory
                {
                    OrderId = order.Id,
                    OldStatus = oldStatus,
                    NewStatus = newStatus,

                    Description =
                        string.IsNullOrWhiteSpace(dto.Description)
                            ? $"{oldStatus} → {newStatus}"
                            : dto.Description.Trim(),

                    ChangedByUserId = changedByUserId
                };

                await _historyRepository.AddAsync(history);

                // Sipariş EF Core tarafından takip edildiği için
                // ayrıca Update çağırmamız gerekmiyor.

                // 7. Değişiklikleri kaydet
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "Sipariş durumu güncellendi."
                };
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();

                _logger.LogError(
                    ex,
                    "{OrderId} siparişinin durumu güncellenemedi.",
                    dto.OrderId);

                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "Sipariş durumu güncellenemedi."
                };
            }
        }

        // YARDIMCI METOTLAR
        private async Task<string> GenerateOrderNumberAsync()
        {
            string orderNumber;

            do
            {
                orderNumber =
                    $"CF-{DateTime.UtcNow:yyyyMMdd}-" +
                    Guid.NewGuid().ToString("N")
                        .Substring(0, 8)
                        .ToUpperInvariant();
            }
            while (await _orderRepository
                .OrderNumberExistsAsync(orderNumber));

            return orderNumber;
        }

        private static ResultDto<T> Failure<T>(string message)
        {
            return new ResultDto<T>
            {
                IsSuccess = false,
                Message = message
            };
        }
    }
}