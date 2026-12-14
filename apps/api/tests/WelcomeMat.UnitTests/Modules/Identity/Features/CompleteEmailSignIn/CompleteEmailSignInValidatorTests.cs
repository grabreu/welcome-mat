using FluentValidation.TestHelper;
using WelcomeMat.Modules.Identity.Features;

namespace WelcomeMat.UnitTests.Modules.Identity.Features.CompleteEmailSignIn;

public class CompleteEmailSignInValidatorTests
{
    private readonly CompleteEmailSignInValidator _validator = new();
    private readonly CompleteEmailSignInCommand _validCommand = new("user@example.com", "123456");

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

    [Fact]
    public void EmptyCodeIsRejected()
    {
        // Arrange
        var command = _validCommand with { Code = string.Empty };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Code);
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("1234567")]
    [InlineData("12345a")]
    public void CodeThatIsNotSixDigitsIsRejected(string code)
    {
        // Arrange
        var command = _validCommand with { Code = code };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Code);
    }
}
