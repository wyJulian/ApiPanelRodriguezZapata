using Application.Invoices.AttachPdf;
using Application.Invoices.GetPdf;
using Application.Invoices.RemovePdf;
using ApiPanelRodriguezZapata.Authorization;
using Domain.Invoices;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("cartera")]
    public class InvoicePdfController : ControllerBase
    {
        private const long MaxRequestBytes = 11 * 1024 * 1024;

        private readonly ISender _sender;

        public InvoicePdfController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("{id:int}", Name = "GetInvoicePdfAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInvoicePdfAsync(int id)
        {
            try
            {
                var pdf = await _sender.Send(new GetInvoicePdfQuery { Id = id });
                if (pdf == null)
                {
                    return NotFound(new { error = "The PDF was not found." });
                }

                Response.Headers.XContentTypeOptions = "nosniff";
                return File(pdf.Content, "application/pdf");
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "AttachInvoicePdfAsync")]
        [EnableRateLimiting("upload")]
        [RequestSizeLimit(MaxRequestBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceDTO>> AttachInvoicePdfAsync(int id, IFormFile file)
        {
            try
            {
                await using var content = file.OpenReadStream();
                var updated = await _sender.Send(new AttachInvoicePdfCommand { Id = id, FileName = file.FileName, Length = file.Length, Content = content });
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

        [HttpDelete("{id:int}", Name = "RemoveInvoicePdfAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveInvoicePdfAsync(int id)
        {
            try
            {
                var removed = await _sender.Send(new RemoveInvoicePdfCommand { Id = id });
                if (!removed)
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
