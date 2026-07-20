using MediScan.Application.Abstractions.Services;
using MediScan.Application.Features.Auth.Commands;
using MediScan.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediScan.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator) => _mediator = mediator;

    /// <summary>Authenticate with username and password.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _mediator.Send(new LoginCommand(request.Username, request.Password, request.DeviceInfo, ip), cancellationToken);
        return Ok(result);
    }

    /// <summary>Register via product QR code scan.</summary>
    [HttpPost("qr-register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(QrRegisterResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> QrRegister([FromBody] QrRegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new QrRegisterCommand(request.QrCode, request.PhoneNumber), cancellationToken);
        return CreatedAtAction(nameof(Login), result);
    }

    /// <summary>Refresh access token using refresh token.</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request, CancellationToken cancellationToken)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _mediator.Send(new RefreshTokenCommand(request.RefreshToken, ip), cancellationToken);
        return Ok(result);
    }

    /// <summary>Send OTP to phone number.</summary>
    [HttpPost("otp/send")]
    [AllowAnonymous]
    public async Task<IActionResult> SendOtp([FromBody] OtpSendRequest request, [FromServices] IOtpService otpService, CancellationToken cancellationToken)
    {
        await otpService.GenerateAndSendAsync(request.PhoneNumber, request.Purpose, cancellationToken: cancellationToken);
        return Ok(new { message = "OTP sent successfully" });
    }

    /// <summary>Verify OTP code.</summary>
    [HttpPost("otp/verify")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyOtp([FromBody] OtpVerifyRequest request, [FromServices] IOtpService otpService, CancellationToken cancellationToken)
    {
        var valid = await otpService.VerifyAsync(request.PhoneNumber, request.Code, request.Purpose, cancellationToken);
        return valid ? Ok(new { verified = true }) : BadRequest(new { verified = false, message = "Invalid or expired OTP" });
    }
}

public record LoginRequest(string Username, string Password, string? DeviceInfo);
public record QrRegisterRequest(string QrCode, string PhoneNumber);
public record RefreshRequest(string RefreshToken);
public record OtpSendRequest(string PhoneNumber, OtpPurpose Purpose);
public record OtpVerifyRequest(string PhoneNumber, string Code, OtpPurpose Purpose);
