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
using Application.WorksitePrices.Create;
using Application.WorksitePrices.Delete;
using Application.WorksitePrices.GetAll;
using Application.WorksitePrices.GetById;
using Application.WorksitePrices.Update;
using Domain.WorksitePrices;
using ApiPanelRodriguezZapata.Authorization;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("obras", ReadOpen = true)]
    public class WorksitePriceController : ControllerBase
    {
        private readonly ISender _sender;

        public WorksitePriceController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllWorksitePriceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<WorksitePriceDTO>>> GetAllWorksitePriceAsync([FromQuery] int? worksiteId = null)
        {
            var items = await _sender.Send(new GetAllWorksitePriceQuery { WorksiteId = worksiteId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetWorksitePriceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorksitePriceDTO>> GetWorksitePriceAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetWorksitePriceByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateWorksitePriceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<WorksitePriceDTO>> CreateWorksitePriceAsync([FromBody] CreateWorksitePriceCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetWorksitePriceAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateWorksitePriceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorksitePriceDTO>> UpdateWorksitePriceAsync([FromBody] UpdateWorksitePriceCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteWorksitePriceAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteWorksitePriceAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteWorksitePriceCommand { Id = id });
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
