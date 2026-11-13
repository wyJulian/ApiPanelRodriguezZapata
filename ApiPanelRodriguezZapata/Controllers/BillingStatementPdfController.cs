using Application.BillingStatements.AttachPdf;
using Application.BillingStatements.GetPdf;
using Application.BillingStatements.RemovePdf;
using ApiPanelRodriguezZapata.Authorization;
using Domain.BillingStatements;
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
    [PageAccess("relaciones")]
    public class BillingStatementPdfController : ControllerBase
    {
        private const long MaxRequestBytes = 11 * 1024 * 1024;

        private readonly ISender _sender;

        public BillingStatementPdfController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("{id:int}", Name = "GetBillingStatementPdfAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBillingStatementPdfAsync(int id)
        {
            try
            {
                var pdf = await _sender.Send(new GetBillingStatementPdfQuery { Id = id });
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

        [HttpPut("{id:int}", Name = "AttachBillingStatementPdfAsync")]
        [EnableRateLimiting("upload")]
        [RequestSizeLimit(MaxRequestBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BillingStatementDTO>> AttachBillingStatementPdfAsync(int id, IFormFile file)
        {
            try
            {
                await using var content = file.OpenReadStream();
                var updated = await _sender.Send(new AttachBillingStatementPdfCommand { Id = id, FileName = file.FileName, Length = file.Length, Content = content });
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

        [HttpDelete("{id:int}", Name = "RemoveBillingStatementPdfAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveBillingStatementPdfAsync(int id)
        {
            try
            {
                var removed = await _sender.Send(new RemoveBillingStatementPdfCommand { Id = id });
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
