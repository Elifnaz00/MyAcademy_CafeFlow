using CafeFlow.DataAccess.Context;
using Microsoft.EntityFrameworkCore.Storage;

namespace CafeFlow.DataAccess.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork, IAsyncDisposable
    {
        private readonly CafeFlowContext _context;

        private IDbContextTransaction? _transaction;

        public UnitOfWork(CafeFlowContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            if (_transaction != null)
            {
                throw new InvalidOperationException(
                    "Zaten aktif bir transaction bulunmaktadır.");
            }

            _transaction = await _context.Database
                .BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException(
                    "Aktif transaction bulunamadı.");
            }

            await _transaction.CommitAsync();

            await _transaction.DisposeAsync();

            _transaction = null;
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction == null)
            {
                return;
            }

            try
            {
                await _transaction.RollbackAsync();
            }
            finally
            {
                await _transaction.DisposeAsync();

                _transaction = null;

                _context.ChangeTracker.Clear();
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction != null)
            {
                await RollbackTransactionAsync();
            }
        }
    }
}