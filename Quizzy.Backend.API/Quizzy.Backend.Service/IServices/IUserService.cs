using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Enum;
using Quizzy.Backend.Service.DTOs.Users.Requests;

namespace Quizzy.Backend.Service.IServices;

public interface IUserService
{
    Task<Result<PagedResult<User>>> GetAllAsync(
        PaginationParameter paginationParameter,
        UserRole? role = null,
        CancellationToken ct = default);

    Task<Result<User>> GetByIdAsync(Guid id);
    Task<Result<User>> GetByEmailAsync(string email);
    Task<bool> CheckPasswordAndEmailAsync(string email, string password);
    Task<Guid> AddAsync(CreateUserDto createUserDto);
    Task<Guid> UpdateAsync(UpdateUserDto updateUserDto);
    Task DeleteAsync(DeleteUserDto deleteUserDto);
}
