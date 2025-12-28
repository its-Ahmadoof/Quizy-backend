using Quizzy.Backend.Core.Enum;

namespace Quizzy.Backend.API.DTOs.Users.Requests
{
    public class CreateUserRequest
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string CountryCallingCode { get; set; }
        public required string PhoneNumber { get; set; }
        public UserRole Role { get; set; }
        public string? Description { get; set; }
        public string? Url { get; set; }
    }

    public class UpdateUserRequest
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public string? Password { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CountryCallingCode { get; set; }
        public UserRole Role { get; set; }
        public string? Description { get; set; }
        public string? Url { get; set; }
    }
}
