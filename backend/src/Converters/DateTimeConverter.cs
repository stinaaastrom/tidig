using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class DateTimeConverter : JsonConverter<DateTime>
{
	private const string Format = "yyyy-MM-ddTHH:mm:sszzz"; // with timezone offset

	public override DateTime Read(
		ref Utf8JsonReader reader,
		Type typeToConvert,
		JsonSerializerOptions options
	)
	{
		return DateTime.Parse(reader.GetString()!);
	}

	public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
	{
		var offset = new DateTimeOffset(value);
		writer.WriteStringValue(offset.ToString(Format));
	}
}
