using CafeFlow.DataAccess.Context;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Repositories.Concrete
{
    public class TableRepository
        : GenericRepository<Table>, ITableRepository
    {
        public TableRepository(CafeFlowContext context)
            : base(context)
        {
        }

        public async Task<List<Table>> GetActiveTablesAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.TableNumber)
                .ToListAsync();
        }

        public async Task<Table?> GetByQrCodeAsync(
            string qrCode)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.QrCode == qrCode);
        }

        public async Task<Table?> GetActiveTableByQrCodeAsync(
            string qrCode)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.QrCode == qrCode &&
                    x.IsActive);
        }
    }
}