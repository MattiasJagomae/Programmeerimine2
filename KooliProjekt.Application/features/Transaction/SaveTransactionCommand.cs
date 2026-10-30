using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
namespace KooliProjekt.Application.features.Transaction
{

    public class SaveTransactionCommand : IRequest<OperationResult<int>>

    {

        public int Id { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public int AssetId { get; set; }

        public int PortfolioId { get; set; }

    }



    public class SaveTransactionCommandHandler : IRequestHandler<SaveTransactionCommand, OperationResult<int>>

    {

        private readonly ApplicationDbContext _context;



        public SaveTransactionCommandHandler(ApplicationDbContext context)

        {

            _context = context;

        }



        public async Task<OperationResult<int>> Handle(SaveTransactionCommand request, CancellationToken cancellationToken)

        {

            Data.Transaction entity;



            if (request.Id == 0)

            {

                entity = new Data.Transaction();

                _context.Transactions.Add(entity);

            }

            else

            {

                entity = await _context.Transactions.FindAsync(new object[] { request.Id }, cancellationToken);

                if (entity == null)

                {

                    var res = new OperationResult<int>();

                    res.AddError("Tehingut ei leitud.");

                    return res;

                }

            }



            entity.Date = request.Date;

            entity.AssetId = request.AssetId > 0 ? request.AssetId : 1;

            entity.PortfolioId = request.PortfolioId > 0 ? request.PortfolioId : 1;



            await _context.SaveChangesAsync(cancellationToken);



            var result = new OperationResult<int>();

            result.Value = entity.Id;

            return result;

        }

    }
}