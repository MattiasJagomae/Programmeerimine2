using System.Security.Claims;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using KooliProjekt.Application.Features.Public.GetMyTransactions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    [Route("api/public")]
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // --- AVALIKUD ANDMED & REGISTREERIMINE ---

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [AllowAnonymous]
        [HttpGet("assets")]
        public async Task<IActionResult> GetPublicAssets()
        {
            var result = await _mediator.Send(new GetPublicAssetsQuery());
            return Result(result);
        }

        // --- PROFIIL ---

        [HttpGet("profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var result = await _mediator.Send(new GetMyProfileQuery());
            return Result(result);
        }

        // --- PORTFELLID ---

        [HttpGet("portfolios")]
        public async Task<IActionResult> GetMyPortfolios()
        {
            var result = await _mediator.Send(new GetMyPortfoliosQuery());
            return Result(result);
        }

        [HttpPost("portfolios")]
        public async Task<IActionResult> CreateMyPortfolio([FromBody] CreateMyPortfolioCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        // --- TEHINGUD JA KIIRTOIMING ---

        [HttpGet("transactions")]
        public async Task<IActionResult> GetMyTransactions([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var query = new GetMyTransactionsQuery(userId, page, pageSize);

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("trading/buy")]
        public async Task<IActionResult> BuyAsset([FromBody] BuyAssetCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpPost("trading/sell")]
        public async Task<IActionResult> SellAsset([FromBody] SellAssetCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpPost("transactions/{id}/complete")]
        public async Task<IActionResult> CompleteMyTransaction(int id)
        {
            var command = new CompleteMyTransactionCommand { Id = id };
            var result = await _mediator.Send(command);
            return Result(result);
        }
    }
}