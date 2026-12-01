using System;
using ECommerce.Application.Requests;
using FluentValidation;

namespace ECommerce.Application.Validations;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(r=>r.Name)
               .NotEmpty().WithMessage("Ürün adı zorunludur")
               .MaximumLength(200).WithMessage("Ürün adı en fazla 200 karakter olmalı")
               .MinimumLength(2).WithMessage("Ürün adı en az iki karakter olmalı");

        RuleFor(r=>r.Price)
               .GreaterThan(0)
               .WithMessage("Fiyat 0'dan büyük olmalıdır");

        RuleFor(r=>r.Stock)
              .GreaterThanOrEqualTo(0)
              .WithMessage("Stok değeri negatif olamaz");


    }

}
