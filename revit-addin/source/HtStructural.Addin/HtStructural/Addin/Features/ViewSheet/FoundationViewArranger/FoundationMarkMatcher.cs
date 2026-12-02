using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;

internal sealed class FoundationMarkMatcher
{
	private readonly Dictionary<ElementId, string> Dw8UA00PJCq;

	private readonly Dictionary<string, Regex> J0kUA26UdFX;

	internal static object PK5CbbwQYtepVuXOaNYu;

	public FoundationMarkMatcher(Dictionary<ElementId, string> dictionary_2)
	{
		Dw8UA00PJCq = dictionary_2 ?? new Dictionary<ElementId, string>();
		J0kUA26UdFX = Dw8UA00PJCq.Values.Distinct(StringComparer.OrdinalIgnoreCase).ToDictionary((string mark) => mark, tDvUAX2VW4D, StringComparer.OrdinalIgnoreCase);
	}

	public HashSet<string> UWHUA6ka9hQ(string string_0)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(string_0) || FoundationViewMarkHelper.wLmUA8UIFQo(string_0))
		{
			return hashSet;
		}
		foreach (KeyValuePair<string, Regex> item in J0kUA26UdFX)
		{
			if (item.Value.IsMatch(string_0))
			{
				hashSet.Add(item.Key);
			}
		}
		return hashSet;
	}

	public bool GFxUArW2DCD(ElementId elementId_0, out string string_0)
	{
		return Dw8UA00PJCq.TryGetValue(elementId_0, out string_0);
	}

	private static Regex tDvUAX2VW4D(string string_0)
	{
		string source = Regex.Replace(string_0.ToUpperInvariant(), "[\\s_.-]+", string.Empty);
		string text = string.Join("[\\s_.-]*", source.Select((char c) => Regex.Escape(c.ToString())));
		return new Regex("(?<![A-Z0-9])" + text + "(?![A-Z0-9])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	}

	internal static bool XCg3MMwQdUcwKOc0Pljl()
	{
		return PK5CbbwQYtepVuXOaNYu == null;
	}
}
