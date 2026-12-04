using System;
using ECommerce.Application.Auth;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Register;

//Kullanıcı yeni kayıt olsa da login olsa da Token üretilecek. 
public record RegisterRequest(string Email, string Password, string FullName, DateOnly BirthDate) : IRequest<AuthResponse>;
