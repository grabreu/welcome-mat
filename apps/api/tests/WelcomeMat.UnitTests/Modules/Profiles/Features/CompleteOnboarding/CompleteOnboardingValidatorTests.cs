using FluentValidation.TestHelper;
using WelcomeMat.Modules.Profiles.Domain;
using WelcomeMat.Modules.Profiles.Features;

namespace WelcomeMat.UnitTests.Modules.Profiles.Features.CompleteOnboarding;

public class CompleteOnboardingValidatorTests
{
    private readonly CompleteOnboardingValidator _validator = new();
    private readonly CompleteOnboardingCommand _validCommand = new(Guid.NewGuid(), "Gabriel", Theme.Dark);

    [Fact]
    public void ValidCommandHasNoErrors()
    {
        // Act
        var result = _validator.TestValidate(_validCommand);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyDisplayNameIsRejected()
    {
        // Arrange
        var command = _validCommand with { DisplayName = string.Empty };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DisplayName);
    }

    [Fact]
    public void DisplayNameAtTheMaximumLengthIsAccepted()
    {
        // Arrange
        var command = _validCommand with { DisplayName = new string('a', 50) };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.DisplayName);
    }

    [Fact]
    public void DisplayNameLongerThanTheMaximumIsRejected()
    {
        // Arrange
        var command = _validCommand with { DisplayName = new string('a', 51) };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DisplayName);
    }

    [Fact]
    public void InvalidThemeIsRejected()
    {
        // Arrange
        var command = _validCommand with { Theme = (Theme)99 };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Theme);
    }
}
