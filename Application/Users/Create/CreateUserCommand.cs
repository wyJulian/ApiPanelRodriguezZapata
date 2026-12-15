using Domain.Users;
using MediatR;
using System.Text.Json.Serialization;

namespace Application.Users.Create
{
    public class CreateUserCommand : IRequest<UserDTO>
    {
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string LastName { get; set; }
        public string? SecondLastName { get; set; }
        public string? PhoneNumber { get; set; }
        public List<int> RoleIds { get; set; } = new();
        public required string Password { get; set; }

        [JsonIgnore]
        public int CurrentUserId { get; set; }
    }
}
