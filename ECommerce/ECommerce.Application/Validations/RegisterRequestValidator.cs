using System;
using ECommerce.Application.Features.Auth.Commands.Register;
using FluentValidation;

namespace ECommerce.Application.Validations;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
   public RegisterRequestValidator()
   {
      RuleFor(r => r.Email).NotEmpty().WithMessage("Eposta zorunludur")
                           .EmailAddress().WithMessage("Eposta formatı geçersiz");

      RuleFor(r=>r.BirthDate).Must(d=> d<= DateOnly.FromDateTime(DateTime.Today)).WithMessage("Doğum tarihi gelecekte olamaz!");
      
      
   }
}
