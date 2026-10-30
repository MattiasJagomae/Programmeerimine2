using KooliProjekt.Application.features.Transaction;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace KooliProjekt.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public TransactionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var result = await _mediator.Send(new GetTransactionQuery { Id = id });

            return Result(result);
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] GetTransactionListQuery query)
        {
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveTransactionCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteTransactionCommand { Id = id });
            return Result(result);
        }
    }
}