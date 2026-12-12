using System;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IAssetRepository AssetRepository { get; }
        IAssetClassRepository AssetClassRepository { get; }
        IAssetMonthlyRepository AssetMonthlyRepository { get; }
        ICashFlowRepository CashFlowRepository { get; }
        IPortfolioRepository PortfolioRepository { get; }
        ITransactionRepository TransactionRepository { get; }
        IUserRepository UserRepository { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitAsync(CancellationToken cancellationToken = default);
        Task RollbackAsync(CancellationToken cancellationToken = default);
    }
}