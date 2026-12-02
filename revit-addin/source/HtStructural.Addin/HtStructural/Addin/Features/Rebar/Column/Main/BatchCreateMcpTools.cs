using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Selection = Autodesk.Revit.UI.Selection.Selection;
using Wall = Autodesk.Revit.DB.Wall;

public class BatchCreateMcpTools
{
	private static object ycDvajwqwqjBNpvAUUWf;

	[McpToolAttribute("revit_create_columns_batch", "Tao hang loat Cot ket cau trong 1 lan goi (nhan mang columns[{x,y,width,height,level_name,mark}])", "{\"type\":\"object\",\"properties\":{\"level_name\":{\"type\":\"string\"},\"width\":{\"type\":\"number\"},\"height\":{\"type\":\"number\"},\"columns\":{\"type\":\"array\",\"items\":{\"type\":\"object\"}}},\"required\":[\"columns\"]}", RequiresTransaction = true)]
	public static void cHMLYFMy4fU(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		eUfLdHgItKq(jobject_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_create_beams_batch", "Tao hang loat Dam/Da kieng ket cau trong 1 lan goi (nhan mang beams[{start_x,start_y,end_x,end_y,width,height,level_name,mark}])", "{\"type\":\"object\",\"properties\":{\"level_name\":{\"type\":\"string\"},\"width\":{\"type\":\"number\"},\"height\":{\"type\":\"number\"},\"beams\":{\"type\":\"array\",\"items\":{\"type\":\"object\"}}},\"required\":[\"beams\"]}", RequiresTransaction = true)]
	public static void NYtLYYasUkI(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		cMtLdUAds0A(jobject_0, document_0, mcpToolResult_0);
	}

	[McpToolAttribute("revit_create_floors_batch", "Tao hang loat San ket cau trong 1 lan goi (nhan mang floors[{points,min_x,min_y,max_x,max_y,thickness_mm,level_name,height_offset_mm,mark}])", "{\"type\":\"object\",\"properties\":{\"level_name\":{\"type\":\"string\"},\"thickness_mm\":{\"type\":\"number\"},\"floors\":{\"type\":\"array\",\"items\":{\"type\":\"object\"}}},\"required\":[\"floors\"]}", RequiresTransaction = true)]
	public static void mfyLYdieks1(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		vcDLdiC2bm5(jobject_0, document_0, mcpToolResult_0);
	}

	private static List<Level> rqHLYprYits(Document document_0)
	{
		return (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
	}

	private static Level X7PLYtdVvER(Document document_0, List<Level> list_0, JObject jobject_0, JObject jobject_1, params string[] keys)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		foreach (string propertyName in keys)
		{
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0[propertyName];
				if (obj != null)
				{
					goto IL_0033;
				}
			}
			else
			{
				obj = null;
			}
			obj = jobject_1?[propertyName];
			goto IL_0033;
			IL_0033:
			JToken jToken = (JToken)obj;
			if (jToken != null && jToken.Type != JTokenType.Null)
			{
				if (jToken.Type == JTokenType.Integer)
				{
					int num2 = jToken.Value<int>();
					if (num2 > 0 && document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num2)) is Level result)
					{
						return result;
					}
				}
				string mwePQzeae73 = jToken.ToString().Trim();
				if (!string.IsNullOrEmpty(mwePQzeae73))
				{
					Level level = list_0.FirstOrDefault((Level l) => l.Name.Equals(mwePQzeae73, StringComparison.OrdinalIgnoreCase));
					if (level != null)
					{
						return level;
					}
					Level level2 = list_0.FirstOrDefault((Level l) => l.Name.IndexOf(mwePQzeae73, StringComparison.OrdinalIgnoreCase) >= 0 || mwePQzeae73.IndexOf(l.Name, StringComparison.OrdinalIgnoreCase) >= 0);
					if (level2 != null)
					{
						return level2;
					}
				}
			}
		}
		Level level3 = (document_0.ActiveView as ViewPlan)?.GenLevel;
		if (level3 == null)
		{
			return list_0.FirstOrDefault();
		}
		return level3;
	}

	private static double pbbLYzJ9FNN(IEnumerable<double> ienumerable_0, JObject jobject_0)
	{
		object obj;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["unit"];
			if (jToken != null)
			{
				obj = jToken.ToString();
				if (obj != null)
				{
					goto IL_001a;
				}
			}
			else
			{
				obj = null;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_001a;
		IL_001a:
		switch (((string)obj).Trim().ToLowerInvariant())
		{
		case "m":
		case "meter":
		case "meters":
			return 1000.0;
		case "mm":
		case "millimeter":
			return 1.0;
		default:
		{
			double num = 0.0;
			foreach (double item in ienumerable_0)
			{
				double num2 = Math.Abs(item);
				if (num2 > num)
				{
					num = num2;
				}
			}
			if (num < 0.15 || !(num <= 100.0))
			{
				return 1.0;
			}
			return 1000.0;
		}
		}
	}

	private static void uWCLdVhU42k(JObject jobject_0, JObject jobject_1, double double_0, double double_1, out double double_2, out double double_3, out string string_0)
	{
		double? num;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["width"];
			num = ((jToken == null) ? ((double?)null) : new double?(jToken.Value<double>()));
		}
		else
		{
			num = null;
		}
		double? num2 = num;
		double valueOrDefault;
		if (!num2.HasValue)
		{
			double? num3;
			if (jobject_0 != null)
			{
				JToken? jToken2 = jobject_0["width_mm"];
				num3 = ((jToken2 == null) ? ((double?)null) : new double?(jToken2.Value<double>()));
			}
			else
			{
				num3 = null;
			}
			double? num4 = num3;
			if (!num4.HasValue)
			{
				double? num5;
				if (jobject_0 != null)
				{
					JToken? jToken3 = jobject_0["b"];
					num5 = ((jToken3 != null) ? new double?(jToken3.Value<double>()) : ((double?)null));
				}
				else
				{
					num5 = null;
				}
				double? num6 = num5;
				if (num6.HasValue)
				{
					valueOrDefault = num6.GetValueOrDefault();
				}
				else
				{
					double? num7;
					if (jobject_1 == null)
					{
						num7 = null;
					}
					else
					{
						JToken? jToken4 = jobject_1["width"];
						num7 = ((jToken4 == null) ? ((double?)null) : new double?(jToken4.Value<double>()));
					}
					double? num8 = num7;
					if (num8.HasValue)
					{
						valueOrDefault = num8.GetValueOrDefault();
					}
					else
					{
						double? num9;
						if (jobject_1 == null)
						{
							num9 = null;
						}
						else
						{
							JToken? jToken5 = jobject_1["width_mm"];
							num9 = ((jToken5 == null) ? ((double?)null) : new double?(jToken5.Value<double>()));
						}
						double? num10 = num9;
						if (!num10.HasValue)
						{
							double? num11;
							if (jobject_1 == null)
							{
								num11 = null;
							}
							else
							{
								JToken? jToken6 = jobject_1["b"];
								num11 = ((jToken6 != null) ? new double?(jToken6.Value<double>()) : ((double?)null));
							}
							double? num12 = num11;
							valueOrDefault = num12.GetValueOrDefault();
						}
						else
						{
							valueOrDefault = num10.GetValueOrDefault();
						}
					}
				}
			}
			else
			{
				valueOrDefault = num4.GetValueOrDefault();
			}
		}
		else
		{
			valueOrDefault = num2.GetValueOrDefault();
		}
		double_2 = valueOrDefault;
		double? num13;
		if (jobject_0 == null)
		{
			num13 = null;
		}
		else
		{
			JToken? jToken7 = jobject_0["height"];
			num13 = ((jToken7 == null) ? ((double?)null) : new double?(jToken7.Value<double>()));
		}
		num2 = num13;
		double valueOrDefault2;
		if (!num2.HasValue)
		{
			double? num14;
			if (jobject_0 == null)
			{
				num14 = null;
			}
			else
			{
				JToken? jToken8 = jobject_0["height_mm"];
				num14 = ((jToken8 == null) ? ((double?)null) : new double?(jToken8.Value<double>()));
			}
			double? num4 = num14;
			if (num4.HasValue)
			{
				valueOrDefault2 = num4.GetValueOrDefault();
			}
			else
			{
				double? num15;
				if (jobject_0 == null)
				{
					num15 = null;
				}
				else
				{
					JToken? jToken9 = jobject_0["h"];
					num15 = ((jToken9 != null) ? new double?(jToken9.Value<double>()) : ((double?)null));
				}
				double? num6 = num15;
				if (num6.HasValue)
				{
					valueOrDefault2 = num6.GetValueOrDefault();
				}
				else
				{
					double? num16;
					if (jobject_0 == null)
					{
						num16 = null;
					}
					else
					{
						JToken? jToken10 = jobject_0["depth"];
						num16 = ((jToken10 == null) ? ((double?)null) : new double?(jToken10.Value<double>()));
					}
					double? num8 = num16;
					if (num8.HasValue)
					{
						valueOrDefault2 = num8.GetValueOrDefault();
					}
					else
					{
						double? num17;
						if (jobject_0 != null)
						{
							JToken? jToken11 = jobject_0["length"];
							num17 = ((jToken11 == null) ? ((double?)null) : new double?(jToken11.Value<double>()));
						}
						else
						{
							num17 = null;
						}
						double? num10 = num17;
						if (!num10.HasValue)
						{
							double? num18;
							if (jobject_1 != null)
							{
								JToken? jToken12 = jobject_1["height"];
								num18 = ((jToken12 != null) ? new double?(jToken12.Value<double>()) : ((double?)null));
							}
							else
							{
								num18 = null;
							}
							double? num12 = num18;
							if (num12.HasValue)
							{
								valueOrDefault2 = num12.GetValueOrDefault();
							}
							else
							{
								double? num19;
								if (jobject_1 == null)
								{
									num19 = null;
								}
								else
								{
									JToken? jToken13 = jobject_1["height_mm"];
									num19 = ((jToken13 != null) ? new double?(jToken13.Value<double>()) : ((double?)null));
								}
								double? num20 = num19;
								if (!num20.HasValue)
								{
									double? num21;
									if (jobject_1 != null)
									{
										JToken? jToken14 = jobject_1["h"];
										num21 = ((jToken14 == null) ? ((double?)null) : new double?(jToken14.Value<double>()));
									}
									else
									{
										num21 = null;
									}
									double? num22 = num21;
									valueOrDefault2 = num22.GetValueOrDefault();
								}
								else
								{
									valueOrDefault2 = num20.GetValueOrDefault();
								}
							}
						}
						else
						{
							valueOrDefault2 = num10.GetValueOrDefault();
						}
					}
				}
			}
		}
		else
		{
			valueOrDefault2 = num2.GetValueOrDefault();
		}
		double_3 = valueOrDefault2;
		object obj;
		if (jobject_0 == null)
		{
			obj = null;
		}
		else
		{
			JToken? jToken15 = jobject_0["type_name"];
			if (jToken15 != null)
			{
				obj = jToken15.Value<string>();
				if (obj != null)
				{
					goto IL_0164;
				}
			}
			else
			{
				obj = null;
			}
		}
		if (jobject_0 != null)
		{
			JToken? jToken16 = jobject_0["typeName"];
			if (jToken16 == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken16.Value<string>();
				if (obj != null)
				{
					goto IL_0164;
				}
			}
		}
		else
		{
			obj = null;
		}
		if (jobject_0 == null)
		{
			obj = null;
		}
		else
		{
			JToken? jToken17 = jobject_0["section"];
			if (jToken17 == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken17.Value<string>();
				if (obj != null)
				{
					goto IL_0164;
				}
			}
		}
		if (jobject_0 != null)
		{
			JToken? jToken18 = jobject_0["size"];
			if (jToken18 == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken18.Value<string>();
				if (obj != null)
				{
					goto IL_0164;
				}
			}
		}
		else
		{
			obj = null;
		}
		if (jobject_1 != null)
		{
			JToken? jToken19 = jobject_1["type_name"];
			if (jToken19 != null)
			{
				obj = jToken19.Value<string>();
				if (obj != null)
				{
					goto IL_0164;
				}
			}
			else
			{
				obj = null;
			}
		}
		else
		{
			obj = null;
		}
		if (jobject_1 != null)
		{
			JToken? jToken20 = jobject_1["typeName"];
			obj = ((jToken20 != null) ? jToken20.Value<string>() : null);
		}
		else
		{
			obj = null;
		}
		goto IL_0164;
		IL_0164:
		string_0 = (string)obj;
		object obj2;
		if (!(double_2 > 0.0) || double_3 <= 0.0)
		{
			obj2 = string_0;
			if (obj2 == null)
			{
				if (jobject_0 == null)
				{
					obj2 = null;
				}
				else
				{
					JToken? jToken21 = jobject_0["mark"];
					if (jToken21 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = jToken21.Value<string>();
						if (obj2 != null)
						{
							goto IL_017f;
						}
					}
				}
				if (jobject_0 != null)
				{
					JToken? jToken22 = jobject_0["name"];
					if (jToken22 != null)
					{
						obj2 = jToken22.Value<string>();
						if (obj2 != null)
						{
							goto IL_017f;
						}
					}
					else
					{
						obj2 = null;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = string.Empty;
			}
			goto IL_017f;
		}
		goto IL_018b;
		IL_018b:
		if (!(double_2 <= 0.0) && double_2 <= 5.0)
		{
			double_2 *= 1000.0;
		}
		if (!(double_3 <= 0.0) && double_3 <= 5.0)
		{
			double_3 *= 1000.0;
		}
		if (!(double_2 > 0.0))
		{
			double_2 = double_0;
		}
		if (double_3 <= 0.0)
		{
			double_3 = double_1;
		}
		return;
		IL_017f:
		string text = (string)obj2;
		if (!string.IsNullOrEmpty(text))
		{
			Match match = Regex.Match(text, "(\\d{2,4})\\s*[xX*×]\\s*(\\d{2,4})");
			if (match.Success)
			{
				if (!(double_2 > 0.0) && double.TryParse(match.Groups[1].Value, out var result))
				{
					double_2 = result;
				}
				if (double_3 <= 0.0 && double.TryParse(match.Groups[2].Value, out var result2))
				{
					double_3 = result2;
				}
			}
		}
		goto IL_018b;
	}

	private static void kHMLdnc7sEQ(Element element_0, JObject jobject_0, JObject jobject_1)
	{
		if (element_0 == null)
		{
			return;
		}
		object obj;
		if (jobject_0 != null)
		{
			JToken? jToken = jobject_0["mark"];
			if (jToken == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_0055;
				}
			}
		}
		else
		{
			obj = null;
		}
		if (jobject_0 == null)
		{
			obj = null;
		}
		else
		{
			JToken? jToken2 = jobject_0["name"];
			if (jToken2 == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken2.Value<string>();
				if (obj != null)
				{
					goto IL_0055;
				}
			}
		}
		if (jobject_0 != null)
		{
			JToken? jToken3 = jobject_0["label"];
			if (jToken3 == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken3.Value<string>();
				if (obj != null)
				{
					goto IL_0055;
				}
			}
		}
		else
		{
			obj = null;
		}
		if (jobject_1 != null)
		{
			JToken? jToken4 = jobject_1["mark"];
			obj = ((jToken4 != null) ? jToken4.Value<string>() : null);
		}
		else
		{
			obj = null;
		}
		goto IL_0055;
		IL_0055:
		string text = (string)obj;
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(text.Trim());
			}
		}
		catch
		{
		}
	}

	private static bool sFwLdseKteG(object object_1, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (object_1 != null)
		{
			if (!(object_1 is JArray { Count: >=2 } jArray))
			{
				if (object_1 is JObject jObject)
				{
					JToken jToken = jObject["x"] ?? jObject["X"];
					JToken jToken2 = jObject["y"] ?? jObject["Y"];
					if (jToken != null && jToken2 != null)
					{
						double_0 = jToken.Value<double>();
						double_1 = jToken2.Value<double>();
						return true;
					}
				}
				return false;
			}
			double_0 = jArray[0].Value<double>();
			double_1 = jArray[1].Value<double>();
			return true;
		}
		return false;
	}

	private static bool eUfLdHgItKq(JObject jobject_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (jobject_0 == null)
			{
				return false;
			}
			List<JObject> list = new List<JObject>();
			if (!(jobject_0["columns"] is JArray { Count: >0 } jArray))
			{
				if (!(jobject_0["items"] is JArray { Count: >0 } jArray2))
				{
					if (jobject_0["x"] == null && jobject_0["point"] == null && jobject_0["pt"] == null)
					{
						return false;
					}
					list.Add(jobject_0);
				}
				else
				{
					foreach (JObject item2 in jArray2.OfType<JObject>())
					{
						list.Add(item2);
					}
				}
			}
			else
			{
				foreach (JObject item3 in jArray.OfType<JObject>())
				{
					list.Add(item3);
				}
			}
			List<Level> list2 = rqHLYprYits(document_0);
			if (list2.Count != 0)
			{
				List<double> list3 = new List<double>();
				foreach (JObject item4 in list)
				{
					if (item4["x"] == null || item4["y"] == null)
					{
						if (sFwLdseKteG(item4["point"] ?? item4["pt"], out var double_, out var double_2))
						{
							list3.Add(double_);
							list3.Add(double_2);
						}
					}
					else
					{
						list3.Add(item4.Value<double>("x"));
						list3.Add(item4.Value<double>("y"));
					}
				}
				double num = pbbLYzJ9FNN(list3, jobject_0);
				List<long> list4 = new List<long>();
				List<string> list5 = new List<string>();
				string text = string.Empty;
				foreach (JObject item5 in list)
				{
					double num2 = 0.0;
					double num3 = 0.0;
					if (item5["x"] != null && item5["y"] != null)
					{
						num2 = item5.Value<double>("x") * num;
						num3 = item5.Value<double>("y") * num;
					}
					else
					{
						if (!sFwLdseKteG(item5["point"] ?? item5["pt"], out var double_3, out var double_4))
						{
							continue;
						}
						num2 = double_3 * num;
						num3 = double_4 * num;
					}
					Level TLRP6mAsLae = X7PLYtdVvER(document_0, list2, item5, jobject_0, "base_level_name", "level_name", "levelName", "levelId", "baseLevelId", "level");
					if (TLRP6mAsLae == null)
					{
						continue;
					}
					if (string.IsNullOrEmpty(text))
					{
						text = TLRP6mAsLae.Name;
					}
					JToken? jToken = item5["typeId"];
					int num4;
					if (jToken != null)
					{
						num4 = jToken.Value<int>();
					}
					else
					{
						JToken? jToken2 = jobject_0["typeId"];
						num4 = ((jToken2 != null) ? jToken2.Value<int>() : 0);
					}
					int num5 = num4;
					FamilySymbol familySymbol = ((num5 <= 0) ? null : (document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num5)) as FamilySymbol));
					if (familySymbol == null)
					{
						uWCLdVhU42k(item5, jobject_0, 200.0, 200.0, out var double_5, out var double_6, out var string_);
						familySymbol = rt2Ld1SUEsH(document_0, double_5, double_6, string_);
					}
					if (familySymbol == null)
					{
						continue;
					}
					if (!familySymbol.IsActive)
					{
						familySymbol.Activate();
						document_0.Regenerate();
					}
					double z = TLRP6mAsLae.Elevation;
					if (item5["z"] != null)
					{
						z = item5.Value<double>("z") * num / 304.8;
					}
					XYZ xYZ = new XYZ(num2 / 304.8, num3 / 304.8, z);
					FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(xYZ, familySymbol, TLRP6mAsLae, StructuralType.Column);
					if (familyInstance == null)
					{
						continue;
					}
					try
					{
						Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
						Parameter parameter2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM);
						Parameter parameter3 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
						Parameter parameter4 = ((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM);
						if (item5["top_level_name"] != null || item5["topLevelId"] != null || jobject_0["top_level_name"] != null || jobject_0["topLevelId"] != null)
						{
							Level level = X7PLYtdVvER(document_0, list2, item5, jobject_0, "top_level_name", "topLevelName", "topLevelId");
							if (level != null && level.Elevation > TLRP6mAsLae.Elevation + 0.01)
							{
								parameter?.Set(TLRP6mAsLae.Id);
								parameter2?.Set(level.Id);
								parameter3?.Set(0.0);
								parameter4?.Set(0.0);
							}
						}
						JToken jToken3 = item5["base_offset"] ?? item5["baseOffset"] ?? item5["base_offset_mm"] ?? jobject_0["base_offset"] ?? jobject_0["baseOffset"];
						if (jToken3 != null && jToken3.Type != JTokenType.Null)
						{
							double num6 = jToken3.Value<double>();
							if (!(Math.Abs(num6) <= 0.001) && Math.Abs(num6) <= 20.0 && item5["base_offset_mm"] == null)
							{
								num6 *= 1000.0;
							}
							parameter3?.Set(num6 / 304.8);
						}
						JToken jToken4 = item5["top_offset"] ?? item5["topOffset"] ?? item5["top_offset_mm"] ?? jobject_0["top_offset"] ?? jobject_0["topOffset"];
						if (jToken4 != null && jToken4.Type != JTokenType.Null)
						{
							double num7 = jToken4.Value<double>();
							if (!(Math.Abs(num7) <= 0.001) && Math.Abs(num7) <= 20.0 && item5["top_offset_mm"] == null)
							{
								num7 *= 1000.0;
							}
							parameter4?.Set(num7 / 304.8);
						}
						if (parameter != null && parameter2 != null && parameter.AsElementId() == parameter2.AsElementId())
						{
							double num8 = parameter3?.AsDouble() ?? 0.0;
							if (Math.Abs((parameter4?.AsDouble() ?? 0.0) - num8) < 0.05)
							{
								Level level2 = list2.FirstOrDefault((Level l) => l.Elevation > TLRP6mAsLae.Elevation + 0.5);
								if (level2 != null)
								{
									parameter2.Set(level2.Id);
									parameter3?.Set(0.0);
									parameter4?.Set(0.0);
								}
								else
								{
									parameter3?.Set(-9.84251968503937);
									parameter4?.Set(0.0);
								}
							}
						}
					}
					catch
					{
					}
					JToken? jToken5 = item5["rotation_deg"];
					double num9;
					if (jToken5 == null)
					{
						JToken? jToken6 = jobject_0["rotation_deg"];
						num9 = ((jToken6 != null) ? jToken6.Value<double>() : 0.0);
					}
					else
					{
						num9 = jToken5.Value<double>();
					}
					double num10 = num9;
					if (!(Math.Abs(num10) <= 0.001))
					{
						try
						{
							Line axis = Line.CreateBound(xYZ, xYZ + XYZ.BasisZ);
							ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, num10 * Math.PI / 180.0);
						}
						catch
						{
						}
					}
					kHMLdnc7sEQ(familyInstance, item5, jobject_0);
					long item = familyInstance.Id.bqynAg4Pog4();
					list4.Add(item);
					JToken? jToken7 = item5["mark"];
					object obj3;
					if (jToken7 != null)
					{
						obj3 = jToken7.Value<string>();
						if (obj3 != null)
						{
							goto IL_0800;
						}
					}
					else
					{
						obj3 = null;
					}
					JToken? jToken8 = item5["name"];
					obj3 = ((jToken8 == null) ? null : jToken8.Value<string>());
					goto IL_0800;
					IL_0800:
					string text2 = (string)obj3;
					if (!string.IsNullOrWhiteSpace(text2))
					{
						list5.Add(text2);
					}
				}
				if (list4.Count != 0)
				{
					mcpToolResult_0.Data["id"] = list4[0];
					mcpToolResult_0.Data["ids"] = new JArray(list4);
					mcpToolResult_0.Data["count"] = list4.Count;
					mcpToolResult_0.Data["level"] = text;
					mcpToolResult_0.Data["message"] = $"Da dung thanh cong {list4.Count} cot ket cau tai Level '{text}'.";
					mcpToolResult_0.Success = true;
					return true;
				}
				mcpToolResult_0.Error = "Khong tao duoc Cot ket cau nao (kiem tra toa do x, y hoac Family Cot trong du an).";
				return true;
			}
			mcpToolResult_0.Error = "Khong tim thay Level nao trong du an.";
			return true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Cot: " + ex.Message;
			return true;
		}
	}

	private static bool cMtLdUAds0A(JObject jobject_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = null;
		try
		{
			if (jobject_0 != null)
			{
				List<JObject> list = new List<JObject>();
				if (!(jobject_0["beams"] is JArray { Count: >0 } jArray))
				{
					if (!(jobject_0["items"] is JArray { Count: >0 } jArray2))
					{
						if (jobject_0["start_x"] == null && jobject_0["x1"] == null && jobject_0["p1"] == null && jobject_0["start"] == null && jobject_0["curve"] == null)
						{
							return false;
						}
						list.Add(jobject_0);
					}
					else
					{
						foreach (JObject item in jArray2.OfType<JObject>())
						{
							list.Add(item);
						}
					}
				}
				else
				{
					foreach (JObject item2 in jArray.OfType<JObject>())
					{
						list.Add(item2);
					}
				}
				List<Level> list2 = rqHLYprYits(document_0);
				if (list2.Count == 0)
				{
					mcpToolResult_0.Error = "Khong tim thay Level nao trong du an.";
					return true;
				}
				List<double> list3 = new List<double>();
				foreach (JObject item3 in list)
				{
					if (item3["start_x"] == null || item3["start_y"] == null || item3["end_x"] == null || item3["end_y"] == null)
					{
						double double_;
						double double_2;
						double double_3;
						double double_4;
						if (item3["x1"] != null && item3["y1"] != null && item3["x2"] != null && item3["y2"] != null)
						{
							list3.Add(item3.Value<double>("x1"));
							list3.Add(item3.Value<double>("y1"));
							list3.Add(item3.Value<double>("x2"));
							list3.Add(item3.Value<double>("y2"));
						}
						else if (sFwLdseKteG(item3["p1"] ?? item3["start"], out double_, out double_2) && sFwLdseKteG(item3["p2"] ?? item3["end"], out double_3, out double_4))
						{
							list3.Add(double_);
							list3.Add(double_2);
							list3.Add(double_3);
							list3.Add(double_4);
						}
					}
					else
					{
						list3.Add(item3.Value<double>("start_x"));
						list3.Add(item3.Value<double>("start_y"));
						list3.Add(item3.Value<double>("end_x"));
						list3.Add(item3.Value<double>("end_y"));
					}
				}
				double num = pbbLYzJ9FNN(list3, jobject_0);
				List<long> list4 = new List<long>();
				List<string> list5 = new List<string>();
				string text = string.Empty;
				foreach (JObject item4 in list)
				{
					Level level = X7PLYtdVvER(document_0, list2, item4, jobject_0, "level_name", "levelName", "refLevelId", "levelId", "level");
					if (level == null)
					{
						continue;
					}
					if (string.IsNullOrEmpty(text))
					{
						text = level.Name;
					}
					JToken? jToken = item4["typeId"];
					int num2;
					if (jToken == null)
					{
						JToken? jToken2 = jobject_0["typeId"];
						num2 = ((jToken2 != null) ? jToken2.Value<int>() : 0);
					}
					else
					{
						num2 = jToken.Value<int>();
					}
					int num3 = num2;
					FamilySymbol familySymbol = ((num3 <= 0) ? null : (document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num3)) as FamilySymbol));
					if (familySymbol == null)
					{
						uWCLdVhU42k(item4, jobject_0, 200.0, 300.0, out var double_5, out var double_6, out var string_);
						familySymbol = jUvLd7aTnEa(document_0, double_5, double_6, string_);
					}
					if (familySymbol == null)
					{
						continue;
					}
					Curve curve = null;
					double elevation = level.Elevation;
					double double_7;
					double double_8;
					double double_9;
					double double_10;
					object obj;
					if (item4["start_x"] != null && item4["start_y"] != null && item4["end_x"] != null && item4["end_y"] != null)
					{
						double num4 = item4.Value<double>("start_x") * num;
						double num5 = item4.Value<double>("start_y") * num;
						double num6 = item4.Value<double>("end_x") * num;
						double num7 = item4.Value<double>("end_y") * num;
						double z = ((item4["start_z"] == null) ? elevation : (item4.Value<double>("start_z") * num / 304.8));
						double z2 = ((item4["end_z"] == null) ? elevation : (item4.Value<double>("end_z") * num / 304.8));
						XYZ xYZ = new XYZ(num4 / 304.8, num5 / 304.8, z);
						XYZ xYZ2 = new XYZ(num6 / 304.8, num7 / 304.8, z2);
						if (xYZ.DistanceTo(xYZ2) > 0.01)
						{
							curve = Line.CreateBound(xYZ, xYZ2);
						}
					}
					else if (item4["x1"] != null && item4["y1"] != null && item4["x2"] != null && item4["y2"] != null)
					{
						double num8 = item4.Value<double>("x1") * num;
						double num9 = item4.Value<double>("y1") * num;
						double num10 = item4.Value<double>("x2") * num;
						double num11 = item4.Value<double>("y2") * num;
						XYZ xYZ3 = new XYZ(num8 / 304.8, num9 / 304.8, elevation);
						XYZ xYZ4 = new XYZ(num10 / 304.8, num11 / 304.8, elevation);
						if (xYZ3.DistanceTo(xYZ4) > 0.01)
						{
							curve = Line.CreateBound(xYZ3, xYZ4);
						}
					}
					else if (!sFwLdseKteG(item4["p1"] ?? item4["start"], out double_7, out double_8) || !sFwLdseKteG(item4["p2"] ?? item4["end"], out double_9, out double_10))
					{
						if ((jObject = item4["curve"] as JObject) != null)
						{
							JToken? jToken3 = jObject["type"];
							if (jToken3 == null)
							{
								obj = null;
							}
							else
							{
								obj = jToken3.Value<string>();
								if (obj != null)
								{
									goto IL_0aa0;
								}
							}
							obj = "line";
							goto IL_0aa0;
						}
					}
					else
					{
						XYZ xYZ5 = new XYZ(double_7 * num / 304.8, double_8 * num / 304.8, elevation);
						XYZ xYZ6 = new XYZ(double_9 * num / 304.8, double_10 * num / 304.8, elevation);
						if (xYZ5.DistanceTo(xYZ6) > 0.01)
						{
							curve = Line.CreateBound(xYZ5, xYZ6);
						}
					}
					goto IL_0938;
					IL_0aa0:
					string text2 = (string)obj;
					if (!(text2 == "line") || !(jObject["p1"] is JArray jArray3) || !(jObject["p2"] is JArray jArray4))
					{
						if (text2 == "arc" && jObject["p1"] is JArray jArray5 && jObject["p2"] is JArray jArray6 && jObject["mid"] is JArray jArray7)
						{
							XYZ end = new XYZ(jArray5[0].Value<double>() / 304.8, jArray5[1].Value<double>() / 304.8, elevation);
							XYZ end2 = new XYZ(jArray6[0].Value<double>() / 304.8, jArray6[1].Value<double>() / 304.8, elevation);
							XYZ pointOnArc = new XYZ(jArray7[0].Value<double>() / 304.8, jArray7[1].Value<double>() / 304.8, elevation);
							curve = Arc.Create(end, end2, pointOnArc);
						}
					}
					else
					{
						double z3 = ((jArray3.Count <= 2) ? elevation : (jArray3[2].Value<double>() / 304.8));
						double z4 = ((jArray4.Count <= 2) ? elevation : (jArray4[2].Value<double>() / 304.8));
						XYZ xYZ7 = new XYZ(jArray3[0].Value<double>() / 304.8, jArray3[1].Value<double>() / 304.8, z3);
						XYZ xYZ8 = new XYZ(jArray4[0].Value<double>() / 304.8, jArray4[1].Value<double>() / 304.8, z4);
						if (xYZ7.DistanceTo(xYZ8) > 0.01)
						{
							curve = Line.CreateBound(xYZ7, xYZ8);
						}
					}
					goto IL_0938;
					IL_091c:
					object obj2;
					string text3 = (string)obj2;
					if (!string.IsNullOrWhiteSpace(text3))
					{
						list5.Add(text3);
					}
					continue;
					IL_0938:
					if (curve == null)
					{
						continue;
					}
					if (!familySymbol.IsActive)
					{
						familySymbol.Activate();
						document_0.Regenerate();
					}
					FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(curve, familySymbol, level, StructuralType.Beam);
					if (familyInstance == null)
					{
						continue;
					}
					try
					{
						JToken jToken4 = item4["startOffset"] ?? item4["start_offset_mm"] ?? jobject_0["startOffset"];
						if (jToken4 != null && jToken4.Type != JTokenType.Null)
						{
							((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION)?.Set(jToken4.Value<double>() / 304.8);
						}
						JToken jToken5 = item4["endOffset"] ?? item4["end_offset_mm"] ?? jobject_0["endOffset"];
						if (jToken5 != null && jToken5.Type != JTokenType.Null)
						{
							((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION)?.Set(jToken5.Value<double>() / 304.8);
						}
						JToken? jToken6 = item4["z_justification"];
						object obj3;
						if (jToken6 == null)
						{
							obj3 = null;
						}
						else
						{
							obj3 = jToken6.Value<string>();
							if (obj3 != null)
							{
								goto IL_05f7;
							}
						}
						JToken? jToken7 = jobject_0["z_justification"];
						if (jToken7 == null)
						{
							obj3 = null;
						}
						else
						{
							obj3 = jToken7.Value<string>();
							if (obj3 != null)
							{
								goto IL_05f7;
							}
						}
						obj3 = string.Empty;
						goto IL_05f7;
						IL_05f7:
						string text4 = ((string)obj3).ToLowerInvariant();
						if (!string.IsNullOrEmpty(text4))
						{
							int value = 0;
							switch (text4)
							{
							case "center":
								value = 1;
								break;
							case "bottom":
								value = 3;
								break;
							case "origin":
								value = 2;
								break;
							}
							((Element)familyInstance).get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.Set(value);
						}
						JToken jToken8 = item4["z_offset"] ?? item4["z_offset_mm"] ?? item4["offset"] ?? jobject_0["z_offset"] ?? jobject_0["z_offset_mm"];
						if (jToken8 != null && jToken8.Type != JTokenType.Null)
						{
							double num12 = jToken8.Value<double>();
							if (Math.Abs(num12) > 0.0005 && Math.Abs(num12) <= 2.0 && item4["z_offset_mm"] == null)
							{
								num12 *= 1000.0;
							}
							((Element)familyInstance).get_Parameter(BuiltInParameter.Z_OFFSET_VALUE)?.Set(num12 / 304.8);
						}
						JToken jToken9 = item4["cross_rotation_deg"] ?? jobject_0["cross_rotation_deg"];
						if (jToken9 != null && jToken9.Type != JTokenType.Null)
						{
							((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE)?.Set(jToken9.Value<double>() * Math.PI / 180.0);
						}
					}
					catch
					{
					}
					kHMLdnc7sEQ(familyInstance, item4, jobject_0);
					list4.Add(familyInstance.Id.bqynAg4Pog4());
					JToken? jToken10 = item4["mark"];
					if (jToken10 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = jToken10.Value<string>();
						if (obj2 != null)
						{
							goto IL_091c;
						}
					}
					JToken? jToken11 = item4["name"];
					if (jToken11 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = jToken11.Value<string>();
						if (obj2 != null)
						{
							goto IL_091c;
						}
					}
					obj2 = familySymbol.Name;
					goto IL_091c;
				}
				if (list4.Count != 0)
				{
					mcpToolResult_0.Data["id"] = list4[0];
					mcpToolResult_0.Data["ids"] = new JArray(list4);
					mcpToolResult_0.Data["count"] = list4.Count;
					mcpToolResult_0.Data["level"] = text;
					string value2 = ((list5.Count <= 0) ? string.Empty : (" (" + string.Join(", ", list5.Take(8)) + ((list5.Count <= 8) ? "" : "...") + ")"));
					mcpToolResult_0.Data["message"] = $"Da dung thanh cong {list4.Count} dam ket cau{value2} tai Level '{text}'.";
					mcpToolResult_0.Success = true;
					return true;
				}
				mcpToolResult_0.Error = "Khong tao duoc Dam ket cau nao (kiem tra toa do start_x, start_y, end_x, end_y hoac Family Dam trong du an).";
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Dam: " + ex.Message;
			return true;
		}
	}

	private static FloorType uHlLdLKkOeH(Document document_0, double? nullable_0, string string_0)
	{
		List<FloorType> list = (from FloorType ft in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).OfClass(typeof(FloorType))
			where !ft.IsFoundationSlab
			select ft).ToList();
		if (list.Count == 0)
		{
			list = new FilteredElementCollector(document_0).OfClass(typeof(FloorType)).Cast<FloorType>().ToList();
		}
		if (list.Count != 0)
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				FloorType floorType = list.FirstOrDefault((FloorType ft) => ft.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase) || ft.Name.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0);
				if (floorType != null)
				{
					return floorType;
				}
			}
			if (nullable_0.HasValue && nullable_0.Value > 0.0)
			{
				double num = ((nullable_0.Value > 5.0) ? nullable_0.Value : (nullable_0.Value * 1000.0));
				string text = Math.Round(num).ToString();
				foreach (FloorType item in list)
				{
					try
					{
						Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM);
						if (parameter != null && parameter.HasValue && Math.Abs(parameter.AsDouble() * 304.8 - num) < 2.0)
						{
							return item;
						}
					}
					catch
					{
					}
					if (item.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return item;
					}
				}
				FloorType floorType2 = list.First();
				string name = "San BTCT - " + text + "mm";
				try
				{
					if (floorType2.Duplicate(name) is FloorType floorType3)
					{
						CompoundStructure compoundStructure = floorType3.GetCompoundStructure();
						if (compoundStructure != null && compoundStructure.LayerCount > 0)
						{
							int num2 = compoundStructure.GetFirstCoreLayerIndex();
							if (num2 < 0 || num2 >= compoundStructure.LayerCount)
							{
								num2 = 0;
							}
							compoundStructure.SetLayerWidth(num2, num / 304.8);
							floorType3.SetCompoundStructure(compoundStructure);
						}
						return floorType3;
					}
				}
				catch
				{
				}
			}
			return list.FirstOrDefault();
		}
		return null;
	}

	private static bool eeYLdC9jaYk(object object_1, double double_0, double double_1, out List<CurveLoop> list_0)
	{
		list_0 = new List<CurveLoop>();
		if (object_1 == null)
		{
			return false;
		}
		List<XYZ> list = new List<XYZ>();
		if (!((((JObject)object_1)["points"] ?? ((JObject)object_1)["boundary"] ?? ((JObject)object_1)["vertices"]) is JArray { Count: >=3 } jArray))
		{
			if (((JObject)object_1)["min_x"] == null || ((JObject)object_1)["min_y"] == null || ((JObject)object_1)["max_x"] == null || ((JObject)object_1)["max_y"] == null)
			{
				if (((JObject)object_1)["x1"] == null || ((JObject)object_1)["y1"] == null || ((JObject)object_1)["x2"] == null || ((JObject)object_1)["y2"] == null)
				{
					if (((JObject)object_1)["start_x"] != null && ((JObject)object_1)["start_y"] != null && ((JObject)object_1)["end_x"] != null && ((JObject)object_1)["end_y"] != null)
					{
						double x = ((JToken)object_1).Value<double>((object)"start_x") * double_0 / 304.8;
						double y = ((JToken)object_1).Value<double>((object)"start_y") * double_0 / 304.8;
						double x2 = ((JToken)object_1).Value<double>((object)"end_x") * double_0 / 304.8;
						double y2 = ((JToken)object_1).Value<double>((object)"end_y") * double_0 / 304.8;
						list.Add(new XYZ(x, y, double_1));
						list.Add(new XYZ(x2, y, double_1));
						list.Add(new XYZ(x2, y2, double_1));
						list.Add(new XYZ(x, y2, double_1));
					}
				}
				else
				{
					double x3 = ((JToken)object_1).Value<double>((object)"x1") * double_0 / 304.8;
					double y3 = ((JToken)object_1).Value<double>((object)"y1") * double_0 / 304.8;
					double x4 = ((JToken)object_1).Value<double>((object)"x2") * double_0 / 304.8;
					double y4 = ((JToken)object_1).Value<double>((object)"y2") * double_0 / 304.8;
					list.Add(new XYZ(x3, y3, double_1));
					list.Add(new XYZ(x4, y3, double_1));
					list.Add(new XYZ(x4, y4, double_1));
					list.Add(new XYZ(x3, y4, double_1));
				}
			}
			else
			{
				double x5 = ((JToken)object_1).Value<double>((object)"min_x") * double_0 / 304.8;
				double y5 = ((JToken)object_1).Value<double>((object)"min_y") * double_0 / 304.8;
				double x6 = ((JToken)object_1).Value<double>((object)"max_x") * double_0 / 304.8;
				double y6 = ((JToken)object_1).Value<double>((object)"max_y") * double_0 / 304.8;
				list.Add(new XYZ(x5, y5, double_1));
				list.Add(new XYZ(x6, y5, double_1));
				list.Add(new XYZ(x6, y6, double_1));
				list.Add(new XYZ(x5, y6, double_1));
			}
		}
		else
		{
			foreach (JToken item in jArray)
			{
				if (sFwLdseKteG(item, out var double_2, out var double_3))
				{
					list.Add(new XYZ(double_2 * double_0 / 304.8, double_3 * double_0 / 304.8, double_1));
				}
			}
		}
		if (list.Count >= 3)
		{
			List<XYZ> list2 = new List<XYZ>();
			foreach (XYZ item2 in list)
			{
				if (list2.Count == 0 || item2.DistanceTo(list2[list2.Count - 1]) > 0.005)
				{
					list2.Add(item2);
				}
			}
			if (list2.Count >= 3 && list2[0].DistanceTo(list2[list2.Count - 1]) <= 0.005)
			{
				list2.RemoveAt(list2.Count - 1);
			}
			if (list2.Count >= 3)
			{
				CurveLoop curveLoop = new CurveLoop();
				for (int i = 0; i < list2.Count; i++)
				{
					XYZ xYZ = list2[i];
					XYZ xYZ2 = list2[(i + 1) % list2.Count];
					if (!(xYZ.DistanceTo(xYZ2) <= 0.005))
					{
						curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
					}
				}
				if (!curveLoop.IsOpen())
				{
					list_0.Add(curveLoop);
					return true;
				}
			}
		}
		return false;
	}

	private static bool vcDLdiC2bm5(JObject jobject_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (jobject_0 == null)
			{
				return false;
			}
			List<JObject> list = new List<JObject>();
			if (!(jobject_0["floors"] is JArray { Count: >0 } jArray))
			{
				if (!(jobject_0["slabs"] is JArray { Count: >0 } jArray2))
				{
					if (!(jobject_0["items"] is JArray { Count: >0 } jArray3))
					{
						if (jobject_0["points"] == null && jobject_0["boundary"] == null && jobject_0["min_x"] == null && jobject_0["x1"] == null && jobject_0["start_x"] == null)
						{
							return false;
						}
						list.Add(jobject_0);
					}
					else
					{
						foreach (JObject item in jArray3.OfType<JObject>())
						{
							list.Add(item);
						}
					}
				}
				else
				{
					foreach (JObject item2 in jArray2.OfType<JObject>())
					{
						list.Add(item2);
					}
				}
			}
			else
			{
				foreach (JObject item3 in jArray.OfType<JObject>())
				{
					list.Add(item3);
				}
			}
			List<Level> list2 = rqHLYprYits(document_0);
			if (list2.Count != 0)
			{
				List<double> list3 = new List<double>();
				foreach (JObject item4 in list)
				{
					if ((item4["points"] ?? item4["boundary"] ?? item4["vertices"]) is JArray jArray4)
					{
						foreach (JToken item5 in jArray4)
						{
							if (sFwLdseKteG(item5, out var double_, out var double_2))
							{
								list3.Add(double_);
								list3.Add(double_2);
							}
						}
					}
					string[] array = new string[12]
					{
						"min_x", "min_y", "max_x", "max_y", "x1", "y1", "x2", "y2", "start_x", "start_y",
						"end_x", "end_y"
					};
					foreach (string text in array)
					{
						if (item4[text] != null)
						{
							list3.Add(item4.Value<double>(text));
						}
					}
				}
				double double_3 = pbbLYzJ9FNN(list3, jobject_0);
				List<long> list4 = new List<long>();
				string text2 = string.Empty;
				foreach (JObject item6 in list)
				{
					Level level = X7PLYtdVvER(document_0, list2, item6, jobject_0, "level_name", "levelName", "levelId", "level");
					if (level == null)
					{
						continue;
					}
					if (string.IsNullOrEmpty(text2))
					{
						text2 = level.Name;
					}
					JToken? jToken = item6["typeId"];
					int num;
					if (jToken == null)
					{
						JToken? jToken2 = jobject_0["typeId"];
						num = ((jToken2 != null) ? jToken2.Value<int>() : 0);
					}
					else
					{
						num = jToken.Value<int>();
					}
					int num2 = num;
					FloorType floorType = ((num2 <= 0) ? null : (document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num2)) as FloorType));
					if (floorType != null)
					{
						goto IL_02dd;
					}
					JToken? jToken3 = item6["thickness_mm"];
					double value;
					if (jToken3 == null)
					{
						JToken? jToken4 = item6["thickness"];
						if (jToken4 == null)
						{
							JToken? jToken5 = item6["hs"];
							if (jToken5 == null)
							{
								JToken? jToken6 = item6["h"];
								if (jToken6 == null)
								{
									JToken? jToken7 = jobject_0["thickness_mm"];
									if (jToken7 == null)
									{
										JToken? jToken8 = jobject_0["thickness"];
										value = ((jToken8 != null) ? jToken8.Value<double>() : 100.0);
									}
									else
									{
										value = jToken7.Value<double>();
									}
								}
								else
								{
									value = jToken6.Value<double>();
								}
							}
							else
							{
								value = jToken5.Value<double>();
							}
						}
						else
						{
							value = jToken4.Value<double>();
						}
					}
					else
					{
						value = jToken3.Value<double>();
					}
					double? nullable_ = value;
					JToken? jToken9 = item6["type_name"];
					object obj;
					if (jToken9 != null)
					{
						obj = jToken9.Value<string>();
						if (obj != null)
						{
							goto IL_05e8;
						}
					}
					else
					{
						obj = null;
					}
					JToken? jToken10 = item6["typeName"];
					if (jToken10 != null)
					{
						obj = jToken10.Value<string>();
						if (obj != null)
						{
							goto IL_05e8;
						}
					}
					else
					{
						obj = null;
					}
					JToken? jToken11 = jobject_0["type_name"];
					obj = ((jToken11 != null) ? jToken11.Value<string>() : null);
					goto IL_05e8;
					IL_05e8:
					string string_ = (string)obj;
					floorType = uHlLdLKkOeH(document_0, nullable_, string_);
					goto IL_02dd;
					IL_02dd:
					if (floorType == null || !eeYLdC9jaYk(item6, double_3, level.Elevation, out var list_) || list_.Count == 0)
					{
						continue;
					}
					Floor floor = Floor.Create(document_0, list_, floorType.Id, level.Id);
					if (floor == null)
					{
						continue;
					}
					try
					{
						JToken jToken12 = item6["height_offset_mm"] ?? item6["heightOffset"] ?? item6["z_offset_mm"] ?? item6["z_offset"] ?? item6["offset"] ?? item6["fl"] ?? jobject_0["height_offset_mm"] ?? jobject_0["heightOffset"] ?? jobject_0["z_offset"];
						double num3 = 0.0;
						if (jToken12 != null && jToken12.Type != JTokenType.Null)
						{
							num3 = jToken12.Value<double>();
							if (Math.Abs(num3) > 0.0005 && Math.Abs(num3) <= 2.0 && item6["height_offset_mm"] == null && item6["z_offset_mm"] == null)
							{
								num3 *= 1000.0;
							}
						}
						((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.Set(num3 / 304.8);
						JToken? jToken13 = item6["isStructural"];
						bool num4;
						if (jToken13 == null)
						{
							JToken? jToken14 = jobject_0["isStructural"];
							num4 = jToken14 == null || jToken14.Value<bool>();
						}
						else
						{
							num4 = jToken13.Value<bool>();
						}
						bool value2 = num4;
						((Element)floor).get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL)?.Set(value2 ? 1 : 0);
					}
					catch
					{
					}
					kHMLdnc7sEQ(floor, item6, jobject_0);
					list4.Add(floor.Id.bqynAg4Pog4());
				}
				if (list4.Count != 0)
				{
					mcpToolResult_0.Data["id"] = list4[0];
					mcpToolResult_0.Data["ids"] = new JArray(list4);
					mcpToolResult_0.Data["count"] = list4.Count;
					mcpToolResult_0.Data["level"] = text2;
					mcpToolResult_0.Data["message"] = $"Da dung thanh cong {list4.Count} o san ket cau tai Level '{text2}'.";
					mcpToolResult_0.Success = true;
					return true;
				}
				mcpToolResult_0.Error = "Khong tao duoc San ket cau nao (kiem tra toa do points[{x,y}] hoac min_x,min_y,max_x,max_y).";
				return true;
			}
			mcpToolResult_0.Error = "Khong tim thay Level nao trong du an.";
			return true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao San: " + ex.Message;
			return true;
		}
	}

	private static WallType f7TLdeT85tb(Document document_0, double? nullable_0, string string_0)
	{
		List<WallType> list = (from WallType wt in new FilteredElementCollector(document_0).OfClass(typeof(WallType))
			where wt.Kind == WallKind.Basic
			select wt).ToList();
		if (list.Count == 0)
		{
			list = new FilteredElementCollector(document_0).OfClass(typeof(WallType)).Cast<WallType>().ToList();
		}
		if (list.Count != 0)
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				WallType wallType = list.FirstOrDefault((WallType wt) => wt.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase) || wt.Name.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0);
				if (wallType != null)
				{
					return wallType;
				}
			}
			if (nullable_0.HasValue && nullable_0.Value > 0.0)
			{
				double num = ((nullable_0.Value > 5.0) ? nullable_0.Value : (nullable_0.Value * 1000.0));
				string text = Math.Round(num).ToString();
				foreach (WallType item in list)
				{
					try
					{
						if (!(Math.Abs(item.Width * 304.8 - num) >= 2.0))
						{
							return item;
						}
					}
					catch
					{
					}
					if (item.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return item;
					}
				}
				WallType wallType2 = list.First();
				try
				{
					if (wallType2.Duplicate("Vach BTCT - " + text + "mm") is WallType wallType3)
					{
						CompoundStructure compoundStructure = wallType3.GetCompoundStructure();
						if (compoundStructure != null && compoundStructure.LayerCount > 0)
						{
							int num2 = compoundStructure.GetFirstCoreLayerIndex();
							if (num2 < 0 || num2 >= compoundStructure.LayerCount)
							{
								num2 = 0;
							}
							compoundStructure.SetLayerWidth(num2, num / 304.8);
							wallType3.SetCompoundStructure(compoundStructure);
						}
						return wallType3;
					}
				}
				catch
				{
				}
			}
			return list.FirstOrDefault();
		}
		return null;
	}

	private static bool PL3Ldl4nqGU(JObject jobject_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (jobject_0 != null)
			{
				List<JObject> list = new List<JObject>();
				if (!(jobject_0["walls"] is JArray { Count: >0 } jArray))
				{
					if (jobject_0["start_x"] == null && jobject_0["x1"] == null && jobject_0["p1"] == null)
					{
						return false;
					}
					list.Add(jobject_0);
				}
				else
				{
					foreach (JObject item in jArray.OfType<JObject>())
					{
						list.Add(item);
					}
				}
				List<Level> list2 = rqHLYprYits(document_0);
				if (list2.Count == 0)
				{
					mcpToolResult_0.Error = "Khong tim thay Level nao trong du an.";
					return true;
				}
				List<double> list3 = new List<double>();
				foreach (JObject item2 in list)
				{
					string[] array = new string[8] { "start_x", "start_y", "end_x", "end_y", "x1", "y1", "x2", "y2" };
					foreach (string text in array)
					{
						if (item2[text] != null)
						{
							list3.Add(item2.Value<double>(text));
						}
					}
				}
				double num = pbbLYzJ9FNN(list3, jobject_0);
				List<long> list4 = new List<long>();
				foreach (JObject item3 in list)
				{
					Level level = X7PLYtdVvER(document_0, list2, item3, jobject_0, "base_level_name", "level_name", "levelName", "baseLevelId", "levelId");
					if (level == null)
					{
						continue;
					}
					JToken? jToken = item3["thickness_mm"];
					double value;
					if (jToken != null)
					{
						value = jToken.Value<double>();
					}
					else
					{
						JToken? jToken2 = item3["thickness"];
						if (jToken2 != null)
						{
							value = jToken2.Value<double>();
						}
						else
						{
							JToken? jToken3 = item3["width"];
							if (jToken3 != null)
							{
								value = jToken3.Value<double>();
							}
							else
							{
								JToken? jToken4 = jobject_0["thickness_mm"];
								value = ((jToken4 == null) ? 200.0 : jToken4.Value<double>());
							}
						}
					}
					double? num2 = value;
					double? nullable_ = num2;
					JToken? jToken5 = item3["type_name"];
					WallType wallType = f7TLdeT85tb(document_0, nullable_, (jToken5 == null) ? null : jToken5.Value<string>());
					if (wallType == null)
					{
						continue;
					}
					JToken? jToken6 = item3["start_x"];
					double num3;
					if (jToken6 != null)
					{
						num3 = jToken6.Value<double>();
					}
					else
					{
						JToken? jToken7 = item3["x1"];
						num3 = ((jToken7 != null) ? jToken7.Value<double>() : 0.0);
					}
					double x = num3 * num / 304.8;
					JToken? jToken8 = item3["start_y"];
					double num4;
					if (jToken8 == null)
					{
						JToken? jToken9 = item3["y1"];
						num4 = ((jToken9 == null) ? 0.0 : jToken9.Value<double>());
					}
					else
					{
						num4 = jToken8.Value<double>();
					}
					double y = num4 * num / 304.8;
					JToken? jToken10 = item3["end_x"];
					double num5;
					if (jToken10 == null)
					{
						JToken? jToken11 = item3["x2"];
						num5 = ((jToken11 == null) ? 0.0 : jToken11.Value<double>());
					}
					else
					{
						num5 = jToken10.Value<double>();
					}
					double x2 = num5 * num / 304.8;
					JToken? jToken12 = item3["end_y"];
					double num6;
					if (jToken12 == null)
					{
						JToken? jToken13 = item3["y2"];
						num6 = ((jToken13 != null) ? jToken13.Value<double>() : 0.0);
					}
					else
					{
						num6 = jToken12.Value<double>();
					}
					double y2 = num6 * num / 304.8;
					XYZ xYZ = new XYZ(x, y, level.Elevation);
					XYZ xYZ2 = new XYZ(x2, y2, level.Elevation);
					if (xYZ.DistanceTo(xYZ2) <= 0.01)
					{
						continue;
					}
					JToken? jToken14 = item3["height_mm"];
					double num7;
					if (jToken14 == null)
					{
						JToken? jToken15 = item3["height"];
						if (jToken15 == null)
						{
							JToken? jToken16 = jobject_0["height_mm"];
							num7 = ((jToken16 == null) ? 3000.0 : jToken16.Value<double>());
						}
						else
						{
							num7 = jToken15.Value<double>();
						}
					}
					else
					{
						num7 = jToken14.Value<double>();
					}
					double num8 = num7;
					if (!(num8 <= 0.0) && num8 <= 20.0)
					{
						num8 *= 1000.0;
					}
					JToken? jToken17 = item3["isStructural"];
					bool num9;
					if (jToken17 != null)
					{
						num9 = jToken17.Value<bool>();
					}
					else
					{
						JToken? jToken18 = jobject_0["isStructural"];
						num9 = jToken18 == null || jToken18.Value<bool>();
					}
					bool structural = num9;
					Wall wall = Wall.Create(document_0, Line.CreateBound(xYZ, xYZ2), wallType.Id, level.Id, num8 / 304.8, 0.0, flip: false, structural);
					if (wall != null)
					{
						kHMLdnc7sEQ(wall, item3, jobject_0);
						list4.Add(wall.Id.bqynAg4Pog4());
					}
				}
				if (list4.Count == 0)
				{
					mcpToolResult_0.Error = "Khong tao duoc Tuong/Vach nao.";
					return true;
				}
				mcpToolResult_0.Data["id"] = list4[0];
				mcpToolResult_0.Data["ids"] = new JArray(list4);
				mcpToolResult_0.Data["count"] = list4.Count;
				mcpToolResult_0.Data["message"] = $"Da dung thanh cong {list4.Count} vach/tuong ket cau.";
				mcpToolResult_0.Success = true;
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Tuong/Vach: " + ex.Message;
			return true;
		}
	}

	private static bool K0eLdM7tLqk(JObject jobject_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (jobject_0 != null)
			{
				List<JObject> list = new List<JObject>();
				if (!(jobject_0["foundations"] is JArray { Count: >0 } jArray))
				{
					if (jobject_0["typeId"] != null || jobject_0["x"] == null || jobject_0["y"] == null)
					{
						return false;
					}
					list.Add(jobject_0);
				}
				else
				{
					foreach (JObject item in jArray.OfType<JObject>())
					{
						list.Add(item);
					}
				}
				List<Level> list2 = rqHLYprYits(document_0);
				if (list2.Count != 0)
				{
					List<double> list3 = new List<double>();
					foreach (JObject item2 in list)
					{
						if (item2["x"] != null && item2["y"] != null)
						{
							list3.Add(item2.Value<double>("x"));
							list3.Add(item2.Value<double>("y"));
						}
					}
					double num = pbbLYzJ9FNN(list3, jobject_0);
					List<FamilySymbol> list4 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsElementType().OfType<FamilySymbol>()
						.ToList();
					List<long> list5 = new List<long>();
					foreach (JObject item3 in list)
					{
						if (item3["x"] == null || item3["y"] == null)
						{
							continue;
						}
						double num2 = item3.Value<double>("x") * num;
						double num3 = item3.Value<double>("y") * num;
						Level level = X7PLYtdVvER(document_0, list2, item3, jobject_0, "level_name", "levelName", "levelId", "level");
						if (level == null)
						{
							continue;
						}
						uWCLdVhU42k(item3, jobject_0, 1200.0, 1200.0, out var double_, out var double_2, out var RsuPQBHBEU9);
						JToken? jToken = item3["thickness_mm"];
						double num4;
						if (jToken == null)
						{
							JToken? jToken2 = item3["thickness"];
							if (jToken2 != null)
							{
								num4 = jToken2.Value<double>();
							}
							else
							{
								JToken? jToken3 = jobject_0["thickness_mm"];
								num4 = ((jToken3 != null) ? jToken3.Value<double>() : 500.0);
							}
						}
						else
						{
							num4 = jToken.Value<double>();
						}
						double num5 = num4;
						if (num5 > 0.0 && num5 <= 5.0)
						{
							num5 *= 1000.0;
						}
						if (list4.Count > 0)
						{
							FamilySymbol familySymbol = list4.FirstOrDefault((FamilySymbol s) => !string.IsNullOrEmpty(RsuPQBHBEU9) && s.Name.IndexOf(RsuPQBHBEU9, StringComparison.OrdinalIgnoreCase) >= 0) ?? list4.First();
							string b7DPQh2biYm = $"{Math.Round(double_)}x{Math.Round(double_2)}x{Math.Round(num5)}";
							FamilySymbol familySymbol2 = list4.FirstOrDefault((FamilySymbol s) => s.Name.Equals(b7DPQh2biYm, StringComparison.OrdinalIgnoreCase));
							if (familySymbol2 == null)
							{
								try
								{
									if (familySymbol.Duplicate(b7DPQh2biYm) is FamilySymbol familySymbol3)
									{
										fy1Ld5FXQwI(familySymbol3, double_, double_2);
										familySymbol = familySymbol3;
										list4.Add(familySymbol3);
									}
								}
								catch
								{
								}
							}
							else
							{
								familySymbol = familySymbol2;
							}
							if (!familySymbol.IsActive)
							{
								familySymbol.Activate();
								document_0.Regenerate();
							}
							XYZ location = new XYZ(num2 / 304.8, num3 / 304.8, level.Elevation);
							FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(location, familySymbol, level, StructuralType.Footing);
							if (familyInstance != null)
							{
								kHMLdnc7sEQ(familyInstance, item3, jobject_0);
								list5.Add(familyInstance.Id.bqynAg4Pog4());
								continue;
							}
						}
						FloorType floorType = uHlLdLKkOeH(document_0, num5, $"Dai mong - {Math.Round(num5)}mm");
						if (floorType != null)
						{
							double num6 = double_ * 0.5 / 304.8;
							double num7 = double_2 * 0.5 / 304.8;
							double num8 = num2 / 304.8;
							double num9 = num3 / 304.8;
							double elevation = level.Elevation;
							CurveLoop curveLoop = new CurveLoop();
							XYZ xYZ = new XYZ(num8 - num6, num9 - num7, elevation);
							XYZ xYZ2 = new XYZ(num8 + num6, num9 - num7, elevation);
							XYZ xYZ3 = new XYZ(num8 + num6, num9 + num7, elevation);
							XYZ xYZ4 = new XYZ(num8 - num6, num9 + num7, elevation);
							curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
							curveLoop.Append(Line.CreateBound(xYZ2, xYZ3));
							curveLoop.Append(Line.CreateBound(xYZ3, xYZ4));
							curveLoop.Append(Line.CreateBound(xYZ4, xYZ));
							Floor floor = Floor.Create(document_0, new List<CurveLoop> { curveLoop }, floorType.Id, level.Id);
							if (floor != null)
							{
								kHMLdnc7sEQ(floor, item3, jobject_0);
								list5.Add(floor.Id.bqynAg4Pog4());
							}
						}
					}
					if (list5.Count != 0)
					{
						mcpToolResult_0.Data["id"] = list5[0];
						mcpToolResult_0.Data["ids"] = new JArray(list5);
						mcpToolResult_0.Data["count"] = list5.Count;
						mcpToolResult_0.Data["message"] = $"Da dung thanh cong {list5.Count} dai mong ket cau.";
						mcpToolResult_0.Success = true;
						return true;
					}
					mcpToolResult_0.Error = "Khong tao duoc Mong don/Dai mong nao.";
					return true;
				}
				mcpToolResult_0.Error = "Khong tim thay Level nao trong du an.";
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Mong don: " + ex.Message;
			return true;
		}
	}

	private static bool bakLd9J2s54(object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (object_1 != null)
			{
				List<Level> list = rqHLYprYits(document_0);
				if (list.Count != 0)
				{
					List<double> list2 = new List<double>();
					if (((JObject)object_1)["points"] is JArray jArray)
					{
						foreach (JToken item in jArray)
						{
							if (sFwLdseKteG(item, out var double_, out var double_2))
							{
								list2.Add(double_);
								list2.Add(double_2);
							}
						}
					}
					string[] array = new string[8] { "min_x", "min_y", "max_x", "max_y", "x1", "y1", "x2", "y2" };
					foreach (string text in array)
					{
						if (((JObject)object_1)[text] != null)
						{
							list2.Add(((JToken)object_1).Value<double>((object)text));
						}
					}
					if (list2.Count != 0)
					{
						double double_3 = pbbLYzJ9FNN(list2, (JObject)object_1);
						Level c81PQQsIUhn = X7PLYtdVvER(document_0, list, (JObject)object_1, null, "base_level_name", "base_level", "level_name") ?? list.First();
						Level level = X7PLYtdVvER(document_0, list, (JObject)object_1, null, "top_level_name", "top_level");
						if (level == null || level.Id == c81PQQsIUhn.Id)
						{
							level = list.FirstOrDefault((Level l) => l.Elevation > c81PQQsIUhn.Elevation + 0.5) ?? list.Last();
						}
						if (!eeYLdC9jaYk(object_1, double_3, c81PQQsIUhn.Elevation, out var list_) || list_.Count == 0)
						{
							return false;
						}
						CurveArray curveArray = new CurveArray();
						foreach (Curve item2 in list_[0])
						{
							curveArray.Append(item2);
						}
						Opening opening = document_0.Create.NewOpening(c81PQQsIUhn, level, curveArray);
						if (opening == null)
						{
							return false;
						}
						JToken? jToken = ((JObject)object_1)["base_offset"];
						double num;
						if (jToken == null)
						{
							JToken? jToken2 = ((JObject)object_1)["base_offset_mm"];
							num = ((jToken2 == null) ? 0.0 : jToken2.Value<double>());
						}
						else
						{
							num = jToken.Value<double>();
						}
						double value = num / 304.8;
						JToken? jToken3 = ((JObject)object_1)["top_offset"];
						double num2;
						if (jToken3 == null)
						{
							JToken? jToken4 = ((JObject)object_1)["top_offset_mm"];
							num2 = ((jToken4 != null) ? jToken4.Value<double>() : 0.0);
						}
						else
						{
							num2 = jToken3.Value<double>();
						}
						double value2 = num2 / 304.8;
						try
						{
							if (!(Math.Abs(value) <= 0.0001))
							{
								((Element)opening).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.Set(value);
							}
							if (Math.Abs(value2) > 0.0001)
							{
								((Element)opening).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET)?.Set(value2);
							}
						}
						catch
						{
						}
						mcpToolResult_0.Data["id"] = opening.Id.bqynAg4Pog4();
						mcpToolResult_0.Data["message"] = $"Da tao Lo mo Thong tang (Shaft Opening) tu '{c81PQQsIUhn.Name}' den '{level.Name}'.";
						mcpToolResult_0.Success = true;
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Shaft Opening: " + ex.Message;
			return true;
		}
	}

	private static string sqLLdxeuXPB()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "AiExports");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	[McpToolAttribute("revit_capture_view_to_chat", "Chup hinh anh View Revit hien tai (Mat bang, Mat cat, 3D) va gui truc tiep hinh anh vao khung Chat cho nguoi dung xem", "{\"type\":\"object\",\"properties\":{\"view_name\":{\"type\":\"string\",\"description\":\"Ten View can chup (bo trong de chup Active View hien tai)\"},\"pixel_size\":{\"type\":\"integer\",\"description\":\"Do phan giai chieu ngang anh PNG (mac dinh 1600)\"}}}", RequiresTransaction = false)]
	public static void MtPLdmTY6LW(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (document_0 != null)
			{
				View view = document_0.ActiveView;
				JToken? jToken = jobject_0["view_name"];
				string vEKPQr1tefy = ((jToken == null) ? null : jToken.Value<string>()?.Trim());
				if (!string.IsNullOrEmpty(vEKPQr1tefy))
				{
					View view2 = new FilteredElementCollector(document_0).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View v) =>
					{
						if (v.IsTemplate)
						{
							return false;
						}
						return v.Name.Equals(vEKPQr1tefy, StringComparison.OrdinalIgnoreCase) || v.Name.IndexOf(vEKPQr1tefy, StringComparison.OrdinalIgnoreCase) >= 0;
					});
					if (view2 != null)
					{
						view = view2;
					}
				}
				if (view == null || view.ViewType == ViewType.Schedule)
				{
					mcpToolResult_0.Error = "Khong the chup anh tu View Schedule. Vui long chon View Mat bang, Mat cat hoac 3D.";
					return;
				}
				JToken? jToken2 = jobject_0["pixel_size"];
				int num = ((jToken2 != null) ? jToken2.Value<int>() : 1600);
				if (num < 600)
				{
					num = 600;
				}
				if (num > 3840)
				{
					num = 3840;
				}
				string text = sqLLdxeuXPB();
				string text2 = "RevitView_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
				string filePath = Path.Combine(text, text2);
				ImageExportOptions imageExportOptions = new ImageExportOptions
				{
					ZoomType = ZoomFitType.FitToPage,
					PixelSize = num,
					ImageResolution = ImageResolution.DPI_150,
					HLRandWFViewsFileType = ImageFileType.PNG,
					ShadowViewsFileType = ImageFileType.PNG,
					FilePath = filePath
				};
				if (!(view.Id == document_0.ActiveView?.Id))
				{
					imageExportOptions.ExportRange = ExportRange.SetOfViews;
					imageExportOptions.SetViewsAndSheets(new List<ElementId> { view.Id });
				}
				else
				{
					imageExportOptions.ExportRange = ExportRange.CurrentView;
				}
				document_0.ExportImage(imageExportOptions);
				string[] files = Directory.GetFiles(text, text2 + "*.png");
				if (files.Length == 0)
				{
					files = Directory.GetFiles(text, text2 + "*");
				}
				if (files.Length == 0)
				{
					mcpToolResult_0.Error = "Khong the xuat file anh tu View hien tai.";
					return;
				}
				string text3 = files[0];
				mcpToolResult_0.Data["file_path"] = text3;
				mcpToolResult_0.Data["view_name"] = view.Name;
				mcpToolResult_0.Data["message"] = $"Đã chụp hình ảnh View '{view.Name}' ({num}px).\n[OUTPUT_IMAGE]: {text3}\n[OUTPUT_FILE]: {text3}";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong co mo hinh Revit nao dang mo.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi chup anh View: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_export_data_to_excel", "Xuat bang thong ke khoi luong be tong, danh sach cau kien (Cot, Dam, San, Tuong, Mong) hoac bang du lieu bat ky ra file Excel (.xlsx) va gui file vao khung Chat", "{\"type\":\"object\",\"properties\":{\"file_name\":{\"type\":\"string\",\"description\":\"Ten file Excel (vd: 'ThongKe_KetCau.xlsx')\"},\"sheet_name\":{\"type\":\"string\",\"description\":\"Ten Sheet (vd: 'ThongKe')\"},\"report_type\":{\"type\":\"string\",\"description\":\"Loai bao cao tu dong tu mo hinh Revit: 'model_summary', 'columns', 'beams', 'floors', 'custom'\"},\"headers\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach tieu de cot neu xuat bang tuy chinh\"},\"rows\":{\"type\":\"array\",\"items\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"description\":\"Danh sach cac dong du lieu [[c1, c2, ...], ...] neu xuat bang tuy chinh\"}}}", RequiresTransaction = false)]
	public static void BwcLdjZKkZi(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		JArray jArray2 = default(JArray);
		jArray2 = default(JArray);
		jArray2 = default(JArray);
		try
		{
			string path = sqLLdxeuXPB();
			JToken? jToken = jobject_0["file_name"];
			object obj;
			if (jToken == null)
			{
				obj = null;
			}
			else
			{
				string? text = jToken.Value<string>();
				if (text != null)
				{
					obj = text.Trim();
					if (obj != null)
					{
						goto IL_0021;
					}
				}
				else
				{
					obj = null;
				}
			}
			obj = string.Empty;
			goto IL_0021;
			IL_0021:
			string text2 = (string)obj;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "ThongKe_Revit_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";
			}
			if (!text2.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
			{
				text2 = Path.GetFileNameWithoutExtension(text2) + ".xlsx";
			}
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				text2 = text2.Replace(oldChar, '_');
			}
			string text3 = Path.Combine(path, text2);
			List<SimpleXlsxWriter.Sheet> list = new List<SimpleXlsxWriter.Sheet>();
			JArray jArray = jobject_0["headers"] as JArray;
			jArray2 = jobject_0["rows"] as JArray;
			if (jArray == null || jArray.Count <= 0 || jArray2 == null || jArray2.Count <= 0)
			{
				goto IL_0370;
			}
			SimpleXlsxWriter.Sheet sheet = new SimpleXlsxWriter.Sheet();
			JToken? jToken2 = jobject_0["sheet_name"];
			object obj2;
			if (jToken2 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jToken2.Value<string>();
				if (obj2 != null)
				{
					goto IL_03cf;
				}
			}
			obj2 = "DuLieu";
			goto IL_03cf;
			IL_0370:
			if (list.Count == 0 && document_0 != null)
			{
				SimpleXlsxWriter.Sheet sheet2 = new SimpleXlsxWriter.Sheet
				{
					Name = "TongHopKhoiLuong"
				};
				sheet2.Headers.AddRange(new string[4] { "STT", "Hang muc ket cau", "So luong cau kien", "The tich be tong (m3)" });
				SimpleXlsxWriter.Sheet sheet3 = new SimpleXlsxWriter.Sheet
				{
					Name = "ChiTietCauKien"
				};
				sheet3.Headers.AddRange(new string[7] { "Element ID", "Hang muc", "Ten / Tiet dien", "Mark", "Tang (Level)", "Chieu dai (mm)", "The tich (m3)" });
				Tuple<BuiltInCategory, string>[] array = new Tuple<BuiltInCategory, string>[5]
				{
					Tuple.Create(BuiltInCategory.OST_StructuralColumns, "Cot ket cau"),
					Tuple.Create(BuiltInCategory.OST_StructuralFraming, "Dam / Da kieng"),
					Tuple.Create(BuiltInCategory.OST_Floors, "Ban san"),
					Tuple.Create(BuiltInCategory.OST_StructuralFoundation, "Dai mong"),
					Tuple.Create(BuiltInCategory.OST_Walls, "Tuong / Vach")
				};
				int num = 1;
				double num2 = 0.0;
				int num3 = 0;
				Tuple<BuiltInCategory, string>[] array2 = array;
				foreach (Tuple<BuiltInCategory, string> tuple in array2)
				{
					IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(tuple.Item1).WhereElementIsNotElementType().ToElements();
					double num4 = 0.0;
					using (IEnumerator<Element> enumerator = list2.GetEnumerator())
					{
						Element current;
						string text4;
						string text5;
						double num6;
						double num5;
						for (; enumerator.MoveNext(); sheet3.Rows.Add(new object[7]
						{
							current.Id.bqynAg4Pog4(),
							tuple.Item2,
							current.Name,
							text4,
							text5,
							num6,
							num5
						}))
						{
							current = enumerator.Current;
							num5 = Math.Round((current.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED)?.AsDouble() ?? 0.0) * 0.028316846592, 3);
							num4 += num5;
							num6 = Math.Round((current.get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM)?.AsDouble() ?? current.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH)?.AsDouble() ?? 0.0) * 304.8, 0);
							Parameter parameter = current.get_Parameter(BuiltInParameter.DOOR_NUMBER);
							object obj3;
							if (parameter == null)
							{
								obj3 = null;
							}
							else
							{
								obj3 = parameter.AsString();
								if (obj3 != null)
								{
									goto IL_019d;
								}
							}
							obj3 = string.Empty;
							goto IL_019d;
							IL_019d:
							text4 = (string)obj3;
							text5 = string.Empty;
							ElementId elementId = current.LevelId;
							if (!(elementId == ElementId.InvalidElementId))
							{
								goto IL_01bd;
							}
							Parameter parameter2 = current.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
							object obj4;
							if (parameter2 == null)
							{
								obj4 = null;
							}
							else
							{
								obj4 = parameter2.AsElementId();
								if (obj4 != null)
								{
									goto IL_025a;
								}
							}
							Parameter parameter3 = current.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM);
							if (parameter3 == null)
							{
								obj4 = null;
							}
							else
							{
								obj4 = parameter3.AsElementId();
								if (obj4 != null)
								{
									goto IL_025a;
								}
							}
							obj4 = ElementId.InvalidElementId;
							goto IL_025a;
							IL_01bd:
							if (!(elementId != null) || !(elementId != ElementId.InvalidElementId))
							{
								continue;
							}
							Element element = document_0.GetElement(elementId);
							object obj5;
							if (element == null)
							{
								obj5 = null;
							}
							else
							{
								obj5 = element.Name;
								if (obj5 != null)
								{
									goto IL_0285;
								}
							}
							obj5 = string.Empty;
							goto IL_0285;
							IL_025a:
							elementId = (ElementId)obj4;
							goto IL_01bd;
							IL_0285:
							text5 = (string)obj5;
						}
					}
					sheet2.Rows.Add(new object[4]
					{
						num++,
						tuple.Item2,
						list2.Count,
						Math.Round(num4, 3)
					});
					num3 += list2.Count;
					num2 += num4;
				}
				sheet2.Rows.Add(new object[4]
				{
					"",
					"TONG CONG",
					num3,
					Math.Round(num2, 3)
				});
				list.Add(sheet2);
				if (sheet3.Rows.Count > 0)
				{
					list.Add(sheet3);
				}
			}
			if (list.Count == 0)
			{
				mcpToolResult_0.Error = "Khong co du lieu de xuat Excel.";
				return;
			}
			SimpleXlsxWriter.Jg6N7YCPCjG(text3, list);
			int value = list.Sum((SimpleXlsxWriter.Sheet s) => s.Rows.Count);
			mcpToolResult_0.Data["file_path"] = text3;
			mcpToolResult_0.Data["message"] = $"Đã xuất bảng tính Excel '{text2}' ({list.Count} sheet, {value} dòng dữ liệu).\n[OUTPUT_FILE]: {text3}";
			mcpToolResult_0.Success = true;
			return;
			IL_03cf:
			sheet.Name = (string)obj2;
			SimpleXlsxWriter.Sheet sheet4 = sheet;
			using (IEnumerator<JToken> enumerator2 = jArray.GetEnumerator())
			{
				List<string> headers;
				object obj6;
				for (; enumerator2.MoveNext(); headers.Add((string)obj6))
				{
					JToken current2 = enumerator2.Current;
					headers = sheet4.Headers;
					if (current2 != null)
					{
						obj6 = current2.ToString();
						if (obj6 != null)
						{
							continue;
						}
					}
					else
					{
						obj6 = null;
					}
					obj6 = string.Empty;
				}
			}
			foreach (JToken item in jArray2)
			{
				if (!(item is JArray jArray3))
				{
					continue;
				}
				object[] array3 = new object[sheet4.Headers.Count];
				for (int num7 = 0; num7 < sheet4.Headers.Count; num7++)
				{
					object obj7;
					if (num7 < jArray3.Count)
					{
						JToken jToken3 = jArray3[num7];
						if (jToken3 != null)
						{
							obj7 = jToken3.ToString();
							if (obj7 != null)
							{
								goto IL_04aa;
							}
						}
						else
						{
							obj7 = null;
						}
						obj7 = string.Empty;
					}
					else
					{
						obj7 = string.Empty;
					}
					goto IL_04aa;
					IL_04aa:
					string text6 = (string)obj7;
					if (double.TryParse(text6, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
					{
						array3[num7] = result;
					}
					else
					{
						array3[num7] = text6;
					}
				}
				sheet4.Rows.Add(array3);
			}
			list.Add(sheet4);
			goto IL_0370;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi xuat Excel: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_export_report_file", "Tao va xuat tep bao cao / thuyet minh / tai lieu (.html, .doc, .csv, .txt, .md, .json) va gui tep vao khung Chat cho nguoi dung mo hoac tai ve", "{\"type\":\"object\",\"properties\":{\"file_name\":{\"type\":\"string\",\"description\":\"Ten file (vd: 'ThuyetMinh_KetCau.html', 'BaoCao.doc', 'ThongKe.csv')\"},\"title\":{\"type\":\"string\",\"description\":\"Tieu de bao cao\"},\"content\":{\"type\":\"string\",\"description\":\"Noi dung bao cao (HTML, Markdown, CSV hoac Van ban)\"},\"format\":{\"type\":\"string\",\"description\":\"Dinh dang: 'html', 'doc', 'csv', 'txt', 'md'\"}}}", RequiresTransaction = false)]
	public static void YZlLdN42L29(JObject jobject_0, object object_1, object object_2, McpToolResult mcpToolResult_0)
	{
		try
		{
			string path = sqLLdxeuXPB();
			JToken? jToken = jobject_0["format"];
			object obj;
			if (jToken == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken.Value<string>();
				if (obj != null)
				{
					goto IL_0022;
				}
			}
			obj = "html";
			goto IL_0022;
			IL_0096:
			object obj2;
			string text = (string)obj2;
			string text2;
			string text3;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "BaoCao_KetCau_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + "." + text3;
			}
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				text2 = text2.Replace(oldChar, '_');
			}
			string text4 = Path.GetExtension(text2).ToLowerInvariant();
			if (string.IsNullOrEmpty(text4))
			{
				text2 = text2 + "." + text3;
				text4 = "." + text3;
			}
			string text5 = Path.Combine(path, text2);
			string str;
			switch (text4)
			{
			default:
				File.WriteAllText(text5, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				break;
			case ".csv":
				File.WriteAllText(text5, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
				break;
			case ".html":
			case ".htm":
			case ".doc":
			{
				string contents = text;
				if (text.IndexOf("<html", StringComparison.OrdinalIgnoreCase) < 0)
				{
					string text6 = text.Replace("\r\n", "\n").Replace("\n", "<br/>\n");
					contents = "<!DOCTYPE html>\n<html lang=\"vi\">\n<head>\n<meta charset=\"utf-8\"/>\n<title>" + SecurityElement.Escape(str) + "</title>\n<style>\nbody { font-family: 'Segoe UI', Arial, sans-serif; margin: 28px auto; max-width: 820px; color: #1E293B; line-height: 1.6; }\nh1 { color: #0F172A; border-bottom: 2px solid #2563EB; padding-bottom: 8px; font-size: 20px; }\ntable { border-collapse: collapse; width: 100%; margin: 12px 0; }\nth, td { border: 1px solid #CBD5E1; padding: 6px 10px; text-align: left; font-size: 13px; }\nth { background: #F1F5F9; font-weight: 600; }\n</style>\n</head>\n<body>\n<h1>" + SecurityElement.Escape(str) + "</h1>\n<div>" + text6 + "</div>\n</body>\n</html>";
				}
				File.WriteAllText(text5, contents, new UTF8Encoding(text4 == ".doc"));
				break;
			}
			}
			mcpToolResult_0.Data["file_path"] = text5;
			mcpToolResult_0.Data["message"] = "Đã xuất tệp báo cáo '" + text2 + "' thành công.\n[OUTPUT_FILE]: " + text5;
			mcpToolResult_0.Success = true;
			return;
			IL_007a:
			object obj3;
			str = (string)obj3;
			JToken? jToken2 = jobject_0["content"];
			if (jToken2 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jToken2.Value<string>();
				if (obj2 != null)
				{
					goto IL_0096;
				}
			}
			obj2 = string.Empty;
			goto IL_0096;
			IL_005d:
			object obj4;
			text2 = (string)obj4;
			JToken? jToken3 = jobject_0["title"];
			if (jToken3 == null)
			{
				obj3 = null;
			}
			else
			{
				string? text7 = jToken3.Value<string>();
				if (text7 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = text7.Trim();
					if (obj3 != null)
					{
						goto IL_007a;
					}
				}
			}
			obj3 = "BÁO CÁO KẾT CẤU HT-STRUCTURAL";
			goto IL_007a;
			IL_0022:
			text3 = ((string)obj).Trim().ToLowerInvariant().TrimStart('.');
			JToken? jToken4 = jobject_0["file_name"];
			if (jToken4 != null)
			{
				string? text8 = jToken4.Value<string>();
				if (text8 != null)
				{
					obj4 = text8.Trim();
					if (obj4 != null)
					{
						goto IL_005d;
					}
				}
				else
				{
					obj4 = null;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = string.Empty;
			goto IL_005d;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi xuat tep bao cao: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_level", "Tao Level moi", "{\"type\":\"object\",\"properties\":{\"elevation\":{\"type\":\"number\"},\"name\":{\"type\":\"string\"}},\"required\":[\"elevation\",\"name\"]}", RequiresTransaction = true)]
	public static void sI0LdcFKWll(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JToken? jToken = ((JObject)object_1)["elevation"];
			double num;
			if (jToken != null)
			{
				num = jToken.Value<double>();
			}
			else
			{
				JToken? jToken2 = ((JObject)object_1)["elevation_mm"];
				if (jToken2 == null)
				{
					num = ((((JObject)object_1)["elevation_m"] != null) ? (((JToken)object_1).Value<double>((object)"elevation_m") * 1000.0) : 0.0);
				}
				else
				{
					num = jToken2.Value<double>();
				}
			}
			double num2 = num;
			if (((JObject)object_1)["elevation"] != null && ((JObject)object_1)["elevation_mm"] == null && Math.Abs(num2) > 0.0001 && Math.Abs(num2) <= 100.0)
			{
				num2 *= 1000.0;
			}
			JToken? jToken3 = ((JObject)object_1)["name"];
			object obj;
			if (jToken3 != null)
			{
				obj = jToken3.Value<string>();
				if (obj != null)
				{
					goto IL_004d;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Level";
			goto IL_004d;
			IL_004d:
			string text = (string)obj;
			double YgyPQ04LHNA = num2 / 304.8;
			Level level = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level l) => Math.Abs(l.Elevation - YgyPQ04LHNA) < 0.00328);
			if (level == null)
			{
				Level level2 = Level.Create(document_0, YgyPQ04LHNA);
				try
				{
					level2.Name = text;
				}
				catch
				{
					level2.Name = text + " (2)";
				}
				mcpToolResult_0.Data["id"] = level2.Id.bqynAg4Pog4();
				mcpToolResult_0.Data["name"] = level2.Name;
				mcpToolResult_0.Data["message"] = "Tao Level moi thanh cong.";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Data["id"] = level.Id.bqynAg4Pog4();
				mcpToolResult_0.Data["name"] = level.Name;
				mcpToolResult_0.Data["message"] = "Dang su dung Level trung cao do.";
				mcpToolResult_0.Success = true;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Level: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_grid", "Tao Grid moi (nhan start_x/start_y/end_x/end_y mm hoac curve{type,p1,p2,mid})", "{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"start_x\":{\"type\":\"number\"},\"start_y\":{\"type\":\"number\"},\"end_x\":{\"type\":\"number\"},\"end_y\":{\"type\":\"number\"},\"curve\":{\"type\":\"object\"}},\"required\":[\"name\"]}", RequiresTransaction = true)]
	public static void f3sLdTnr51E(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		JArray jArray2 = default(JArray);
		JObject jObject = default(JObject);
		jArray2 = default(JArray);
		jObject = default(JObject);
		jArray2 = default(JArray);
		jObject = default(JObject);
		try
		{
			string KGfPQfBUVhc = ((JObject)object_1)?["name"]?.ToString();
			if (string.IsNullOrWhiteSpace(KGfPQfBUVhc))
			{
				KGfPQfBUVhc = "G";
			}
			jObject = ((JObject)object_1)?["curve"] as JObject;
			if (jObject == null && ((JObject)object_1)?["start_x"] != null && ((JObject)object_1)["start_y"] != null && ((JObject)object_1)["end_x"] != null && ((JObject)object_1)["end_y"] != null)
			{
				JObject jObject2 = new JObject();
				jObject2["type"] = "line";
				jObject2["p1"] = new JArray(((JToken)object_1).Value<double>((object)"start_x"), ((JToken)object_1).Value<double>((object)"start_y"), 0.0);
				jObject2["p2"] = new JArray(((JToken)object_1).Value<double>((object)"end_x"), ((JToken)object_1).Value<double>((object)"end_y"), 0.0);
				jObject = jObject2;
			}
			object obj;
			if (jObject != null)
			{
				JToken? jToken = jObject["type"];
				if (jToken != null)
				{
					obj = jToken.ToString();
					if (obj != null)
					{
						goto IL_0076;
					}
				}
				else
				{
					obj = null;
				}
				obj = "line";
				goto IL_0076;
			}
			mcpToolResult_0.Error = "Thieu toa do Grid: can start_x/start_y/end_x/end_y (mm) hoac curve{type,p1,p2}.";
			return;
			IL_0076:
			string text = (string)obj;
			Curve curve = null;
			if (!(text == "line"))
			{
				if (text == "arc")
				{
					JArray jArray = jObject["p1"] as JArray;
					jArray2 = jObject["p2"] as JArray;
					JArray jArray3 = jObject["mid"] as JArray;
					XYZ end = new XYZ(jArray[0].Value<double>() / 304.8, jArray[1].Value<double>() / 304.8, jArray[2].Value<double>() / 304.8);
					XYZ end2 = new XYZ(jArray2[0].Value<double>() / 304.8, jArray2[1].Value<double>() / 304.8, jArray2[2].Value<double>() / 304.8);
					XYZ pointOnArc = new XYZ(jArray3[0].Value<double>() / 304.8, jArray3[1].Value<double>() / 304.8, jArray3[2].Value<double>() / 304.8);
					curve = Arc.Create(end, end2, pointOnArc);
				}
			}
			else
			{
				JArray jArray4 = jObject["p1"] as JArray;
				JArray jArray5 = jObject["p2"] as JArray;
				XYZ endpoint = new XYZ(jArray4[0].Value<double>() / 304.8, jArray4[1].Value<double>() / 304.8, jArray4[2].Value<double>() / 304.8);
				XYZ endpoint2 = new XYZ(jArray5[0].Value<double>() / 304.8, jArray5[1].Value<double>() / 304.8, jArray5[2].Value<double>() / 304.8);
				curve = Line.CreateBound(endpoint, endpoint2);
			}
			if (!(curve == null))
			{
				Grid grid = new FilteredElementCollector(document_0).OfClass(typeof(Grid)).Cast<Grid>().FirstOrDefault((Grid g) => g.Name.Equals(KGfPQfBUVhc, StringComparison.OrdinalIgnoreCase));
				if (grid != null)
				{
					try
					{
						if (grid.Pinned)
						{
							grid.Pinned = false;
						}
						document_0.Delete(grid.Id);
					}
					catch
					{
					}
				}
				Grid grid2 = null;
				if (curve is Line line)
				{
					grid2 = Grid.Create(document_0, line);
				}
				else if (curve is Arc arc)
				{
					grid2 = Grid.Create(document_0, arc);
				}
				if (grid2 == null)
				{
					mcpToolResult_0.Error = "Khong the tao Grid tu kieu duong cong nay.";
					return;
				}
				try
				{
					grid2.Name = KGfPQfBUVhc;
				}
				catch
				{
					grid2.Name = KGfPQfBUVhc + " (2)";
				}
				mcpToolResult_0.Data["id"] = grid2.Id.bqynAg4Pog4();
				mcpToolResult_0.Data["name"] = grid2.Name;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Loai duong Grid khong duoc ho tro.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Grid: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_duplicate_type", "Duplicate Type (FamilySymbol) hien co de tao Type moi", "{\"type\":\"object\",\"properties\":{\"sourceTypeName\":{\"type\":\"string\"},\"categoryName\":{\"type\":\"string\"},\"newTypeName\":{\"type\":\"string\"}},\"required\":[\"sourceTypeName\",\"categoryName\",\"newTypeName\"]}", RequiresTransaction = true)]
	public static void PrCLd3we9fC(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string d7yPQ81CknG = jobject_0["sourceTypeName"].Value<string>();
			string text = jobject_0["categoryName"].Value<string>();
			string m96PQ5IZGdy = jobject_0["newTypeName"].Value<string>();
			if (Enum.TryParse<BuiltInCategory>(text, ignoreCase: true, out var HZfPQutmSC3))
			{
				ElementType elementType = null;
				if (HZfPQutmSC3 == BuiltInCategory.OST_Floors || HZfPQutmSC3 == BuiltInCategory.OST_Walls || HZfPQutmSC3 == BuiltInCategory.OST_StructuralFoundation)
				{
					elementType = new FilteredElementCollector(document_0).OfCategory(HZfPQutmSC3).WhereElementIsElementType().Cast<ElementType>()
						.FirstOrDefault((ElementType x) => x.Name.Equals(d7yPQ81CknG, StringComparison.OrdinalIgnoreCase));
				}
				if (elementType == null)
				{
					elementType = new FilteredElementCollector(document_0).OfCategory(HZfPQutmSC3).OfClass(typeof(FamilySymbol)).Cast<ElementType>()
						.FirstOrDefault((ElementType x) => x.Name.Equals(d7yPQ81CknG, StringComparison.OrdinalIgnoreCase) || x.FamilyName.Equals(d7yPQ81CknG, StringComparison.OrdinalIgnoreCase));
					if (elementType == null && (HZfPQutmSC3 == BuiltInCategory.OST_StructuralFoundation || HZfPQutmSC3 == BuiltInCategory.OST_Floors))
					{
						elementType = new FilteredElementCollector(document_0).OfCategory(HZfPQutmSC3).OfClass(typeof(FloorType)).Cast<ElementType>()
							.FirstOrDefault((ElementType x) => x.Name.Equals(d7yPQ81CknG, StringComparison.OrdinalIgnoreCase) || x.FamilyName.Equals(d7yPQ81CknG, StringComparison.OrdinalIgnoreCase));
					}
				}
				if (elementType == null)
				{
					mcpToolResult_0.Error = "Khong tim thay Seed Type nguon '" + d7yPQ81CknG + "' cho Category " + text;
					return;
				}
				ElementType elementType2 = new FilteredElementCollector(document_0).WhereElementIsElementType().Cast<ElementType>().FirstOrDefault((ElementType x) => x.Name.Equals(m96PQ5IZGdy, StringComparison.OrdinalIgnoreCase) && x.Category != null && x.Category.Id.bqynAg4Pog4() == (int)HZfPQutmSC3);
				if (elementType2 != null && elementType.GetType() != elementType2.GetType())
				{
					try
					{
						document_0.Delete(elementType2.Id);
						elementType2 = null;
					}
					catch (Exception ex)
					{
						try
						{
							elementType2.Name = m96PQ5IZGdy + "_old_" + elementType2.Id.bqynAg4Pog4();
							elementType2 = null;
						}
						catch (Exception ex2)
						{
							mcpToolResult_0.Error = $"Conflict type class. Khong the xoa ({ex.Message}) va khong the doi ten type cu ({ex2.Message}). Type hiene tai: {elementType2.GetType().Name}, Type can dung: {elementType.GetType().Name}";
							return;
						}
					}
				}
				if (elementType2 == null)
				{
					ElementType elementType3 = elementType.Duplicate(m96PQ5IZGdy);
					mcpToolResult_0.Data["id"] = elementType3.Id.bqynAg4Pog4();
					mcpToolResult_0.Data["message"] = "Duplicate type thanh cong.";
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Data["id"] = elementType2.Id.bqynAg4Pog4();
					mcpToolResult_0.Data["message"] = "Type da ton tai.";
					mcpToolResult_0.Success = true;
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay category: " + text;
			}
		}
		catch (Exception ex3)
		{
			mcpToolResult_0.Error = "Loi khi duplicate type: " + ex3.Message;
		}
	}

	[McpToolAttribute("revit_create_column", "Tao Cot ket cau moi", "{\"type\":\"object\",\"properties\":{\"typeId\":{\"type\":\"integer\"},\"levelId\":{\"type\":\"integer\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"rotation_deg\":{\"type\":\"number\"},\"baseOffset\":{\"type\":\"number\"},\"topOffset\":{\"type\":\"number\"},\"topLevelId\":{\"type\":\"integer\"}},\"required\":[\"typeId\",\"levelId\",\"x\",\"y\",\"z\"]}", RequiresTransaction = true)]
	public static void eqCLdZoNmAq(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (!eUfLdHgItKq(jobject_0, document_0, mcpToolResult_0))
		{
			zv3LdPyRRXq(jobject_0, object_1, document_0, mcpToolResult_0);
		}
	}

	private static void zv3LdPyRRXq(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JToken? jToken = jobject_0["typeId"];
			int num = ((jToken != null) ? jToken.Value<int>() : 0);
			JToken? jToken2 = jobject_0["levelId"];
			int num2 = ((jToken2 != null) ? jToken2.Value<int>() : 0);
			double num3 = jobject_0["x"].Value<double>();
			double num4 = jobject_0["y"].Value<double>();
			JToken? jToken3 = jobject_0["z"];
			double num5 = ((jToken3 != null) ? jToken3.Value<double>() : 0.0);
			if (!(Math.Abs(num3) > 200.0) && Math.Abs(num4) <= 200.0 && Math.Abs(num5) <= 200.0 && (Math.Abs(num3) > 0.001 || Math.Abs(num4) > 0.001))
			{
				num3 *= 1000.0;
				num4 *= 1000.0;
				num5 *= 1000.0;
			}
			num3 /= 304.8;
			num4 /= 304.8;
			num5 /= 304.8;
			FamilySymbol familySymbol = null;
			if (num > 0)
			{
				familySymbol = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num)) as FamilySymbol;
			}
			double? nullable_;
			double? nullable_2;
			object obj;
			if (familySymbol == null)
			{
				JToken? jToken4 = jobject_0["width"];
				nullable_ = ((jToken4 == null) ? ((double?)null) : new double?(jToken4.Value<double>()));
				JToken? jToken5 = jobject_0["height"];
				nullable_2 = ((jToken5 == null) ? ((double?)null) : new double?(jToken5.Value<double>()));
				JToken? jToken6 = jobject_0["typeName"];
				if (jToken6 == null)
				{
					obj = null;
				}
				else
				{
					obj = jToken6.Value<string>();
					if (obj != null)
					{
						goto IL_012c;
					}
				}
				JToken? jToken7 = jobject_0["type_name"];
				obj = ((jToken7 == null) ? null : jToken7.Value<string>());
				goto IL_012c;
			}
			goto IL_013b;
			IL_032e:
			object obj2;
			Level level = (Level)obj2;
			goto IL_014d;
			IL_013b:
			level = null;
			if (num2 > 0)
			{
				level = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num2)) as Level;
			}
			if (level != null)
			{
				goto IL_014d;
			}
			JToken? jToken8 = jobject_0["level_name"];
			object obj3;
			if (jToken8 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = jToken8.Value<string>();
				if (obj3 != null)
				{
					goto IL_044d;
				}
			}
			JToken? jToken9 = jobject_0["levelName"];
			obj3 = ((jToken9 != null) ? jToken9.Value<string>() : null);
			goto IL_044d;
			IL_014d:
			if (familySymbol != null && level != null)
			{
				if (!familySymbol.IsActive)
				{
					familySymbol.Activate();
					document_0.Regenerate();
				}
				XYZ xYZ = new XYZ(num3, num4, num5);
				FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(xYZ, familySymbol, level, StructuralType.Column);
				try
				{
					if (jobject_0["baseOffset"] != null)
					{
						((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.Set(jobject_0["baseOffset"].Value<double>() / 304.8);
					}
					if (jobject_0["topLevelId"] != null)
					{
						((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.Set(ElementIdCompat.KSInAEUoaV8(jobject_0["topLevelId"].Value<int>()));
					}
					if (jobject_0["topOffset"] != null)
					{
						((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.Set(jobject_0["topOffset"].Value<double>() / 304.8);
					}
				}
				catch
				{
				}
				JToken? jToken10 = jobject_0["rotation_deg"];
				double num6 = ((jToken10 != null) ? jToken10.Value<double>() : 0.0);
				if (!(Math.Abs(num6) <= 0.001))
				{
					XYZ endpoint = xYZ + XYZ.BasisZ;
					Line axis = Line.CreateBound(xYZ, endpoint);
					double angle = num6 * Math.PI / 180.0;
					ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, angle);
				}
				mcpToolResult_0.Data["id"] = familyInstance.Id.bqynAg4Pog4();
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Symbol hoac Level nguon khong hop le.";
			}
			return;
			IL_012c:
			string string_ = (string)obj;
			familySymbol = rt2Ld1SUEsH(document_0, nullable_, nullable_2, string_);
			goto IL_013b;
			IL_044d:
			string AcIPQ7JpuuH = (string)obj3;
			if (!string.IsNullOrEmpty(AcIPQ7JpuuH))
			{
				level = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level l) => l.Name.Equals(AcIPQ7JpuuH, StringComparison.OrdinalIgnoreCase) || l.Name.Contains(AcIPQ7JpuuH));
			}
			if (level != null)
			{
				goto IL_014d;
			}
			ViewPlan obj5 = document_0.ActiveView as ViewPlan;
			if (obj5 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = obj5.GenLevel;
				if (obj2 != null)
				{
					goto IL_032e;
				}
			}
			obj2 = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
				orderby l.Elevation
				select l).FirstOrDefault();
			goto IL_032e;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Cot: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_beam", "Tao Dam ket cau moi", "{\"type\":\"object\",\"properties\":{\"typeId\":{\"type\":\"integer\"},\"refLevelId\":{\"type\":\"integer\"},\"curve\":{\"type\":\"object\"},\"startOffset\":{\"type\":\"number\"},\"endOffset\":{\"type\":\"number\"},\"z_justification\":{\"type\":\"string\"},\"z_offset\":{\"type\":\"number\"},\"cross_rotation_deg\":{\"type\":\"number\"}},\"required\":[\"typeId\",\"refLevelId\",\"curve\"]}", RequiresTransaction = true)]
	public static void yUeLdR1NtX5(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (!cMtLdUAds0A(jobject_0, document_0, mcpToolResult_0))
		{
			zfkLdJoY06N(jobject_0, object_1, document_0, mcpToolResult_0);
		}
	}

	private static void zfkLdJoY06N(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		JObject jObject = null;
		JArray jArray2 = default(JArray);
		jArray2 = default(JArray);
		jArray2 = default(JArray);
		try
		{
			JToken? jToken = jobject_0["typeId"];
			int num = ((jToken != null) ? jToken.Value<int>() : 0);
			JToken? jToken2 = jobject_0["refLevelId"];
			int num2;
			if (jToken2 == null)
			{
				JToken? jToken3 = jobject_0["levelId"];
				num2 = ((jToken3 != null) ? jToken3.Value<int>() : 0);
			}
			else
			{
				num2 = jToken2.Value<int>();
			}
			int num3 = num2;
			FamilySymbol familySymbol = null;
			if (num > 0)
			{
				familySymbol = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num)) as FamilySymbol;
			}
			if (familySymbol != null)
			{
				goto IL_0050;
			}
			JToken? jToken4 = jobject_0["width"];
			double? nullable_ = ((jToken4 != null) ? new double?(jToken4.Value<double>()) : ((double?)null));
			JToken? jToken5 = jobject_0["height"];
			double? nullable_2 = ((jToken5 != null) ? new double?(jToken5.Value<double>()) : ((double?)null));
			JToken? jToken6 = jobject_0["typeName"];
			object obj;
			if (jToken6 == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken6.Value<string>();
				if (obj != null)
				{
					goto IL_03d6;
				}
			}
			JToken? jToken7 = jobject_0["type_name"];
			obj = ((jToken7 == null) ? null : jToken7.Value<string>());
			goto IL_03d6;
			IL_03d6:
			string string_ = (string)obj;
			familySymbol = jUvLd7aTnEa(document_0, nullable_, nullable_2, string_);
			goto IL_0050;
			IL_0366:
			object obj2;
			Level level = (Level)obj2;
			goto IL_0060;
			IL_078f:
			object obj3;
			string text = (string)obj3;
			Curve curve;
			if (!(text == "line"))
			{
				if (text == "arc")
				{
					JArray jArray = jObject["p1"] as JArray;
					jArray2 = jObject["p2"] as JArray;
					JArray jArray3 = jObject["mid"] as JArray;
					XYZ end = new XYZ(jArray[0].Value<double>() / 304.8, jArray[1].Value<double>() / 304.8, jArray[2].Value<double>() / 304.8);
					XYZ end2 = new XYZ(jArray2[0].Value<double>() / 304.8, jArray2[1].Value<double>() / 304.8, jArray2[2].Value<double>() / 304.8);
					XYZ pointOnArc = new XYZ(jArray3[0].Value<double>() / 304.8, jArray3[1].Value<double>() / 304.8, jArray3[2].Value<double>() / 304.8);
					curve = Arc.Create(end, end2, pointOnArc);
				}
			}
			else
			{
				JArray jArray4 = jObject["p1"] as JArray;
				JArray jArray5 = jObject["p2"] as JArray;
				XYZ endpoint = new XYZ(jArray4[0].Value<double>() / 304.8, jArray4[1].Value<double>() / 304.8, jArray4[2].Value<double>() / 304.8);
				XYZ endpoint2 = new XYZ(jArray5[0].Value<double>() / 304.8, jArray5[1].Value<double>() / 304.8, jArray5[2].Value<double>() / 304.8);
				curve = Line.CreateBound(endpoint, endpoint2);
			}
			goto IL_00ba;
			IL_0060:
			if (familySymbol != null && level != null)
			{
				curve = null;
				if ((jObject = jobject_0["curve"] as JObject) == null)
				{
					if (jobject_0["p1"] is JArray jArray6 && jobject_0["p2"] is JArray jArray7)
					{
						double num4 = jArray6[0].Value<double>();
						double num5 = jArray6[1].Value<double>();
						double num6 = ((jArray6.Count > 2) ? jArray6[2].Value<double>() : (level.Elevation * 304.8));
						double num7 = jArray7[0].Value<double>();
						double num8 = jArray7[1].Value<double>();
						double num9 = ((jArray7.Count <= 2) ? (level.Elevation * 304.8) : jArray7[2].Value<double>());
						if (!(Math.Abs(num4) > 200.0) && Math.Abs(num5) <= 200.0 && (!(Math.Abs(num4) <= 0.001) || Math.Abs(num5) > 0.001))
						{
							num4 *= 1000.0;
							num5 *= 1000.0;
							num6 *= 1000.0;
							num7 *= 1000.0;
							num8 *= 1000.0;
							num9 *= 1000.0;
						}
						XYZ endpoint3 = new XYZ(num4 / 304.8, num5 / 304.8, num6 / 304.8);
						XYZ endpoint4 = new XYZ(num7 / 304.8, num8 / 304.8, num9 / 304.8);
						curve = Line.CreateBound(endpoint3, endpoint4);
					}
					goto IL_00ba;
				}
				JToken? jToken8 = jObject["type"];
				if (jToken8 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = jToken8.Value<string>();
					if (obj3 != null)
					{
						goto IL_078f;
					}
				}
				obj3 = "line";
				goto IL_078f;
			}
			mcpToolResult_0.Error = "Symbol hoac Level nguon khong hop le.";
			return;
			IL_00ba:
			if (!(curve == null))
			{
				if (!familySymbol.IsActive)
				{
					familySymbol.Activate();
					document_0.Regenerate();
				}
				FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(curve, familySymbol, level, StructuralType.Beam);
				try
				{
					StructuralFramingUtils.DisallowJoinAtEnd(familyInstance, 0);
					StructuralFramingUtils.DisallowJoinAtEnd(familyInstance, 1);
				}
				catch
				{
				}
				try
				{
					if (jobject_0["startOffset"] != null)
					{
						((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END0_ELEVATION)?.Set(jobject_0["startOffset"].Value<double>() / 304.8);
					}
					if (jobject_0["endOffset"] != null)
					{
						((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEAM_END1_ELEVATION)?.Set(jobject_0["endOffset"].Value<double>() / 304.8);
					}
					if (jobject_0["z_justification"] != null)
					{
						string text2 = jobject_0["z_justification"].Value<string>().ToLower();
						int value = 0;
						switch (text2)
						{
						case "center":
							value = 1;
							break;
						case "origin":
							value = 2;
							break;
						case "bottom":
							value = 3;
							break;
						}
						((Element)familyInstance).get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.Set(value);
					}
					if (jobject_0["z_offset"] != null)
					{
						((Element)familyInstance).get_Parameter(BuiltInParameter.Z_OFFSET_VALUE)?.Set(jobject_0["z_offset"].Value<double>() / 304.8);
					}
					if (jobject_0["cross_rotation_deg"] != null)
					{
						((Element)familyInstance).get_Parameter(BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE)?.Set(jobject_0["cross_rotation_deg"].Value<double>() * Math.PI / 180.0);
					}
				}
				catch
				{
				}
				mcpToolResult_0.Data["id"] = familyInstance.Id.bqynAg4Pog4();
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Curve khong duoc ho tro.";
			}
			return;
			IL_0050:
			level = null;
			if (num3 > 0)
			{
				level = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num3)) as Level;
			}
			if (level != null)
			{
				goto IL_0060;
			}
			JToken? jToken9 = jobject_0["level_name"];
			object obj6;
			if (jToken9 != null)
			{
				obj6 = jToken9.Value<string>();
				if (obj6 != null)
				{
					goto IL_0758;
				}
			}
			else
			{
				obj6 = null;
			}
			JToken? jToken10 = jobject_0["levelName"];
			obj6 = ((jToken10 != null) ? jToken10.Value<string>() : null);
			goto IL_0758;
			IL_0758:
			string T1LPQqppfmS = (string)obj6;
			if (!string.IsNullOrEmpty(T1LPQqppfmS))
			{
				level = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level l) => l.Name.Equals(T1LPQqppfmS, StringComparison.OrdinalIgnoreCase) || l.Name.Contains(T1LPQqppfmS));
			}
			if (level != null)
			{
				goto IL_0060;
			}
			ViewPlan obj7 = document_0.ActiveView as ViewPlan;
			if (obj7 != null)
			{
				obj2 = obj7.GenLevel;
				if (obj2 != null)
				{
					goto IL_0366;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
				orderby l.Elevation
				select l).FirstOrDefault();
			goto IL_0366;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Dam: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_floor", "Tao San ket cau moi", "{\"type\":\"object\",\"properties\":{\"typeId\":{\"type\":\"integer\"},\"levelId\":{\"type\":\"integer\"},\"boundary_loops\":{\"type\":\"array\"},\"heightOffset\":{\"type\":\"number\"},\"isStructural\":{\"type\":\"boolean\"}},\"required\":[\"typeId\",\"levelId\",\"boundary_loops\"]}", RequiresTransaction = true)]
	public static void UiiLdDqkr3l(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (!vcDLdiC2bm5(jobject_0, document_0, mcpToolResult_0))
		{
			LOSLdbqafmp(jobject_0, object_1, document_0, mcpToolResult_0);
		}
	}

	private static void LOSLdbqafmp(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JToken? jToken = jobject_0["typeId"];
			int num = ((jToken != null) ? jToken.Value<int>() : 0);
			JToken? jToken2 = jobject_0["levelId"];
			int num2 = ((jToken2 != null) ? jToken2.Value<int>() : 0);
			JToken? jToken3 = jobject_0["isStructural"];
			bool value = jToken3 == null || jToken3.Value<bool>();
			JToken? jToken4 = jobject_0["heightOffset"];
			double value2 = ((jToken4 == null) ? 0.0 : jToken4.Value<double>()) / 304.8;
			FloorType floorType = null;
			if (num > 0)
			{
				floorType = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num)) as FloorType;
			}
			if (floorType != null)
			{
				goto IL_0078;
			}
			JToken? jToken5 = jobject_0["thickness"];
			double? num3 = ((jToken5 != null) ? new double?(jToken5.Value<double>()) : ((double?)null));
			JToken? jToken6 = jobject_0["typeName"];
			object obj;
			if (jToken6 == null)
			{
				obj = null;
			}
			else
			{
				obj = jToken6.Value<string>();
				if (obj != null)
				{
					goto IL_073a;
				}
			}
			JToken? jToken7 = jobject_0["type_name"];
			obj = ((jToken7 != null) ? jToken7.Value<string>() : null);
			goto IL_073a;
			IL_0088:
			Level level;
			if (floorType == null || level == null)
			{
				mcpToolResult_0.Error = "FloorType hoac Level khong hop le.";
				return;
			}
			List<CurveLoop> list = new List<CurveLoop>();
			if (!(jobject_0["points"] is JArray { Count: >=3 } jArray))
			{
				if (jobject_0["boundary_loops"] is JArray jArray2)
				{
					foreach (JArray item in jArray2)
					{
						CurveLoop curveLoop = new CurveLoop();
						foreach (JObject item2 in item)
						{
							string text = item2["type"].Value<string>();
							Curve curve = null;
							if (!(text == "line"))
							{
								if (text == "arc")
								{
									JArray jArray4 = item2["p1"] as JArray;
									JArray jArray5 = item2["p2"] as JArray;
									JArray jArray6 = item2["mid"] as JArray;
									XYZ end = new XYZ(jArray4[0].Value<double>() / 304.8, jArray4[1].Value<double>() / 304.8, jArray4[2].Value<double>() / 304.8);
									XYZ end2 = new XYZ(jArray5[0].Value<double>() / 304.8, jArray5[1].Value<double>() / 304.8, jArray5[2].Value<double>() / 304.8);
									XYZ pointOnArc = new XYZ(jArray6[0].Value<double>() / 304.8, jArray6[1].Value<double>() / 304.8, jArray6[2].Value<double>() / 304.8);
									curve = Arc.Create(end, end2, pointOnArc);
								}
							}
							else
							{
								JArray jArray7 = item2["p1"] as JArray;
								JArray jArray8 = item2["p2"] as JArray;
								XYZ endpoint = new XYZ(jArray7[0].Value<double>() / 304.8, jArray7[1].Value<double>() / 304.8, jArray7[2].Value<double>() / 304.8);
								XYZ endpoint2 = new XYZ(jArray8[0].Value<double>() / 304.8, jArray8[1].Value<double>() / 304.8, jArray8[2].Value<double>() / 304.8);
								curve = Line.CreateBound(endpoint, endpoint2);
							}
							if (curve != null)
							{
								curveLoop.Append(curve);
							}
						}
						list.Add(curveLoop);
					}
				}
			}
			else
			{
				List<XYZ> list2 = new List<XYZ>();
				foreach (JArray item3 in jArray)
				{
					double num4 = item3[0].Value<double>();
					double num5 = item3[1].Value<double>();
					if (!(Math.Abs(num4) > 200.0) && Math.Abs(num5) <= 200.0 && (!(Math.Abs(num4) <= 0.001) || Math.Abs(num5) > 0.001))
					{
						num4 *= 1000.0;
						num5 *= 1000.0;
					}
					list2.Add(new XYZ(num4 / 304.8, num5 / 304.8, level.Elevation));
				}
				CurveLoop curveLoop2 = new CurveLoop();
				for (int i = 0; i < list2.Count; i++)
				{
					XYZ xYZ = list2[i];
					XYZ xYZ2 = list2[(i + 1) % list2.Count];
					if (!xYZ.IsAlmostEqualTo(xYZ2))
					{
						curveLoop2.Append(Line.CreateBound(xYZ, xYZ2));
					}
				}
				if (!curveLoop2.IsOpen())
				{
					list.Add(curveLoop2);
				}
			}
			if (list.Count == 0)
			{
				mcpToolResult_0.Error = "Khong tao duoc CurveLoop hop le.";
				return;
			}
			Floor floor = Floor.Create(document_0, list, floorType.Id, level.Id);
			if (floor == null)
			{
				mcpToolResult_0.Error = "Revit khong the tao san.";
				return;
			}
			try
			{
				((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.Set(value2);
				((Element)floor).get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL)?.Set(value ? 1 : 0);
			}
			catch
			{
			}
			mcpToolResult_0.Data["id"] = floor.Id.bqynAg4Pog4();
			mcpToolResult_0.Success = true;
			return;
			IL_073a:
			string d4IPQavbxVc = (string)obj;
			List<FloorType> source = new FilteredElementCollector(document_0).OfClass(typeof(FloorType)).Cast<FloorType>().ToList();
			if (!string.IsNullOrEmpty(d4IPQavbxVc))
			{
				floorType = source.FirstOrDefault((FloorType ft) => ft.Name.Equals(d4IPQavbxVc, StringComparison.OrdinalIgnoreCase) || ft.Name.Contains(d4IPQavbxVc));
			}
			if (floorType == null && num3.HasValue && num3 > 0.0)
			{
				string AEMPQEU4wDx = Math.Round((num3.Value > 5.0) ? num3.Value : (num3.Value * 1000.0)).ToString();
				floorType = source.FirstOrDefault((FloorType ft) => ft.Name.Contains(AEMPQEU4wDx));
			}
			if (floorType == null)
			{
				floorType = source.FirstOrDefault();
			}
			goto IL_0078;
			IL_0536:
			object obj3;
			string BcyPQoqK3wd = (string)obj3;
			if (!string.IsNullOrEmpty(BcyPQoqK3wd))
			{
				level = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level l) => l.Name.Equals(BcyPQoqK3wd, StringComparison.OrdinalIgnoreCase) || l.Name.Contains(BcyPQoqK3wd));
			}
			if (level != null)
			{
				goto IL_0088;
			}
			ViewPlan obj4 = document_0.ActiveView as ViewPlan;
			object obj5;
			if (obj4 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = obj4.GenLevel;
				if (obj5 != null)
				{
					goto IL_0595;
				}
			}
			obj5 = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
				orderby l.Elevation
				select l).FirstOrDefault();
			goto IL_0595;
			IL_0078:
			level = null;
			if (num2 > 0)
			{
				level = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num2)) as Level;
			}
			if (level != null)
			{
				goto IL_0088;
			}
			JToken? jToken8 = jobject_0["level_name"];
			if (jToken8 != null)
			{
				obj3 = jToken8.Value<string>();
				if (obj3 != null)
				{
					goto IL_0536;
				}
			}
			else
			{
				obj3 = null;
			}
			JToken? jToken9 = jobject_0["levelName"];
			obj3 = ((jToken9 == null) ? null : jToken9.Value<string>());
			goto IL_0536;
			IL_0595:
			level = (Level)obj5;
			goto IL_0088;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao San: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_wall", "Tao Tuong ket cau moi", "{\"type\":\"object\",\"properties\":{\"typeId\":{\"type\":\"integer\"},\"baseLevelId\":{\"type\":\"integer\"},\"topLevelId\":{\"type\":\"integer\"},\"curve\":{\"type\":\"object\"},\"baseOffset\":{\"type\":\"number\"},\"topOffset\":{\"type\":\"number\"},\"isStructural\":{\"type\":\"boolean\"}},\"required\":[\"typeId\",\"baseLevelId\",\"curve\"]}", RequiresTransaction = true)]
	public static void ftnLdvtkocr(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (!PL3Ldl4nqGU(jobject_0, document_0, mcpToolResult_0))
		{
			aQpLdBMcSfY(jobject_0, object_1, document_0, mcpToolResult_0);
		}
	}

	private static void aQpLdBMcSfY(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		JArray jArray2 = default(JArray);
		JObject jObject = default(JObject);
		jArray2 = default(JArray);
		jObject = default(JObject);
		jArray2 = default(JArray);
		jObject = default(JObject);
		try
		{
			int int_ = jobject_0["typeId"].Value<int>();
			int int_2 = jobject_0["baseLevelId"].Value<int>();
			jObject = jobject_0["curve"] as JObject;
			string text = jObject["type"].Value<string>();
			JToken? jToken = jobject_0["isStructural"];
			bool structural = jToken == null || jToken.Value<bool>();
			WallType wallType = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as WallType;
			Level level = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_2)) as Level;
			if (wallType == null || level == null)
			{
				mcpToolResult_0.Error = "WallType hoac BaseLevel khong hop le.";
				return;
			}
			Curve curve = null;
			if (!(text == "line"))
			{
				if (text == "arc")
				{
					JArray jArray = jObject["p1"] as JArray;
					jArray2 = jObject["p2"] as JArray;
					JArray jArray3 = jObject["mid"] as JArray;
					XYZ end = new XYZ(jArray[0].Value<double>() / 304.8, jArray[1].Value<double>() / 304.8, jArray[2].Value<double>() / 304.8);
					XYZ end2 = new XYZ(jArray2[0].Value<double>() / 304.8, jArray2[1].Value<double>() / 304.8, jArray2[2].Value<double>() / 304.8);
					XYZ pointOnArc = new XYZ(jArray3[0].Value<double>() / 304.8, jArray3[1].Value<double>() / 304.8, jArray3[2].Value<double>() / 304.8);
					curve = Arc.Create(end, end2, pointOnArc);
				}
			}
			else
			{
				JArray jArray4 = jObject["p1"] as JArray;
				JArray jArray5 = jObject["p2"] as JArray;
				XYZ endpoint = new XYZ(jArray4[0].Value<double>() / 304.8, jArray4[1].Value<double>() / 304.8, jArray4[2].Value<double>() / 304.8);
				XYZ endpoint2 = new XYZ(jArray5[0].Value<double>() / 304.8, jArray5[1].Value<double>() / 304.8, jArray5[2].Value<double>() / 304.8);
				curve = Line.CreateBound(endpoint, endpoint2);
			}
			if (curve == null)
			{
				mcpToolResult_0.Error = "Curve tuong khong duoc ho tro.";
				return;
			}
			double height = 9.84251968503937;
			Wall wall = Wall.Create(document_0, curve, wallType.Id, level.Id, height, 0.0, flip: false, structural);
			if (wall != null)
			{
				try
				{
					if (jobject_0["baseOffset"] != null && jobject_0["baseOffset"].Type != JTokenType.Null)
					{
						((Element)wall).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.Set(jobject_0["baseOffset"].Value<double>() / 304.8);
					}
					if (jobject_0["topLevelId"] == null || jobject_0["topLevelId"].Type == JTokenType.Null)
					{
						if (jobject_0["unconnectedHeight"] != null && jobject_0["unconnectedHeight"].Type != JTokenType.Null)
						{
							((Element)wall).get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE)?.Set(ElementId.InvalidElementId);
							((Element)wall).get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.Set(jobject_0["unconnectedHeight"].Value<double>() / 304.8);
						}
					}
					else
					{
						int int_3 = jobject_0["topLevelId"].Value<int>();
						((Element)wall).get_Parameter(BuiltInParameter.WALL_HEIGHT_TYPE)?.Set(ElementIdCompat.KSInAEUoaV8(int_3));
						document_0.Regenerate();
						if (jobject_0["topOffset"] != null && jobject_0["topOffset"].Type != JTokenType.Null)
						{
							((Element)wall).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET)?.Set(jobject_0["topOffset"].Value<double>() / 304.8);
						}
					}
				}
				catch (Exception ex)
				{
					mcpToolResult_0.Error = "Loi khi gan parameter tuong: " + ex.Message;
					return;
				}
				mcpToolResult_0.Data["id"] = wall.Id.bqynAg4Pog4();
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong the tao tuong.";
			}
		}
		catch (Exception ex2)
		{
			mcpToolResult_0.Error = "Loi khi tao Tuong: " + ex2.Message;
		}
	}

	[McpToolAttribute("revit_create_foundation", "Tao Mong don ket cau", "{\"type\":\"object\",\"properties\":{\"typeId\":{\"type\":\"integer\"},\"levelId\":{\"type\":\"integer\"},\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"},\"z\":{\"type\":\"number\"},\"rotation_deg\":{\"type\":\"number\"},\"offset\":{\"type\":\"number\"}},\"required\":[\"typeId\",\"levelId\",\"x\",\"y\",\"z\"]}", RequiresTransaction = true)]
	public static void kqILdGCeaDZ(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (!K0eLdM7tLqk(jobject_0, document_0, mcpToolResult_0))
		{
			M6MLdhmr10L(jobject_0, object_1, document_0, mcpToolResult_0);
		}
	}

	private static void M6MLdhmr10L(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = jobject_0["typeId"].Value<int>();
			int num2 = jobject_0["levelId"].Value<int>();
			double x = jobject_0["x"].Value<double>() / 304.8;
			double y = jobject_0["y"].Value<double>() / 304.8;
			double z = jobject_0["z"].Value<double>() / 304.8;
			FamilySymbol familySymbol = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num)) as FamilySymbol;
			Level level = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num2)) as Level;
			if (familySymbol != null && level != null)
			{
				if (!familySymbol.IsActive)
				{
					familySymbol.Activate();
					document_0.Regenerate();
				}
				XYZ xYZ = new XYZ(x, y, z);
				FamilyInstance familyInstance = document_0.Create.NewFamilyInstance(xYZ, familySymbol, level, StructuralType.Footing);
				try
				{
					if (jobject_0["offset"] != null)
					{
						((Element)familyInstance).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.Set(jobject_0["offset"].Value<double>() / 304.8);
					}
				}
				catch
				{
				}
				JToken? jToken = jobject_0["rotation_deg"];
				double num3 = ((jToken == null) ? 0.0 : jToken.Value<double>());
				if (!(Math.Abs(num3) <= 0.001))
				{
					XYZ endpoint = xYZ + XYZ.BasisZ;
					Line axis = Line.CreateBound(xYZ, endpoint);
					double angle = num3 * Math.PI / 180.0;
					ElementTransformUtils.RotateElement(document_0, familyInstance.Id, axis, angle);
				}
				mcpToolResult_0.Data["id"] = familyInstance.Id.bqynAg4Pog4();
				mcpToolResult_0.Success = true;
			}
			else
			{
				Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num));
				string value = ((element != null) ? element.GetType().FullName : "null");
				string text = ((familySymbol != null) ? "Symbol is OK" : $"Symbol ID {num} is null (Element exists: {element != null}, Class: {value})");
				string text2 = ((level == null) ? $"Level ID {num2} is null (Element exists: {document_0.GetElement(ElementIdCompat.KSInAEUoaV8(num2)) != null})" : "Level is OK");
				mcpToolResult_0.Error = "Symbol hoac Level khong hop le. " + text + " | " + text2;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Mong don: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_wall_foundation", "Tao Mong bang duoi tuong", "{\"type\":\"object\",\"properties\":{\"wallId\":{\"type\":\"integer\"},\"typeId\":{\"type\":\"integer\"}},\"required\":[\"wallId\",\"typeId\"]}", RequiresTransaction = true)]
	public static void GS2LdwbuCE3(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = jobject_0["wallId"].Value<int>();
			int int_2 = jobject_0["typeId"].Value<int>();
			Wall wall = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_)) as Wall;
			WallFoundationType wallFoundationType = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_2)) as WallFoundationType;
			if (wall == null || wallFoundationType == null)
			{
				mcpToolResult_0.Error = "Wall hoac WallFoundationType khong hop le.";
				return;
			}
			WallFoundation wallFoundation = WallFoundation.Create(document_0, wall.Id, wallFoundationType.Id);
			mcpToolResult_0.Data["id"] = wallFoundation.Id.bqynAg4Pog4();
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao WallFoundation: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_floor_boundary", "Lay boundary loops cua Floor physical element thong qua Sketch", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}")]
	public static void SdFLdQuJqCJ(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		JArray jArray2 = default(JArray);
		JObject jObject = default(JObject);
		jArray2 = default(JArray);
		jObject = default(JObject);
		jArray2 = default(JArray);
		jObject = default(JObject);
		try
		{
			ElementId id = ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>());
			Element element = document_0.GetElement(id);
			if (element != null)
			{
				if (!(element is Floor { SketchId: var sketchId }))
				{
					mcpToolResult_0.Data["boundary_loops"] = new JArray();
					mcpToolResult_0.Success = true;
				}
				else if (sketchId == null || sketchId == ElementId.InvalidElementId)
				{
					mcpToolResult_0.Error = "Floor khong co SketchId hop le (co the la san doc hoac shape-edited).";
				}
				else if (document_0.GetElement(sketchId) is Sketch sketch)
				{
					JArray jArray = new JArray();
					foreach (CurveArray item in sketch.Profile)
					{
						jArray2 = new JArray();
						foreach (Curve item2 in item)
						{
							jObject = new JObject();
							if (item2 is Line line)
							{
								jObject["type"] = "line";
								XYZ endPoint = line.GetEndPoint(0);
								XYZ endPoint2 = line.GetEndPoint(1);
								jObject["p1"] = new JArray
								{
									McpUnitHelper.NaILKiM0nmS(endPoint.X),
									McpUnitHelper.NaILKiM0nmS(endPoint.Y),
									McpUnitHelper.NaILKiM0nmS(endPoint.Z)
								};
								jObject["p2"] = new JArray
								{
									McpUnitHelper.NaILKiM0nmS(endPoint2.X),
									McpUnitHelper.NaILKiM0nmS(endPoint2.Y),
									McpUnitHelper.NaILKiM0nmS(endPoint2.Z)
								};
							}
							else if (!(item2 is Arc arc))
							{
								jObject["type"] = "unknown";
							}
							else
							{
								jObject["type"] = "arc";
								XYZ endPoint3 = arc.GetEndPoint(0);
								XYZ endPoint4 = arc.GetEndPoint(1);
								XYZ xYZ = arc.Evaluate(0.5, normalized: true);
								jObject["p1"] = new JArray
								{
									McpUnitHelper.NaILKiM0nmS(endPoint3.X),
									McpUnitHelper.NaILKiM0nmS(endPoint3.Y),
									McpUnitHelper.NaILKiM0nmS(endPoint3.Z)
								};
								jObject["p2"] = new JArray
								{
									McpUnitHelper.NaILKiM0nmS(endPoint4.X),
									McpUnitHelper.NaILKiM0nmS(endPoint4.Y),
									McpUnitHelper.NaILKiM0nmS(endPoint4.Z)
								};
								jObject["mid"] = new JArray
								{
									McpUnitHelper.NaILKiM0nmS(xYZ.X),
									McpUnitHelper.NaILKiM0nmS(xYZ.Y),
									McpUnitHelper.NaILKiM0nmS(xYZ.Z)
								};
							}
							jArray2.Add(jObject);
						}
						jArray.Add(jArray2);
					}
					mcpToolResult_0.Data["boundary_loops"] = jArray;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Khong the lay doi tuong Sketch.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay Element.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay boundary san: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_family_symbols", "Lay danh sach tat ca cac FamilySymbol (Types) cua mot Category", "{\"type\":\"object\",\"properties\":{\"categoryName\":{\"type\":\"string\"}},\"required\":[\"categoryName\"]}")]
	public static void O4ALd6RtdZj(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string text = jobject_0["categoryName"].Value<string>();
			if (Enum.TryParse<BuiltInCategory>(text, ignoreCase: true, out var result))
			{
				Type typeFromHandle = typeof(FamilySymbol);
				if (result != BuiltInCategory.OST_Floors)
				{
					if (result == BuiltInCategory.OST_Walls)
					{
						typeFromHandle = typeof(WallType);
					}
				}
				else
				{
					typeFromHandle = typeof(FloorType);
				}
				List<ElementType> list = ((result == BuiltInCategory.OST_StructuralFoundation) ? (from ElementType s in new FilteredElementCollector(document_0).OfCategory(result).WhereElementIsElementType()
					orderby s.FamilyName, s.Name
					select s).ToList() : (from ElementType s in new FilteredElementCollector(document_0).OfCategory(result).OfClass(typeFromHandle)
					orderby s.FamilyName, s.Name
					select s).ToList());
				JArray jArray = new JArray();
				foreach (ElementType item2 in list)
				{
					string text2 = item2.FamilyName;
					if (string.IsNullOrEmpty(text2))
					{
						if (item2 is WallType)
						{
							text2 = "Basic Wall";
						}
						else if (item2 is FloorType)
						{
							text2 = "Floor";
						}
					}
					JObject item = new JObject
					{
						["name"] = item2.Name,
						["familyName"] = text2,
						["id"] = item2.Id.bqynAg4Pog4(),
						["className"] = item2.GetType().Name
					};
					jArray.Add(item);
				}
				mcpToolResult_0.Data["symbols"] = jArray;
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong tim thay BuiltInCategory: " + text;
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay family symbols: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_clear_model", "Xoa sach cac cau kien va type ket cau do add-in tao ra de import moi", "{}", RequiresTransaction = true)]
	public static void DI4LdraxLTs(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<BuiltInCategory> list = new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Floors,
				BuiltInCategory.OST_Walls,
				BuiltInCategory.OST_StructuralFoundation
			};
			int num = 0;
			int num2 = 0;
			foreach (BuiltInCategory item in list)
			{
				foreach (Element item2 in new FilteredElementCollector(document_0).OfCategory(item).WhereElementIsNotElementType().ToElements())
				{
					bool flag;
					if (!(flag = item2.LookupParameter("HT_SourceId") != null) && item2.GetTypeId() != null)
					{
						Element element = document_0.GetElement(item2.GetTypeId());
						if (element != null && (element.Name.StartsWith("COL_R_") || element.Name.StartsWith("BEAM_R_") || element.Name.StartsWith("FLOOR_") || element.Name.StartsWith("WALL_") || element.Name.StartsWith("PILE_") || element.Name.StartsWith("FND_SLAB_")))
						{
							flag = true;
						}
					}
					if (flag)
					{
						try
						{
							document_0.Delete(item2.Id);
							num++;
						}
						catch
						{
						}
					}
				}
			}
			foreach (Element item3 in new FilteredElementCollector(document_0).WhereElementIsElementType().ToElements())
			{
				string name = item3.Name;
				if (name.StartsWith("COL_R_") || name.StartsWith("BEAM_R_") || name.StartsWith("FLOOR_") || name.StartsWith("WALL_") || name.StartsWith("PILE_") || name.StartsWith("FND_SLAB_"))
				{
					try
					{
						document_0.Delete(item3.Id);
						num2++;
					}
					catch
					{
					}
				}
			}
			mcpToolResult_0.Data["deleted_elements"] = num;
			mcpToolResult_0.Data["deleted_types"] = num2;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi clear model: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_post_import_processing", "Thuc hien auto-join cac cau kien giao nhau va override mau sac truc quan premium tren active view", "{}", RequiresTransaction = true)]
	public static void xe6LdXonJTM(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			View activeView = document_0.ActiveView;
			if (activeView == null)
			{
				mcpToolResult_0.Error = "Khong tim thay Active View de override mau sac.";
				return;
			}
			IList<Element> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements();
			IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
			IList<Element> list3 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToElements();
			IList<Element> list4 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsNotElementType().ToElements();
			IList<Element> list5 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements();
			List<Element> list6 = new List<Element>();
			list6.AddRange(list);
			list6.AddRange(list2);
			list6.AddRange(list3);
			list6.AddRange(list4);
			list6.AddRange(list5);
			int num = 0;
			for (int i = 0; i < list6.Count; i++)
			{
				Element element = list6[i];
				BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				for (int j = i + 1; j < list6.Count; j++)
				{
					Element element2 = list6[j];
					if (element.Id == element2.Id)
					{
						continue;
					}
					BoundingBoxXYZ boundingBoxXYZ2 = element2.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null && !(boundingBoxXYZ.Max.X < boundingBoxXYZ2.Min.X) && !(boundingBoxXYZ.Min.X > boundingBoxXYZ2.Max.X) && !(boundingBoxXYZ.Max.Y < boundingBoxXYZ2.Min.Y) && !(boundingBoxXYZ.Min.Y > boundingBoxXYZ2.Max.Y) && !(boundingBoxXYZ.Max.Z < boundingBoxXYZ2.Min.Z) && !(boundingBoxXYZ.Min.Z > boundingBoxXYZ2.Max.Z) && !JoinGeometryUtils.AreElementsJoined(document_0, element, element2))
					{
						try
						{
							JoinGeometryUtils.JoinGeometry(document_0, element, element2);
							num++;
						}
						catch
						{
						}
					}
				}
			}
			FillPatternElement fillPatternElement = new FilteredElementCollector(document_0).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement x) => x.GetFillPattern() != null && x.GetFillPattern().IsSolidFill);
			int num2 = 0;
			if (fillPatternElement != null)
			{
				Color color_ = new Color(235, 94, 85);
				Color color_2 = new Color(244, 162, 97);
				Color color_3 = new Color(42, 157, 143);
				Color color_4 = new Color(38, 70, 83);
				Color color_5 = new Color(100, 110, 120);
				OverrideGraphicSettings overrideGraphicSettings = QJoLd0T8i2u(color_, fillPatternElement.Id);
				OverrideGraphicSettings overrideGraphicSettings2 = QJoLd0T8i2u(color_2, fillPatternElement.Id);
				OverrideGraphicSettings overrideGraphicSettings3 = QJoLd0T8i2u(color_3, fillPatternElement.Id);
				OverrideGraphicSettings overrideGraphicSettings4 = QJoLd0T8i2u(color_4, fillPatternElement.Id);
				OverrideGraphicSettings overrideGraphicSettings5 = QJoLd0T8i2u(color_5, fillPatternElement.Id);
				foreach (Element item in list)
				{
					try
					{
						activeView.SetElementOverrides(item.Id, overrideGraphicSettings);
						num2++;
					}
					catch
					{
					}
				}
				foreach (Element item2 in list2)
				{
					try
					{
						activeView.SetElementOverrides(item2.Id, overrideGraphicSettings2);
						num2++;
					}
					catch
					{
					}
				}
				foreach (Element item3 in list3)
				{
					try
					{
						activeView.SetElementOverrides(item3.Id, overrideGraphicSettings3);
						num2++;
					}
					catch
					{
					}
				}
				foreach (Element item4 in list4)
				{
					try
					{
						activeView.SetElementOverrides(item4.Id, overrideGraphicSettings4);
						num2++;
					}
					catch
					{
					}
				}
				foreach (Element item5 in list5)
				{
					try
					{
						activeView.SetElementOverrides(item5.Id, overrideGraphicSettings5);
						num2++;
					}
					catch
					{
					}
				}
			}
			mcpToolResult_0.Data["joined_count"] = num;
			mcpToolResult_0.Data["colored_count"] = num2;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi xu ly sau import (Join/Color): " + ex.Message;
		}
	}

	private static OverrideGraphicSettings QJoLd0T8i2u(Color color_0, ElementId elementId_0)
	{
		OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
		overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId_0);
		overrideGraphicSettings.SetSurfaceForegroundPatternColor(color_0);
		overrideGraphicSettings.SetCutForegroundPatternId(elementId_0);
		overrideGraphicSettings.SetCutForegroundPatternColor(color_0);
		return overrideGraphicSettings;
	}

	[McpToolAttribute("revit_get_element_solid_mesh", "Lay du lieu mesh tam giac cua mot doi tuong de export hinh hoc DirectShape", "{\"type\":\"object\",\"properties\":{\"elementId\":{\"type\":\"integer\"}},\"required\":[\"elementId\"]}")]
	public static void jVQLd2HSwVO(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		JArray jArray2 = default(JArray);
		jArray2 = default(JArray);
		jArray2 = default(JArray);
		try
		{
			int int_ = jobject_0["elementId"].Value<int>();
			Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_));
			if (element == null)
			{
				mcpToolResult_0.Error = "Khong tim thay element.";
				return;
			}
			Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine,
				ComputeReferences = false
			};
			GeometryElement geometryElement = element.get_Geometry(options);
			if (!(geometryElement == null))
			{
				List<XYZ> list = new List<XYZ>();
				List<int[]> list2 = new List<int[]>();
				coELdfpdRxh(geometryElement, list, list2);
				if (list.Count != 0)
				{
					JArray jArray = new JArray();
					foreach (XYZ item3 in list)
					{
						JArray item = new JArray
						{
							item3.X * 304.8,
							item3.Y * 304.8,
							item3.Z * 304.8
						};
						jArray.Add(item);
					}
					jArray2 = new JArray();
					foreach (int[] item4 in list2)
					{
						JArray item2 = new JArray
						{
							item4[0],
							item4[1],
							item4[2]
						};
						jArray2.Add(item2);
					}
					mcpToolResult_0.Data["vertices"] = jArray;
					mcpToolResult_0.Data["triangles"] = jArray2;
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Khong extract duoc solid mesh nao.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Element khong co hinh hoc.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay solid mesh: " + ex.Message;
		}
	}

	private static void coELdfpdRxh(object object_1, List<XYZ> list_0, List<int[]> list_1)
	{
		if (!(object_1 is GeometryElement geometryElement))
		{
			if (!(object_1 is GeometryInstance { Transform: var transform } geometryInstance))
			{
				if (!(object_1 is Solid { Volume: >0.0 } solid))
				{
					return;
				}
				{
					foreach (Face face in solid.Faces)
					{
						Mesh mesh = face.Triangulate();
						if (mesh != null)
						{
							int count = list_0.Count;
							for (int i = 0; i < mesh.Vertices.Count; i++)
							{
								list_0.Add(mesh.Vertices[i]);
							}
							for (int j = 0; j < mesh.NumTriangles; j++)
							{
								MeshTriangle meshTriangle = mesh.get_Triangle(j);
								list_1.Add(new int[3]
								{
									(int)meshTriangle.get_Index(0) + count,
									(int)meshTriangle.get_Index(1) + count,
									(int)meshTriangle.get_Index(2) + count
								});
							}
						}
					}
					return;
				}
			}
			GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
			if (!(symbolGeometry != null))
			{
				return;
			}
			List<XYZ> list = new List<XYZ>();
			List<int[]> list2 = new List<int[]>();
			coELdfpdRxh(symbolGeometry, list, list2);
			int count2 = list_0.Count;
			foreach (XYZ item in list)
			{
				list_0.Add(transform.OfPoint(item));
			}
			{
				foreach (int[] item2 in list2)
				{
					list_1.Add(new int[3]
					{
						item2[0] + count2,
						item2[1] + count2,
						item2[2] + count2
					});
				}
				return;
			}
		}
		foreach (GeometryObject item3 in geometryElement)
		{
			coELdfpdRxh(item3, list_0, list_1);
		}
	}

	[McpToolAttribute("revit_create_direct_shape", "Tao DirectShape tu du lieu mesh tam giac", "{\"type\":\"object\",\"properties\":{\"vertices\":{\"type\":\"array\"},\"triangles\":{\"type\":\"array\"},\"categoryName\":{\"type\":\"string\"}},\"required\":[\"vertices\",\"triangles\",\"categoryName\"]}", RequiresTransaction = true)]
	public static void C00LdICBctr(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		JArray jArray2 = default(JArray);
		jArray2 = default(JArray);
		jArray2 = default(JArray);
		try
		{
			JArray jArray = jobject_0["vertices"] as JArray;
			jArray2 = jobject_0["triangles"] as JArray;
			string text = jobject_0["categoryName"].Value<string>();
			Category category = null;
			try
			{
				BuiltInCategory categoryId = (BuiltInCategory)Enum.Parse(typeof(BuiltInCategory), text);
				category = Category.GetCategory(document_0, categoryId);
			}
			catch
			{
				category = ((CategoryNameMap)document_0.Settings.Categories).get_Item(text);
			}
			if (category != null)
			{
				TessellatedShapeBuilder tessellatedShapeBuilder = new TessellatedShapeBuilder();
				tessellatedShapeBuilder.Target = TessellatedShapeBuilderTarget.Solid;
				tessellatedShapeBuilder.Fallback = TessellatedShapeBuilderFallback.Salvage;
				tessellatedShapeBuilder.OpenConnectedFaceSet(isSolid: true);
				List<XYZ> list = new List<XYZ>();
				foreach (JArray item in jArray)
				{
					list.Add(new XYZ(item[0].Value<double>() / 304.8, item[1].Value<double>() / 304.8, item[2].Value<double>() / 304.8));
				}
				foreach (JArray item2 in jArray2)
				{
					int index = item2[0].Value<int>();
					int index2 = item2[1].Value<int>();
					int index3 = item2[2].Value<int>();
					List<XYZ> outerLoopVertices = new List<XYZ>
					{
						list[index],
						list[index2],
						list[index3]
					};
					tessellatedShapeBuilder.AddFace(new TessellatedFace(outerLoopVertices, ElementId.InvalidElementId));
				}
				IList<GeometryObject> list2 = null;
				try
				{
					tessellatedShapeBuilder.CloseConnectedFaceSet();
					tessellatedShapeBuilder.Build();
					list2 = tessellatedShapeBuilder.GetBuildResult().GetGeometricalObjects();
				}
				catch
				{
					TessellatedShapeBuilder tessellatedShapeBuilder2 = new TessellatedShapeBuilder();
					tessellatedShapeBuilder2.Target = TessellatedShapeBuilderTarget.Mesh;
					tessellatedShapeBuilder2.Fallback = TessellatedShapeBuilderFallback.Salvage;
					tessellatedShapeBuilder2.OpenConnectedFaceSet(isSolid: true);
					foreach (JArray item3 in jArray2)
					{
						int index4 = item3[0].Value<int>();
						int index5 = item3[1].Value<int>();
						int index6 = item3[2].Value<int>();
						List<XYZ> outerLoopVertices2 = new List<XYZ>
						{
							list[index4],
							list[index5],
							list[index6]
						};
						tessellatedShapeBuilder2.AddFace(new TessellatedFace(outerLoopVertices2, ElementId.InvalidElementId));
					}
					tessellatedShapeBuilder2.CloseConnectedFaceSet();
					tessellatedShapeBuilder2.Build();
					list2 = tessellatedShapeBuilder2.GetBuildResult().GetGeometricalObjects();
				}
				if (list2 != null && list2.Count != 0)
				{
					DirectShape directShape = DirectShape.CreateElement(document_0, category.Id);
					directShape.SetShape(list2);
					mcpToolResult_0.Data["id"] = directShape.Id.bqynAg4Pog4();
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Khong build duoc hinh hoc DirectShape ke ca sau khi fallback ve Mesh.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Category " + text + " khong hop le.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao DirectShape: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_change_beam_section", "Doi tiet dien (FamilySymbol) cho Dam ket cau (Framing) trong Revit va dong bo sang FEM 3D. Ho tro loc theo ten cu, kich thuoc cu, active view hoac toan bo mo hinh.", "{\"type\":\"object\",\"properties\":{\"source_filter\":{\"type\":\"string\",\"description\":\"Loc tiet dien nguon can doi (vi du: '200x400' hoac 'all')\"},\"new_width\":{\"type\":\"number\",\"description\":\"Be rong moi b (mm), vi du: 200\"},\"new_height\":{\"type\":\"number\",\"description\":\"Chieu cao moi h (mm), vi du: 450, 500\"},\"new_type_name\":{\"type\":\"string\",\"description\":\"Ten type moi (tuy chon, mac dinh auto tao '200x450')\"},\"scope\":{\"type\":\"string\",\"description\":\"Pham vi: 'all', 'active_view', 'selected' (mac dinh 'all')\"}},\"required\":[\"new_width\",\"new_height\"]}", RequiresTransaction = true)]
	public static void GGJLdyjaTjL(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		CbXLd8kolrN(jtoken_0, uiapplication_0, document_0, mcpToolResult_0, BuiltInCategory.OST_StructuralFraming, "Dam");
	}

	[McpToolAttribute("revit_change_column_section", "Doi tiet dien (FamilySymbol) cho Cot ket cau (Columns) trong Revit va dong bo sang FEM 3D.", "{\"type\":\"object\",\"properties\":{\"source_filter\":{\"type\":\"string\",\"description\":\"Loc tiet dien nguon can doi (vi du: '200x200' hoac 'all')\"},\"new_width\":{\"type\":\"number\",\"description\":\"Be rong moi b (mm), vi du: 300\"},\"new_height\":{\"type\":\"number\",\"description\":\"Chieu cao moi h (mm), vi du: 400\"},\"new_type_name\":{\"type\":\"string\",\"description\":\"Ten type moi (tuy chon, mac dinh auto tao '300x400')\"},\"scope\":{\"type\":\"string\",\"description\":\"Pham vi: 'all', 'active_view', 'selected' (mac dinh 'all')\"}},\"required\":[\"new_width\",\"new_height\"]}", RequiresTransaction = true)]
	public static void DSHLdSS0DKh(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		CbXLd8kolrN(jtoken_0, uiapplication_0, document_0, mcpToolResult_0, BuiltInCategory.OST_StructuralColumns, "Cot");
	}

	[McpToolAttribute("revit_change_section", "Doi tiet dien cho Dam hoac Cot ket cau trong Revit va dong bo sang FEM 3D.", "{\"type\":\"object\",\"properties\":{\"category\":{\"type\":\"string\",\"description\":\"'beam' (dam) hoac 'column' (cot)\"},\"source_filter\":{\"type\":\"string\",\"description\":\"Loc tiet dien nguon (vi du '200x400' hoac 'all')\"},\"new_width\":{\"type\":\"number\",\"description\":\"Be rong moi b (mm)\"},\"new_height\":{\"type\":\"number\",\"description\":\"Chieu cao moi h (mm)\"},\"new_type_name\":{\"type\":\"string\",\"description\":\"Ten type moi\"},\"scope\":{\"type\":\"string\",\"description\":\"'all', 'active_view', 'selected'\"}},\"required\":[\"new_width\",\"new_height\"]}", RequiresTransaction = true)]
	public static void aNvLdWRH8C1(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		BuiltInCategory builtInCategory = ((!(jtoken_0.Value<string>("category") ?? "beam").ToLowerInvariant().Contains("col")) ? BuiltInCategory.OST_StructuralFraming : BuiltInCategory.OST_StructuralColumns);
		string string_ = ((builtInCategory != BuiltInCategory.OST_StructuralColumns) ? "Dam" : "Cot");
		CbXLd8kolrN(jtoken_0, uiapplication_0, document_0, mcpToolResult_0, builtInCategory, string_);
	}

	private static void CbXLd8kolrN(JToken jtoken_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0, BuiltInCategory builtInCategory_0, string string_0)
	{
		try
		{
			double Su9PQYP79Qs = jtoken_0.Value<double?>("new_width") ?? 200.0;
			double TtlPQdPEcJG = jtoken_0.Value<double?>("new_height") ?? 450.0;
			if (!(Su9PQYP79Qs > 5.0))
			{
				Su9PQYP79Qs *= 1000.0;
			}
			if (!(TtlPQdPEcJG > 5.0))
			{
				TtlPQdPEcJG *= 1000.0;
			}
			string text = (jtoken_0.Value<string>("source_filter") ?? jtoken_0.Value<string>("filter") ?? "all").Trim();
			string text2 = (jtoken_0.Value<string>("scope") ?? "all").ToLowerInvariant();
			string? text3 = jtoken_0.Value<string>("new_type_name");
			object obj;
			if (text3 == null)
			{
				obj = null;
			}
			else
			{
				obj = text3.Trim();
				if (obj != null)
				{
					goto IL_00d6;
				}
			}
			obj = string.Empty;
			goto IL_00d6;
			IL_00d6:
			string pkGPQFTL30q = (string)obj;
			if (string.IsNullOrEmpty(pkGPQFTL30q))
			{
				pkGPQFTL30q = $"{Math.Round(Su9PQYP79Qs)}x{Math.Round(TtlPQdPEcJG)}";
			}
			List<FamilyInstance> list = new List<FamilyInstance>();
			object obj2;
			object obj3;
			if (uiapplication_0 != null)
			{
				obj2 = uiapplication_0.ActiveUIDocument;
				if (obj2 != null)
				{
					obj3 = ((UIDocument)obj2).Selection?.GetElementIds();
					goto IL_0155;
				}
			}
			else
			{
				obj2 = null;
			}
			obj3 = null;
			goto IL_0155;
			IL_0155:
			ICollection<ElementId> collection = (ICollection<ElementId>)obj3;
			if (!(text2 == "selected") || collection == null || collection.Count <= 0)
			{
				list = ((text2 == "active_view" && document_0.ActiveView != null) ? new FilteredElementCollector(document_0, document_0.ActiveView.Id).OfCategory(builtInCategory_0).WhereElementIsNotElementType().OfClass(typeof(FamilyInstance))
					.Cast<FamilyInstance>()
					.ToList() : new FilteredElementCollector(document_0).OfCategory(builtInCategory_0).WhereElementIsNotElementType().OfClass(typeof(FamilyInstance))
					.Cast<FamilyInstance>()
					.ToList());
			}
			else
			{
				foreach (ElementId item in collection)
				{
					if (document_0.GetElement(item) is FamilyInstance { Category: not null } familyInstance && familyInstance.Category.Id.bqynAg4Pog4() == (int)builtInCategory_0)
					{
						list.Add(familyInstance);
					}
				}
			}
			if (list.Count != 0)
			{
				List<FamilyInstance> list2 = new List<FamilyInstance>();
				double result = 0.0;
				double result2 = 0.0;
				Match match = Regex.Match(text, "(\\d+)\\s*[xX*×]\\s*(\\d+)");
				if (match.Success)
				{
					double.TryParse(match.Groups[1].Value, out result);
					double.TryParse(match.Groups[2].Value, out result2);
				}
				string value = text.ToLowerInvariant().Replace(" ", "");
				foreach (FamilyInstance item2 in list)
				{
					if (text.Equals("all", StringComparison.OrdinalIgnoreCase))
					{
						list2.Add(item2);
						continue;
					}
					FamilySymbol symbol = item2.Symbol;
					object obj4;
					if (symbol != null)
					{
						string name = symbol.Name;
						if (name != null)
						{
							obj4 = name.ToLowerInvariant().Replace(" ", "");
							if (obj4 != null)
							{
								goto IL_02b9;
							}
						}
						else
						{
							obj4 = null;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = string.Empty;
					goto IL_02b9;
					IL_02b9:
					string name2 = item2.Name;
					object obj5;
					if (name2 == null)
					{
						obj5 = null;
					}
					else
					{
						obj5 = name2.ToLowerInvariant().Replace(" ", "");
						if (obj5 != null)
						{
							goto IL_02ce;
						}
					}
					obj5 = string.Empty;
					goto IL_02ce;
					IL_02ce:
					string text4 = (string)obj5;
					if (((string)obj4).Contains(value) || text4.Contains(value))
					{
						list2.Add(item2);
					}
					else if (result > 0.0 && result2 > 0.0 && symbol != null)
					{
						double num = Vp2Ldu0PEGW(symbol, bool_0: true);
						double num2 = Vp2Ldu0PEGW(symbol, bool_0: false);
						if (Math.Abs(num - result) < 5.0 && Math.Abs(num2 - result2) < 5.0)
						{
							list2.Add(item2);
						}
					}
				}
				if (list2.Count == 0)
				{
					if (!(text2 == "selected") || list.Count <= 0)
					{
						List<string> list3 = (from c in list
							select c.Symbol?.Name into n
							where !string.IsNullOrEmpty(n)
							select n).Distinct().Take(5).ToList();
						string value2 = ((list3.Count <= 0) ? "khong ro" : string.Join(", ", list3));
						mcpToolResult_0.Error = $"Khong tim thay {string_0} nao khop voi bo loc '{text}'. Cac tiet dien hien co: {value2}";
						return;
					}
					list2 = list;
				}
				List<FamilySymbol> source = new FilteredElementCollector(document_0).OfCategory(builtInCategory_0).WhereElementIsElementType().Cast<FamilySymbol>()
					.ToList();
				FamilySymbol familySymbol = source.FirstOrDefault((FamilySymbol s) => s.Name.Equals(pkGPQFTL30q, StringComparison.OrdinalIgnoreCase));
				if (familySymbol == null)
				{
					familySymbol = source.FirstOrDefault((FamilySymbol s) =>
					{
						double num5 = Vp2Ldu0PEGW(s, bool_0: true);
						double num6 = Vp2Ldu0PEGW(s, bool_0: false);
						return !(Math.Abs(num5 - Su9PQYP79Qs) >= 5.0) && Math.Abs(num6 - TtlPQdPEcJG) < 5.0;
					});
				}
				if (familySymbol == null)
				{
					FamilySymbol familySymbol2 = list2[0].Symbol ?? source.FirstOrDefault();
					if (familySymbol2 == null)
					{
						mcpToolResult_0.Error = "Khong tim thay FamilySymbol nguon de duplicate sang '" + pkGPQFTL30q + "'.";
						return;
					}
					familySymbol = familySymbol2.Duplicate(pkGPQFTL30q) as FamilySymbol;
					if (familySymbol != null)
					{
						fy1Ld5FXQwI(familySymbol, Su9PQYP79Qs, TtlPQdPEcJG);
					}
				}
				if (familySymbol != null)
				{
					if (!familySymbol.IsActive)
					{
						familySymbol.Activate();
						document_0.Regenerate();
					}
					int num3 = 0;
					foreach (FamilyInstance item3 in list2)
					{
						if (item3.GetTypeId() != familySymbol.Id)
						{
							item3.ChangeTypeId(familySymbol.Id);
							num3++;
						}
					}
					int num4 = 0;
					try
					{
						HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
						if (htFemEngine != null)
						{
							double width = Su9PQYP79Qs / 1000.0;
							double height = TtlPQdPEcJG / 1000.0;
							if (builtInCategory_0 != BuiltInCategory.OST_StructuralFraming || htFemEngine.Beams == null)
							{
								if (builtInCategory_0 == BuiltInCategory.OST_StructuralColumns && htFemEngine.Columns != null)
								{
									foreach (HtColumn column in htFemEngine.Columns)
									{
										if (text.Equals("all", StringComparison.OrdinalIgnoreCase) || column.Name.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0 || (result > 0.0 && result2 > 0.0 && Math.Abs(column.Width * 1000.0 - result) < 10.0 && Math.Abs(column.Height * 1000.0 - result2) < 10.0))
										{
											column.Width = width;
											column.Height = height;
											column.B = Su9PQYP79Qs;
											column.H = TtlPQdPEcJG;
											column.SectionName = pkGPQFTL30q;
											num4++;
										}
									}
								}
							}
							else
							{
								foreach (HtBeam beam in htFemEngine.Beams)
								{
									if (text.Equals("all", StringComparison.OrdinalIgnoreCase) || beam.Name.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0 || (result > 0.0 && result2 > 0.0 && Math.Abs(beam.Width * 1000.0 - result) < 10.0 && Math.Abs(beam.Height * 1000.0 - result2) < 10.0))
									{
										beam.Width = width;
										beam.Height = height;
										beam.SectionName = pkGPQFTL30q;
										num4++;
									}
								}
							}
							if (num4 > 0)
							{
								HtAnalysisSession.T20N1I8wc0c();
							}
						}
					}
					catch
					{
					}
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data["count"] = num3;
					mcpToolResult_0.Data["total_matched"] = list2.Count;
					mcpToolResult_0.Data["new_type"] = pkGPQFTL30q;
					mcpToolResult_0.Data["new_type_id"] = familySymbol.Id.bqynAg4Pog4();
					string value3 = ((num4 <= 0) ? string.Empty : $" (va dong bo {num4} phan tu sang FEM 3D)");
					mcpToolResult_0.Data["message"] = $"Da doi thanh cong {num3} {string_0.ToLowerInvariant()} sang tiet dien {pkGPQFTL30q} ({Su9PQYP79Qs}x{TtlPQdPEcJG}mm) trong Revit{value3}.";
				}
				else
				{
					mcpToolResult_0.Error = "Khong the khoi tao tiet dien '" + pkGPQFTL30q + "'.";
				}
			}
			else
			{
				mcpToolResult_0.Error = $"Khong tim thay cau kien {string_0} nao phu hop trong pham vi '{text2}'.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi doi tiet dien " + string_0 + ": " + ex.Message;
		}
	}

	private static bool fy1Ld5FXQwI(Element element_0, double double_0, double double_1)
	{
		if (element_0 != null)
		{
			double value = double_0 / 304.8;
			double value2 = double_1 / 304.8;
			bool flag = false;
			bool flag2 = false;
			try
			{
				Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH) ?? element_0.get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM);
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
				{
					parameter.Set(value);
					flag = true;
				}
				Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT) ?? element_0.get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM);
				if (parameter2 != null && !parameter2.IsReadOnly && parameter2.StorageType == StorageType.Double)
				{
					parameter2.Set(value2);
					flag2 = true;
				}
			}
			catch
			{
			}
			string[] array = new string[11]
			{
				"b", "Width", "B", "w", "Width/Diameter", "Be rong", "Rong", "Chieu rong", "b dam", "b cot",
				"b_beam"
			};
			string[] array2 = new string[10] { "h", "Height", "H", "d", "Chieu cao", "Cao", "h dam", "h cot", "Depth", "h_beam" };
			if (!flag)
			{
				string[] array3 = array;
				foreach (string name in array3)
				{
					Parameter parameter3 = element_0.LookupParameter(name);
					if (parameter3 != null && !parameter3.IsReadOnly && parameter3.StorageType == StorageType.Double)
					{
						parameter3.Set(value);
						flag = true;
						break;
					}
				}
			}
			if (!flag2)
			{
				string[] array3 = array2;
				foreach (string name2 in array3)
				{
					Parameter parameter4 = element_0.LookupParameter(name2);
					if (parameter4 != null && !parameter4.IsReadOnly && parameter4.StorageType == StorageType.Double)
					{
						parameter4.Set(value2);
						flag2 = true;
						break;
					}
				}
			}
			return flag | flag2;
		}
		return false;
	}

	private static double Vp2Ldu0PEGW(Element element_0, bool bool_0)
	{
		if (element_0 != null)
		{
			try
			{
				Parameter parameter = ((!bool_0) ? (element_0.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT) ?? element_0.get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM)) : (element_0.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH) ?? element_0.get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM)));
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					return Math.Round(parameter.AsDouble() * 304.8);
				}
				string[] array = (bool_0 ? new string[11]
				{
					"b", "Width", "B", "w", "Width/Diameter", "Be rong", "Rong", "Chieu rong", "b dam", "b cot",
					"b_beam"
				} : new string[10] { "h", "Height", "H", "d", "Chieu cao", "Cao", "h dam", "h cot", "Depth", "h_beam" });
				foreach (string name in array)
				{
					Parameter parameter2 = element_0.LookupParameter(name);
					if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double)
					{
						return Math.Round(parameter2.AsDouble() * 304.8);
					}
				}
				Match match = Regex.Match(element_0.Name, "(\\d+)\\s*[xX*×]\\s*(\\d+)");
				if (match.Success)
				{
					if (bool_0 && double.TryParse(match.Groups[1].Value, out var result))
					{
						return result;
					}
					if (!bool_0 && double.TryParse(match.Groups[2].Value, out var result2))
					{
						return result2;
					}
				}
			}
			catch
			{
			}
			return 0.0;
		}
		return 0.0;
	}

	public static FamilySymbol rt2Ld1SUEsH(Document document_0, double? nullable_0, double? nullable_1, string string_0)
	{
		List<FamilySymbol> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsElementType().Cast<FamilySymbol>()
			.ToList();
		if (list.Count != 0)
		{
			if (!string.IsNullOrEmpty(string_0))
			{
				FamilySymbol familySymbol = list.FirstOrDefault((FamilySymbol s) => s.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase) || s.Name.Contains(string_0));
				if (familySymbol != null)
				{
					return familySymbol;
				}
			}
			if (nullable_0.HasValue && nullable_1.HasValue && nullable_0 > 0.0 && nullable_1 > 0.0)
			{
				double num = ((nullable_0.Value > 5.0) ? nullable_0.Value : (nullable_0.Value * 1000.0));
				double num2 = ((nullable_1.Value > 5.0) ? nullable_1.Value : (nullable_1.Value * 1000.0));
				foreach (FamilySymbol item in list)
				{
					double num3 = Vp2Ldu0PEGW(item, bool_0: true);
					double num4 = Vp2Ldu0PEGW(item, bool_0: false);
					if (Math.Abs(num3 - num) < 5.0 && !(Math.Abs(num4 - num2) >= 5.0))
					{
						return item;
					}
				}
				FamilySymbol familySymbol2 = list.First();
				string name = $"{Math.Round(num)}x{Math.Round(num2)}";
				try
				{
					if (familySymbol2.Duplicate(name) is FamilySymbol familySymbol3)
					{
						fy1Ld5FXQwI(familySymbol3, num, num2);
						return familySymbol3;
					}
				}
				catch
				{
				}
			}
			return list.FirstOrDefault();
		}
		return null;
	}

	public static FamilySymbol jUvLd7aTnEa(Document document_0, double? nullable_0, double? nullable_1, string string_0)
	{
		List<FamilySymbol> list = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsElementType().Cast<FamilySymbol>()
			.ToList();
		if (list.Count != 0)
		{
			if (!string.IsNullOrEmpty(string_0))
			{
				FamilySymbol familySymbol = list.FirstOrDefault((FamilySymbol s) => s.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase) || s.Name.Contains(string_0));
				if (familySymbol != null)
				{
					return familySymbol;
				}
			}
			if (nullable_0.HasValue && nullable_1.HasValue && nullable_0 > 0.0 && nullable_1 > 0.0)
			{
				double num = ((nullable_0.Value > 5.0) ? nullable_0.Value : (nullable_0.Value * 1000.0));
				double num2 = ((nullable_1.Value > 5.0) ? nullable_1.Value : (nullable_1.Value * 1000.0));
				foreach (FamilySymbol item in list)
				{
					double num3 = Vp2Ldu0PEGW(item, bool_0: true);
					double num4 = Vp2Ldu0PEGW(item, bool_0: false);
					if (Math.Abs(num3 - num) < 5.0 && !(Math.Abs(num4 - num2) >= 5.0))
					{
						return item;
					}
				}
				FamilySymbol familySymbol2 = list.First();
				string name = $"{Math.Round(num)}x{Math.Round(num2)}";
				try
				{
					if (familySymbol2.Duplicate(name) is FamilySymbol familySymbol3)
					{
						fy1Ld5FXQwI(familySymbol3, num, num2);
						return familySymbol3;
					}
				}
				catch
				{
				}
			}
			return list.FirstOrDefault();
		}
		return null;
	}

	[McpToolAttribute("revit_create_shaft_opening", "Tao Lo mo Thong tang (Shaft Opening) xuyen qua cac tang", "{\"type\":\"object\",\"properties\":{\"points\":{\"type\":\"array\",\"items\":{\"type\":\"array\",\"items\":{\"type\":\"number\"}},\"description\":\"Toa do cac dinh da giac [[x1, y1], [x2, y2], ...] (m hoac mm)\"},\"base_level\":{\"type\":\"string\",\"description\":\"Ten tang bat dau (vd: 'Tang 1')\"},\"top_level\":{\"type\":\"string\",\"description\":\"Ten tang ket thuc (vd: 'Tang 3', 'Mai')\"},\"base_offset\":{\"type\":\"number\",\"description\":\"Offset chan lo mo (mm)\"},\"top_offset\":{\"type\":\"number\",\"description\":\"Offset dinh lo mo (mm)\"}},\"required\":[\"points\"]}", RequiresTransaction = true)]
	public static void V7MLdOBYTwD(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		if (!bakLd9J2s54(jobject_0, document_0, mcpToolResult_0))
		{
			WQ8Ldq3x709(jobject_0, object_1, document_0, mcpToolResult_0);
		}
	}

	private static void WQ8Ldq3x709(JObject jobject_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			if (jobject_0["points"] is JArray { Count: >=3 } jArray)
			{
				List<Level> list = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
					orderby l.Elevation
					select l).ToList();
				if (list.Count != 0)
				{
					JToken? jToken = jobject_0["base_level"];
					string eASP6CAfyvW = ((jToken != null) ? jToken.Value<string>() : null);
					JToken? jToken2 = jobject_0["top_level"];
					string VvkP6i6da0f = ((jToken2 == null) ? null : jToken2.Value<string>());
					Level level = null;
					if (!string.IsNullOrEmpty(eASP6CAfyvW))
					{
						level = list.FirstOrDefault((Level l) => l.Name.Equals(eASP6CAfyvW, StringComparison.OrdinalIgnoreCase) || l.Name.Contains(eASP6CAfyvW));
					}
					if (level == null)
					{
						level = list.First();
					}
					Level level2 = null;
					if (!string.IsNullOrEmpty(VvkP6i6da0f))
					{
						level2 = list.FirstOrDefault((Level l) => l.Name.Equals(VvkP6i6da0f, StringComparison.OrdinalIgnoreCase) || l.Name.Contains(VvkP6i6da0f));
					}
					if (level2 == null || level2.Id == level.Id)
					{
						level2 = list.Last();
					}
					List<XYZ> list2 = new List<XYZ>();
					foreach (JArray item in jArray)
					{
						double num = item[0].Value<double>();
						double num2 = item[1].Value<double>();
						if (!(Math.Abs(num) > 200.0) && Math.Abs(num2) <= 200.0)
						{
							num *= 1000.0;
							num2 *= 1000.0;
						}
						list2.Add(new XYZ(num / 304.8, num2 / 304.8, level.Elevation));
					}
					CurveArray curveArray = new CurveArray();
					for (int num3 = 0; num3 < list2.Count; num3++)
					{
						XYZ xYZ = list2[num3];
						XYZ xYZ2 = list2[(num3 + 1) % list2.Count];
						if (!xYZ.IsAlmostEqualTo(xYZ2))
						{
							curveArray.Append(Line.CreateBound(xYZ, xYZ2));
						}
					}
					Opening opening = document_0.Create.NewOpening(level, level2, curveArray);
					if (opening == null)
					{
						mcpToolResult_0.Error = "Revit khong the tao Shaft Opening.";
						return;
					}
					JToken? jToken3 = jobject_0["base_offset"];
					double value = ((jToken3 == null) ? 0.0 : jToken3.Value<double>()) / 304.8;
					JToken? jToken4 = jobject_0["top_offset"];
					double value2 = ((jToken4 != null) ? jToken4.Value<double>() : 0.0) / 304.8;
					try
					{
						if (!(Math.Abs(value) <= 0.0001))
						{
							((Element)opening).get_Parameter(BuiltInParameter.WALL_BASE_OFFSET)?.Set(value);
						}
						if (Math.Abs(value2) > 0.0001)
						{
							((Element)opening).get_Parameter(BuiltInParameter.WALL_TOP_OFFSET)?.Set(value2);
						}
					}
					catch
					{
					}
					mcpToolResult_0.Data["id"] = opening.Id.bqynAg4Pog4();
					mcpToolResult_0.Data["message"] = $"Tao Lo mo Thong tang thanh cong tu {level.Name} den {level2.Name}.";
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Khong tim thay Level nao trong du an.";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Lo mo bat buoc phai co it nhat 3 diem de tao duong bao khep kin.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Shaft Opening: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_delete_elements", "Xoa cac cau kien trong mo hinh Revit theo Element IDs hoac theo Category va Scope", "{\"type\":\"object\",\"properties\":{\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"category\":{\"type\":\"string\",\"description\":\"'column', 'beam', 'floor', 'wall', 'rebar', 'dimension', 'all'\"},\"scope\":{\"type\":\"string\",\"description\":\"'selected', 'active_view', 'all'\"}},\"required\":[]}", RequiresTransaction = true)]
	public static void hw9LdgyRI8B(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<ElementId> list = new List<ElementId>();
			if (((JObject)object_1)["element_ids"] != null && ((JObject)object_1)["element_ids"] is JArray { Count: >0 } jArray)
			{
				foreach (JToken item in jArray)
				{
					list.Add(ElementIdCompat.KSInAEUoaV8(item.Value<int>()));
				}
			}
			else
			{
				string text = (((JToken)object_1).Value<string>((object)"category") ?? string.Empty).ToLowerInvariant();
				string text2 = (((JToken)object_1).Value<string>((object)"scope") ?? "active_view").ToLowerInvariant();
				BuiltInCategory? builtInCategory = null;
				if (text.Contains("col"))
				{
					builtInCategory = BuiltInCategory.OST_StructuralColumns;
				}
				else if (text.Contains("beam") || text.Contains("framing"))
				{
					builtInCategory = BuiltInCategory.OST_StructuralFraming;
				}
				else if (!text.Contains("floor") && !text.Contains("slab"))
				{
					if (!text.Contains("wall"))
					{
						if (text.Contains("rebar"))
						{
							builtInCategory = BuiltInCategory.OST_Rebar;
						}
						else if (text.Contains("dim"))
						{
							builtInCategory = BuiltInCategory.OST_Dimensions;
						}
					}
					else
					{
						builtInCategory = BuiltInCategory.OST_Walls;
					}
				}
				else
				{
					builtInCategory = BuiltInCategory.OST_Floors;
				}
				FilteredElementCollector filteredElementCollector = ((text2 == "active_view" && document_0.ActiveView != null) ? new FilteredElementCollector(document_0, document_0.ActiveView.Id) : new FilteredElementCollector(document_0));
				filteredElementCollector = (builtInCategory.HasValue ? filteredElementCollector.OfCategory(builtInCategory.Value).WhereElementIsNotElementType() : filteredElementCollector.WhereElementIsNotElementType());
				list = filteredElementCollector.ToElementIds().ToList();
			}
			if (list.Count == 0)
			{
				mcpToolResult_0.Data["message"] = "Khong co phan tu nao phu hop de xoa.";
				mcpToolResult_0.Success = true;
				return;
			}
			ICollection<ElementId> collection = document_0.Delete(list);
			mcpToolResult_0.Data["deleted_count"] = collection.Count;
			mcpToolResult_0.Data["message"] = $"Da xoa thanh cong {collection.Count} phan tu.";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi xoa phan tu: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_get_view_elements_spatial", "Trich xuat toa do hinh hoc 2D/3D (tam, BoundingBox, chieu dai, tiet dien, goc xoay) cua cac cau kien trong View phuc vu Auto Dim/Rebar ma khong bi de net.", "{\"type\":\"object\",\"properties\":{\"category\":{\"type\":\"string\",\"description\":\"'column', 'beam', 'foundation', 'floor', 'wall', 'grid', 'all'\"},\"scope\":{\"type\":\"string\",\"description\":\"'active_view' (mac dinh) hoac 'selected'\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[]}")]
	public static void IXFLdaxQECx(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string text = (((JToken)object_1).Value<string>((object)"category") ?? "all").ToLowerInvariant();
			string text2 = (((JToken)object_1).Value<string>((object)"scope") ?? "active_view").ToLowerInvariant();
			View view = McpUnitHelper.kqXLKeHpk57((JObject)object_1, document_0);
			object obj;
			object obj2;
			if (uiapplication_0 != null)
			{
				obj = uiapplication_0.ActiveUIDocument;
				if (obj != null)
				{
					obj2 = ((UIDocument)obj).Selection?.GetElementIds();
					goto IL_0051;
				}
			}
			else
			{
				obj = null;
			}
			obj2 = null;
			goto IL_0051;
			IL_0051:
			ICollection<ElementId> collection = (ICollection<ElementId>)obj2;
			List<Element> list = new List<Element>();
			if (!(text2 == "selected") || collection == null || collection.Count <= 0)
			{
				if (view != null)
				{
					FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0, view.Id).WhereElementIsNotElementType();
					if (!text.Contains("col"))
					{
						if (text.Contains("beam"))
						{
							filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralFraming);
						}
						else if (text.Contains("foundation") || text.Contains("footing"))
						{
							filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralFoundation);
						}
						else if (text.Contains("floor") || text.Contains("slab"))
						{
							filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_Floors);
						}
						else if (!text.Contains("wall"))
						{
							if (text.Contains("grid"))
							{
								filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_Grids);
							}
						}
						else
						{
							filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_Walls);
						}
					}
					else
					{
						filteredElementCollector = filteredElementCollector.OfCategory(BuiltInCategory.OST_StructuralColumns);
					}
					list = filteredElementCollector.ToList();
				}
			}
			else
			{
				foreach (ElementId item in collection)
				{
					Element element = document_0.GetElement(item);
					if (element != null && element.Category != null)
					{
						list.Add(element);
					}
				}
			}
			JArray jArray = new JArray();
			foreach (Element item2 in list)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox(view) ?? item2.get_BoundingBox((View)null);
					XYZ xYZ = XYZ.Zero;
					double num = 0.0;
					double num2 = 0.0;
					double num3 = 0.0;
					double num4 = 0.0;
					if (boundingBoxXYZ != null)
					{
						xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
						num = Math.Round((boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8);
						num2 = Math.Round((boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8);
					}
					if (item2 is FamilyInstance familyInstance)
					{
						if (familyInstance.Location is LocationPoint locationPoint)
						{
							xYZ = locationPoint.Point;
							num4 = Math.Round(locationPoint.Rotation * 180.0 / Math.PI, 1);
						}
						else if (familyInstance.Location is LocationCurve locationCurve)
						{
							xYZ = (locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) * 0.5;
							num3 = Math.Round(locationCurve.Curve.Length * 304.8);
						}
						if (familyInstance.Symbol != null)
						{
							double num5 = Vp2Ldu0PEGW(familyInstance.Symbol, bool_0: true);
							double num6 = Vp2Ldu0PEGW(familyInstance.Symbol, bool_0: false);
							if (num5 > 0.0)
							{
								num = num5;
							}
							if (num6 > 0.0)
							{
								num2 = num6;
							}
						}
					}
					Parameter parameter = item2.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					object obj3;
					if (parameter != null)
					{
						obj3 = parameter.AsString();
						if (obj3 != null)
						{
							goto IL_01d3;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = string.Empty;
					goto IL_01d3;
					IL_0214:
					JObject jObject;
					object obj4;
					jObject["category"] = (string?)obj4;
					jObject["name"] = item2.Name;
					string text3;
					jObject["mark"] = text3;
					jObject["center_x"] = Math.Round(xYZ.X * 304.8, 1);
					jObject["center_y"] = Math.Round(xYZ.Y * 304.8, 1);
					jObject["center_z"] = Math.Round(xYZ.Z * 304.8, 1);
					jObject["width"] = num;
					jObject["height"] = num2;
					jObject["length"] = num3;
					jObject["rotation_deg"] = num4;
					JObject jObject2 = jObject;
					if (boundingBoxXYZ != null)
					{
						jObject2["bbox_min_x"] = Math.Round(boundingBoxXYZ.Min.X * 304.8, 1);
						jObject2["bbox_min_y"] = Math.Round(boundingBoxXYZ.Min.Y * 304.8, 1);
						jObject2["bbox_max_x"] = Math.Round(boundingBoxXYZ.Max.X * 304.8, 1);
						jObject2["bbox_max_y"] = Math.Round(boundingBoxXYZ.Max.Y * 304.8, 1);
					}
					jArray.Add(jObject2);
					continue;
					IL_01d3:
					text3 = (string)obj3;
					jObject = new JObject { ["id"] = item2.Id.bqynAg4Pog4() };
					Category category = item2.Category;
					if (category != null)
					{
						obj4 = category.Name;
						if (obj4 != null)
						{
							goto IL_0214;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "Khac";
					goto IL_0214;
				}
				catch
				{
				}
			}
			mcpToolResult_0.Data["total_count"] = jArray.Count;
			mcpToolResult_0.Data["elements"] = jArray;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi doc toa do khong gian: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_move_element", "Dich chuyen cau kien trong Revit theo khoang cach dx, dy, dz (don vi mm).", "{\"type\":\"object\",\"properties\":{\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId can dich chuyen. Neu trong se lay cac cau kien dang chon\"},\"element_id\":{\"type\":\"integer\"},\"elementId\":{\"type\":\"integer\"},\"dx\":{\"type\":\"number\",\"description\":\"Khoang cach dich theo X (mm), vi du: 200 hoac -150\"},\"dy\":{\"type\":\"number\",\"description\":\"Khoang cach dich theo Y (mm), vi du: 300 hoac -200\"},\"dz\":{\"type\":\"number\",\"description\":\"Khoang cach dich theo Z (mm), mac dinh: 0\"}},\"required\":[\"dx\",\"dy\"]}", RequiresTransaction = true)]
	public static void nPsLdKpkZA4(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JToken? jToken = jobject_0["dx"];
			double num = ((jToken == null) ? 0.0 : jToken.Value<double>());
			JToken? jToken2 = jobject_0["dy"];
			double num2 = ((jToken2 != null) ? jToken2.Value<double>() : 0.0);
			JToken? jToken3 = jobject_0["dz"];
			double num3 = ((jToken3 != null) ? jToken3.Value<double>() : 0.0);
			XYZ xYZ = new XYZ(num / 304.8, num2 / 304.8, num3 / 304.8);
			if (xYZ.IsAlmostEqualTo(XYZ.Zero))
			{
				mcpToolResult_0.Error = "Khoang cach dich chuyen bang 0.";
				return;
			}
			List<ElementId> list = new List<ElementId>();
			if (jobject_0["element_ids"] is JArray { Count: >0 } jArray)
			{
				foreach (JToken item in jArray)
				{
					list.Add(ElementIdCompat.KSInAEUoaV8(item.Value<int>()));
				}
			}
			else if (jobject_0["element_id"] != null)
			{
				list.Add(ElementIdCompat.KSInAEUoaV8(jobject_0["element_id"].Value<int>()));
			}
			else if (jobject_0["elementId"] != null)
			{
				list.Add(ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>()));
			}
			else
			{
				ICollection<ElementId> collection = uiapplication_0?.ActiveUIDocument?.Selection?.GetElementIds();
				if (collection != null && collection.Count > 0)
				{
					list.AddRange(collection);
				}
			}
			if (list.Count != 0)
			{
				foreach (ElementId item2 in list)
				{
					Element element = document_0.GetElement(item2);
					if (element != null && element.Pinned)
					{
						try
						{
							element.Pinned = false;
						}
						catch
						{
						}
					}
				}
				ElementTransformUtils.MoveElements(document_0, list, xYZ);
				mcpToolResult_0.Data["moved_count"] = list.Count;
				mcpToolResult_0.Data["dx_mm"] = num;
				mcpToolResult_0.Data["dy_mm"] = num2;
				mcpToolResult_0.Data["dz_mm"] = num3;
				mcpToolResult_0.Data["message"] = $"Da dich chuyen thanh cong {list.Count} cau kien (dX={num}mm, dY={num2}mm, dZ={num3}mm).";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Vui long chon it nhat 1 cau kien hoac truyen danh sach element_ids de dich chuyen.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi dich chuyen cau kien: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_rotate_element", "Xoay cau kien quanh truc dung (Z) di qua tam mot goc theta (do).", "{\"type\":\"object\",\"properties\":{\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId can xoay. Neu trong se lay cac cau kien dang chon\"},\"element_id\":{\"type\":\"integer\"},\"elementId\":{\"type\":\"integer\"},\"angle_deg\":{\"type\":\"number\",\"description\":\"Goc xoay tinh bang do (deg), vi du: 90, 45, 180\"},\"angleDegrees\":{\"type\":\"number\",\"description\":\"Alias cho angle_deg\"}},\"required\":[]}", RequiresTransaction = true)]
	public static void nS6LdE4h0cm(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			JToken? jToken = jobject_0["angle_deg"];
			if (jToken != null)
			{
				if (jToken == null)
				{
					goto IL_0019;
				}
			}
			else
			{
				jToken = jobject_0["angleDegrees"];
				if (jToken == null)
				{
					goto IL_0019;
				}
			}
			double num = jToken.Value<double>();
			goto IL_0023;
			IL_0023:
			double num2 = num;
			if (Math.Abs(num2) >= 0.001)
			{
				double angle = num2 * Math.PI / 180.0;
				List<ElementId> list = new List<ElementId>();
				if (!(jobject_0["element_ids"] is JArray { Count: >0 } jArray))
				{
					if (jobject_0["element_id"] == null)
					{
						if (jobject_0["elementId"] == null)
						{
							ICollection<ElementId> collection = uiapplication_0?.ActiveUIDocument?.Selection?.GetElementIds();
							if (collection != null && collection.Count > 0)
							{
								list.AddRange(collection);
							}
						}
						else
						{
							list.Add(ElementIdCompat.KSInAEUoaV8(jobject_0["elementId"].Value<int>()));
						}
					}
					else
					{
						list.Add(ElementIdCompat.KSInAEUoaV8(jobject_0["element_id"].Value<int>()));
					}
				}
				else
				{
					foreach (JToken item in jArray)
					{
						list.Add(ElementIdCompat.KSInAEUoaV8(item.Value<int>()));
					}
				}
				if (list.Count == 0)
				{
					mcpToolResult_0.Error = "Vui long chon it nhat 1 cau kien hoac truyen danh sach element_ids de xoay.";
					return;
				}
				int num3 = 0;
				foreach (ElementId item2 in list)
				{
					Element element = document_0.GetElement(item2);
					if (element == null)
					{
						continue;
					}
					if (element.Pinned)
					{
						try
						{
							element.Pinned = false;
						}
						catch
						{
						}
					}
					XYZ xYZ = XYZ.Zero;
					if (!(element.Location is LocationPoint locationPoint))
					{
						if (!(element.Location is LocationCurve locationCurve))
						{
							BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null) ?? element.get_BoundingBox(document_0.ActiveView);
							if (boundingBoxXYZ != null)
							{
								xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
							}
						}
						else
						{
							xYZ = (locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) * 0.5;
						}
					}
					else
					{
						xYZ = locationPoint.Point;
					}
					Line axis = Line.CreateBound(xYZ, xYZ + XYZ.BasisZ);
					try
					{
						ElementTransformUtils.RotateElement(document_0, item2, axis, angle);
						num3++;
					}
					catch
					{
					}
				}
				mcpToolResult_0.Data["rotated_count"] = num3;
				mcpToolResult_0.Data["angle_deg"] = num2;
				mcpToolResult_0.Data["message"] = $"Da xoay thanh cong {num3} cau kien mot goc {num2} do.";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Goc xoay qua nho hoac bang 0.";
			}
			return;
			IL_0019:
			num = 0.0;
			goto IL_0023;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi xoay cau kien: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_copy_element", "Sao chep cau kien theo khoang cach dx, dy, dz (mm) hoac sao chep len cac tang (target_level_names).", "{\"type\":\"object\",\"properties\":{\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"Danh sach ElementId can copy. Neu trong se lay cac cau kien dang chon\"},\"dx\":{\"type\":\"number\",\"description\":\"Khoang cach copy theo X (mm)\"},\"dy\":{\"type\":\"number\",\"description\":\"Khoang cach copy theo Y (mm)\"},\"dz\":{\"type\":\"number\",\"description\":\"Khoang cach copy theo Z (mm)\"},\"target_level_names\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"Danh sach ten tang can copy len (vi du: ['Tang 2', 'Tang 3'])\"}},\"required\":[]}", RequiresTransaction = true)]
	public static void LUwLd4ArlW9(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		JArray jArray2 = null;
		try
		{
			List<ElementId> list = new List<ElementId>();
			if (!(jobject_0["element_ids"] is JArray { Count: >0 } jArray))
			{
				ICollection<ElementId> collection = uiapplication_0?.ActiveUIDocument?.Selection?.GetElementIds();
				if (collection != null && collection.Count > 0)
				{
					list.AddRange(collection);
				}
			}
			else
			{
				foreach (JToken item in jArray)
				{
					list.Add(ElementIdCompat.KSInAEUoaV8(item.Value<int>()));
				}
			}
			List<int> list2;
			List<Level> source;
			Level level;
			object obj2;
			if (list.Count != 0)
			{
				list2 = new List<int>();
				if ((jArray2 = jobject_0["target_level_names"] as JArray) == null || !(jArray2.Count > 0))
				{
					JToken? jToken = jobject_0["dx"];
					double num = ((jToken == null) ? 0.0 : jToken.Value<double>());
					JToken? jToken2 = jobject_0["dy"];
					double num2 = ((jToken2 == null) ? 0.0 : jToken2.Value<double>());
					JToken? jToken3 = jobject_0["dz"];
					XYZ translation = new XYZ(z: ((jToken3 != null) ? jToken3.Value<double>() : 0.0) / 304.8, x: num / 304.8, y: num2 / 304.8);
					foreach (ElementId item2 in ElementTransformUtils.CopyElements(document_0, list, translation))
					{
						list2.Add(item2.bqynAg4Pog4());
					}
					goto IL_0133;
				}
				source = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().ToList();
				level = null;
				Element element = document_0.GetElement(list[0]);
				if (element != null)
				{
					ElementId levelId = element.LevelId;
					if (levelId != null && levelId != ElementId.InvalidElementId)
					{
						level = document_0.GetElement(levelId) as Level;
					}
				}
				if (level != null)
				{
					goto IL_020c;
				}
				ViewPlan obj = document_0.ActiveView as ViewPlan;
				if (obj == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = obj.GenLevel;
					if (obj2 != null)
					{
						goto IL_037e;
					}
				}
				obj2 = source.OrderBy((Level l) => l.Elevation).FirstOrDefault();
				goto IL_037e;
			}
			mcpToolResult_0.Error = "Vui long chon it nhat 1 cau kien de sao chep.";
			return;
			IL_020c:
			foreach (JToken item3 in jArray2)
			{
				string USgP6lxnZuH = item3.Value<string>();
				Level level2 = source.FirstOrDefault((Level l) => l.Name.Equals(USgP6lxnZuH, StringComparison.OrdinalIgnoreCase) || l.Name.Contains(USgP6lxnZuH));
				if (level2 == null || level == null || !(level2.Id != level.Id))
				{
					continue;
				}
				double z = level2.Elevation - level.Elevation;
				foreach (ElementId item4 in ElementTransformUtils.CopyElements(document_0, list, new XYZ(0.0, 0.0, z)))
				{
					list2.Add(item4.bqynAg4Pog4());
				}
			}
			goto IL_0133;
			IL_0133:
			mcpToolResult_0.Data["created_count"] = list2.Count;
			mcpToolResult_0.Data["created_ids"] = JArray.FromObject(list2);
			mcpToolResult_0.Data["message"] = $"Da sao chep thanh cong {list2.Count} phan tu moi.";
			mcpToolResult_0.Success = true;
			return;
			IL_037e:
			level = (Level)obj2;
			goto IL_020c;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi sao chep cau kien: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_mirror_element", "Lay doi xung cau kien qua truc luoi (Grid) hoac mat phang qua 2 diem.", "{\"type\":\"object\",\"properties\":{\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"grid_name\":{\"type\":\"string\",\"description\":\"Ten luoi truc lam truc doi xung (vi du: 'A', '1')\"},\"p1_x\":{\"type\":\"number\"},\"p1_y\":{\"type\":\"number\"},\"p2_x\":{\"type\":\"number\"},\"p2_y\":{\"type\":\"number\"},\"copy\":{\"type\":\"boolean\",\"description\":\"Sao chep giu lai goc (mac dinh: true)\"}},\"required\":[]}", RequiresTransaction = true)]
	public static void CHTLdoirWmL(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			List<ElementId> list = new List<ElementId>();
			if (!(jobject_0["element_ids"] is JArray { Count: >0 } jArray))
			{
				ICollection<ElementId> collection = uiapplication_0?.ActiveUIDocument?.Selection?.GetElementIds();
				if (collection != null && collection.Count > 0)
				{
					list.AddRange(collection);
				}
			}
			else
			{
				foreach (JToken item in jArray)
				{
					list.Add(ElementIdCompat.KSInAEUoaV8(item.Value<int>()));
				}
			}
			if (list.Count != 0)
			{
				JToken? jToken = jobject_0["copy"];
				bool flag = jToken == null || jToken.Value<bool>();
				Plane plane = null;
				JToken? jToken2 = jobject_0["grid_name"];
				string tj7P69AjB2A = ((jToken2 == null) ? null : jToken2.Value<string>());
				if (!string.IsNullOrEmpty(tj7P69AjB2A))
				{
					Grid grid = new FilteredElementCollector(document_0).OfClass(typeof(Grid)).Cast<Grid>().FirstOrDefault((Grid g) => g.Name.Equals(tj7P69AjB2A, StringComparison.OrdinalIgnoreCase) || g.Name.Contains(tj7P69AjB2A));
					if (grid != null && grid.Curve is Line line)
					{
						plane = Plane.CreateByNormalAndOrigin(line.Direction.Normalize().CrossProduct(XYZ.BasisZ).Normalize(), line.GetEndPoint(0));
					}
				}
				if (plane == null && jobject_0["p1_x"] != null && jobject_0["p1_y"] != null && jobject_0["p2_x"] != null && jobject_0["p2_y"] != null)
				{
					XYZ xYZ = new XYZ(jobject_0["p1_x"].Value<double>() / 304.8, jobject_0["p1_y"].Value<double>() / 304.8, 0.0);
					plane = Plane.CreateByNormalAndOrigin((new XYZ(jobject_0["p2_x"].Value<double>() / 304.8, jobject_0["p2_y"].Value<double>() / 304.8, 0.0) - xYZ).Normalize().CrossProduct(XYZ.BasisZ).Normalize(), xYZ);
				}
				if (plane != null)
				{
					ElementTransformUtils.MirrorElements(document_0, list, plane, flag);
					mcpToolResult_0.Data["mirrored_count"] = list.Count;
					mcpToolResult_0.Data["copied"] = flag;
					mcpToolResult_0.Data["message"] = $"Da lay doi xung {list.Count} cau kien thanh cong.";
					mcpToolResult_0.Success = true;
				}
				else
				{
					mcpToolResult_0.Error = "Chua xac dinh duoc truc doi xung (vui long nhap grid_name hoac toa do p1, p2).";
				}
			}
			else
			{
				mcpToolResult_0.Error = "Vui long chon it nhat 1 cau kien de lay doi xung.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi lay doi xung: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_join_geometry", "Noi hinh hoc (Join Geometry) giua 2 phan tu hoac tu dong join Dam - Cot - San trong View (mac dinh Active View) de tru be tong chinh xac.", "{\"type\":\"object\",\"properties\":{\"element1_id\":{\"type\":\"integer\"},\"element2_id\":{\"type\":\"integer\"},\"scope\":{\"type\":\"string\",\"description\":\"'specified' (2 phan tu cu the), 'active_view' (tu dong join trong view), 'selected' (cac phan tu dang chon)\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[]}", RequiresTransaction = true)]
	public static void FqdLdkRBK7Q(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string text = (((JToken)object_1).Value<string>((object)"scope") ?? "specified").ToLowerInvariant();
			int num = 0;
			if (text == "specified" && ((JObject)object_1)["element1_id"] != null && ((JObject)object_1)["element2_id"] != null)
			{
				Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(((JObject)object_1)["element1_id"].Value<int>()));
				Element element2 = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(((JObject)object_1)["element2_id"].Value<int>()));
				if (element != null && element2 != null && !JoinGeometryUtils.AreElementsJoined(document_0, element, element2))
				{
					JoinGeometryUtils.JoinGeometry(document_0, element, element2);
					num++;
				}
				goto IL_04a9;
			}
			View view = McpUnitHelper.kqXLKeHpk57((JObject)object_1, document_0);
			object obj;
			if (!(text == "selected"))
			{
				obj = ((view == null) ? new List<Element>() : new FilteredElementCollector(document_0, view.Id).WhereElementIsNotElementType().ToList());
			}
			else
			{
				if (uiapplication_0 == null)
				{
					obj = null;
				}
				else
				{
					UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
					if (activeUIDocument == null)
					{
						obj = null;
					}
					else
					{
						Selection selection = activeUIDocument.Selection;
						if (selection == null)
						{
							obj = null;
						}
						else
						{
							ICollection<ElementId> elementIds = selection.GetElementIds();
							if (elementIds != null)
							{
								obj = (from x in elementIds.Select(document_0.GetElement)
									where x != null
									select x).ToList();
								if (obj != null)
								{
									goto IL_0373;
								}
							}
							else
							{
								obj = null;
							}
						}
					}
				}
				obj = new List<Element>();
			}
			goto IL_0373;
			IL_0373:
			List<Element> list = ((IEnumerable<Element>)obj).Where((Element e) =>
			{
				Category category = e.Category;
				return category != null && category.Id?.bqynAg4Pog4() == -2001330;
			}).ToList();
			List<Element> list2 = ((IEnumerable<Element>)obj).Where((Element e) =>
			{
				Category category = e.Category;
				return category != null && category.Id?.bqynAg4Pog4() == -2001320;
			}).ToList();
			List<Element> list3 = ((IEnumerable<Element>)obj).Where((Element e) =>
			{
				Category category = e.Category;
				return category != null && category.Id?.bqynAg4Pog4() == -2000032;
			}).ToList();
			foreach (Element item in list)
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				foreach (Element item2 in list2)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 == null || !(boundingBoxXYZ.Min.X <= boundingBoxXYZ2.Max.X) || !(boundingBoxXYZ.Max.X >= boundingBoxXYZ2.Min.X) || !(boundingBoxXYZ.Min.Y <= boundingBoxXYZ2.Max.Y) || !(boundingBoxXYZ.Max.Y >= boundingBoxXYZ2.Min.Y) || !(boundingBoxXYZ.Min.Z <= boundingBoxXYZ2.Max.Z) || !(boundingBoxXYZ.Max.Z >= boundingBoxXYZ2.Min.Z))
					{
						continue;
					}
					try
					{
						if (!JoinGeometryUtils.AreElementsJoined(document_0, item, item2))
						{
							JoinGeometryUtils.JoinGeometry(document_0, item, item2);
							num++;
						}
					}
					catch
					{
					}
				}
			}
			foreach (Element item3 in list2)
			{
				BoundingBoxXYZ boundingBoxXYZ3 = item3.get_BoundingBox((View)null);
				if (boundingBoxXYZ3 == null)
				{
					continue;
				}
				foreach (Element item4 in list3)
				{
					BoundingBoxXYZ boundingBoxXYZ4 = item4.get_BoundingBox((View)null);
					if (boundingBoxXYZ4 == null || !(boundingBoxXYZ3.Min.X <= boundingBoxXYZ4.Max.X) || !(boundingBoxXYZ3.Max.X >= boundingBoxXYZ4.Min.X) || !(boundingBoxXYZ3.Min.Y <= boundingBoxXYZ4.Max.Y) || !(boundingBoxXYZ3.Max.Y >= boundingBoxXYZ4.Min.Y) || !(boundingBoxXYZ3.Min.Z <= boundingBoxXYZ4.Max.Z) || !(boundingBoxXYZ3.Max.Z >= boundingBoxXYZ4.Min.Z))
					{
						continue;
					}
					try
					{
						if (!JoinGeometryUtils.AreElementsJoined(document_0, item4, item3))
						{
							JoinGeometryUtils.JoinGeometry(document_0, item4, item3);
							num++;
						}
					}
					catch
					{
					}
				}
			}
			goto IL_04a9;
			IL_04a9:
			mcpToolResult_0.Data["joined_count"] = num;
			mcpToolResult_0.Data["message"] = $"Da thuc hien Join Geometry thanh cong cho {num} cap cau kien.";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi Join Geometry: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_unjoin_geometry", "Tach lien ket hinh hoc (Unjoin Geometry) giua 2 phan tu hoac cac phan tu dang chon / trong View.", "{\"type\":\"object\",\"properties\":{\"element1_id\":{\"type\":\"integer\"},\"element2_id\":{\"type\":\"integer\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[]}", RequiresTransaction = true)]
	public static void nMbLdA8Qp9i(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int num = 0;
			if (jobject_0["element1_id"] != null && jobject_0["element2_id"] != null)
			{
				Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(jobject_0["element1_id"].Value<int>()));
				Element element2 = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(jobject_0["element2_id"].Value<int>()));
				if (element != null && element2 != null && JoinGeometryUtils.AreElementsJoined(document_0, element, element2))
				{
					JoinGeometryUtils.UnjoinGeometry(document_0, element, element2);
					num++;
				}
			}
			else
			{
				View view = McpUnitHelper.kqXLKeHpk57(jobject_0, document_0);
				ICollection<ElementId> collection = uiapplication_0?.ActiveUIDocument?.Selection?.GetElementIds();
				List<Element> list;
				if (collection != null && collection.Count >= 2)
				{
					list = (from x in collection.Select(document_0.GetElement)
						where x != null
						select x).ToList();
				}
				else
				{
					list = (((jobject_0["view_id"] != null || jobject_0["viewId"] != null) && view != null) ? new FilteredElementCollector(document_0, view.Id).WhereElementIsNotElementType().ToList() : new List<Element>());
				}
				if (list.Count >= 2)
				{
					for (int num2 = 0; num2 < list.Count; num2++)
					{
						for (int num3 = num2 + 1; num3 < list.Count; num3++)
						{
							try
							{
								if (JoinGeometryUtils.AreElementsJoined(document_0, list[num2], list[num3]))
								{
									JoinGeometryUtils.UnjoinGeometry(document_0, list[num2], list[num3]);
									num++;
								}
							}
							catch
							{
							}
						}
					}
				}
			}
			mcpToolResult_0.Data["unjoined_count"] = num;
			mcpToolResult_0.Data["message"] = $"Da tach (Unjoin) thanh cong {num} cap cau kien.";
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi Unjoin Geometry: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_align_elements", "Can chinh vi tri (Align) giua 2 cau kien theo mep hoac tim.", "{\"type\":\"object\",\"properties\":{\"reference_element_id\":{\"type\":\"integer\",\"description\":\"ElementId cua cau kien moc lam chuan\"},\"target_element_id\":{\"type\":\"integer\",\"description\":\"ElementId cua cau kien can dich chuyen den khop\"},\"alignment_type\":{\"type\":\"string\",\"description\":\"'center_x', 'center_y', 'min_x', 'max_x', 'min_y', 'max_y', 'top_z', 'bottom_z'\"}},\"required\":[\"reference_element_id\",\"target_element_id\"]}", RequiresTransaction = true)]
	public static void G1bLdFYsbfB(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			int int_ = ((JObject)object_1)["reference_element_id"].Value<int>();
			int int_2 = ((JObject)object_1)["target_element_id"].Value<int>();
			string text = (((JToken)object_1).Value<string>((object)"alignment_type") ?? "center_x").ToLowerInvariant();
			Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_));
			Element element2 = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_2));
			if (element == null || element2 == null)
			{
				mcpToolResult_0.Error = "Khong tim thay Reference Element hoac Target Element.";
				return;
			}
			BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null) ?? element.get_BoundingBox(document_0.ActiveView);
			BoundingBoxXYZ boundingBoxXYZ2 = element2.get_BoundingBox((View)null) ?? element2.get_BoundingBox(document_0.ActiveView);
			if (boundingBoxXYZ != null && boundingBoxXYZ2 != null)
			{
				XYZ xYZ = XYZ.Zero;
				switch (text)
				{
				case "center_x":
				{
					double num3 = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5;
					double num4 = (boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) * 0.5;
					xYZ = new XYZ(num3 - num4, 0.0, 0.0);
					break;
				}
				case "center_y":
				{
					double num = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5;
					double num2 = (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) * 0.5;
					xYZ = new XYZ(0.0, num - num2, 0.0);
					break;
				}
				case "min_y":
					xYZ = new XYZ(0.0, boundingBoxXYZ.Min.Y - boundingBoxXYZ2.Min.Y, 0.0);
					break;
				case "max_y":
					xYZ = new XYZ(0.0, boundingBoxXYZ.Max.Y - boundingBoxXYZ2.Max.Y, 0.0);
					break;
				case "max_x":
					xYZ = new XYZ(boundingBoxXYZ.Max.X - boundingBoxXYZ2.Max.X, 0.0, 0.0);
					break;
				case "min_x":
					xYZ = new XYZ(boundingBoxXYZ.Min.X - boundingBoxXYZ2.Min.X, 0.0, 0.0);
					break;
				case "bottom_z":
					xYZ = new XYZ(0.0, 0.0, boundingBoxXYZ.Min.Z - boundingBoxXYZ2.Min.Z);
					break;
				case "top_z":
					xYZ = new XYZ(0.0, 0.0, boundingBoxXYZ.Max.Z - boundingBoxXYZ2.Max.Z);
					break;
				}
				if (element2.Pinned)
				{
					try
					{
						element2.Pinned = false;
					}
					catch
					{
					}
				}
				ElementTransformUtils.MoveElement(document_0, element2.Id, xYZ);
				mcpToolResult_0.Data["delta_x_mm"] = Math.Round(xYZ.X * 304.8, 1);
				mcpToolResult_0.Data["delta_y_mm"] = Math.Round(xYZ.Y * 304.8, 1);
				mcpToolResult_0.Data["delta_z_mm"] = Math.Round(xYZ.Z * 304.8, 1);
				mcpToolResult_0.Data["message"] = $"Da can chinh vi tri (Align {text}) thanh cong cho cau kien {element2.Name}.";
				mcpToolResult_0.Success = true;
			}
			else
			{
				mcpToolResult_0.Error = "Khong the lay BoundingBox cua cau kien.";
			}
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi Align cau kien: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_isolate_elements", "Tam thoi co lap (Isolate), an (Hide) hoac Reset hien thi cac cau kien trong View (mac dinh Active View).", "{\"type\":\"object\",\"properties\":{\"element_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"elementIds\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"category\":{\"type\":\"string\",\"description\":\"'column', 'beam', 'floor', 'wall', 'rebar', 'foundation'\"},\"action\":{\"type\":\"string\",\"description\":\"'isolate' (co lap), 'hide' (an), 'reset' (khoi phuc hien thi binh thuong)\"},\"view_id\":{\"type\":\"integer\",\"description\":\"ID View muc tieu (tuy chon, mac dinh ActiveView)\"}},\"required\":[]}", RequiresTransaction = true)]
	public static void RGHLdYjbfPx(object object_1, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string text = (((JToken)object_1).Value<string>((object)"action") ?? "isolate").ToLowerInvariant();
			View view = McpUnitHelper.kqXLKeHpk57((JObject)object_1, document_0);
			if (view == null)
			{
				mcpToolResult_0.Error = "Khong tim thay View muc tieu.";
				return;
			}
			if (text == "reset")
			{
				if (view.IsInTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate))
				{
					view.DisableTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate);
				}
				mcpToolResult_0.Data["message"] = "Da khoi phuc trang thai hien thi binh thuong cua View.";
				mcpToolResult_0.Success = true;
				return;
			}
			List<ElementId> list = new List<ElementId>();
			JArray jArray = (((JObject)object_1)["element_ids"] as JArray) ?? (((JObject)object_1)["elementIds"] as JArray);
			if (jArray != null && jArray.Count > 0)
			{
				foreach (JToken item in jArray)
				{
					list.Add(ElementIdCompat.KSInAEUoaV8(item.Value<int>()));
				}
			}
			else
			{
				string text2 = (((JToken)object_1).Value<string>((object)"category") ?? string.Empty).ToLowerInvariant();
				if (string.IsNullOrEmpty(text2))
				{
					ICollection<ElementId> collection = uiapplication_0?.ActiveUIDocument?.Selection?.GetElementIds();
					if (collection != null && collection.Count > 0)
					{
						list.AddRange(collection);
					}
				}
				else
				{
					BuiltInCategory? builtInCategory = null;
					if (!text2.Contains("col"))
					{
						if (text2.Contains("beam") || text2.Contains("framing"))
						{
							builtInCategory = BuiltInCategory.OST_StructuralFraming;
						}
						else if (text2.Contains("floor") || text2.Contains("slab"))
						{
							builtInCategory = BuiltInCategory.OST_Floors;
						}
						else if (!text2.Contains("wall"))
						{
							if (text2.Contains("rebar"))
							{
								builtInCategory = BuiltInCategory.OST_Rebar;
							}
							else if (text2.Contains("foundation"))
							{
								builtInCategory = BuiltInCategory.OST_StructuralFoundation;
							}
						}
						else
						{
							builtInCategory = BuiltInCategory.OST_Walls;
						}
					}
					else
					{
						builtInCategory = BuiltInCategory.OST_StructuralColumns;
					}
					if (builtInCategory.HasValue)
					{
						list = new FilteredElementCollector(document_0, view.Id).OfCategory(builtInCategory.Value).WhereElementIsNotElementType().ToElementIds()
							.ToList();
					}
				}
			}
			if (list.Count == 0)
			{
				mcpToolResult_0.Error = "Khong co phan tu nao de thuc hien thao tac " + text;
				return;
			}
			if (text == "isolate")
			{
				view.IsolateElementsTemporary(list);
				mcpToolResult_0.Data["message"] = $"Da co lap tam thoi (Isolate) {list.Count} phan tu trong View.";
			}
			else if (text == "hide")
			{
				view.HideElementsTemporary(list);
				mcpToolResult_0.Data["message"] = $"Da an tam thoi (Hide) {list.Count} phan tu trong View.";
			}
			mcpToolResult_0.Data["count"] = list.Count;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi thao tac hien thi (Isolate/Hide): " + ex.Message;
		}
	}

	internal static bool Xn7oKAwqQI46qgi5GY6C()
	{
		return ycDvajwqwqjBNpvAUUWf == null;
	}
}
