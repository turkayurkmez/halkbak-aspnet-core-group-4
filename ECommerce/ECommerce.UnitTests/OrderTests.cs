using System;
using ECommerce.Domain;
using FluentAssertions;

namespace ECommerce.UnitTests;

public class OrderTests
{
    [Fact]
    public void En_az_10_adet_urunde_yuzde_bes_indirim_uygular()
    {
        //AAA
        //Arrange:
        var quantity = 10;
        var price = 100m;

        var order = new Order{ Items = [new OrderItem{ ProductId=1, UnitPrice=price, Quantity=quantity}]};

        //Act:
        var total = order.CalculateTotal();

        //Assert:
        total.Should().Be(950);

    }
    [Fact]
    public void Farkli_Urunlerden_toplam_10_adet_alinirsa_yuzde_bes_indirim_uygular()
    {
        var order = new Order
        {
            Items = [
              new OrderItem{ ProductId=1, Quantity=6, UnitPrice=100M},
              new OrderItem{ ProductId=2, Quantity=4, UnitPrice=50M},   

            ]
        };

        var total = order.CalculateTotal();
        total.Should().Be(760m);
    }



}
