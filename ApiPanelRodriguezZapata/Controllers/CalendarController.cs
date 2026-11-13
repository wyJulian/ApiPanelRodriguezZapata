using Application.Calendar.Get;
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
    [PageAccess("calendario")]
    public class CalendarController : ControllerBase
    {
        private readonly ISender _sender;

        public CalendarController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetCalendarAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CalendarDTO>> GetCalendarAsync([FromQuery] string? month = null)
        {
            try
            {
                var result = await _sender.Send(new GetCalendarQuery { Month = month });
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }
    }
}
