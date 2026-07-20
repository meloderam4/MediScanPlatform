using System.Reflection;
using FluentValidation;
using MediScan.Application.Abstractions.Services;
using MediScan.Application.Features.Auth.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace MediScan.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;
    }
}

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}

public class QrRegisterCommandValidator : AbstractValidator<QrRegisterCommand>
{
    public QrRegisterCommandValidator()
    {
        RuleFor(x => x.QrCode).NotEmpty();
        RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^\+?[0-9]{10,15}$");
    }
}
