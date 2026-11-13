using Application.AccountsPayable.Create;
using Application.AccountsPayable.Delete;
using Application.AccountsPayable.GetAll;
using Application.AccountsPayable.GetById;
using Application.AccountsPayable.Pay;
using Application.AccountsPayable.Update;
using Domain.AccountsPayable;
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
    [PageAccess("por-pagar")]
    public class AccountPayableController : ControllerBase
    {
        private readonly ISender _sender;

        public AccountPayableController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllAccountPayableAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AccountPayableDTO>>> GetAllAccountPayableAsync([FromQuery] int? truckId = null, [FromQuery] int? expenseId = null, [FromQuery] int? worksiteId = null)
        {
            var items = await _sender.Send(new GetAllAccountPayableQuery { TruckId = truckId, ExpenseId = expenseId, WorksiteId = worksiteId });
            return Ok(items);
        }

        [HttpGet("{id:int}", Name = "GetAccountPayableAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AccountPayableDTO>> GetAccountPayableAsync(int id)
        {
            try
            {
                var item = await _sender.Send(new GetAccountPayableByIdQuery { Id = id });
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

        [HttpPost(Name = "CreateAccountPayableAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AccountPayableDTO>> CreateAccountPayableAsync([FromBody] CreateAccountPayableCommand command)
        {
            try
            {
                var created = await _sender.Send(command);
                return CreatedAtRoute("GetAccountPayableAsync", new { id = created.Id }, created);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPost("{id:int}/pay", Name = "PayAccountPayableAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AccountPayableDTO>> PayAccountPayableAsync([FromBody] PayAccountPayableCommand command, int id)
        {
            command.Id = id;

            try
            {
                var paid = await _sender.Send(command);
                if (paid == null)
                {
                    return NotFound();
                }

                return Ok(paid);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPut("{id:int}", Name = "UpdateAccountPayableAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AccountPayableDTO>> UpdateAccountPayableAsync([FromBody] UpdateAccountPayableCommand command, int id)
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

        [HttpDelete("{id:int}", Name = "DeleteAccountPayableAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteAccountPayableAsync(int id)
        {
            try
            {
                var deleted = await _sender.Send(new DeleteAccountPayableCommand { Id = id });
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
