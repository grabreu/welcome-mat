using FluentValidation.TestHelper;
using WelcomeMat.Modules.Identity.Features;

namespace WelcomeMat.UnitTests.Modules.Identity.Features.StartEmailSignIn;

public class StartEmailSignInValidatorTests
{
    private readonly StartEmailSignInValidator _validator = new();
    private readonly StartEmailSignInCommand _validCommand = new("user@example.com");

    [Fact]
    public void ValidCommandHasNoErrors()
    {
        // Act
        var result = _validator.TestValidate(_validCommand);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyEmailIsRejected()
    {
        // Arrange
        var command = _validCommand with { Email = string.Empty };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void InvalidEmailIsRejected()
    {
        // Arrange
        var command = _validCommand with { Email = "not-an-email" };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void EmailAtTheMaximumLengthIsAccepted()
    {
        // Arrange
        var command = _validCommand with { Email = new string('a', 244) + "@example.com" };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void EmailLongerThanTheMaximumIsRejected()
    {
        // Arrange
        var command = _validCommand with { Email = new string('a', 245) + "@example.com" };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }
}
