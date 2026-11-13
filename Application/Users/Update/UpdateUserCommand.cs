using System.Text.Json.Serialization;
using Domain.Users;
using MediatR;

namespace Application.Users.Update
{
    public class UpdateUserCommand : IRequest<UserDTO?>
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string LastName { get; set; }
        public string? SecondLastName { get; set; }
        public string? PhoneNumber { get; set; }
        public List<int> RoleIds { get; set; } = new();
        public bool IsActive { get; set; }

        [JsonIgnore]
        public int CurrentUserId { get; set; }
    }
}
