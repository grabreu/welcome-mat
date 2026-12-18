using FluentValidation.TestHelper;
using WelcomeMat.Users.Features;

namespace WelcomeMat.Users.Tests.Unit.Features;

public class CompleteOnboardingValidatorTests
{
    private readonly CompleteOnboardingValidator _validator = new();
    private readonly CompleteOnboardingCommand _validCommand = new(Guid.CreateVersion7(), "Gabriel");

    [Fact]
    public void ValidCommandHasNoErrors()
    {
        var result = _validator.TestValidate(_validCommand);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyDisplayNameIsRejected()
    {
        var command = _validCommand with { DisplayName = string.Empty };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DisplayName);
    }

    [Fact]
    public void DisplayNameAtTheMaximumLengthIsAccepted()
    {
        var command = _validCommand with { DisplayName = new string('a', 50) };

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.DisplayName);
    }

    [Fact]
    public void DisplayNameLongerThanTheMaximumIsRejected()
    {
        var command = _validCommand with { DisplayName = new string('a', 51) };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DisplayName);
    }
}
