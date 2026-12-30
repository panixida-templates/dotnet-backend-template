using Organization.Product.Module.Domain.Users.ValueObjects;

namespace Organization.Product.Module.UnitTests.Domain.Users.ValueObjects;

public sealed class UserNameTests
{
    [Fact(DisplayName = "Create should trim name when value has surrounding whitespace")]
    public void Create_Should_TrimName_When_ValueHasSurroundingWhitespace()
    {
        var value = "  John Doe  ";

        var result = UserName.Create(value);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Value.ShouldBe("John Doe");
    }

    [Fact(DisplayName = "Create should return failure when name is empty")]
    public void Create_Should_ReturnFailure_When_NameIsEmpty()
    {
        var value = "   ";

        var result = UserName.Create(value);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "User name cannot be empty.");

        error.ShouldHaveField(nameof(UserName));
    }

    [Fact(DisplayName = "Create should return failure when name is too long")]
    public void Create_Should_ReturnFailure_When_NameIsTooLong()
    {
        var value = new string('a', 201);

        var result = UserName.Create(value);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "User name cannot be longer than 200 characters.");

        error.ShouldHaveField(nameof(UserName));
    }

    [Fact(DisplayName = "Equals should compare by value when names are equal")]
    public void Equals_Should_CompareByValue_When_NamesAreEqual()
    {
        var first = UserName.Create("John Doe").Value;
        var second = UserName.Create("John Doe").Value;

        first.ShouldBe(second);
        first.GetHashCode().ShouldBe(second.GetHashCode());
    }

    [Fact(DisplayName = "ToString should format the value when initialized")]
    public void ToString_Should_FormatValue_When_Initialized()
    {
        var value = UserName.Create("John Doe").Value;

        var text = value.ToString();

        text.ShouldBe("UserName { Value = John Doe }");
    }
}
