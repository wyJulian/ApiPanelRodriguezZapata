using Application.Invoices.Create;
using Application.Invoices.Delete;
using Application.Invoices.GetAll;
using Application.Invoices.GetById;
using Application.Invoices.Update;
using Domain.Invoices;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.InvoicePayments.Create;
using Application.InvoicePayments.Delete;
using Application.InvoicePayments.GetAll;
using Application.InvoicePayments.GetById;
using Application.InvoicePayments.Update;
using Domain.InvoicePayments;
using ApiPanelRodriguezZapata.Authorization;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("cartera")]
    public class InvoicePaymentController : ControllerBase
    {
        private readonly ISender _sender;

        public InvoicePaymentController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllInvoicePaymentAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<InvoicePaymentDTO>>> GetAllInvoicePaymentAsync([FromQuery] int? invoiceId = null)
        {
            var items = await _sender.Send(new GetAllInvoicePaymentQuery { InvoiceId = invoiceId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetInvoicePaymentAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoicePaymentDTO>> GetInvoicePaymentAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetInvoicePaymentByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateInvoicePaymentAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoicePaymentDTO>> CreateInvoicePaymentAsync([FromBody] CreateInvoicePaymentCommand command)
        {
            try
            {
                command.RecordedBy = User.FindFirst("name")?.Value;
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetInvoicePaymentAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateInvoicePaymentAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoicePaymentDTO>> UpdateInvoicePaymentAsync([FromBody] UpdateInvoicePaymentCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteInvoicePaymentAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteInvoicePaymentAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteInvoicePaymentCommand { Id = id });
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
