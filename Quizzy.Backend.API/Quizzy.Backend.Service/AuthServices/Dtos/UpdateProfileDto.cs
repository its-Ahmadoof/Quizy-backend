using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Service.AuthServices.Dtos;

public class UpdateProfileDto
{
    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    [EmailAddress]
    [StringLength(256)]
    public string? Email { get; set; }
}
