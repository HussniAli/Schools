using System.Text.Json;
using System.Text.Json.Serialization;

namespace SMS.Api.Converters;

public class TimeOnlyJsonConverter : JsonConverter<TimeOnly>
{
    public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value))
            throw new JsonException("Time value cannot be null or empty.");

        // Try parsing "HH:mm:ss" format first
        if (TimeOnly.TryParseExact(value, "HH:mm:ss", out var timeOnly))
            return timeOnly;

        // Try parsing "HH:mm" format
        if (TimeOnly.TryParseExact(value, "HH:mm", out timeOnly))
            return timeOnly;

        // Try parsing standard format
        if (TimeOnly.TryParse(value, out timeOnly))
            return timeOnly;

        throw new JsonException($"Unable to convert \"{value}\" to TimeOnly.");
    }

    public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString("HH:mm:ss"));
    }
}
