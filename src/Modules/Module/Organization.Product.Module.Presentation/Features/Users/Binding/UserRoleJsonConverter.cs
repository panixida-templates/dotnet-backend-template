using System.Text.Json;
using System.Text.Json.Serialization;

using Organization.Product.Module.Application.Enumerations;

namespace Organization.Product.Module.Presentation.Features.Users.Binding;

internal sealed class UserRoleJsonConverter : JsonConverter<UserRole>
{
    public override UserRole Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String
            && UserRoleNames.TryParse(reader.GetString()?.Trim(), out var role))
        {
            return role;
        }

        throw new JsonException("Expected a single user role name.");
    }

    public override void Write(Utf8JsonWriter writer, UserRole value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(Enum.GetName(value) ?? throw new JsonException("Unknown user role."));
    }
}
