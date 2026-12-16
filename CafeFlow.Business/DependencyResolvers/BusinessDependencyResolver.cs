using CafeFlow.Business.Mappings;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Abstract;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Concrate;
using CafeFlow.Business.Patterns.ChainOfResponsibility.Handlers;
using CafeFlow.Business.Patterns.FactoryMethod.Abstract;
using CafeFlow.Business.Patterns.FactoryMethod.Concrete;
using CafeFlow.Business.Patterns.FactoryMethod.Resolvers;
using CafeFlow.Business.Patterns.Observer.Abstract;
using CafeFlow.Business.Patterns.Observer.Concrate;
using CafeFlow.Business.Patterns.State.Abstract;
using CafeFlow.Business.Patterns.State.States;
using CafeFlow.Business.Patterns.State.Resolvers;
using CafeFlow.Business.Patterns.Observer.Observers;
using CafeFlow.Business.Patterns.Strategy.Abstract;
using CafeFlow.Business.Patterns.Strategy.Concrete;
using CafeFlow.Business.Patterns.Strategy.Resolvers;
using CafeFlow.Business.Services.Abstract;
using CafeFlow.Business.Services.Concrete;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CafeFlow.Business.DependencyResolvers
{
    public static class BusinessDependencyResolver
    {
        public static IServiceCollection AddBusiness(
            this IServiceCollection services)
        {
            // Mapster Configuration
            MappingConfig.RegisterMappings();

            // FluentValidation Registration
            services.AddValidatorsFromAssembly(
                typeof(BusinessDependencyResolver).Assembly);

            // Business Services
            services.AddScoped<ICategoryService, CategoryService>();

            services.AddScoped<IProductService, ProductService>();

            services.AddScoped<ITableService, TableService>();
            services.AddScoped<IProductPricingService, ProductPricingService>();
            // Strategy Pattern
            services.AddScoped<IOrderPricingStrategy, DeliveryPricingStrategy>();

            services.AddScoped<IOrderPricingStrategy, PickupPricingStrategy>();

            services.AddScoped<IOrderPricingStrategy, DineInPricingStrategy>();
            services.AddScoped<ICartService, CartService>();

            services.AddScoped<IOrderPricingStrategyResolver,
                OrderPricingStrategyResolver>();

            // Chain of Responsibility Handlers
            services.AddScoped<CartValidationHandler>();
            services.AddScoped<ProductValidationHandler>();
            services.AddScoped<OrderTypeValidationHandler>();
            services.AddScoped<CustomerValidationHandler>();
            services.AddScoped<DeliveryAddressValidationHandler>();
            services.AddScoped<TableValidationHandler>();
            services.AddScoped<PriceValidationHandler>();

            // Order Validation Chain
            services.AddScoped<IOrderValidationChain, OrderValidationChain>();

            // Factory Method Pattern
            services.AddScoped<IOrderFactory, DeliveryOrderFactory>();
            services.AddScoped<IOrderFactory, PickupOrderFactory>();
            services.AddScoped<IOrderFactory, DineInOrderFactory>();

            services.AddScoped<IOrderFactoryResolver, OrderFactoryResolver>();

            services.AddScoped<IOrderService, OrderService>();

            // Observer Pattern
            services.AddScoped<IOrderObserver, KitchenObserver>();
            services.AddScoped<IOrderObserver, CashierObserver>();
            services.AddScoped<IOrderObserver, CustomerObserver>();

            services.AddScoped<IOrderSubject, OrderSubject>();

            // State Pattern
            services.AddScoped<IOrderState, ReceivedState>();
            services.AddScoped<IOrderState, PreparingState>();
            services.AddScoped<IOrderState, ReadyState>();
            services.AddScoped<IOrderState, DeliveredState>();
            services.AddScoped<IOrderState, CancelledState>();

            services.AddScoped<IOrderStateResolver, OrderStateResolver>();





            return services;
        }
    }
}