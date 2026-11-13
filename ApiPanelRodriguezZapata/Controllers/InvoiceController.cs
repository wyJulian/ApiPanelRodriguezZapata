using Application.Invoices.Create;
using Application.Invoices.Delete;
using Application.Invoices.GetAll;
using Application.Invoices.GetById;
using Application.Invoices.Issue;
using Application.Invoices.MarkPaid;
using Application.Invoices.Update;
using Domain.Invoices;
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
    [PageAccess("cartera")]
    public class InvoiceController : ControllerBase
    {
        private readonly ISender _sender;

        public InvoiceController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllInvoiceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<InvoiceDTO>>> GetAllInvoiceAsync([FromQuery] int? clientId = null)
        {
            var items = await _sender.Send(new GetAllInvoiceQuery { ClientId = clientId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetInvoiceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceDTO>> GetInvoiceAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetInvoiceByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateInvoiceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoiceDTO>> CreateInvoiceAsync([FromBody] CreateInvoiceCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetInvoiceAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateInvoiceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceDTO>> UpdateInvoiceAsync([FromBody] UpdateInvoiceCommand command, int id)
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

        [HttpPost("issue", Name = "IssueInvoiceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoiceDTO>> IssueInvoiceAsync([FromBody] IssueInvoiceCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetInvoiceAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPost("{id:int}/mark-paid", Name = "MarkInvoicePaidAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoiceDTO>> MarkInvoicePaidAsync(int id, [FromBody] MarkInvoicePaidCommand command)
        {
            command.Id = id;
            command.RecordedBy = User.FindFirst("name")?.Value;

            try
            {
                return Ok(await _sender.Send(command));
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpDelete("{id:int}", Name = "DeleteInvoiceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteInvoiceAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteInvoiceCommand { Id = id });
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
