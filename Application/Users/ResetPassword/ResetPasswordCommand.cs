using System.Text.Json.Serialization;
using MediatR;

namespace Application.Users.ResetPassword
{
    public class ResetPasswordCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public required string NewPassword { get; set; }

        [JsonIgnore]
        public int CurrentUserId { get; set; }
    }
}
