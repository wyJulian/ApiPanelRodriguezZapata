using Application.Search.Get;
using Domain.Reports;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SearchController : ControllerBase
    {
        private readonly ISender _sender;

        public SearchController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetSearchAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SearchDTO>> GetSearchAsync([FromQuery] string? q = null)
        {
            try
            {
                var result = await _sender.Send(new SearchQuery { CurrentUserId = int.Parse(User.FindFirst("sub")!.Value), Q = q });
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }
    }
}
