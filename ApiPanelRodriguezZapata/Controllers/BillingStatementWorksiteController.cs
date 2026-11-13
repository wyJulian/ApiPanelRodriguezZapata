using Application.BillingStatements.Create;
using Application.BillingStatements.Delete;
using Application.BillingStatements.GetAll;
using Application.BillingStatements.GetById;
using Application.BillingStatements.Update;
using Domain.BillingStatements;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.BillingStatementWorksites.Create;
using Application.BillingStatementWorksites.Delete;
using Application.BillingStatementWorksites.GetAll;
using Application.BillingStatementWorksites.GetById;
using Application.BillingStatementWorksites.Update;
using Domain.BillingStatementWorksites;
using ApiPanelRodriguezZapata.Authorization;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("relaciones", ReadOpen = true)]
    public class BillingStatementWorksiteController : ControllerBase
    {
        private readonly ISender _sender;

        public BillingStatementWorksiteController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllBillingStatementWorksiteAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<BillingStatementWorksiteDTO>>> GetAllBillingStatementWorksiteAsync([FromQuery] int? billingStatementId = null, [FromQuery] int? worksiteId = null)
        {
            var items = await _sender.Send(new GetAllBillingStatementWorksiteQuery { BillingStatementId = billingStatementId, WorksiteId = worksiteId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetBillingStatementWorksiteAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BillingStatementWorksiteDTO>> GetBillingStatementWorksiteAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetBillingStatementWorksiteByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateBillingStatementWorksiteAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BillingStatementWorksiteDTO>> CreateBillingStatementWorksiteAsync([FromBody] CreateBillingStatementWorksiteCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetBillingStatementWorksiteAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateBillingStatementWorksiteAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BillingStatementWorksiteDTO>> UpdateBillingStatementWorksiteAsync([FromBody] UpdateBillingStatementWorksiteCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteBillingStatementWorksiteAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteBillingStatementWorksiteAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteBillingStatementWorksiteCommand { Id = id });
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
