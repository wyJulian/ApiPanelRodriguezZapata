using Application.AccountPayablePayments.GetAll;
using ApiPanelRodriguezZapata.Authorization;
using Domain.AccountPayablePayments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [PageAccess("por-pagar")]
    public class AccountPayablePaymentController : ControllerBase
    {
        private readonly ISender _sender;

        public AccountPayablePaymentController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet(Name = "GetAllAccountPayablePaymentAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AccountPayablePaymentDTO>>> GetAllAccountPayablePaymentAsync([FromQuery] int? accountPayableId = null)
        {
            var result = await _sender.Send(new GetAllAccountPayablePaymentQuery { AccountPayableId = accountPayableId });
            return Ok(result);
        }
    }
}
