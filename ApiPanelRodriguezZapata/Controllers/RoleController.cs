using Domain.Reports;
using Application.DeleteBlocks.Get;
using Application.Roles.Create;
using Application.Roles.Delete;
using Application.Roles.GetAll;
using Application.Roles.GetById;
using Application.Roles.SetPages;
using Application.Roles.Update;
using ApiPanelRodriguezZapata.Authorization;
using Domain.Roles;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("roles", ReadOpen = true)]
    public class RoleController : ControllerBase
    {
        private readonly ISender _sender;

        public RoleController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("", Name = "GetAllRoleAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<RoleDTO>>> GetAllRoleAsync()
        {
            return Ok(await _sender.Send(new GetAllRoleQuery()));
        }

        [HttpGet("{id:int}", Name = "GetRoleAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RoleDTO>> GetRoleAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetRoleByIdQuery { Id = id });
                return item == null ? NotFound() : Ok(item);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPost("", Name = "CreateRoleAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RoleDTO>> CreateRoleAsync([FromBody] CreateRoleCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetRoleAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateRoleAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RoleDTO>> UpdateRoleAsync([FromBody] UpdateRoleCommand command, int id)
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

        [HttpPut("{id:int}/pages", Name = "SetRolePagesAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RoleDTO>> SetRolePagesAsync([FromBody] SetRolePagesCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteRoleAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteRoleAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteRoleCommand { Id = id });
                return deleted ? NoContent() : NotFound();
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpGet("delete-blocks", Name = "GetRoleDeleteBlocksAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DeleteBlockDTO>>> GetRoleDeleteBlocksAsync()
        {
            return Ok(await _sender.Send(new GetDeleteBlocksQuery { Entity = "role" }));
        }
    }
}
