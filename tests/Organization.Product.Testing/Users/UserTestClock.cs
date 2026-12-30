namespace Organization.Product.Testing.Users;

public sealed class UserTestClock : TimeProvider
{
    public static DateOnly Today { get; } = new(year: 2020, month: 6, day: 15);

    public override DateTimeOffset GetUtcNow()
    {
        return new DateTimeOffset(Today, TimeOnly.MinValue, TimeSpan.Zero);
    }
}
