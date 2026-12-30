using System.Net;
using System.Net.Http.Json;

using Organization.Product.Module.Application.Enumerations;
using Organization.Product.Module.Presentation.Features.Users.Write.Create;

using static Organization.Product.Module.FunctionalTests.Presentation.Features.Users.UsersApiConstants;

namespace Organization.Product.Module.FunctionalTests.Presentation.Features.Users.Write.Delete;

public sealed class DeleteUserEndpointTests(FunctionalTestFixture fixture) : FunctionalTestBase(fixture)
{
    [Fact(DisplayName = "Delete users should remove user when user exists")]
    public async Task DeleteUsers_Should_RemoveUser_When_UserExists()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var createResponse = await Client.PostAsJsonAsync(
            UsersPath,
            new CreateUserRequest(
                Role: UserRole.User,
                Name: "John Doe",
                Email: "delete@example.com",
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

        var deleteResponse = await Client.DeleteAsync($"{UsersPath}/{createdUser.Id}", cancellationToken);
        var detailsResponse = await Client.GetAsync($"{UsersPath}/{createdUser.Id}", cancellationToken);

        deleteResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        detailsResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
