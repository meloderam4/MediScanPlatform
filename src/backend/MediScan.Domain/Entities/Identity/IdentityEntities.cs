using MediScan.Domain.Common;
using MediScan.Domain.Entities.Analysis;
using MediScan.Domain.Enums;

namespace MediScan.Domain.Entities.Identity;

/// <summary>
/// Core user account. Supports multiple authentication methods and RBAC.
/// </summary>
public class User : BaseEntity, IAggregateRoot
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string? PasswordSalt { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool PhoneConfirmed { get; set; }
    public bool MustChangePassword { get; set; }
    public UserStatus Status { get; set; } = UserStatus.PendingVerification;
    public DateTime? LastLoginAt { get; set; }
    public string? LastLoginIp { get; set; }
    public int FailedLoginAttempts { get; set; }
    public DateTime? LockoutEnd { get; set; }
    public bool BiometricEnabled { get; set; }
    public Language PreferredLanguage { get; set; } = Language.Persian;
    public ThemeMode PreferredTheme { get; set; } = ThemeMode.System;
    public string? FcmToken { get; set; }
    public Guid? WorkspaceId { get; set; }
    public Guid? RegisteredViaQrCodeId { get; set; }

    public UserProfile? Profile { get; set; }
    public DoctorProfile? DoctorProfile { get; set; }
    public Workspace? Workspace { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<OtpCode> OtpCodes { get; set; } = new List<OtpCode>();
}

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; }
    public int Priority { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class Permission : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class UserRole : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public Guid? AssignedBy { get; set; }

    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}

public class RolePermission : BaseEntity
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }

    public Role Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? RevokedReason { get; set; }
    public string? ReplacedByToken { get; set; }
    public string? CreatedByIp { get; set; }
    public string? DeviceInfo { get; set; }
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsRevoked => RevokedAt != null;
    public bool IsActive => !IsRevoked && !IsExpired;

    public User User { get; set; } = null!;
}

public class OtpCode : BaseEntity
{
    public Guid? UserId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public int AttemptCount { get; set; }
    public bool IsUsed { get; set; }

    public User? User { get; set; }
}

public class QrRegistrationCode : BaseEntity, IAggregateRoot
{
    public string Code { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public QrCodeStatus Status { get; set; } = QrCodeStatus.Active;
    public DateTime? UsedAt { get; set; }
    public Guid? UsedByUserId { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string BatchNumber { get; set; } = string.Empty;

    public Product Product { get; set; } = null!;
    public User? UsedByUser { get; set; }
}

public class Workspace : BaseEntity, IAggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public Guid OwnerUserId { get; set; }
    public Guid? ProductId { get; set; }
    public bool IsPrivate { get; set; } = true;

    public User Owner { get; set; } = null!;
    public Product? Product { get; set; }
    public ICollection<Folder> Folders { get; set; } = new List<Folder>();
}
