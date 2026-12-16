using CafeFlow.Entities.Concrete;

namespace CafeFlow.DataAccess.Repositories.Abstract
{
    public interface ICustomerRepository
        : IGenericRepository<Customer>
    {
        Task<Customer?> GetByAppUserIdAsync(Guid appUserId);

        Task<List<Customer>> GetByPhoneNumberAsync(
            string phoneNumber);

        Task<List<Customer>> GetByEmailAsync(string email);
    }
}