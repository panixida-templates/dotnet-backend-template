using Organization.Product.Module.Domain.Users.ValueObjects;
using Organization.Product.Testing.Users;

namespace Organization.Product.Module.UnitTests.Domain.Users.ValueObjects;

public sealed class BirthDateTests
{
    [Fact(DisplayName = "Create should return birth date when user is old enough")]
    public void Create_Should_ReturnBirthDate_When_UserIsOldEnough()
    {
        var birthDate = UserTestClock.Today.AddYears(-BirthDate.MinimumAge);

        var result = BirthDate.Create(value: birthDate, today: UserTestClock.Today);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Value.ShouldBe(birthDate);
    }

    [Fact(DisplayName = "Create should return failure when birth date is in future")]
    public void Create_Should_ReturnFailure_When_BirthDateIsInFuture()
    {
        var value = UserTestClock.Today.AddDays(1);

        var result = BirthDate.Create(value: value, today: UserTestClock.Today);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "Birth date cannot be in the future.");

        error.ShouldHaveField(nameof(BirthDate));
    }

    [Fact(DisplayName = "Create should return failure when user is below the minimum age")]
    public void Create_Should_ReturnFailure_When_UserIsBelowTheMinimumAge()
    {
        var value = UserTestClock.Today.AddYears(-BirthDate.MinimumAge).AddDays(1);

        var result = BirthDate.Create(value: value, today: UserTestClock.Today);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "User must be at least 18 years old.");

        error.ShouldHaveField(nameof(BirthDate));
    }

    [Fact(DisplayName = "Restore should preserve the stored date when reading a user")]
    public void Restore_Should_PreserveTheStoredDate_When_ReadingAUser()
    {
        var value = new DateOnly(year: 1990, month: 6, day: 15);

        var birthDate = BirthDate.Restore(value);

        birthDate.Value.ShouldBe(value);
    }

    [Theory(DisplayName = "GetAge should calculate age when date is on or after birth date")]
    [InlineData(1990, 6, 14, 2026, 6, 14, 36)]
    [InlineData(1990, 6, 15, 2026, 6, 14, 35)]
    [InlineData(1990, 1, 1, 2026, 6, 14, 36)]
    [InlineData(1990, 12, 1, 2026, 6, 14, 35)]
    public void GetAge_Should_CalculateAge_When_DateIsOnOrAfterBirthDate(
        int birthYear,
        int birthMonth,
        int birthDay,
        int onYear,
        int onMonth,
        int onDay,
        int expectedAge)
    {
        var birthDate = BirthDate.Create(
            value: new DateOnly(birthYear, birthMonth, birthDay),
            today: UserTestClock.Today).Value;

        var age = birthDate.GetAge(new DateOnly(onYear, onMonth, onDay));

        age.ShouldBe(expectedAge);
    }

    [Fact(DisplayName = "GetAge should throw when calculation date is earlier than birth date")]
    public void GetAge_Should_Throw_When_CalculationDateIsEarlierThanBirthDate()
    {
        var birthDate = BirthDate.Create(
            value: UserTestClock.Today.AddYears(-30),
            today: UserTestClock.Today).Value;

        var exception = Should.Throw<ArgumentOutOfRangeException>(
            () => birthDate.GetAge(birthDate.Value.AddDays(-1)));

        exception.ParamName.ShouldBe("onDate");
    }

    [Theory(DisplayName = "IsAtLeast should return whether user reached age when calculation date is valid")]
    [InlineData(21, true)]
    [InlineData(31, false)]
    public void IsAtLeast_Should_ReturnWhetherUserReachedAge_When_CalculationDateIsValid(
        int requiredAge,
        bool expected)
    {
        var birthDate = BirthDate.Create(
            value: new DateOnly(2000, 1, 1),
            today: UserTestClock.Today).Value;

        var result = birthDate.IsAtLeast(requiredAge, new DateOnly(2021, 1, 1));

        result.ShouldBe(expected);
    }

    [Fact(DisplayName = "Equals should compare by value when birth dates are equal")]
    public void Equals_Should_CompareByValue_When_BirthDatesAreEqual()
    {
        var first = BirthDate.Create(
            value: new DateOnly(2000, 1, 1),
            today: UserTestClock.Today).Value;
        var second = BirthDate.Create(
            value: new DateOnly(2000, 1, 1),
            today: UserTestClock.Today).Value;

        first.ShouldBe(second);
    }

    [Fact(DisplayName = "ToString should format the value when initialized")]
    public void ToString_Should_FormatValue_When_Initialized()
    {
        var value = BirthDate.Create(
            value: new DateOnly(year: 1990, month: 1, day: 1),
            today: UserTestClock.Today).Value;

        var text = value.ToString();

        text.ShouldBe(FormattableString.Invariant($"BirthDate {{ Value = {value.Value} }}"));
    }
}
