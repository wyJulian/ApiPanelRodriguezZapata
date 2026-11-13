using Application.Companies.Create;
using Application.Companies.Delete;
using Application.Companies.GetAll;
using Application.Companies.GetById;
using Application.Companies.Update;
using Domain.Companies;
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
    [PageAccess("empresa", ReadOpen = true)]
    public class CompanyController : ControllerBase
    {
        private readonly ISender _sender;

        public CompanyController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllCompanyAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CompanyDTO>>> GetAllCompanyAsync()
        {
            var items = await _sender.Send(new GetAllCompanyQuery {  });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetCompanyAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CompanyDTO>> GetCompanyAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetCompanyByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateCompanyAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CompanyDTO>> CreateCompanyAsync([FromBody] CreateCompanyCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetCompanyAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateCompanyAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CompanyDTO>> UpdateCompanyAsync([FromBody] UpdateCompanyCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteCompanyAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteCompanyAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteCompanyCommand { Id = id });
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
