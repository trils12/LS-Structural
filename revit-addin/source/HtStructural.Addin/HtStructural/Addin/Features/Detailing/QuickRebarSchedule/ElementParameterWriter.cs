using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

using Parameter = Autodesk.Revit.DB.Parameter;

public sealed class ElementParameterWriter
{
	private readonly Element I4lCTwL39jt;

	private readonly Dictionary<string, List<Parameter>> v6bCTQXfU5g = new Dictionary<string, List<Parameter>>(StringComparer.OrdinalIgnoreCase);

	private static object mcdny9wECJdN21ZAHhk4;

	public Element Element => I4lCTwL39jt;

	public ElementParameterWriter(Element element_1)
	{
		I4lCTwL39jt = element_1;
		try
		{
			foreach (Parameter parameter in element_1.Parameters)
			{
				string text = parameter?.Definition?.Name;
				if (!string.IsNullOrEmpty(text))
				{
					if (!v6bCTQXfU5g.TryGetValue(text, out var value))
					{
						value = new List<Parameter>(1);
						v6bCTQXfU5g[text] = value;
					}
					value.Add(parameter);
				}
			}
		}
		catch
		{
		}
	}

	public List<Parameter> CbxCTGp97oo(string string_0)
	{
		v6bCTQXfU5g.TryGetValue(string_0, out var value);
		return value;
	}

	public Parameter XAMCThAQd4y(string string_0)
	{
		List<Parameter> list = CbxCTGp97oo(string_0);
		if (list != null && list.Count > 0)
		{
			return list[0];
		}
		return null;
	}

	public void Set(string name, double val, bool isLengthFeet = false, bool isLengthMmWhenNumber = false)
	{
		try
		{
			List<Parameter> list = CbxCTGp97oo(name);
			if (list != null)
			{
				foreach (Parameter item in list)
				{
					if (item != null && !item.IsReadOnly)
					{
						RebarScheduleParameterCalculator.aB7CT5wahbg(item, val, isLengthFeet, isLengthMmWhenNumber);
					}
				}
				return;
			}
			Parameter parameter = I4lCTwL39jt.LookupParameter(name);
			if (parameter != null && !parameter.IsReadOnly)
			{
				RebarScheduleParameterCalculator.aB7CT5wahbg(parameter, val, isLengthFeet, isLengthMmWhenNumber);
			}
		}
		catch
		{
		}
	}

	internal static bool BTPFVawEil6Ukas1l10j()
	{
		return mcdny9wECJdN21ZAHhk4 == null;
	}
}
