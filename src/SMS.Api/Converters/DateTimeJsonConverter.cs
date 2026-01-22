using System.Text.Json;
using System.Text.Json.Serialization;

namespace SMS.Api.Converters;

/// <summary>
/// Custom JSON converter for DateTime that handles local datetime strings
/// Preserves the time value without timezone conversion
/// </summary>
public class DateTimeJsonConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value))
            throw new JsonException("DateTime value cannot be null or empty.");

        // Try parsing local datetime format: "YYYY-MM-DDTHH:mm:ss" (without timezone)
        if (DateTime.TryParseExact(value, "yyyy-MM-ddTHH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var dateTime))
        {
            // Treat as local time (Unspecified kind)
            return DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified);
        }

        // Try parsing ISO format with timezone
        if (DateTime.TryParse(value, null, System.Globalization.DateTimeStyles.RoundtripKind, out dateTime))
        {
            // If it's UTC, convert to local (Unspecified) to preserve the time value
            if (dateTime.Kind == DateTimeKind.Utc)
            {
                return DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified);
            }
            return dateTime;
        }

        throw new JsonException($"Unable to convert \"{value}\" to DateTime.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        // Write as local datetime string format: "YYYY-MM-DDTHH:mm:ss"
        writer.WriteStringValue(value.ToString("yyyy-MM-ddTHH:mm:ss"));
    }
}
