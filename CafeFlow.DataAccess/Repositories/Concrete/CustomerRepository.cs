using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Repositories.Concrete
{
    public class CustomerRepository
        : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(CafeFlowContext context)
            : base(context)
        {
        }

        public async Task<Customer?> GetByAppUserIdAsync(
            Guid appUserId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(x =>
                    x.AppUserId == appUserId);
        }

        public async Task<List<Customer>> GetByPhoneNumberAsync(
            string phoneNumber)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.PhoneNumber == phoneNumber)
                .ToListAsync();
        }

        public async Task<List<Customer>> GetByEmailAsync(
            string email)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.Email == email)
                .ToListAsync();
        }
    }
}