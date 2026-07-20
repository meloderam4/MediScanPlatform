namespace MediScan.Domain.Enums;

public enum UserStatus
{
    PendingVerification = 0,
    Active = 1,
    Suspended = 2,
    Deactivated = 3
}

public enum Gender
{
    Unknown = 0,
    Male = 1,
    Female = 2,
    Other = 3
}

public enum DoctorVerificationStatus
{
    Pending = 0,
    UnderReview = 1,
    Approved = 2,
    Rejected = 3,
    Suspended = 4
}

public enum OtpPurpose
{
    Login = 0,
    Registration = 1,
    PasswordReset = 2,
    PhoneVerification = 3,
    TwoFactor = 4
}

public enum AnalysisStatus
{
    Draft = 0,
    Processing = 1,
    Completed = 2,
    Failed = 3,
    SyncPending = 4
}

public enum ImageQualityIssue
{
    None = 0,
    Blur = 1,
    WrongAngle = 2,
    WrongRotation = 3,
    LowLight = 4,
    OverExposure = 5,
    BadFocus = 6,
    Reflection = 7,
    Shadow = 8,
    DirtyLens = 9,
    PerspectiveError = 10
}

public enum ParameterResultStatus
{
    Normal = 0,
    Abnormal = 1,
    Borderline = 2,
    Invalid = 3
}

public enum FolderPermissionLevel
{
    View = 0,
    Edit = 1,
    Admin = 2
}

public enum SubscriptionStatus
{
    Active = 1,
    Expired = 2,
    Cancelled = 3,
    Trial = 4,
    PendingPayment = 5
}

public enum SubscriptionPlanType
{
    Free = 0,
    Monthly = 1,
    Yearly = 2,
    PremiumAi = 3
}

public enum ChatRoomType
{
    Private = 0,
    Group = 1
}

public enum MessageType
{
    Text = 0,
    Image = 1,
    Voice = 2,
    File = 3,
    System = 4
}

public enum CallType
{
    Voice = 0,
    Video = 1
}

public enum CallStatus
{
    Initiated = 0,
    Ringing = 1,
    Connected = 2,
    Ended = 3,
    Missed = 4,
    Rejected = 5
}

public enum NotificationType
{
    AnalysisReady = 0,
    DoctorMessage = 1,
    SubscriptionExpired = 2,
    SystemUpdate = 3,
    AccessRequest = 4,
    AccessGranted = 5,
    ReportShared = 6
}

public enum DoctorAccessRequestStatus
{
    Pending = 0,
    Accepted = 1,
    Rejected = 2,
    Revoked = 3
}

public enum SyncOperationType
{
    Create = 0,
    Update = 1,
    Delete = 2
}

public enum SyncEntityType
{
    Analysis = 0,
    Folder = 1,
    Profile = 2,
    ChatMessage = 3
}

public enum InvestmentProposalStatus
{
    Submitted = 0,
    UnderReview = 1,
    Approved = 2,
    Rejected = 3,
    ContractSigned = 4
}

public enum ContentType
{
    Video = 0,
    Pdf = 1,
    Image = 2,
    Article = 3
}

public enum ColorSpaceType
{
    Rgb = 0,
    Hsv = 1,
    Lab = 2,
    YCrCb = 3
}

public enum AiProviderType
{
    MaiDxo = 0,
    OpenAi = 1,
    AzureAi = 2,
    GoogleVertex = 3,
    Custom = 4
}

public enum AuditAction
{
    Create = 0,
    Update = 1,
    Delete = 2,
    Login = 3,
    Logout = 4,
    AccessDenied = 5,
    Export = 6
}

public enum QrCodeStatus
{
    Active = 0,
    Used = 1,
    Expired = 2,
    Revoked = 3
}

public enum Language
{
    Persian = 0,
    English = 1
}

public enum ThemeMode
{
    Light = 0,
    Dark = 1,
    System = 2
}
