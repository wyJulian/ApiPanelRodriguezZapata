using Application.MonthlyOperations.Create;
using Application.MonthlyOperations.Delete;
using Application.MonthlyOperations.GetAll;
using Application.MonthlyOperations.GetById;
using Application.MonthlyOperations.Update;
using Domain.MonthlyOperations;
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
    public class MonthlyOperationController : ControllerBase
    {
        private readonly ISender _sender;

        public MonthlyOperationController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllMonthlyOperationAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<MonthlyOperationDTO>>> GetAllMonthlyOperationAsync([FromQuery] int? truckId = null)
        {
            var items = await _sender.Send(new GetAllMonthlyOperationQuery { TruckId = truckId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetMonthlyOperationAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MonthlyOperationDTO>> GetMonthlyOperationAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetMonthlyOperationByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateMonthlyOperationAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MonthlyOperationDTO>> CreateMonthlyOperationAsync([FromBody] CreateMonthlyOperationCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetMonthlyOperationAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateMonthlyOperationAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MonthlyOperationDTO>> UpdateMonthlyOperationAsync([FromBody] UpdateMonthlyOperationCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteMonthlyOperationAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteMonthlyOperationAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteMonthlyOperationCommand { Id = id });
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
