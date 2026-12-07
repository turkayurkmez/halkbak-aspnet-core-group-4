using System;
using ECommerce.Application.Auth;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public record LoginRequest(string Email, string Password) : IRequest<AuthResponse>;

