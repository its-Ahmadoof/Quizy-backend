using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Enum;

namespace Quizzy.Backend.API.DTOs.Users.Responses
{
    public class GeneralUserResponse
    {
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public UserRole Role { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CountryCallingCode { get; set; }
        public string? Description { get; set; }
        public string? Url { get; set; }

        public static GeneralUserResponse Transfrom(User user)
        {
            var response = new GeneralUserResponse()
            {
                Email = user.Email ?? string.Empty,
                Role = user.Role,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                CountryCallingCode = user.CountryCallingCode,
                Id = user.Id
            };

            if (user is Teacher teacher)
            {
                response.Description = teacher.Description;
                response.Url = teacher.Url;
            }

            return response;
        }
    }
}
