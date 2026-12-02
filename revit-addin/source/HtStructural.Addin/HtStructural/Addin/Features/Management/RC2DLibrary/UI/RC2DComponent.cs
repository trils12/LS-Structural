using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public sealed class RC2DComponent
{
	[CompilerGenerated]
	private string n3ILIe5IKsC = "";

	[CompilerGenerated]
	private string oEMLIlVKFwV = "";

	[CompilerGenerated]
	private Dictionary<string, JToken> xDMLIMlxAM1 = new Dictionary<string, JToken>();

	internal static object sgX6d1w5XKvyHfuC86bB;

	[JsonProperty("component_id")]
	public string Id
	{
		[CompilerGenerated]
		get
		{
			return n3ILIe5IKsC;
		}
		[CompilerGenerated]
		set
		{
			n3ILIe5IKsC = value;
		}
	}

	[JsonProperty("shape_code")]
	public string Code
	{
		[CompilerGenerated]
		get
		{
			return oEMLIlVKFwV;
		}
		[CompilerGenerated]
		set
		{
			oEMLIlVKFwV = value;
		}
	}

	[JsonProperty("params")]
	public Dictionary<string, JToken> Parameters
	{
		[CompilerGenerated]
		get
		{
			return xDMLIMlxAM1;
		}
		[CompilerGenerated]
		set
		{
			xDMLIMlxAM1 = value;
		}
	}

	public double Number(string name, double fallback)
	{
		if (Parameters.TryGetValue(name, out var value))
		{
			if (value.Type == JTokenType.Float || value.Type == JTokenType.Integer)
			{
				double num = value.Value<double>();
				if (double.IsNaN(num) || double.IsInfinity(num))
				{
					throw new InvalidOperationException(name + " không hữu hạn.");
				}
				return num;
			}
			throw new InvalidOperationException(Id + ": " + name + " phải là số.");
		}
		return fallback;
	}

	public string Text(string name, string fallback)
	{
		if (!Parameters.TryGetValue(name, out var value))
		{
			return fallback;
		}
		return value.Value<string>() ?? fallback;
	}

	internal static bool lj1TSlw50fuWM510WYDH()
	{
		return sgX6d1w5XKvyHfuC86bB == null;
	}
}
