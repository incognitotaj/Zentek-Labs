using FluentAssertions;
using FluentValidation;
using Products.Application.Behaviours;
using Products.Application.Commands.CreateProduct;
using Products.Application.Validators;

namespace Products.UnitTests.Application;

public sealed class ValidationBehaviourTests
{
    [Fact]
    public async Task Handle_WithValidCommand_ShouldCallNext()
    {
        var validators = new[] { new CreateProductCommandValidator() };
        var behaviour = new ValidationBehaviour<CreateProductCommand, object>(validators);
        var command = new CreateProductCommand("Valid Name", "Description", 10m, "Red");
        var nextCalled = false;

        var result = await behaviour.Handle(
            command,
            () =>
            {
                nextCalled = true;
                return Task.FromResult<object>(new object());
            },
            CancellationToken.None);

        nextCalled.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WithInvalidCommand_ShouldThrowValidationException()
    {
        var validators = new[] { new CreateProductCommandValidator() };
        var behaviour = new ValidationBehaviour<CreateProductCommand, object>(validators);
        var command = new CreateProductCommand("", "Description", -1m, "");

        var act = async () => await behaviour.Handle(
            command,
            () => Task.FromResult<object>(new object()),
            CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task Handle_WithNoValidators_ShouldCallNext()
    {
        var behaviour = new ValidationBehaviour<CreateProductCommand, object>(
            Enumerable.Empty<IValidator<CreateProductCommand>>());
        var command = new CreateProductCommand("", "", -1m, "");
        var nextCalled = false;

        await behaviour.Handle(
            command,
            () =>
            {
                nextCalled = true;
                return Task.FromResult<object>(new object());
            },
            CancellationToken.None);

        nextCalled.Should().BeTrue();
    }
}
