using FluentValidation.TestHelper;
using WelcomeMat.Users.Features;

namespace WelcomeMat.Users.Tests.Unit.Features;

public class StartEmailSignInValidatorTests
{
    private readonly StartEmailSignInValidator _validator = new();
    private readonly StartEmailSignInCommand _validCommand = new("user@example.com");

    [Fact]
    public void ValidCommandHasNoErrors()
    {
        var result = _validator.TestValidate(_validCommand);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyEmailIsRejected()
    {
        var command = _validCommand with { Email = string.Empty };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void InvalidEmailIsRejected()
    {
        var command = _validCommand with { Email = "not-an-email" };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void EmailAtTheMaximumLengthIsAccepted()
    {
        var command = _validCommand with { Email = new string('a', 244) + "@example.com" };

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void EmailLongerThanTheMaximumIsRejected()
    {
        var command = _validCommand with { Email = new string('a', 245) + "@example.com" };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }
}
