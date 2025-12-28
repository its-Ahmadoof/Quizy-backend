using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.Notifications.Requests;
using Quizzy.Backend.Service.DTOs.Notifications.Responses;

namespace Quizzy.Backend.Service.IServices;

public interface INotificationService
{
    Task<Result<NotificationDto>> SendAsync(PushNotificationRequestDto request, Guid? actorId, CancellationToken ct = default);
    Task<Result<PagedResult<NotificationDto>>> GetAsync(PaginationParameter pagination, CancellationToken ct = default);
    Task<Result<PagedResult<NotificationDto>>> GetForUserAsync(Guid userId, PaginationParameter pagination, CancellationToken ct = default);
    Task<Result<UserDeviceDto>> RegisterDeviceAsync(RegisterDeviceRequestDto request, CancellationToken ct = default);
    Task<Result<bool>> UnregisterDeviceAsync(UnregisterDeviceRequestDto request, CancellationToken ct = default);
    Task<Result<IEnumerable<UserDeviceDto>>> GetDevicesAsync(Guid userId, CancellationToken ct = default);
}
