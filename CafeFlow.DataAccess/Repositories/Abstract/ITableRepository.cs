using CafeFlow.Entities.Concrete;

namespace CafeFlow.DataAccess.Repositories.Abstract
{
    public interface ITableRepository
        : IGenericRepository<Table>
    {
        Task<List<Table>> GetActiveTablesAsync();

        Task<Table?> GetByQrCodeAsync(string qrCode);

        Task<Table?> GetActiveTableByQrCodeAsync(
            string qrCode);
    }
}