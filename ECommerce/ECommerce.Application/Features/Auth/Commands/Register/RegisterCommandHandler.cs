using System;
using ECommerce.Application.Auth;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler(InMemoryUsers users, IJWTService jwtService) : IRequestHandler<RegisterRequest, AuthResponse>
{
    public Task<AuthResponse> Handle(RegisterRequest request, CancellationToken cancellationToken)
    {
        var newId = users.LastId + 1;
        var user = new AppUser(
                Id: newId,
                Email: request.Email, 
                Password: request.Password, 
                FullName: request.FullName, 
                BirthDate: request.BirthDate, 
                Roles: [AppRoles.Customer]);

        users.Add(user);
        return Task.FromResult(jwtService.CreateToken(user));
    }
}
