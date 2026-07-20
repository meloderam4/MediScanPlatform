using MediScan.Application.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MediScan.API.Hubs;

/// <summary>
/// Real-time chat hub for private and group messaging.
/// </summary>
[Authorize]
public class ChatHub : Hub
{
    private readonly ICurrentUserService _currentUser;
    private readonly INotificationService _notifications;

    public ChatHub(ICurrentUserService currentUser, INotificationService notifications)
    {
        _currentUser = currentUser;
        _notifications = notifications;
    }

    public async Task JoinRoom(string roomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
    }

    public async Task LeaveRoom(string roomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
    }

    public async Task SendMessage(string roomId, string content, string messageType = "Text")
    {
        var senderId = _currentUser.UserId!.Value;
        var message = new
        {
            Id = Guid.NewGuid(),
            RoomId = roomId,
            SenderId = senderId,
            Content = content,
            Type = messageType,
            SentAt = DateTime.UtcNow
        };

        await Clients.Group(roomId).SendAsync("ReceiveMessage", message);
    }

    public async Task SendTypingIndicator(string roomId, bool isTyping)
    {
        var userId = _currentUser.UserId!.Value;
        await Clients.OthersInGroup(roomId).SendAsync("TypingIndicator", new { userId, isTyping });
    }

    public override async Task OnConnectedAsync()
    {
        var userId = _currentUser.UserId?.ToString();
        if (userId != null)
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
        await base.OnConnectedAsync();
    }
}

/// <summary>
/// WebRTC signaling hub for voice and video calls.
/// </summary>
[Authorize]
public class CallHub : Hub
{
    private readonly ICurrentUserService _currentUser;

    public CallHub(ICurrentUserService currentUser) => _currentUser = currentUser;

    public async Task InitiateCall(string targetUserId, string callType)
    {
        var callerId = _currentUser.UserId!.Value;
        await Clients.Group($"user_{targetUserId}").SendAsync("IncomingCall", new
        {
            CallerId = callerId,
            CallType = callType,
            SessionId = Context.ConnectionId
        });
    }

    public async Task SendOffer(string targetUserId, string offer)
    {
        await Clients.Group($"user_{targetUserId}").SendAsync("ReceiveOffer", new
        {
            From = _currentUser.UserId,
            Offer = offer
        });
    }

    public async Task SendAnswer(string targetUserId, string answer)
    {
        await Clients.Group($"user_{targetUserId}").SendAsync("ReceiveAnswer", new
        {
            From = _currentUser.UserId,
            Answer = answer
        });
    }

    public async Task SendIceCandidate(string targetUserId, string candidate)
    {
        await Clients.Group($"user_{targetUserId}").SendAsync("ReceiveIceCandidate", new
        {
            From = _currentUser.UserId,
            Candidate = candidate
        });
    }

    public async Task EndCall(string targetUserId)
    {
        await Clients.Group($"user_{targetUserId}").SendAsync("CallEnded", new
        {
            EndedBy = _currentUser.UserId
        });
    }
}
