using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using KooliProjekt.Application.features.Asset;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.WebAPI.Controllers
{
    public class AddFileRequest
    {
        public IFormFile File { get; set; }
    }

    public class AssetsController : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public AssetsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new GetAssetQuery { Id = id });
            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] GetAssetListQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<OperationResult<int>>> Post([FromBody] SaveAssetCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<OperationResult<Unit>>> Delete(int id)
        {
            var command = new DeleteAssetCommand { Id = id };
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/files")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddFile(int id, [FromForm] AddFileRequest request)
        {
            var command = new AddFileCommand { AssetId = id, File = request?.File };
            var result = await _mediator.Send(command);
            if (result?.Errors != null && result.Errors.Count > 0)
            {
                return BadRequest(result.Errors);
            }

            return Ok();
        }

        [HttpGet("{id}/files")]
        public async Task<IActionResult> ListFiles(int id)
        {
            var query = new ListFilesQuery { AssetId = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}/files/{fileName}")]
        public async Task<IActionResult> GetFile(int id, string fileName)
        {
            var query = new GetFileQuery { AssetId = id, FileName = fileName };
            var stream = await _mediator.Send(query);
            if (stream == null)
            {
                return NotFound();
            }

            return File(stream, "application/octet-stream", fileName);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}/files/{fileName}")]
        public async Task<IActionResult> DeleteFile(int id, string fileName)
        {
            var command = new DeleteFileCommand { AssetId = id, FileName = fileName };
            var result = await _mediator.Send(command);
            if (result?.Errors != null && result.Errors.Count > 0)
            {
                return BadRequest(result.Errors);
            }

            return NoContent();
        }
    }
}