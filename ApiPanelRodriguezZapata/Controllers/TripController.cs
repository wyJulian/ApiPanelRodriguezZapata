using Application.Trips.Create;
using Application.Trips.Delete;
using Application.Trips.GetAll;
using Application.Trips.GetById;
using Application.Trips.Update;
using Domain.Trips;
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
    [PageAccess("viajes", ReadOpen = true)]
    public class TripController : ControllerBase
    {
        private readonly ISender _sender;

        public TripController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllTripAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TripDTO>>> GetAllTripAsync([FromQuery] int? truckId = null, [FromQuery] int? clientId = null, [FromQuery] int? worksiteId = null, [FromQuery] int? billingStatementId = null, [FromQuery] int? invoiceId = null)
        {
            var items = await _sender.Send(new GetAllTripQuery { TruckId = truckId, ClientId = clientId, WorksiteId = worksiteId, BillingStatementId = billingStatementId, InvoiceId = invoiceId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetTripAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TripDTO>> GetTripAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetTripByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateTripAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TripDTO>> CreateTripAsync([FromBody] CreateTripCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetTripAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateTripAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TripDTO>> UpdateTripAsync([FromBody] UpdateTripCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteTripAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteTripAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteTripCommand { Id = id });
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
