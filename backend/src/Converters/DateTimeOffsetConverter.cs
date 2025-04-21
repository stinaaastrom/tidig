using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class DateTimeOffsetConverter : JsonConverter<DateTimeOffset>
{
	private const string Format = "yyyy-MM-ddTHH:mm:sszzz";

	public override DateTimeOffset Read(
		ref Utf8JsonReader reader,
		Type typeToConvert,
		JsonSerializerOptions options
	)
	{
		return DateTimeOffset.Parse(reader.GetString()!);
	}

	public override void Write(
		Utf8JsonWriter writer,
		DateTimeOffset value,
		JsonSerializerOptions options
	)
	{
		writer.WriteStringValue(value.ToString(Format));
	}
}
