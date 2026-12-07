using System;
using ECommerce.Application.Auth;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler(InMemoryUsers users, IJWTService jwtService) : IRequestHandler<LoginRequest, AuthResponse>
{
    public Task<AuthResponse> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = users.FindByEmail(request.Email);
        if (user is null || user?.Password != request.Password)
        {
            throw new UnauthorizedAccessException("E-posta veya şifre hatalı ");
        }

        return Task.FromResult(jwtService.CreateToken(user!));
    }
}
