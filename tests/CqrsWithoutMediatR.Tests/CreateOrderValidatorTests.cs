using CqrsWithoutMediatR.Application.Orders;
using CqrsWithoutMediatR.Domain;

namespace CqrsWithoutMediatR.Tests;

public class CreateOrderValidatorTests
{
    private readonly CreateOrderValidator _sut = new();

    [Fact]
    public void Valid_command_passes()
    {
        var command = new CreateOrder("a@b.com", new List<OrderLine> { new("SKU", 1, 10m) });
        var result = _sut.Validate(command);
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("", "CustomerEmail")]
    [InlineData("not-an-email", "CustomerEmail")]
    public void Invalid_email_fails(string email, string expectedProperty)
    {
        var command = new CreateOrder(email, new List<OrderLine> { new("SKU", 1, 10m) });
        var result = _sut.Validate(command);
        Assert.Contains(result.Errors, e => e.Property == expectedProperty);
    }

    [Fact]
    public void Empty_lines_fails()
    {
        var command = new CreateOrder("a@b.com", new List<OrderLine>());
        var result = _sut.Validate(command);
        Assert.Contains(result.Errors, e => e.Property == "Lines");
    }

    [Fact]
    public void Negative_price_fails()
    {
        var command = new CreateOrder("a@b.com", new List<OrderLine> { new("SKU", 1, -5m) });
        var result = _sut.Validate(command);
        Assert.Contains(result.Errors, e => e.Property == "Lines[0].UnitPrice");
    }
}
