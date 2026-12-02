using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public static class TrussMemberKeyHelper
{
	internal static object gEsbjAQGpaOUQvWcwaMR;

	public static string SLHlZ7yhOJH(string string_0, string string_1)
	{
		if (string.IsNullOrEmpty(string_0) || string.IsNullOrEmpty(string_1))
		{
			return null;
		}
		if (string.CompareOrdinal(string_0, string_1) <= 0)
		{
			return string_0 + "|" + string_1;
		}
		return string_1 + "|" + string_0;
	}

	public static string vlLlZOC6tlF(TrussMemberData trussMemberData_0, IDictionary<int, TrussNodeData> idictionary_0)
	{
		if (trussMemberData_0 == null || idictionary_0 == null)
		{
			return null;
		}
		if (idictionary_0.TryGetValue(trussMemberData_0.StartNodeId, out var value))
		{
			if (idictionary_0.TryGetValue(trussMemberData_0.EndNodeId, out var value2))
			{
				return SLHlZ7yhOJH(value.Key, value2.Key);
			}
			return null;
		}
		return null;
	}

	internal static bool GlTV3kQGtmZWiuKxlIho()
	{
		return gEsbjAQGpaOUQvWcwaMR == null;
	}
}
