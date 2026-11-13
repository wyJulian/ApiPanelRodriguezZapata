using Application.BillingStatements.Compose;
using Application.BillingStatements.Create;
using Application.BillingStatements.Delete;
using Application.BillingStatements.Export;
using Application.BillingStatements.GetAll;
using Application.BillingStatements.GetById;
using Application.BillingStatements.Merge;
using Application.BillingStatements.Recompose;
using Application.BillingStatements.Update;
using Domain.BillingStatements;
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
    [PageAccess("relaciones", ReadOpen = true)]
    public class BillingStatementController : ControllerBase
    {
        private readonly ISender _sender;

        public BillingStatementController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllBillingStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<BillingStatementDTO>>> GetAllBillingStatementAsync([FromQuery] int? clientId = null, [FromQuery] int? invoiceId = null)
        {
            var items = await _sender.Send(new GetAllBillingStatementQuery { ClientId = clientId, InvoiceId = invoiceId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetBillingStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BillingStatementDTO>> GetBillingStatementAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetBillingStatementByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateBillingStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BillingStatementDTO>> CreateBillingStatementAsync([FromBody] CreateBillingStatementCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetBillingStatementAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPost("compose", Name = "ComposeBillingStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BillingStatementDTO>> ComposeBillingStatementAsync([FromBody] ComposeBillingStatementCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetBillingStatementAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpGet("{id:int}/excel", Name = "ExportBillingStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ExportBillingStatementAsync(int id)
        {
            try
            {
                var file = await _sender.Send(new ExportBillingStatementQuery { Id = id });
                if (file == null)
                {
                    return NotFound();
                }

                return File(file.Content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file.FileName);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPost("merge", Name = "MergeBillingStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BillingStatementDTO>> MergeBillingStatementAsync([FromBody] MergeBillingStatementCommand command)
        {
            try
            {
                var merged = await _sender.Send(command);
                if (merged == null)
                {
                    return NotFound();
                }

                return Ok(merged);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}/compose", Name = "RecomposeBillingStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BillingStatementDTO>> RecomposeBillingStatementAsync([FromBody] RecomposeBillingStatementCommand command, int id)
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

        [HttpPut("{id:int}", Name = "UpdateBillingStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BillingStatementDTO>> UpdateBillingStatementAsync([FromBody] UpdateBillingStatementCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteBillingStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteBillingStatementAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteBillingStatementCommand { Id = id });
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
