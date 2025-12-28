using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quizzy.Backend.Core.Enum;

namespace Quizzy.Backend.Service.AuthServices.Dtos
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(50)]
        public required string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public required string LastName { get; set; }

        [Required]
        [Phone]
        [MaxLength(20)]
        public required string PhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        [MaxLength(50)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$",
            ErrorMessage = "Password must be at least 8 characters long and include uppercase, lowercase, number, and special character.")]
        public required string Password { get; set; }

        [Required]
        public UserRole Role { get; set; } = UserRole.Student;

        [Required]
        [StringLength(5, MinimumLength = 1, ErrorMessage = "Country calling code is required.")]
        [RegularExpression(@"^\+?\d{1,4}$", ErrorMessage = "Country calling code must contain 1 to 4 digits and may start with '+' only.")]
        public required string CountryCallingCode { get; set; }
    }
}
