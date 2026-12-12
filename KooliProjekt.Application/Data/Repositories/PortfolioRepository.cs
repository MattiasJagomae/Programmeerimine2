using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Data.Repositories
{
    public class PortfolioRepository : BaseRepository<Portfolio>, IPortfolioRepository
    {
        public PortfolioRepository(ApplicationDbContext dbContext) : base(dbContext) { }
    }
}