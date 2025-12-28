using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.Users.Requests;
using Quizzy.Backend.API.DTOs.Users.Responses;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Enum;
using Quizzy.Backend.Service.DTOs.Users.Requests;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<GeneralUserResponse>>> GetAllUser([FromQuery] PaginationParameter paginationParameter, [FromQuery] UserRole? role)
    {
        var users = await userService.GetAllAsync(paginationParameter, role);

        return users.EnsureMapped(
            page => page.Map(GeneralUserResponse.Transfrom),
            () => ApiException.Internal("į?į?įųį? į?ā?į? į?ā?ā?į?į?į?į?ā?ā?ā?."));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GeneralUserResponse>> GetUserById(Guid id)
    {
        var user = await userService.GetByIdAsync(id);
        var value = user.EnsureValue(() => ApiException.NotFound("į?ā?ā?į?į?į?į?ā? į?ā?į? ā?ā?į?ā?į?."));
        return GeneralUserResponse.Transfrom(value);
    }

    [HttpGet("email")]
    public async Task<ActionResult<GeneralUserResponse>> GetUserByEmail(string email)
    {
        var user = await userService.GetByEmailAsync(email);
        var value = user.EnsureValue(() => ApiException.NotFound("į?ā?ā?į?į?į?į?ā? į?ā?į? ā?ā?į?ā?į?."));
        return GeneralUserResponse.Transfrom(value);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserRequest request)
    {
        var dto = new CreateUserDto(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            request.CountryCallingCode,
            request.PhoneNumber,
            request.Role,
            request.Description,
            request.Url);

        var userId = await userService.AddAsync(dto);
        return Ok(userId);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, UpdateUserRequest request)
    {
        var dto = new UpdateUserDto(
            id,
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            request.CountryCallingCode,
            request.Role,
            request.Password,
            request.Description,
            request.Url);

        var userId = await userService.UpdateAsync(dto);
        return Ok(userId);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var dto = new DeleteUserDto(id);
        await userService.DeleteAsync(dto);
        return Ok();
    }
}
