using Application.Maintenances.Create;
using Application.Maintenances.Delete;
using Application.Maintenances.GetAll;
using Application.Maintenances.GetById;
using Application.Maintenances.Update;
using Domain.Maintenances;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ApiPanelRodriguezZapata.Authorization;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("volquetas")]
    public class MaintenanceController : ControllerBase
    {
        private readonly ISender _sender;

        public MaintenanceController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllMaintenanceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<MaintenanceDTO>>> GetAllMaintenanceAsync([FromQuery] int? truckId = null, [FromQuery] int? expenseId = null)
        {
            var items = await _sender.Send(new GetAllMaintenanceQuery { TruckId = truckId, ExpenseId = expenseId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetMaintenanceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MaintenanceDTO>> GetMaintenanceAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetMaintenanceByIdQuery { Id = id });
                if (item == null)
                {
                    return NotFound();
                }

                return Ok(item);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPost(Name = "CreateMaintenanceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MaintenanceDTO>> CreateMaintenanceAsync([FromBody] CreateMaintenanceCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetMaintenanceAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateMaintenanceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MaintenanceDTO>> UpdateMaintenanceAsync([FromBody] UpdateMaintenanceCommand command, int id)
        {
            command.Id = id;

            try
            {
                var updated = await _sender.Send(command);
                if (updated == null)
                {
                    return NotFound();
                }

                return Ok(updated);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpDelete("{id:int}", Name = "DeleteMaintenanceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteMaintenanceAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteMaintenanceCommand { Id = id });
                if (!deleted)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }
    }
}
