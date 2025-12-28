using System.ComponentModel.DataAnnotations;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Enum;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.Auth_Service.Hasher;
using Quizzy.Backend.Service.DTOs.Users.Requests;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Validation.BaseValidation;
using Quizzy.Backend.Service.Validation.Validators.Users;

namespace Quizzy.Backend.Service.Services;

public class UserService(IUnitOfWork uow, IValidationService validator, IPasswordHasher passwordHasher) : IUserService
{
    private readonly IPasswordHasher _passwordHasher = passwordHasher;

    public async Task<Result<PagedResult<User>>> GetAllAsync(PaginationParameter paginationParameter, UserRole? role = null, CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<User>();

            if (role is UserRole filterRole)
            {
                spec.Where(u => u.Role == filterRole);
            }

            spec.Paginate(paginationParameter.Page, paginationParameter.PerPage);

            return Result<PagedResult<User>>.Success(await uow.UserRepository.PagedListAsync(spec, ct));
        }
        catch (Exception ex)
        {

            return Result<PagedResult<User>>.Failure(ex.Message);
        }
    }

    public async Task<Result<User>> GetByIdAsync(Guid id)
    {
        var user = await uow.UserRepository.GetByIdAsync(id);

        return user is null
       ? Result<User>.Failure("User not found")
       : Result<User>.Success(user);
    }

    public async Task<Guid> AddAsync(CreateUserDto createUserDto)
    {
        await validator.ValidateAsync(createUserDto);

        var user = BuildUserFromRole(createUserDto.Role, createUserDto.Description, createUserDto.Url);

        user.FirstName = createUserDto.FirstName;
        user.LastName = createUserDto.LastName;
        user.Email = createUserDto.Email;
        var normalizedCountryCode = NormalizeCountryCallingCode(createUserDto.CountryCallingCode)
            ?? throw new ValidationException("Country calling code is required.");

        var normalizedPhone = NormalizePhoneNumber(createUserDto.PhoneNumber, normalizedCountryCode);
        if (string.IsNullOrWhiteSpace(normalizedPhone))
        {
            throw new ValidationException("Phone number is required.");
        }

        user.Password = _passwordHasher.HashPassword(createUserDto.Password) ;
        user.PhoneNumber = normalizedPhone;
        user.CountryCallingCode = normalizedCountryCode;
        user.Role = createUserDto.Role;
        user.CreatedAt = DateTime.UtcNow;

        await uow.UserRepository.AddAsync(user);
        await uow.CompleteAsync();

        return user.Id;
    }

    public async Task<Guid> UpdateAsync(UpdateUserDto updateUserDto)
    {
        await validator.ValidateAsync(updateUserDto);

        var user = await uow.UserRepository.GetByIdAsync(updateUserDto.Id);
        if (user == null)
        {
            throw new ValidationException("User not found");
        }

        if (!IsRoleMatchingEntity(user, updateUserDto.Role))
        {
            throw new ValidationException("Changing user role is not supported.");
        }

        user.FirstName = updateUserDto.FirstName;
        user.LastName = updateUserDto.LastName;
        user.Email = updateUserDto.Email;
        if (updateUserDto.Password != null)
        {
            user.Password = _passwordHasher.HashPassword(updateUserDto.Password);
        }

        if (!string.IsNullOrWhiteSpace(updateUserDto.PhoneNumber))
        {
            var normalizedCountryCode = NormalizeCountryCallingCode(updateUserDto.CountryCallingCode ?? user.CountryCallingCode);
            var normalizedPhone = NormalizePhoneNumber(updateUserDto.PhoneNumber, normalizedCountryCode);

            user.PhoneNumber = string.IsNullOrWhiteSpace(normalizedPhone) ? user.PhoneNumber : normalizedPhone;
            if (!string.IsNullOrWhiteSpace(normalizedCountryCode))
            {
                user.CountryCallingCode = normalizedCountryCode;
            }
        }
        else if (!string.IsNullOrWhiteSpace(updateUserDto.CountryCallingCode))
        {
            user.CountryCallingCode = NormalizeCountryCallingCode(updateUserDto.CountryCallingCode);
        }
        user.Role = updateUserDto.Role;

        if (user is Teacher teacher)
        {
            teacher.Description = updateUserDto.Description;
            teacher.Url = updateUserDto.Url;
        }

        await uow.UserRepository.UpdateAsync(user);
        await uow.CompleteAsync();

        return user.Id;
    }

    public async Task DeleteAsync(DeleteUserDto deleteUserDto)
    {
        await validator.ValidateAsync(deleteUserDto);
        var user = await uow.UserRepository.GetByIdAsync(deleteUserDto.Id);

        if (user == null)
        {
            throw new ValidationException("User not found");
        }

        await uow.UserRepository.DeleteAsync(user);
        await uow.CompleteAsync();
    }

    public async Task<bool> CheckPasswordAndEmailAsync(string email, string password)
    {
        var user = await uow.UserRepository.GetByItemAsync(u => u.Email == email && u.Password == password);
        if (user == null)
        {
            throw new ValidationException("Invalid email or password");

        }
        return true;
    }

    public async Task<Result<User>> GetByEmailAsync(string email)
    {
        var user = await uow.UserRepository.GetByItemAsync(u => u.Email == email);
        if (user == null)
        {
            throw new ValidationException("Email not found");
        }
        return Result<User>.Success(user);
    }

    private static User BuildUserFromRole(UserRole role, string? description, string? url) =>
        role switch
        {
            UserRole.Student => new Student(),
            UserRole.Teacher => new Teacher
            {
                Description = description,
                Url = url
            },
            UserRole.SuperAdmin => new Admin(),
            _ => throw new ValidationException("Invalid user role")
        };

    private static bool IsRoleMatchingEntity(User user, UserRole role) => user switch
    {
        Student => role == UserRole.Student,
        Teacher => role == UserRole.Teacher,
        Admin => role == UserRole.SuperAdmin,
        _ => false
    };

    private static string? NormalizeCountryCallingCode(string? countryCallingCode)
    {
        if (string.IsNullOrWhiteSpace(countryCallingCode))
        {
            return null;
        }

        var digits = new string(countryCallingCode.Where(char.IsDigit).ToArray());
        return string.IsNullOrWhiteSpace(digits) ? null : digits;
    }

    private static string NormalizePhoneNumber(string phoneNumber, string? countryCallingCode = null)
    {
        var digits = new string((phoneNumber ?? string.Empty).Where(char.IsDigit).ToArray());
        if (string.IsNullOrWhiteSpace(digits))
        {
            return string.Empty;
        }

        var normalizedCountryCode = NormalizeCountryCallingCode(countryCallingCode);
        if (string.IsNullOrWhiteSpace(normalizedCountryCode))
        {
            return digits;
        }

        var nationalNumber = digits;

        if (nationalNumber.StartsWith("00", StringComparison.Ordinal))
        {
            nationalNumber = nationalNumber[2..];
        }

        if (nationalNumber.StartsWith(normalizedCountryCode, StringComparison.Ordinal))
        {
            nationalNumber = nationalNumber[normalizedCountryCode.Length..];
        }

        if (nationalNumber.Length > 0 && nationalNumber[0] == '0')
        {
            nationalNumber = nationalNumber[1..];
        }

        if (string.IsNullOrWhiteSpace(nationalNumber))
        {
            return string.Empty;
        }

        return $"{normalizedCountryCode}{nationalNumber}";
    }
}
