using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.SheetNumbering;

using Parameter = Autodesk.Revit.DB.Parameter;

public class SheetFormulaEvaluator
{
	private class BnFYdW3sbeM0Urv79rKE : Exception
	{
		internal static object TTxx5fr81QvyQ5t7w3Tw;

		internal static bool LJbwNlr878GXJhx3FDe4()
		{
			return TTxx5fr81QvyQ5t7w3Tw == null;
		}
	}

	private readonly DataTable Iwpnt4ivxY5;

	private static object dXDMOewsBM9TnWO9u1bm;

	public SheetFormulaEvaluator()
	{
		Iwpnt4ivxY5 = new DataTable();
	}

	public object Evaluate(string formula, object currentItem, Document doc, Func<string, object> cellValueProvider)
	{
		if (!string.IsNullOrEmpty(formula))
		{
			if (formula.StartsWith("="))
			{
				string text = formula.Substring(1).Trim();
				if (!Regex.IsMatch(text, "^[A-Za-z]+[0-9]+$"))
				{
					Match match = Regex.Match(text, "^PARAM\\(\\s*(?:\"(?<ParamName>[^\"]+)\"|'(?<ParamName>[^']+)'|(?<ParamName>[^'\"\\)]+))\\s*\\)$", RegexOptions.IgnoreCase);
					if (!match.Success)
					{
						if (!EpQntWyvO16(text))
						{
							try
							{
								string string_ = text;
								string_ = hn1nt1BrNcr(string_, currentItem, doc);
								string_ = AvKnt7Qe22N(string_, cellValueProvider);
								return Convert.ToDouble(Iwpnt4ivxY5.Compute(string_, string.Empty));
							}
							catch (BnFYdW3sbeM0Urv79rKE)
							{
								return "#VALUE!";
							}
							catch (Exception)
							{
								return double.NaN;
							}
						}
						return GLbnt8yVKau(text, currentItem, doc, cellValueProvider);
					}
					string string_2 = match.Groups["ParamName"].Value.Trim();
					return ao3ntq33dgd(currentItem, string_2, doc);
				}
				return cellValueProvider(text.ToUpperInvariant());
			}
			if (!double.TryParse(formula, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return formula;
			}
			return result;
		}
		return 0.0;
	}

	private bool EpQntWyvO16(string string_0)
	{
		bool flag = false;
		for (int i = 0; i < string_0.Length; i++)
		{
			switch (string_0[i])
			{
			case '&':
				if (!flag)
				{
					return true;
				}
				break;
			case '"':
				flag = !flag;
				break;
			}
		}
		return false;
	}

	private object GLbnt8yVKau(string string_0, object object_1, Document document_0, Func<string, object> func_0)
	{
		List<string> list = wyVntu2Vm4C(string_0, '&');
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string item in list)
		{
			string text = item.Trim();
			if (text.Length == 0)
			{
				continue;
			}
			if (text.Length < 2 || !text.StartsWith("\"") || !text.EndsWith("\""))
			{
				if (!Regex.IsMatch(text, "^[A-Za-z]+[0-9]+$"))
				{
					Match match = Regex.Match(text, "^PARAM\\(\\s*(?:\"(?<ParamName>[^\"]+)\"|'(?<ParamName>[^']+)'|(?<ParamName>[^'\"\\)]+))\\s*\\)$", RegexOptions.IgnoreCase);
					if (!match.Success)
					{
						try
						{
							string string_1 = hn1nt1BrNcr(text, object_1, document_0);
							string_1 = AvKnt7Qe22N(string_1, func_0);
							object value = Iwpnt4ivxY5.Compute(string_1, string.Empty);
							stringBuilder.Append(Convert.ToDouble(value).ToString(CultureInfo.InvariantCulture));
						}
						catch (Exception)
						{
							stringBuilder.Append(text);
						}
					}
					else
					{
						string string_2 = match.Groups["ParamName"].Value.Trim();
						stringBuilder.Append(ewGnt5QXBvJ(ao3ntq33dgd(object_1, string_2, document_0)));
					}
				}
				else
				{
					stringBuilder.Append(ewGnt5QXBvJ(func_0(text.ToUpperInvariant())));
				}
			}
			else
			{
				stringBuilder.Append(text.Substring(1, text.Length - 2).Replace("\"\"", "\""));
			}
		}
		return stringBuilder.ToString();
	}

	private string ewGnt5QXBvJ(object object_1)
	{
		if (object_1 == null)
		{
			return string.Empty;
		}
		if (!(object_1 is double num))
		{
			return object_1.ToString();
		}
		return num.ToString(CultureInfo.InvariantCulture);
	}

	private List<string> wyVntu2Vm4C(string string_0, char char_0)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (char c in string_0)
		{
			if (c != '"')
			{
				if (c != char_0 || flag)
				{
					stringBuilder.Append(c);
					continue;
				}
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
			}
			else
			{
				flag = !flag;
				stringBuilder.Append(c);
			}
		}
		list.Add(stringBuilder.ToString());
		return list;
	}

	private string hn1nt1BrNcr(string string_0, object object_1, Document document_0)
	{
		return new Regex("PARAM\\(\\s*(?:\"(?<ParamName>[^\"]+)\"|'(?<ParamName>[^']+)'|(?<ParamName>[^'\"\\)]+))\\s*\\)", RegexOptions.IgnoreCase).Replace(string_0, (Match match) =>
		{
			string string_1 = match.Groups["ParamName"].Value.Trim();
			return sKwntg1VKXJ(object_1, string_1, document_0).ToString(CultureInfo.InvariantCulture);
		});
	}

	private string AvKnt7Qe22N(string string_0, Func<string, object> func_0)
	{
		return new Regex("\\b[A-Za-z]+[0-9]+\\b").Replace(string_0, (Match match) =>
		{
			string arg = match.Value.ToUpperInvariant();
			object obj = func_0(arg);
			double result;
			if (!(obj is double num))
			{
				if (obj == null)
				{
					result = 0.0;
				}
				else if (!double.TryParse(sdintO0EXZs(obj.ToString()), NumberStyles.Any, CultureInfo.InvariantCulture, out result))
				{
					throw new BnFYdW3sbeM0Urv79rKE();
				}
			}
			else
			{
				result = num;
			}
			return result.ToString(CultureInfo.InvariantCulture);
		});
	}

	private string sdintO0EXZs(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		string_0 = string_0.Trim();
		if (Regex.Match(string_0, "^-?(?:\\d+(?:[\\.,]\\d+)?)\\s*[a-zA-Z%³²]*$").Success)
		{
			Match match = Regex.Match(string_0, "-?\\d+([\\.,]\\d+)?");
			if (match.Success)
			{
				return match.Value.Replace(',', '.');
			}
		}
		return null;
	}

	private object ao3ntq33dgd(object object_1, string string_0, Document document_0)
	{
		if (object_1 == null || document_0 == null)
		{
			return string.Empty;
		}
		Element element = UShntaI2oyP(object_1, document_0);
		if (element != null)
		{
			Parameter parameter = null;
			if (Enum.TryParse<BuiltInParameter>(string_0, ignoreCase: true, out var result))
			{
				parameter = element.get_Parameter(result);
			}
			if (parameter == null)
			{
				parameter = element.LookupParameter(string_0);
			}
			if (parameter == null)
			{
				ElementId typeId = element.GetTypeId();
				if (typeId != ElementId.InvalidElementId)
				{
					parameter = element.Document.GetElement(typeId)?.LookupParameter(string_0);
				}
			}
			if (parameter == null || !parameter.HasValue)
			{
				return string.Empty;
			}
			if (parameter.StorageType != StorageType.String)
			{
				return R1OntEKEqoc(element, string_0);
			}
			return parameter.AsString() ?? string.Empty;
		}
		return string.Empty;
	}

	private double sKwntg1VKXJ(object object_1, string string_0, Document document_0)
	{
		if (object_1 != null && document_0 != null)
		{
			Element element = UShntaI2oyP(object_1, document_0);
			if (element != null)
			{
				return R1OntEKEqoc(element, string_0);
			}
			return 0.0;
		}
		return 0.0;
	}

	private Element UShntaI2oyP(object object_1, Document document_0)
	{
		if (object_1 == null)
		{
			return null;
		}
		if (object_1 is DataRowView dataRowView)
		{
			return QCAntKr2Jxg((!dataRowView.Row.Table.Columns.Contains("ElementId")) ? null : dataRowView["ElementId"], document_0);
		}
		if (object_1 is DataRow dataRow)
		{
			return QCAntKr2Jxg((!dataRow.Table.Columns.Contains("ElementId")) ? null : dataRow["ElementId"], document_0);
		}
		PropertyInfo property = object_1.GetType().GetProperty("Element");
		if (!(property != null) || !typeof(Element).IsAssignableFrom(property.PropertyType))
		{
			PropertyInfo property2 = object_1.GetType().GetProperty("ElementId");
			if (property2 != null && property2.PropertyType == typeof(ElementId))
			{
				ElementId elementId = (ElementId)property2.GetValue(object_1, null);
				if (elementId != ElementId.InvalidElementId)
				{
					return document_0.GetElement(elementId);
				}
			}
			return null;
		}
		return property.GetValue(object_1, null) as Element;
	}

	private Element QCAntKr2Jxg(object object_1, Document document_0)
	{
		if (document_0 != null && object_1 != null && !(object_1 is DBNull))
		{
			if (long.TryParse(object_1.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				ElementId elementId = ElementIdCompat.KSInAEUoaV8(checked((int)result));
				if (elementId == ElementId.InvalidElementId)
				{
					return null;
				}
				return document_0.GetElement(elementId);
			}
			return null;
		}
		return null;
	}

	private double R1OntEKEqoc(Element element_0, string string_0)
	{
		Parameter parameter = null;
		if (Enum.TryParse<BuiltInParameter>(string_0, ignoreCase: true, out var result))
		{
			parameter = element_0.get_Parameter(result);
		}
		if (parameter == null)
		{
			parameter = element_0.LookupParameter(string_0);
		}
		if (parameter == null)
		{
			ElementId typeId = element_0.GetTypeId();
			if (typeId != ElementId.InvalidElementId)
			{
				parameter = element_0.Document.GetElement(typeId)?.LookupParameter(string_0);
			}
		}
		if (parameter != null && parameter.HasValue)
		{
			if (parameter.StorageType != StorageType.Double)
			{
				if (parameter.StorageType != StorageType.Integer)
				{
					if (parameter.StorageType != StorageType.String)
					{
						return 0.0;
					}
					if (double.TryParse(parameter.AsString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
					{
						return result2;
					}
					return 0.0;
				}
				return parameter.AsInteger();
			}
			double num = parameter.AsDouble();
			string text = null;
			MethodInfo method = parameter.Definition.GetType().GetMethod("GetSpecTypeId");
			if (method != null)
			{
				object obj = method.Invoke(parameter.Definition, null);
				if (obj != null)
				{
					text = obj.GetType().GetProperty("TypeId")?.GetValue(obj, null) as string;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				PropertyInfo property = parameter.Definition.GetType().GetProperty("ParameterType");
				if (property != null)
				{
					text = property.GetValue(parameter.Definition, null)?.ToString();
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (text.IndexOf("length", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.Millimeters);
				}
				if (text.IndexOf("area", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.SquareMeters);
				}
				if (text.IndexOf("volume", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.CubicMeters);
				}
				if (text.IndexOf("force", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return UnitUtils.ConvertFromInternalUnits(num, UnitTypeId.Kilonewtons);
				}
			}
			return num;
		}
		return 0.0;
	}

	internal static bool U3j0kfwsGXTci8DCQsnb()
	{
		return dXDMOewsBM9TnWO9u1bm == null;
	}
}
