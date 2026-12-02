using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HtStructural.Addin.Features.Rebar.Foundation;

public static class JsonSerializerHelper
{
	private static readonly JsonSerializerOptions TOenYx8Sc9K;

	private static object MCpiK3wVXDlZ6JvQqsaa;

	public static T? cGBnYC0I6N9<T>(string string_0) where T : class
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			try
			{
				return JsonSerializer.Deserialize<T>(string_0, TOenYx8Sc9K);
			}
			catch (Exception)
			{
				throw;
			}
		}
		return null;
	}

	public static string McUnYeWLV6q<T>(T gparam_0)
	{
		try
		{
			return JsonSerializer.Serialize(gparam_0, TOenYx8Sc9K);
		}
		catch (Exception)
		{
			throw;
		}
	}

	public static Dictionary<string, JsonElement> CwHnY9x7SMF(string string_0)
	{
		try
		{
			return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(string_0, TOenYx8Sc9K) ?? new Dictionary<string, JsonElement>();
		}
		catch (Exception)
		{
			return new Dictionary<string, JsonElement>();
		}
	}

	static JsonSerializerHelper()
	{
		TOenYx8Sc9K = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			PropertyNamingPolicy = null,
			WriteIndented = true,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			Converters = { (JsonConverter)new JsonStringEnumConverter() }
		};
	}

	internal static bool r0vRndwV0V5hmuld0UJj()
	{
		return MCpiK3wVXDlZ6JvQqsaa == null;
	}
}
