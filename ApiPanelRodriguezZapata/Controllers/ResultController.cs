using Application.Results.Get;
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
    [PageAccess("resultados")]
    public class ResultController : ControllerBase
    {
        private readonly ISender _sender;

        public ResultController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetResultAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ResultsDTO>> GetResultAsync([FromQuery] int? year = null, [FromQuery] string? month = null)
        {
            try
            {
                var result = await _sender.Send(new GetResultsQuery { Year = year, Month = month });
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }
    }
}
