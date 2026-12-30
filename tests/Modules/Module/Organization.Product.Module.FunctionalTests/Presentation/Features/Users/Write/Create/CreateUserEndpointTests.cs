using System.Net;
using System.Net.Http.Json;

using Organization.Product.Module.Application.Enumerations;
using Organization.Product.Module.Presentation.Features.Users.Read.GetDetails;
using Organization.Product.Module.Presentation.Features.Users.Write.Create;

using static Organization.Product.Module.FunctionalTests.Presentation.Features.Users.UsersApiConstants;

namespace Organization.Product.Module.FunctionalTests.Presentation.Features.Users.Write.Create;

public sealed class CreateUserEndpointTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    [Fact(DisplayName = "Post users should create user and return details when request is valid")]
    public async Task PostUsers_Should_CreateUserAndReturnDetails_When_RequestIsValid()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var birthDate = new DateOnly(year: 1985, month: 6, day: 15);
        var request = new CreateUserRequest(
            Role: UserRole.Admin,
            Name: "John Doe",
            Email: "john@example.com",
            Phone: "+12345678901",
            BirthDate: birthDate,
            Avatar: "https://example.com/avatar.png");

        var createResponse = await Client.PostAsJsonAsync(
            UsersPath,
            request,
            JsonOptions,
            cancellationToken);

        createResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        createResponse.Headers.Location.ShouldNotBeNull();

        var createdUser = await createResponse.Content.ReadFromJsonAsync<CreateUserResponse>(
            JsonOptions,
            cancellationToken);
        createdUser.ShouldNotBeNull();
        createdUser.Id.ShouldNotBe(Guid.Empty);

        var detailsResponse = await Client.GetAsync(createResponse.Headers.Location, cancellationToken);
        var details = await detailsResponse.Content.ReadFromJsonAsync<UserDetailsResponse>(
            JsonOptions,
            cancellationToken);

        detailsResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        details.ShouldNotBeNull();
        details.Id.ShouldBe(createdUser.Id);
        details.Name.ShouldBe("John Doe");
        details.Email.ShouldBe("john@example.com");
        details.Phone.ShouldBe("+12345678901");
        details.BirthDate.ShouldBe(birthDate);
        details.Avatar.ShouldBe("https://example.com/avatar.png");
    }

    [Fact(DisplayName = "Post users should return bad request when request is invalid")]
    public async Task PostUsers_Should_ReturnBadRequest_When_RequestIsInvalid()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var request = new CreateUserRequest(
            Role: UserRole.User,
            Name: "",
            Email: "invalid-email",
            Phone: "123",
            BirthDate: DateOnly.MaxValue,
            Avatar: new string('a', 501));

        var response = await Client.PostAsJsonAsync(
            UsersPath,
            request,
            JsonOptions,
            cancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Theory(DisplayName = "Post users should return bad request when the role is not a declared name")]
    [InlineData(1)]
    [InlineData("1")]
    [InlineData("Unknown")]
    [InlineData("Admin,User")]
    public async Task PostUsers_Should_ReturnBadRequest_When_TheRoleIsNotADeclaredName(object role)
    {
        var request = new
        {
            Role = role,
            Name = "John Doe",
            Email = "john@example.com",
            Phone = "+12345678901",
            BirthDate = new DateOnly(year: 1990, month: 6, day: 15),
            Avatar = "https://example.com/avatar.png"
        };

        var response = await Client.PostAsJsonAsync(
            UsersPath,
            request,
            JsonOptions,
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}
