using Quizzy.Backend.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quizzy.Backend.Service.AuthServices.Dtos
{
    public class AuthDto
    {
        public string? Message { get; set; }
        public bool IsAuthenticated { get; set; }
        public bool RequiresVerification { get; set; }
        public Guid UserId { get; set; }
        public string? Token { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CountryCallingCode { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Role { get; set; }
    }
}
