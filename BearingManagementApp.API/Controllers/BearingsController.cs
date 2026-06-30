using BearingManagementApp.Application.Features.Bearings.Commands;
using BearingManagementApp.Application.Features.Bearings.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BearingManagementApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BearingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BearingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBearings()
        {
            var bearings = await _mediator.Send(new GetAllBearingsQuery());
            return Ok(bearings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBearingById(Guid id)
        {
            var bearing = await _mediator.Send(new GetBearingByIdQuery(id));
            if (bearing == null)
                return NotFound();

            return Ok(bearing);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBearing([FromBody] CreateBearingCommand command)
        {
            if (command == null)
            {
                return BadRequest();
            }

            var bearing = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetBearingById), new { id = bearing.Id }, bearing);
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateBearing([FromBody] UpdateBearingCommand request)
        {
            if (request == null)
                return BadRequest();

            var bearing = await _mediator.Send(request);
            if (bearing == null)
                return NotFound();

            return Ok(bearing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBearing(Guid id)
        {
            var result = await _mediator.Send(new DeleteBearingCommand(id));
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
