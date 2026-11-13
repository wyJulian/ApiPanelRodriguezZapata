using Application.Trucks.Create;
using Application.Trucks.Delete;
using Application.Trucks.GetAll;
using Application.Trucks.GetById;
using Application.Trucks.Update;
using Domain.Trucks;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.TruckScheduledMaintenances.Create;
using Application.TruckScheduledMaintenances.Delete;
using Application.TruckScheduledMaintenances.GetAll;
using Application.TruckScheduledMaintenances.GetById;
using Application.TruckScheduledMaintenances.Update;
using Domain.TruckScheduledMaintenances;
using ApiPanelRodriguezZapata.Authorization;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("volquetas")]
    public class TruckScheduledMaintenanceController : ControllerBase
    {
        private readonly ISender _sender;

        public TruckScheduledMaintenanceController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllTruckScheduledMaintenanceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TruckScheduledMaintenanceDTO>>> GetAllTruckScheduledMaintenanceAsync([FromQuery] int? truckId = null)
        {
            var items = await _sender.Send(new GetAllTruckScheduledMaintenanceQuery { TruckId = truckId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetTruckScheduledMaintenanceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TruckScheduledMaintenanceDTO>> GetTruckScheduledMaintenanceAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetTruckScheduledMaintenanceByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateTruckScheduledMaintenanceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TruckScheduledMaintenanceDTO>> CreateTruckScheduledMaintenanceAsync([FromBody] CreateTruckScheduledMaintenanceCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetTruckScheduledMaintenanceAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateTruckScheduledMaintenanceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TruckScheduledMaintenanceDTO>> UpdateTruckScheduledMaintenanceAsync([FromBody] UpdateTruckScheduledMaintenanceCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteTruckScheduledMaintenanceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteTruckScheduledMaintenanceAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteTruckScheduledMaintenanceCommand { Id = id });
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
