using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quizzy.Backend.Service.AuthServices.Dtos
{
    public class LogInDto
    {
        [Required]
       
        public required string PhoneNumber { set; get; }

        //[Required]
        //[MaxLength(50)]
        //[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$",
        //    ErrorMessage = "Password must be at least 8 characters long and include uppercase, lowercase, number, and special character.")]
        public required string Password { set; get; }

        [StringLength(5, MinimumLength = 1, ErrorMessage = "Country calling code must be between 1 and 5 characters.")]
        [RegularExpression(@"^\+?\d{1,4}$", ErrorMessage = "Country calling code must contain 1 to 4 digits and may start with '+' only.")]
        public string? CountryCallingCode { get; set; }
    }
}
