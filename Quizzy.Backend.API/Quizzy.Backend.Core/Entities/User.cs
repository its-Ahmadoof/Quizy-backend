using System.ComponentModel.DataAnnotations.Schema;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Enum;

namespace Quizzy.Backend.Core.Entities;

public abstract class User : BaseEntity
{
    public string? PhoneNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? CountryCallingCode { get; set; }
    
    // Keep Role in database for JWT claims and compatibility
    // But also provide computed property for type safety
    public UserRole Role { get; set; }
    
    /// <summary>
    /// Computed property that derives role from actual type.
    /// This ensures type safety and prevents role/type mismatches.
    /// </summary>
    [NotMapped]
    public UserRole DerivedRole => this switch
    {
        Student => UserRole.Student,
        Teacher => UserRole.Teacher,
        Admin => UserRole.SuperAdmin,
        _ => throw new InvalidOperationException($"Unknown user type: {GetType().Name}")
    };
    
    public List<UserDevice> Devices { get; set; } = [];
    public List<NotificationTarget> NotificationTargets { get; set; } = [];
    
    /// <summary>
    /// Validates that the stored Role matches the actual entity type.
    /// Should be called after entity creation or when Role is set.
    /// </summary>
    public bool IsRoleConsistent() => Role == DerivedRole;
}
