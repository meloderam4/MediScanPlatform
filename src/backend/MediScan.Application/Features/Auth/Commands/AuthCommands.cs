using MediScan.Application.Abstractions.Persistence;
using MediScan.Application.Abstractions.Services;
using MediScan.Domain.Entities.Identity;
using MediScan.Domain.Enums;
using MediatR;

namespace MediScan.Application.Features.Auth.Commands;

// --- Login ---
public record LoginCommand(string Username, string Password, string? DeviceInfo, string? IpAddress) : IRequest<AuthResponse>;

public record AuthResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    Guid UserId,
    string Username,
    IEnumerable<string> Roles,
    bool MustChangePassword
);

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwt;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuditService _audit;

    public LoginCommandHandler(
        IUserRepository users, IRefreshTokenRepository refreshTokens, IUnitOfWork unitOfWork,
        IJwtTokenService jwt, IPasswordHasher passwordHasher, IAuditService audit)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _unitOfWork = unitOfWork;
        _jwt = jwt;
        _passwordHasher = passwordHasher;
        _audit = audit;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByUsernameAsync(request.Username, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow)
            throw new UnauthorizedAccessException("Account is locked. Try again later.");

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            user.FailedLoginAttempts++;
            if (user.FailedLoginAttempts >= 5)
                user.LockoutEnd = DateTime.UtcNow.AddMinutes(15);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        user.FailedLoginAttempts = 0;
        user.LockoutEnd = null;
        user.LastLoginAt = DateTime.UtcNow;
        user.LastLoginIp = request.IpAddress;

        var userWithRoles = await _users.GetWithRolesAsync(user.Id, cancellationToken);
        var roles = userWithRoles!.UserRoles.Select(ur => ur.Role.Name).ToList();
        var permissions = userWithRoles.UserRoles.SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Name)).Distinct();

        var (accessToken, expiresAt) = _jwt.GenerateAccessToken(user, roles, permissions);
        var refreshTokenValue = _jwt.GenerateRefreshToken();

        await _refreshTokens.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenValue,
            TokenHash = _jwt.HashToken(refreshTokenValue),
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedByIp = request.IpAddress,
            DeviceInfo = request.DeviceInfo
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _audit.LogAsync(AuditAction.Login, "User", user.Id, cancellationToken: cancellationToken);

        return new AuthResponse(accessToken, expiresAt, refreshTokenValue, user.Id, user.Username, roles, user.MustChangePassword);
    }
}

// --- QR Registration ---
public record QrRegisterCommand(string QrCode, string PhoneNumber) : IRequest<QrRegisterResponse>;

public record QrRegisterResponse(
    Guid UserId,
    string Username,
    string TemporaryPassword,
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken
);

public class QrRegisterCommandHandler : IRequestHandler<QrRegisterCommand, QrRegisterResponse>
{
    private readonly IQrCodeRepository _qrCodes;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwt;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ISmsService _sms;

    public QrRegisterCommandHandler(
        IQrCodeRepository qrCodes, IUserRepository users, IUnitOfWork unitOfWork,
        IJwtTokenService jwt, IPasswordHasher passwordHasher, ISmsService sms)
    {
        _qrCodes = qrCodes;
        _users = users;
        _unitOfWork = unitOfWork;
        _jwt = jwt;
        _passwordHasher = passwordHasher;
        _sms = sms;
    }

    public async Task<QrRegisterResponse> Handle(QrRegisterCommand request, CancellationToken cancellationToken)
    {
        var qr = await _qrCodes.GetByCodeAsync(request.QrCode, cancellationToken)
            ?? throw new InvalidOperationException("Invalid QR code.");

        if (qr.Status != QrCodeStatus.Active)
            throw new InvalidOperationException("QR code is no longer valid.");

        if (qr.ExpiresAt.HasValue && qr.ExpiresAt < DateTime.UtcNow)
            throw new InvalidOperationException("QR code has expired.");

        var username = $"user_{Guid.NewGuid().ToString("N")[..8]}";
        var tempPassword = Guid.NewGuid().ToString("N")[..12];

        var workspace = new Workspace
        {
            Name = $"{qr.Product.Name} Workspace",
            IsPrivate = true
        };

        var user = new User
        {
            Username = username,
            Email = $"{username}@mediscan.local",
            PhoneNumber = request.PhoneNumber,
            PasswordHash = _passwordHasher.HashPassword(tempPassword),
            MustChangePassword = true,
            Status = UserStatus.Active,
            PhoneConfirmed = true,
            RegisteredViaQrCodeId = qr.Id,
            Workspace = workspace
        };
        workspace.OwnerUserId = user.Id;

        await _users.AddAsync(user, cancellationToken);

        qr.Status = QrCodeStatus.Used;
        qr.UsedAt = DateTime.UtcNow;
        qr.UsedByUserId = user.Id;

        var (accessToken, expiresAt) = _jwt.GenerateAccessToken(user, ["User"], []);
        var refreshTokenValue = _jwt.GenerateRefreshToken();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _sms.SendAsync(request.PhoneNumber,
            $"MediScan: Username={username}, Temp Password={tempPassword}. Please change your password after login.",
            cancellationToken);

        return new QrRegisterResponse(user.Id, username, tempPassword, accessToken, expiresAt, refreshTokenValue);
    }
}

// --- Refresh Token ---
public record RefreshTokenCommand(string RefreshToken, string? IpAddress) : IRequest<AuthResponse>;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwt;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokens, IUserRepository users,
        IUnitOfWork unitOfWork, IJwtTokenService jwt)
    {
        _refreshTokens = refreshTokens;
        _users = users;
        _unitOfWork = unitOfWork;
        _jwt = jwt;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _jwt.HashToken(request.RefreshToken);
        var storedToken = await _refreshTokens.GetByTokenHashAsync(tokenHash, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        if (!storedToken.IsActive)
            throw new UnauthorizedAccessException("Refresh token expired or revoked.");

        var user = await _users.GetWithRolesAsync(storedToken.UserId, cancellationToken)
            ?? throw new UnauthorizedAccessException("User not found.");

        storedToken.RevokedAt = DateTime.UtcNow;
        storedToken.RevokedReason = "Replaced by new token";

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var permissions = user.UserRoles.SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Name)).Distinct();
        var (accessToken, expiresAt) = _jwt.GenerateAccessToken(user, roles, permissions);
        var newRefreshToken = _jwt.GenerateRefreshToken();

        storedToken.ReplacedByToken = newRefreshToken;

        await _refreshTokens.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = newRefreshToken,
            TokenHash = _jwt.HashToken(newRefreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedByIp = request.IpAddress
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse(accessToken, expiresAt, newRefreshToken, user.Id, user.Username, roles, user.MustChangePassword);
    }
}
