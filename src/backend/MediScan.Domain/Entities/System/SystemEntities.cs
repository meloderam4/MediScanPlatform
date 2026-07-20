using MediScan.Domain.Common;
using MediScan.Domain.Enums;

namespace MediScan.Domain.Entities.System;

public class Notification : BaseEntity, IAggregateRoot
{
    public Guid UserId { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string? DataJson { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public bool PushSent { get; set; }
    public DateTime? PushSentAt { get; set; }

    public User User { get; set; } = null!;
}

public class AuditLog : BaseEntity
{
    public Guid? UserId { get; set; }
    public AuditAction Action { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? OldValuesJson { get; set; }
    public string? NewValuesJson { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? RequestPath { get; set; }

    public User? User { get; set; }
}

public class SyncQueueItem : BaseEntity
{
    public Guid UserId { get; set; }
    public SyncEntityType EntityType { get; set; }
    public SyncOperationType OperationType { get; set; }
    public string EntityId { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public long ClientTimestamp { get; set; }
    public int ClientVersion { get; set; }
    public bool IsProcessed { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public int RetryCount { get; set; }

    public User User { get; set; } = null!;
}

public class SystemSetting : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = "General";
    public bool IsEncrypted { get; set; }
}

public class EmailTemplate : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
    public Language Language { get; set; } = Language.Persian;
    public bool IsActive { get; set; } = true;
}

public class AppRelease : BaseEntity
{
    public string Version { get; set; } = string.Empty;
    public int VersionCode { get; set; }
    public string Platform { get; set; } = "android";
    public string? ApkUrl { get; set; }
    public string? ReleaseNotes { get; set; }
    public bool IsMandatory { get; set; }
    public DateTime ReleasedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}
