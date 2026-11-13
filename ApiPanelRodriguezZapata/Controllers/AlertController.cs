using Application.Alerts.Get;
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
    [PageAccess("inicio")]
    public class AlertController : ControllerBase
    {
        private readonly ISender _sender;

        public AlertController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAlertAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AlertsDTO>> GetAlertAsync()
        {
            try
            {
                var result = await _sender.Send(new GetAlertsQuery());
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }
    }
}
