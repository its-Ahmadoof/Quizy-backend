using FirebaseAdmin.Messaging;

namespace Quizzy.Backend.Service.Notifications;

public interface IFirebaseMessagingClient
{
    Task<BatchResponse?> SendMulticastAsync(
        IEnumerable<string> deviceTokens,
        string title,
        string body,
        string? imageUrl,
        IDictionary<string, string>? data,
        CancellationToken ct = default);
}
