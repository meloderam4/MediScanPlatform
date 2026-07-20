namespace MediScan.Application.Abstractions.Services;

public interface IJwtTokenService
{
    (string AccessToken, DateTime ExpiresAt) GenerateAccessToken(Domain.Entities.Identity.User user, IEnumerable<string> roles, IEnumerable<string> permissions);
    string GenerateRefreshToken();
    string HashToken(string token);
    Guid? ValidateAccessToken(string token);
}

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}

public interface IOtpService
{
    Task<string> GenerateAndSendAsync(string phoneNumber, Domain.Enums.OtpPurpose purpose, Guid? userId = null, CancellationToken cancellationToken = default);
    Task<bool> VerifyAsync(string phoneNumber, string code, Domain.Enums.OtpPurpose purpose, CancellationToken cancellationToken = default);
}

public interface ISmsService
{
    Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
}

public interface IObjectStorageService
{
    Task<string> UploadAsync(Stream stream, string fileName, string contentType, string bucket, CancellationToken cancellationToken = default);
    Task<Stream> DownloadAsync(string objectKey, string bucket, CancellationToken cancellationToken = default);
    Task DeleteAsync(string objectKey, string bucket, CancellationToken cancellationToken = default);
    Task<string> GetPresignedUrlAsync(string objectKey, string bucket, TimeSpan expiry, CancellationToken cancellationToken = default);
}

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Username { get; }
    IEnumerable<string> Roles { get; }
    IEnumerable<string> Permissions { get; }
    bool IsAuthenticated { get; }
}

public interface IAuditService
{
    Task LogAsync(Domain.Enums.AuditAction action, string entityType, Guid? entityId, object? oldValues = null, object? newValues = null, CancellationToken cancellationToken = default);
}

public interface INotificationService
{
    Task SendPushAsync(Guid userId, string title, string body, object? data = null, CancellationToken cancellationToken = default);
    Task CreateInAppAsync(Guid userId, Domain.Enums.NotificationType type, string title, string body, object? data = null, CancellationToken cancellationToken = default);
}

public interface IImageProcessingService
{
    Task<ImageProcessingResult> ProcessAsync(Stream imageStream, Guid productId, CancellationToken cancellationToken = default);
}

public record ImageProcessingResult(
    Stream ProcessedImage,
    decimal QualityScore,
    IReadOnlyList<string> DetectedIssues,
    IReadOnlyList<string> CorrectionsApplied,
    decimal AlignmentScore,
    IReadOnlyDictionary<string, decimal> ParameterValues
);

public interface IMedicalAiService
{
    Task<AiDiagnosisResult> AnalyzeAsync(Guid analysisId, CancellationToken cancellationToken = default);
}

public record AiDiagnosisResult(
    decimal RiskScore,
    Dictionary<string, decimal> DiseaseProbabilities,
    string Recommendations,
    string MedicalExplanation,
    Domain.Enums.AiProviderType Provider
);

public interface IReportGeneratorService
{
    Task<string> GeneratePdfAsync(Guid analysisId, string language, CancellationToken cancellationToken = default);
}

public interface ISyncService
{
    Task<SyncResult> ProcessBatchAsync(Guid userId, IEnumerable<SyncItem> items, CancellationToken cancellationToken = default);
}

public record SyncItem(string ClientId, Domain.Enums.SyncEntityType EntityType, Domain.Enums.SyncOperationType Operation, string Payload, long ClientTimestamp, int ClientVersion);
public record SyncResult(int Processed, int Failed, IReadOnlyList<string> Errors);

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
    Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken cancellationToken = default);
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
}
