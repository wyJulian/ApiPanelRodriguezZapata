using Domain.Reports;
using Application.DeleteBlocks.Get;
using Application.Pages.Create;
using Application.Pages.Delete;
using Application.Pages.GetAll;
using Application.Pages.GetById;
using Application.Pages.Update;
using ApiPanelRodriguezZapata.Authorization;
using Domain.Pages;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("paginas", ReadOpen = true)]
    public class PageController : ControllerBase
    {
        private readonly ISender _sender;

        public PageController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("", Name = "GetAllPageAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PageDTO>>> GetAllPageAsync()
        {
            return Ok(await _sender.Send(new GetAllPageQuery()));
        }

        [HttpGet("{id:int}", Name = "GetPageAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PageDTO>> GetPageAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetPageByIdQuery { Id = id });
                return item == null ? NotFound() : Ok(item);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPost("", Name = "CreatePageAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PageDTO>> CreatePageAsync([FromBody] CreatePageCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetPageAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdatePageAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PageDTO>> UpdatePageAsync([FromBody] UpdatePageCommand command, int id)
        {
            command.Id = id;

            try
            {
                var updated = await _sender.Send(command);
                return updated == null ? NotFound() : Ok(updated);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpDelete("{id:int}", Name = "DeletePageAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeletePageAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeletePageCommand { Id = id });
                return deleted ? NoContent() : NotFound();
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpGet("delete-blocks", Name = "GetPageDeleteBlocksAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DeleteBlockDTO>>> GetPageDeleteBlocksAsync()
        {
            return Ok(await _sender.Send(new GetDeleteBlocksQuery { Entity = "page" }));
        }
    }
}
