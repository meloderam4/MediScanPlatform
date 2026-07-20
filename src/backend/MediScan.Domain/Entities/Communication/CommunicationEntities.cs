using MediScan.Domain.Common;
using MediScan.Domain.Enums;

namespace MediScan.Domain.Entities.Communication;

public class ChatRoom : BaseEntity, IAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public ChatRoomType Type { get; set; } = ChatRoomType.Private;
    public string? AvatarUrl { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public DateTime? LastMessageAt { get; set; }

    public User? CreatedByUser { get; set; }
    public ICollection<ChatParticipant> Participants { get; set; } = new List<ChatParticipant>();
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}

public class ChatParticipant : BaseEntity
{
    public Guid ChatRoomId { get; set; }
    public Guid UserId { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastReadAt { get; set; }
    public bool IsAdmin { get; set; }
    public bool IsMuted { get; set; }

    public ChatRoom ChatRoom { get; set; } = null!;
    public User User { get; set; } = null!;
}

public class ChatMessage : BaseEntity
{
    public Guid ChatRoomId { get; set; }
    public Guid SenderId { get; set; }
    public MessageType Type { get; set; } = MessageType.Text;
    public string Content { get; set; } = string.Empty;
    public string? MediaUrl { get; set; }
    public string? MediaContentType { get; set; }
    public long? MediaSizeBytes { get; set; }
    public int? VoiceDurationSeconds { get; set; }
    public bool IsEdited { get; set; }
    public DateTime? EditedAt { get; set; }
    public Guid? ReplyToMessageId { get; set; }
    public string? ClientId { get; set; }

    public ChatRoom ChatRoom { get; set; } = null!;
    public User Sender { get; set; } = null!;
    public ChatMessage? ReplyToMessage { get; set; }
}

public class CallSession : BaseEntity, IAggregateRoot
{
    public Guid InitiatorId { get; set; }
    public Guid? ChatRoomId { get; set; }
    public CallType Type { get; set; }
    public CallStatus Status { get; set; } = CallStatus.Initiated;
    public DateTime? ConnectedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public int DurationSeconds { get; set; }
    public string? WebRtcSessionId { get; set; }
    public string? SignalingDataJson { get; set; }

    public User Initiator { get; set; } = null!;
    public ChatRoom? ChatRoom { get; set; }
    public ICollection<CallParticipant> Participants { get; set; } = new List<CallParticipant>();
}

public class CallParticipant : BaseEntity
{
    public Guid CallSessionId { get; set; }
    public Guid UserId { get; set; }
    public CallStatus Status { get; set; } = CallStatus.Ringing;
    public DateTime? JoinedAt { get; set; }
    public DateTime? LeftAt { get; set; }

    public CallSession CallSession { get; set; } = null!;
    public User User { get; set; } = null!;
}
