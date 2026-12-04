using System;
using ECommerce.Application.Requests;
using FluentValidation;

namespace ECommerce.Application.Validations;

public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(c=>c.Name).NotEmpty()
                          .WithMessage("Kategori adını boş bırakamazsınız")
                          .MinimumLength(2)
                          .WithMessage("Kategori adı en az iki harf olmalı.");
                          
    }

}
