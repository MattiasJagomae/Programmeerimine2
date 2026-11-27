using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
	[Authorize(Policy = "AdminOnly")]
	[Route("api/admin/[controller]")]
	[ApiController]
	public abstract class AdminApiBaseController : ControllerBase
	{
	}
}