using Domain.Reports;
using Application.DeleteBlocks.Get;
using Application.Worksites.Create;
using Application.Worksites.Delete;
using Application.Worksites.GetAll;
using Application.Worksites.GetById;
using Application.Worksites.Update;
using Domain.Worksites;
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
    [PageAccess("obras", ReadOpen = true)]
    public class WorksiteController : ControllerBase
    {
        private readonly ISender _sender;

        public WorksiteController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllWorksiteAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<WorksiteDTO>>> GetAllWorksiteAsync([FromQuery] int? clientId = null)
        {
            var items = await _sender.Send(new GetAllWorksiteQuery { ClientId = clientId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetWorksiteAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorksiteDTO>> GetWorksiteAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetWorksiteByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateWorksiteAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<WorksiteDTO>> CreateWorksiteAsync([FromBody] CreateWorksiteCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetWorksiteAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateWorksiteAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorksiteDTO>> UpdateWorksiteAsync([FromBody] UpdateWorksiteCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteWorksiteAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteWorksiteAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteWorksiteCommand { Id = id });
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

        [HttpGet("delete-blocks", Name = "GetWorksiteDeleteBlocksAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DeleteBlockDTO>>> GetWorksiteDeleteBlocksAsync()
        {
            return Ok(await _sender.Send(new GetDeleteBlocksQuery { Entity = "worksite" }));
        }
    }
}
