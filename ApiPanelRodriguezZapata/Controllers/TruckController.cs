using Domain.Reports;
using Application.DeleteBlocks.Get;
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
using ApiPanelRodriguezZapata.Authorization;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("volquetas", ReadOpen = true)]
    public class TruckController : ControllerBase
    {
        private readonly ISender _sender;

        public TruckController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllTruckAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TruckDTO>>> GetAllTruckAsync()
        {
            var items = await _sender.Send(new GetAllTruckQuery {  });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetTruckAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TruckDTO>> GetTruckAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetTruckByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateTruckAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TruckDTO>> CreateTruckAsync([FromBody] CreateTruckCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetTruckAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateTruckAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TruckDTO>> UpdateTruckAsync([FromBody] UpdateTruckCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteTruckAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteTruckAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteTruckCommand { Id = id });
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

        [HttpGet("delete-blocks", Name = "GetTruckDeleteBlocksAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DeleteBlockDTO>>> GetTruckDeleteBlocksAsync()
        {
            return Ok(await _sender.Send(new GetDeleteBlocksQuery { Entity = "truck" }));
        }
    }
}
