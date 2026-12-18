using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Honu.Maui.EntityFlow.OData;

/// <summary>
/// The body of a PATCH of a whole entity. PanoramicData.OData.Client writes an entity without its null
/// values, so a PATCH could never clear a value: <c>"LocationId": null</c> would not be sent and the service
/// would keep the old reference. The body is a dictionary of the entity's properties instead, which the
/// client writes with nulls, through its own converters (enums, dates).
/// </summary>
/// <remarks>
/// Names are the property names (<c>[JsonPropertyName]</c> applies, <c>[JsonIgnore]</c> leaves a property
/// out). Simple properties (numbers, strings, enums, dates, Guid, binary, and their nullable forms) are
/// always written. A reference (or other complex value) is written only when not null, as before: a
/// reference that was simply not expanded must not unlink anything. Collections are not written: a PATCH
/// does not update related collections, and the client cannot write one held in a dictionary.
/// </remarks>
internal static class ODataPatchBody
{
    public static Dictionary<string, object?> Create(object entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var typeInfo = JsonSerializerOptions.Default.GetTypeInfo(entity.GetType());
        var body = new Dictionary<string, object?>(StringComparer.Ordinal);

        if (typeInfo.Kind != JsonTypeInfoKind.Object)
        {
            throw new InvalidOperationException($"{entity.GetType().Name} is not an object type.");
        }

        foreach (var property in typeInfo.Properties)
        {
            if (property.Get is not { } get || IsCollection(property.PropertyType))
            {
                continue;
            }

            var value = get(entity);
            if (value is not null || IsSimple(property.PropertyType))
            {
                body[property.Name] = value;
            }
        }

        return body;
    }

    private static bool IsCollection(Type type)
        => type != typeof(string) && type != typeof(byte[]) && typeof(System.Collections.IEnumerable).IsAssignableFrom(type);

    private static bool IsSimple(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return type.IsPrimitive
            || type.IsEnum
            || type == typeof(string)
            || type == typeof(decimal)
            || type == typeof(DateTime)
            || type == typeof(DateTimeOffset)
            || type == typeof(DateOnly)
            || type == typeof(TimeOnly)
            || type == typeof(TimeSpan)
            || type == typeof(Guid)
            || type == typeof(byte[]);
    }
}
