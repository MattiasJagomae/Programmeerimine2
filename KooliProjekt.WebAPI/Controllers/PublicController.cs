using System.Security.Claims;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    [Route("api/public")]
    [ApiController]
    [Authorize] 
    public class PublicController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("transactions")]
        public async Task<IActionResult> GetMyTransactions([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
           
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

           
            return Ok(new { userId = userId, message = "Siin on ainult sisselogitud kasutaja andmed" });
        }
    }
}