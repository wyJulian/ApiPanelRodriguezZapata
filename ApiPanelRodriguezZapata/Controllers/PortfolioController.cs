using Application.Portfolio.ExportClientStatement;
using Application.Portfolio.Get;
using Application.Portfolio.GetClientStatement;
using Application.Portfolio.GetClientStatements;
using Domain.Reports;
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
    [PageAccess("cartera", "relaciones")]
    public class PortfolioController : ControllerBase
    {
        private readonly ISender _sender;

        public PortfolioController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetPortfolioAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PortfolioDTO>> GetPortfolioAsync()
        {
            try
            {
                var result = await _sender.Send(new GetPortfolioQuery());
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpGet("clients", Name = "GetClientStatementsAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ClientStatementDTO>>> GetClientStatementsAsync()
        {
            return Ok(await _sender.Send(new GetClientStatementsQuery()));
        }

        [HttpGet("clients/{id:int}", Name = "GetClientStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClientStatementDetailDTO>> GetClientStatementAsync(int id)
        {
            try
            {
                var result = await _sender.Send(new GetClientStatementQuery { Id = id });
                return result == null ? NotFound() : Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpGet("clients/{id:int}/excel", Name = "ExportClientStatementAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ExportClientStatementAsync(int id)
        {
            try
            {
                var file = await _sender.Send(new ExportClientStatementQuery { Id = id });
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
    }
}
