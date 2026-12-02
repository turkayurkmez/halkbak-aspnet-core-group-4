using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using FluentValidation;

namespace ECommerce.Application.Validations;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator(IUnitOfWork uow)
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

        RuleFor(x=>x.CategoryId)
               .MustAsync(async (id,_)=> await uow.Categories.IsExistsAsync(id))
               .WithMessage("Belirttiğiniz kategori db'de kayıtlı değil");


       string regex ="^[A-Z0-9-]{4,20}$";
        
        RuleFor(x=>x.Sku)
              .NotEmpty().WithMessage("SKU zorunludur")
              .Matches(regex).WithMessage("SKU yalnızca büyük harf, sayı ve - karakteri içerebilir. Ayrıca 4 ila 20 karakter arasında olmalıdır  ");


    }

}
