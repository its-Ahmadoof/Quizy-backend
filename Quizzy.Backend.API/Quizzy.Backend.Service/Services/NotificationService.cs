using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.Notifications.Requests;
using Quizzy.Backend.Service.DTOs.Notifications.Responses;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Notifications;

namespace Quizzy.Backend.Service.Services;

public class NotificationService : INotificationService
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IUnitOfWork _uow;
    private readonly IFirebaseMessagingClient _messagingClient;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        IUnitOfWork uow,
        IFirebaseMessagingClient messagingClient,
        ILogger<NotificationService> logger)
    {
        _uow = uow;
        _messagingClient = messagingClient;
        _logger = logger;
    }

    public async Task<Result<NotificationDto>> SendAsync(PushNotificationRequestDto request, Guid? actorId, CancellationToken ct = default)
    {
        if (request is null)
        {
            return Result<NotificationDto>.Failure("Request payload is required.");
        }

        var normalizedTitle = request.Title.Trim();
        var normalizedBody = request.Body.Trim();

        if (string.IsNullOrWhiteSpace(normalizedTitle) || string.IsNullOrWhiteSpace(normalizedBody))
        {
            return Result<NotificationDto>.Failure("Title and body are required.");
        }

        var now = DateTime.UtcNow;
        var notificationRepository = _uow.Repository<Notification>();
        var notificationTargetRepository = _uow.Repository<NotificationTarget>();
        var userDeviceRepository = _uow.Repository<UserDevice>();

        var targetUserIds = request.UserIds?
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList() ?? [];

        if (targetUserIds.Count > 0)
        {
            var existingUsers = await _uow.UserRepository.GetByIdsAsync(targetUserIds);
            var existingUserIds = existingUsers.Select(u => u.Id).ToHashSet();
            var missingIds = targetUserIds.Where(id => !existingUserIds.Contains(id)).ToList();

            if (missingIds.Count > 0)
            {
                return Result<NotificationDto>.Failure($"Some user ids were not found: {string.Join(", ", missingIds)}");
            }
        }

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            Title = normalizedTitle,
            Body = normalizedBody,
            DataJson = request.Data is { Count: > 0 } ? JsonSerializer.Serialize(request.Data, SerializerOptions) : null,
            ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl,
            IsBroadcast = targetUserIds.Count == 0,
            SentAt = now,
            SentBy = actorId,
            CreatedAt = now,
            UpdatedAt = now
        };

        if (!notification.IsBroadcast)
        {
            notification.Targets = targetUserIds
                .Select(userId => new NotificationTarget
                {
                    Id = Guid.NewGuid(),
                    NotificationId = notification.Id,
                    UserId = userId,
                    CreatedAt = now,
                    UpdatedAt = now
                })
                .ToList();
        }

        await notificationRepository.AddAsync(notification);

        if (notification.Targets.Count > 0)
        {
            foreach (var target in notification.Targets)
            {
                await notificationTargetRepository.AddAsync(target);
            }
        }

        await _uow.CompleteAsync(ct);

        var deviceSpec = notification.IsBroadcast
            ? new BaseSpecification<UserDevice>(d => d.IsActive && d.RevokedAt == null)
            : new BaseSpecification<UserDevice>(d => d.IsActive && d.RevokedAt == null && targetUserIds.Contains(d.UserId));

        var devices = await userDeviceRepository.ListAsync(deviceSpec, ct);
        var tokens = devices.Select(d => d.DeviceToken).ToList();

        try
        {
            await _messagingClient.SendMulticastAsync(tokens, notification.Title, notification.Body, notification.ImageUrl, request.Data, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to deliver notification via Firebase.");
            return Result<NotificationDto>.Failure("Notification saved but push delivery failed.");
        }

        return Result<NotificationDto>.Success(Map(notification));
    }

    public async Task<Result<PagedResult<NotificationDto>>> GetAsync(PaginationParameter pagination, CancellationToken ct = default)
    {
        var spec = new BaseSpecification<Notification>()
            .Include(n => n.Targets)
            .AddOrderByDescending(n => n.SentAt)
            .Paginate(pagination.Page, pagination.PerPage);

        var paged = await _uow.Repository<Notification>().PagedListAsync(spec, ct);
        var projected = paged.Map(notification => Map(notification));

        return Result<PagedResult<NotificationDto>>.Success(projected);
    }

    public async Task<Result<PagedResult<NotificationDto>>> GetForUserAsync(Guid userId, PaginationParameter pagination, CancellationToken ct = default)
    {
        var spec = new BaseSpecification<Notification>(n =>
                n.IsBroadcast ||
                n.Targets.Any(t => t.UserId == userId))
            .Include(n => n.Targets)
            .AddOrderByDescending(n => n.SentAt)
            .Paginate(pagination.Page, pagination.PerPage);

        var paged = await _uow.Repository<Notification>().PagedListAsync(spec, ct);
        var projected = paged.Map(notification => Map(notification, userId));

        return Result<PagedResult<NotificationDto>>.Success(projected);
    }

    public async Task<Result<UserDeviceDto>> RegisterDeviceAsync(RegisterDeviceRequestDto request, CancellationToken ct = default)
    {
        if (request is null)
        {
            return Result<UserDeviceDto>.Failure("Request payload is required.");
        }

        if (request.UserId == Guid.Empty)
        {
            return Result<UserDeviceDto>.Failure("User id is required.");
        }

        var exists = await _uow.UserRepository.ExistsAsync(request.UserId, ct);
        if (!exists)
        {
            return Result<UserDeviceDto>.Failure("User not found.");
        }

        var deviceRepository = _uow.Repository<UserDevice>();
        var normalizedToken = request.DeviceToken.Trim();
        var now = DateTime.UtcNow;

        var existingDevice = await deviceRepository.GetByItemAsync(d => d.DeviceToken == normalizedToken);

        if (existingDevice is not null)
        {
            existingDevice.UserId = request.UserId;
            existingDevice.DeviceType = request.DeviceType ?? existingDevice.DeviceType;
            existingDevice.DeviceName = request.DeviceName ?? existingDevice.DeviceName;
            existingDevice.Platform = request.Platform ?? existingDevice.Platform;
            existingDevice.IsActive = true;
            existingDevice.LastSyncedAt = now;
            existingDevice.RevokedAt = null;
            existingDevice.UpdatedAt = now;

            await deviceRepository.UpdateAsync(existingDevice);
            await _uow.CompleteAsync(ct);

            return Result<UserDeviceDto>.Success(Map(existingDevice));
        }

        var newDevice = new UserDevice
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            DeviceToken = normalizedToken,
            DeviceType = request.DeviceType,
            DeviceName = request.DeviceName,
            Platform = request.Platform,
            IsActive = true,
            LastSyncedAt = now,
            CreatedAt = now,
            UpdatedAt = now
        };

        await deviceRepository.AddAsync(newDevice);
        await _uow.CompleteAsync(ct);

        return Result<UserDeviceDto>.Success(Map(newDevice));
    }

    public async Task<Result<bool>> UnregisterDeviceAsync(UnregisterDeviceRequestDto request, CancellationToken ct = default)
    {
        if (request is null)
        {
            return Result<bool>.Failure("Request payload is required.");
        }

        if (request.UserId == Guid.Empty)
        {
            return Result<bool>.Failure("User id is required.");
        }

        var deviceRepository = _uow.Repository<UserDevice>();
        var normalizedToken = request.DeviceToken.Trim();

        var device = await deviceRepository.GetByItemAsync(d =>
            d.DeviceToken == normalizedToken && d.UserId == request.UserId);

        if (device is null)
        {
            return Result<bool>.Failure("Device token not found for this user.");
        }

        device.IsActive = false;
        device.RevokedAt = DateTime.UtcNow;
        device.UpdatedAt = device.RevokedAt;

        await deviceRepository.UpdateAsync(device);
        await _uow.CompleteAsync(ct);

        return Result<bool>.Success(true);
    }

    public async Task<Result<IEnumerable<UserDeviceDto>>> GetDevicesAsync(Guid userId, CancellationToken ct = default)
    {
        var spec = new BaseSpecification<UserDevice>(d => d.UserId == userId)
            .AddOrderByDescending(d => d.LastSyncedAt ?? d.CreatedAt);

        var devices = await _uow.Repository<UserDevice>().ListAsync(spec, ct);
        var result = devices.Select(Map);

        return Result<IEnumerable<UserDeviceDto>>.Success(result);
    }

    private static NotificationDto Map(Notification notification, Guid? singleUserId = null)
    {
        var data = string.IsNullOrWhiteSpace(notification.DataJson)
            ? null
            : JsonSerializer.Deserialize<Dictionary<string, string>>(notification.DataJson, SerializerOptions);

        IEnumerable<NotificationTarget> relevantTargets = notification.Targets ?? [];

        if (singleUserId.HasValue)
        {
            relevantTargets = relevantTargets.Where(t => t.UserId == singleUserId);
        }

        var targetIds = relevantTargets
            .Where(t => t.UserId.HasValue)
            .Select(t => t.UserId!.Value)
            .Distinct()
            .ToArray();

        return new NotificationDto
        {
            Id = notification.Id,
            Title = notification.Title,
            Body = notification.Body,
            ImageUrl = notification.ImageUrl,
            IsBroadcast = notification.IsBroadcast,
            SentAt = notification.SentAt,
            SentBy = notification.SentBy,
            Data = data,
            TargetUserIds = targetIds
        };
    }

    private static UserDeviceDto Map(UserDevice device) => new()
    {
        Id = device.Id,
        UserId = device.UserId,
        DeviceToken = device.DeviceToken,
        DeviceType = device.DeviceType,
        DeviceName = device.DeviceName,
        Platform = device.Platform,
        IsActive = device.IsActive,
        LastSyncedAt = device.LastSyncedAt,
        RevokedAt = device.RevokedAt
    };
}
