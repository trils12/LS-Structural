using System;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

internal static class McpToolSchemaValidator
{
	private static object Tfr6Epw7kHaC2BX16m4G;

	internal static JObject kt5LKgZ2koZ(string string_0)
	{
		try
		{
			return JObject.Parse(string_0);
		}
		catch (Exception ex)
		{
			return new JObject { ["_schemaError"] = ex.Message };
		}
	}

	internal static bool IsValid(JObject toolObj)
	{
		if (toolObj["inputSchema"] is JObject jObject)
		{
			return jObject["_schemaError"] == null;
		}
		return false;
	}

	internal static bool Go0LJnw7ALuQYyOkapcr()
	{
		return Tfr6Epw7kHaC2BX16m4G == null;
	}
}
