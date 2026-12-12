using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        private IDbContextTransaction _currentTransaction;

        public UnitOfWork(
            ApplicationDbContext dbContext,
            IAssetRepository assetRepository,
            IAssetClassRepository assetClassRepository,
            IAssetMonthlyRepository assetMonthlyRepository,
            ICashFlowRepository cashFlowRepository,
            IPortfolioRepository portfolioRepository,
            ITransactionRepository transactionRepository,
            IUserRepository userRepository)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            AssetRepository = assetRepository ?? throw new ArgumentNullException(nameof(assetRepository));
            AssetClassRepository = assetClassRepository ?? throw new ArgumentNullException(nameof(assetClassRepository));
            AssetMonthlyRepository = assetMonthlyRepository ?? throw new ArgumentNullException(nameof(assetMonthlyRepository));
            CashFlowRepository = cashFlowRepository ?? throw new ArgumentNullException(nameof(cashFlowRepository));
            PortfolioRepository = portfolioRepository ?? throw new ArgumentNullException(nameof(portfolioRepository));
            TransactionRepository = transactionRepository ?? throw new ArgumentNullException(nameof(transactionRepository));
            UserRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public IAssetRepository AssetRepository { get; }
        public IAssetClassRepository AssetClassRepository { get; }
        public IAssetMonthlyRepository AssetMonthlyRepository { get; }
        public ICashFlowRepository CashFlowRepository { get; }
        public IPortfolioRepository PortfolioRepository { get; }
        public ITransactionRepository TransactionRepository { get; }
        public IUserRepository UserRepository { get; }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction != null)
            {
                return;
            }

            _currentTransaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);

                if (_currentTransaction != null)
                {
                    await _currentTransaction.CommitAsync(cancellationToken);
                }
            }
            catch
            {
                await RollbackAsync(cancellationToken);
                throw;
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
        }

        public async Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.RollbackAsync(cancellationToken);
                }
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
        }

        public void Dispose()
        {
            _currentTransaction?.Dispose();
            _dbContext.Dispose();
        }
    }
}