using CafeFlow.Dto.TableDtos;

namespace CafeFlow.Business.Services.Abstract
{
    public interface ITableService
    {
        Task<List<TableDto>> GetActiveTablesAsync();

        Task<TableValidationResultDto>
            ValidateQrCodeAsync(string? qrCode);
    }
}