using CafeFlow.Business.Services.Abstract;
using CafeFlow.DataAccess.Repositories.Abstract;
using CafeFlow.Dto.TableDtos;
using Mapster;

namespace CafeFlow.Business.Services.Concrete
{
    public class TableService : ITableService
    {
        private readonly ITableRepository
            _tableRepository;

        public TableService(
            ITableRepository tableRepository)
        {
            _tableRepository = tableRepository;
        }

        public async Task<List<TableDto>>
            GetActiveTablesAsync()
        {
            var tables = await _tableRepository
                .GetActiveTablesAsync();

            return tables.Adapt<List<TableDto>>();
        }

        public async Task<TableValidationResultDto>
            ValidateQrCodeAsync(string? qrCode)
        {
            if (string.IsNullOrWhiteSpace(qrCode))
            {
                return new TableValidationResultDto
                {
                    IsValid = false,
                    Message = "QR kod bilgisi bulunamadı."
                };
            }

            qrCode = qrCode.Trim();

            if (!Guid.TryParseExact(
                    qrCode, "N", out var parsedQrCode))
            {
                return new TableValidationResultDto
                {
                    IsValid = false,
                    Message = "QR kod formatı geçersiz."
                };
            }

            var table = await _tableRepository
                .GetByQrCodeAsync(
                    parsedQrCode.ToString("N"));

            if (table == null)
            {
                return new TableValidationResultDto
                {
                    IsValid = false,
                    Message = "Geçersiz masa QR kodu."
                };
            }

            if (!table.IsActive)
            {
                return new TableValidationResultDto
                {
                    IsValid = false,
                    Message = "Bu masa şu anda hizmet dışıdır."
                };
            }

            return new TableValidationResultDto
            {
                IsValid = true,
                Message = "Masa başarıyla doğrulandı.",
                TableId = table.Id,
                TableNumber = table.TableNumber
            };
        }
    }
}