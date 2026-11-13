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
using Application.TruckTires.Create;
using Application.TruckTires.Delete;
using Application.TruckTires.GetAll;
using Application.TruckTires.GetById;
using Application.TruckTires.Update;
using Domain.TruckTires;
using ApiPanelRodriguezZapata.Authorization;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("volquetas")]
    public class TruckTireController : ControllerBase
    {
        private readonly ISender _sender;

        public TruckTireController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllTruckTireAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TruckTireDTO>>> GetAllTruckTireAsync([FromQuery] int? truckId = null)
        {
            var items = await _sender.Send(new GetAllTruckTireQuery { TruckId = truckId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetTruckTireAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TruckTireDTO>> GetTruckTireAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetTruckTireByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateTruckTireAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TruckTireDTO>> CreateTruckTireAsync([FromBody] CreateTruckTireCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetTruckTireAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateTruckTireAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TruckTireDTO>> UpdateTruckTireAsync([FromBody] UpdateTruckTireCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteTruckTireAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteTruckTireAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteTruckTireCommand { Id = id });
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
