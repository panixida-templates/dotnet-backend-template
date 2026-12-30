using System.Net;
using System.Net.Http.Json;

using Organization.Product.Module.Application.Enumerations;
using Organization.Product.Module.Presentation.Features.Users.Read.GetDetails;
using Organization.Product.Module.Presentation.Features.Users.Write.Create;
using Organization.Product.Module.Presentation.Features.Users.Write.Update;

using static Organization.Product.Module.FunctionalTests.Presentation.Features.Users.UsersApiConstants;

namespace Organization.Product.Module.FunctionalTests.Presentation.Features.Users.Write.Update;

public sealed class UpdateUserEndpointTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    [Fact(DisplayName = "Put users should update user when request is valid")]
    public async Task PutUsers_Should_UpdateUser_When_RequestIsValid()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var createResponse = await Client.PostAsJsonAsync(
            UsersPath,
            new CreateUserRequest(
                Role: UserRole.User,
                Name: "John Doe",
                Email: "old@example.com",
                Phone: "+12345678901",
                BirthDate: new DateOnly(year: 1990, month: 6, day: 15),
                Avatar: "https://example.com/avatar.png"),
            JsonOptions,
            cancellationToken);
        createResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        var createdUser = await createResponse.Content.ReadFromJsonAsync<CreateUserResponse>(
            JsonOptions,
            cancellationToken);
        createdUser.ShouldNotBeNull();

        var birthDate = new DateOnly(year: 1980, month: 6, day: 15);
        var request = new UpdateUserRequest(
            Role: UserRole.Moderator,
            Name: "Jane Doe",
            Email: "new@example.com",
            Phone: "+19876543210",
            BirthDate: birthDate,
            Avatar: null);

        var updateResponse = await Client.PutAsJsonAsync(
            $"{UsersPath}/{createdUser.Id}",
            request,
            JsonOptions,
            cancellationToken);
        var detailsResponse = await Client.GetAsync($"{UsersPath}/{createdUser.Id}", cancellationToken);
        var details = await detailsResponse.Content.ReadFromJsonAsync<UserDetailsResponse>(
            JsonOptions,
            cancellationToken);

        updateResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        detailsResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        details.ShouldNotBeNull();
        details.Id.ShouldBe(createdUser.Id);
        details.Name.ShouldBe("Jane Doe");
        details.Email.ShouldBe("new@example.com");
        details.Phone.ShouldBe("+19876543210");
        details.BirthDate.ShouldBe(birthDate);
        details.Avatar.ShouldBeNull();
    }
}
