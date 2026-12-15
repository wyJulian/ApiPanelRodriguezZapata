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
using Application.Materials.Create;
using Application.Materials.Delete;
using Application.Materials.GetAll;
using Application.Materials.GetById;
using Application.Materials.Update;
using Domain.Materials;
using ApiPanelRodriguezZapata.Authorization;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("materiales", ReadOpen = true)]
    public class MaterialController : ControllerBase
    {
        private readonly ISender _sender;

        public MaterialController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllMaterialAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<MaterialDTO>>> GetAllMaterialAsync([FromQuery] int? worksiteId = null)
        {
            var items = await _sender.Send(new GetAllMaterialQuery { WorksiteId = worksiteId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetMaterialAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MaterialDTO>> GetMaterialAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetMaterialByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateMaterialAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MaterialDTO>> CreateMaterialAsync([FromBody] CreateMaterialCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetMaterialAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateMaterialAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MaterialDTO>> UpdateMaterialAsync([FromBody] UpdateMaterialCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteMaterialAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteMaterialAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteMaterialCommand { Id = id });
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

        [HttpGet("delete-blocks", Name = "GetMaterialDeleteBlocksAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DeleteBlockDTO>>> GetMaterialDeleteBlocksAsync()
        {
            return Ok(await _sender.Send(new GetDeleteBlocksQuery { Entity = "material" }));
        }
    }
}
