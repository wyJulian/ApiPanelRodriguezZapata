using Application.Portfolio.Get;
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
    }
}
