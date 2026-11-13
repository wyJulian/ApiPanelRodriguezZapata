using Application.DocumentExpirations.Create;
using Application.DocumentExpirations.Delete;
using Application.DocumentExpirations.GetAll;
using Application.DocumentExpirations.GetById;
using Application.DocumentExpirations.Update;
using Domain.DocumentExpirations;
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
    [PageAccess("volquetas")]
    public class DocumentExpirationController : ControllerBase
    {
        private readonly ISender _sender;

        public DocumentExpirationController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllDocumentExpirationAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DocumentExpirationDTO>>> GetAllDocumentExpirationAsync([FromQuery] int? truckId = null)
        {
            var items = await _sender.Send(new GetAllDocumentExpirationQuery { TruckId = truckId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetDocumentExpirationAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DocumentExpirationDTO>> GetDocumentExpirationAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetDocumentExpirationByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateDocumentExpirationAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DocumentExpirationDTO>> CreateDocumentExpirationAsync([FromBody] CreateDocumentExpirationCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetDocumentExpirationAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateDocumentExpirationAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DocumentExpirationDTO>> UpdateDocumentExpirationAsync([FromBody] UpdateDocumentExpirationCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteDocumentExpirationAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteDocumentExpirationAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteDocumentExpirationCommand { Id = id });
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
