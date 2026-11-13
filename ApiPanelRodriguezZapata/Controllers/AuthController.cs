using Application.IServices;
using Application.Users.ChangePassword;
using Application.Users.ConfirmEmail;
using Application.Users.ForgotPassword;
using Application.Users.RecoverPassword;
using Application.Users.RequestEmailConfirmation;
using Application.Users.GetById;
using Application.Users.LogoutAll;
using Application.Users.Login;
using Domain.Users;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Application.Users.GetMe;
using Application.Users.GetPermissions;
using Application.Users.Refresh;
using Domain.UserRoles;

namespace ApiPanelRodriguezZapata.Controllers
{
    [Route("api/auth")]
    [ApiController]
    [Authorize]
    public class AuthController : ControllerBase
    {
        private readonly ISender _sender;

        public AuthController(ISender sender)
        {
            _sender = sender;
        }

        private int CurrentUserId => int.Parse(User.FindFirst("sub")!.Value);

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("login", Name = "LoginAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<LoginResultDTO>> LoginAsync([FromBody] LoginCommand command)
        {
            try
            {
                var result = await _sender.Send(command);
                if (result.IsLocked)
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new { error = result.Error });
                }

                return result.Token == null ? Unauthorized(new { error = result.Error }) : Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpGet("me", Name = "GetMeAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<SessionUserDTO>> GetMeAsync()
        {
            var me = await _sender.Send(new GetMeQuery { Id = CurrentUserId });
            return me == null ? Unauthorized() : Ok(me);
        }

        [HttpGet("permissions", Name = "GetPermissionsAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<PermissionsDTO>> GetPermissionsAsync()
        {
            return Ok(await _sender.Send(new GetPermissionsQuery { UserId = CurrentUserId }));
        }

        [EnableRateLimiting("auth")]
        [HttpPost("refresh", Name = "RefreshTokenAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<LoginResultDTO>> RefreshTokenAsync()
        {
            DateTime? sessionStart = long.TryParse(User.FindFirst("sat")?.Value, out var seconds) ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime : null;
            var result = await _sender.Send(new RefreshTokenCommand { CurrentUserId = CurrentUserId, SessionStart = sessionStart });
            return result.Token == null ? Unauthorized(new { error = result.Error, code = "session_max_age" }) : Ok(result);
        }

        [HttpPost("change-password", Name = "ChangePasswordAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<LoginResultDTO>> ChangePasswordAsync([FromBody] ChangePasswordCommand command)
        {
            command.CurrentUserId = CurrentUserId;

            try
            {
                var result = await _sender.Send(command);
                if (result.IsLocked)
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new { error = result.Error });
                }

                return result.Token == null ? BadRequest(new { error = result.Error }) : Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPost("request-email-confirmation", Name = "RequestEmailConfirmationAsync")]
        [EnableRateLimiting("auth")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult> RequestEmailConfirmationAsync()
        {
            try
            {
                var result = await _sender.Send(new RequestEmailConfirmationCommand { CurrentUserId = CurrentUserId });
                return result switch
                {
                    null => Unauthorized(),
                    EmailSendResult.Sent => NoContent(),
                    EmailSendResult.Cooldown => StatusCode(StatusCodes.Status429TooManyRequests, new { error = "Wait a minute before requesting another email." }),
                    _ => StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = "The email could not be sent. Try again later." })
                };
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPost("confirm-email", Name = "ConfirmEmailAsync")]
        [EnableRateLimiting("auth")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult> ConfirmEmailAsync([FromBody] ConfirmEmailCommand command)
        {
            command.CurrentUserId = CurrentUserId;

            try
            {
                await _sender.Send(command);
                return NoContent();
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("forgot-password", Name = "ForgotPasswordAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult> ForgotPasswordAsync([FromBody] ForgotPasswordCommand command)
        {
            try
            {
                await _sender.Send(command);
                return NoContent();
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost("recover-password", Name = "RecoverPasswordAsync")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult> RecoverPasswordAsync([FromBody] RecoverPasswordCommand command)
        {
            try
            {
                await _sender.Send(command);
                return NoContent();
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage, e.ErrorCode }));
            }
        }

        [HttpPost("logout-all", Name = "LogoutAllAsync")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult> LogoutAllAsync()
        {
            await _sender.Send(new LogoutAllCommand { CurrentUserId = CurrentUserId });
            return NoContent();
        }
    }
}
