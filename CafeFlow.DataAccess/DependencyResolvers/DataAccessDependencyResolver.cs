using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.DataAccess.Repositories.Concrete;
using CafeFlow.DataAccess.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CafeFlow.DataAccess.DependencyResolvers
{
    public static class DataAccessDependencyResolver
    {
        public static IServiceCollection AddDataAccess(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<CafeFlowContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            // Generic Repository
            services.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>));

            // Specific Repositories
            services.AddScoped<ICategoryRepository,
                CategoryRepository>();

            services.AddScoped<IProductRepository,
                ProductRepository>();

            services.AddScoped<IProductSizeRepository,
                ProductSizeRepository>();

            services.AddScoped<IProductOptionRepository,
                ProductOptionRepository>();

            services.AddScoped<ITableRepository,
                TableRepository>();

            services.AddScoped<ICustomerRepository,
                CustomerRepository>();

            services.AddScoped<IOrderRepository,
                OrderRepository>();

            services.AddScoped<IOrderStatusHistoryRepository,
                OrderStatusHistoryRepository>();

            services.AddScoped<INotificationRepository,
                NotificationRepository>();

            // Unit of Work
            services.AddScoped<IUnitOfWork,
                UnitOfWork.UnitOfWork>();

            return services;
        }
    }
}