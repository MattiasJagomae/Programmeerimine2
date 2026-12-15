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
        public async Task<IActionResult> GetPublicAssets([FromQuery] GetPublicAssetsQuery query)
        {
            var result = await _mediator.Send(query);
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
        public async Task<IActionResult> GetMyPortfolios([FromQuery] GetMyPortfoliosQuery query)
        {
            var result = await _mediator.Send(query);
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
        public async Task<IActionResult> GetMyTransactions([FromQuery] GetMyTransactionsQuery query)
        {
            query.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            var result = await _mediator.Send(query);
            return Result(result);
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