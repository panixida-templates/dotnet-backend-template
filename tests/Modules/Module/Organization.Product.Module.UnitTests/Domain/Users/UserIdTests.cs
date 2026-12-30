using Organization.Product.Module.Domain.Users;

namespace Organization.Product.Module.UnitTests.Domain.Users;

public sealed class UserIdTests
{
    [Fact(DisplayName = "New should create non-empty id when called")]
    public void New_Should_CreateNonEmptyId_When_Called()
    {
        var id = UserId.New();

        id.Value.ShouldNotBe(Guid.Empty);
    }

    [Fact(DisplayName = "Create should return id when value is not empty")]
    public void Create_Should_ReturnId_When_ValueIsNotEmpty()
    {
        var value = Guid.NewGuid();

        var result = UserId.Create(value);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Value.ShouldBe(value);
    }

    [Fact(DisplayName = "Create should return failure when value is empty")]
    public void Create_Should_ReturnFailure_When_ValueIsEmpty()
    {
        var value = Guid.Empty;

        var result = UserId.Create(value);

        result.ShouldHaveSingleError(
            ErrorType.Validation,
            "User id cannot be empty.");
    }

    [Fact(DisplayName = "ToString should format the value when initialized")]
    public void ToString_Should_FormatValue_When_Initialized()
    {
        var value = UserId.New();

        var text = value.ToString();

        text.ShouldBe(value.Value.ToString());
    }
}
