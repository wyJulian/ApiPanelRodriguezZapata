using System.Text.Json.Serialization;
using Application.Users.Login;
using MediatR;

namespace Application.Users.ChangePassword
{
    public class ChangePasswordCommand : IRequest<LoginResultDTO>
    {
        public required string CurrentPassword { get; set; }
        public required string NewPassword { get; set; }

        [JsonIgnore]
        public int CurrentUserId { get; set; }
    }
}
