using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class GridLevelMcpTools
{
	internal static object iWINs5wqpIBUoWyN5ZxV;

	[McpToolAttribute("revit_create_grids", "Tao nhanh he luoi truc (Grid) theo 2 phuong X/Y tu nhip deu hoac danh sach nhip le", "{\"type\":\"object\",\"properties\":{\"x_count\":{\"type\":\"integer\",\"description\":\"So truc dung (danh so 1,2,3...)\"},\"x_spacing_mm\":{\"type\":\"number\",\"description\":\"Nhip deu truc X (mm)\"},\"x_spacings_mm\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"Danh sach nhip le truc X (mm)\"},\"y_count\":{\"type\":\"integer\"},\"y_spacing_mm\":{\"type\":\"number\"},\"y_spacings_mm\":{\"type\":\"array\",\"items\":{\"type\":\"number\"}},\"origin_x_mm\":{\"type\":\"number\"},\"origin_y_mm\":{\"type\":\"number\"},\"extent_mm\":{\"type\":\"number\",\"description\":\"Doan thua dau truc (mm), mac dinh 2000\"}}}", RequiresTransaction = true)]
	public static void CreateGrids(object p, object app, Document doc, McpToolResult result)
	{
		try
		{
			string text = XPaLz96RU6a(doc, p ?? new JObject(), out var jobject_);
			foreach (JProperty item in jobject_.Properties())
			{
				result.Data[item.Name] = item.Value;
			}
			result.Data["message"] = text;
			result.Success = true;
		}
		catch (Exception ex)
		{
			result.Error = "Loi khi tao luoi truc: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_levels", "Tao nhanh cac cao trinh Level tu danh sach ten + cao do (mm) hoac sinh deu theo chieu cao tang", "{\"type\":\"object\",\"properties\":{\"levels\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"name\":{\"type\":\"string\"},\"elevation_mm\":{\"type\":\"number\"}}},\"description\":\"Danh sach {name, elevation_mm}\"},\"base_elevation_mm\":{\"type\":\"number\"},\"story_height_mm\":{\"type\":\"number\"},\"count\":{\"type\":\"integer\"},\"prefix\":{\"type\":\"string\",\"description\":\"Tien to ten tang, mac dinh T\"}}}", RequiresTransaction = true)]
	public static void VnLLzl7OM2l(object object_1, object object_2, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string text = tWJLzx9VOpD(document_0, object_1 ?? new JObject(), out var jobject_);
			foreach (JProperty item in jobject_.Properties())
			{
				mcpToolResult_0.Data[item.Name] = item.Value;
			}
			mcpToolResult_0.Data["message"] = text;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao Level: " + ex.Message;
		}
	}

	[McpToolAttribute("revit_create_views_from_levels", "Tao nhanh Floor Plan / Ceiling Plan con thieu tu cac Level (mac dinh quet tat ca Level)", "{\"type\":\"object\",\"properties\":{\"level_ids\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"}},\"level_names\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"view_type\":{\"type\":\"string\",\"description\":\"floor, ceiling hoac both (mac dinh floor)\"},\"name_prefix\":{\"type\":\"string\"},\"scale\":{\"type\":\"integer\"},\"template_id\":{\"type\":\"integer\"}}}", RequiresTransaction = true)]
	public static void cH9LzM6mOgl(JToken jtoken_0, object object_1, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			string text = NrVLzmlcm5t(document_0, jtoken_0 ?? new JObject(), out var jobject_);
			foreach (JProperty item in jobject_.Properties())
			{
				mcpToolResult_0.Data[item.Name] = item.Value;
			}
			mcpToolResult_0.Data["message"] = text;
			mcpToolResult_0.Success = true;
		}
		catch (Exception ex)
		{
			mcpToolResult_0.Error = "Loi khi tao View tu Level: " + ex.Message;
		}
	}

	public static string XPaLz96RU6a(Document document_0, object object_1, out JObject jobject_0)
	{
		jobject_0 = new JObject();
		if (document_0 == null)
		{
			throw new InvalidOperationException("Khong co tai lieu Revit nao dang mo.");
		}
		double valueOrDefault = ((JToken)object_1).Value<double?>((object)"origin_x_mm").GetValueOrDefault();
		double valueOrDefault2 = ((JToken)object_1).Value<double?>((object)"origin_y_mm").GetValueOrDefault();
		double num = ((JToken)object_1).Value<double?>((object)"extent_mm") ?? 2000.0;
		bool flag = ((JToken)object_1).Value<bool?>((object)"replace_existing") ?? true;
		List<double> list = K6nLzcMKtt9(object_1, "x_spacings_mm", "x_count", "x_spacing_mm");
		List<double> list2 = K6nLzcMKtt9(object_1, "y_spacings_mm", "y_count", "y_spacing_mm");
		if (list.Count == 0 && list2.Count == 0)
		{
			throw new InvalidOperationException("Can nhap nhip truc: x_count + x_spacing_mm hoac x_spacings_mm (tuong tu cho Y).");
		}
		List<double> list3 = mqmLzTNEnwu(valueOrDefault, list);
		List<double> list4 = mqmLzTNEnwu(valueOrDefault2, list2);
		if (list3.Count == 0 && ((JToken)object_1).Value<int?>((object)"x_count") == 1)
		{
			list3.Add(valueOrDefault);
		}
		if (list4.Count == 0 && ((JToken)object_1).Value<int?>((object)"y_count") == 1)
		{
			list4.Add(valueOrDefault2);
		}
		double num2 = ((list4.Count <= 0) ? valueOrDefault2 : list4.First());
		double num3 = ((list4.Count <= 0) ? valueOrDefault2 : list4.Last());
		double num4 = ((list3.Count <= 0) ? valueOrDefault : list3.First());
		double num5 = ((list3.Count <= 0) ? valueOrDefault : list3.Last());
		List<Grid> list5 = new FilteredElementCollector(document_0).OfClass(typeof(Grid)).Cast<Grid>().ToList();
		if (flag && list5.Count > 0)
		{
			List<ElementId> elementIds = list5.Select((Grid g) => g.Id).ToList();
			try
			{
				foreach (Grid item in list5)
				{
					if (item.Pinned)
					{
						item.Pinned = false;
					}
				}
				document_0.Delete(elementIds);
				list5.Clear();
			}
			catch
			{
			}
		}
		HashSet<string> hashSet = new HashSet<string>(list5.Select((Grid g) => g.Name), StringComparer.OrdinalIgnoreCase);
		JArray jArray = ((JObject)object_1)["x_names"] as JArray;
		JArray jArray2 = ((JObject)object_1)["y_names"] as JArray;
		JArray jArray3 = new JArray();
		List<string> list6 = new List<string>();
		List<string> list7 = new List<string>();
		int num6 = 0;
		for (int num7 = 0; num7 < list3.Count; num7++)
		{
			string text = epXLz3bRbfq((jArray != null && num7 < jArray.Count && !string.IsNullOrWhiteSpace(jArray[num7]?.ToString())) ? jArray[num7].ToString().Trim() : (num7 + 1).ToString(), hashSet);
			XYZ endpoint = new XYZ(McpUnitHelper.oMPLKCxaIFv(list3[num7]), McpUnitHelper.oMPLKCxaIFv(num2 - num), 0.0);
			XYZ endpoint2 = new XYZ(McpUnitHelper.oMPLKCxaIFv(list3[num7]), McpUnitHelper.oMPLKCxaIFv(num3 + num), 0.0);
			Grid grid = Grid.Create(document_0, Line.CreateBound(endpoint, endpoint2));
			grid.Name = text;
			hashSet.Add(text);
			list6.Add($"{text}({list3[num7]:0}mm)");
			jArray3.Add(new JObject
			{
				["id"] = grid.Id.bqynAg4Pog4(),
				["name"] = text,
				["x_mm"] = list3[num7]
			});
			num6++;
		}
		for (int num8 = 0; num8 < list4.Count; num8++)
		{
			string text2 = epXLz3bRbfq((jArray2 != null && num8 < jArray2.Count && !string.IsNullOrWhiteSpace(jArray2[num8]?.ToString())) ? jArray2[num8].ToString().Trim() : W8kLzZPBMuh(num8), hashSet);
			XYZ endpoint3 = new XYZ(McpUnitHelper.oMPLKCxaIFv(num4 - num), McpUnitHelper.oMPLKCxaIFv(list4[num8]), 0.0);
			XYZ endpoint4 = new XYZ(McpUnitHelper.oMPLKCxaIFv(num5 + num), McpUnitHelper.oMPLKCxaIFv(list4[num8]), 0.0);
			Grid grid2 = Grid.Create(document_0, Line.CreateBound(endpoint3, endpoint4));
			grid2.Name = text2;
			hashSet.Add(text2);
			list7.Add($"{text2}({list4[num8]:0}mm)");
			jArray3.Add(new JObject
			{
				["id"] = grid2.Id.bqynAg4Pog4(),
				["name"] = text2,
				["y_mm"] = list4[num8]
			});
			num6++;
		}
		string result = $"Da tao {num6} truc luoi: Truc X [{string.Join(", ", list6)}] va Truc Y [{string.Join(", ", list7)}].";
		jobject_0["grids"] = jArray3;
		jobject_0["count"] = num6;
		return result;
	}

	public static string tWJLzx9VOpD(Document document_0, object object_1, out JObject jobject_0)
	{
		jobject_0 = new JObject();
		if (document_0 == null)
		{
			throw new InvalidOperationException("Khong co tai lieu Revit nao dang mo.");
		}
		List<Tuple<string, double>> list = new List<Tuple<string, double>>();
		if (((JObject)object_1)["levels"] is JArray source)
		{
			foreach (JObject item in source.OfType<JObject>())
			{
				string text = item.Value<string>("name");
				double? num = item.Value<double?>("elevation_mm");
				if (!string.IsNullOrWhiteSpace(text) && num.HasValue)
				{
					list.Add(Tuple.Create(text.Trim(), num.Value));
				}
			}
		}
		if (list.Count == 0)
		{
			int valueOrDefault = ((JToken)object_1).Value<int?>((object)"count").GetValueOrDefault();
			double num2 = ((JToken)object_1).Value<double?>((object)"story_height_mm") ?? 3600.0;
			double valueOrDefault2 = ((JToken)object_1).Value<double?>((object)"base_elevation_mm").GetValueOrDefault();
			string text2 = ((JToken)object_1).Value<string>((object)"prefix");
			if (string.IsNullOrWhiteSpace(text2))
			{
				text2 = "T";
			}
			if (valueOrDefault <= 0)
			{
				throw new InvalidOperationException("Can nhap danh sach levels[{name, elevation_mm}] hoac count + story_height_mm.");
			}
			for (int i = 0; i < valueOrDefault; i++)
			{
				list.Add(Tuple.Create(text2 + (i + 1), valueOrDefault2 + (double)i * num2));
			}
		}
		List<Level> list2 = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().ToList();
		HashSet<string> hashSet = new HashSet<string>(list2.Select((Level l) => l.Name), StringComparer.OrdinalIgnoreCase);
		JArray jArray = new JArray();
		JArray jArray2 = new JArray();
		foreach (Tuple<string, double> s in list)
		{
			Level level = list2.FirstOrDefault((Level l) => Math.Abs(McpUnitHelper.NaILKiM0nmS(l.Elevation) - s.Item2) < 0.5);
			if (level == null)
			{
				string text3 = epXLz3bRbfq(s.Item1, hashSet);
				Level level2 = Level.Create(document_0, McpUnitHelper.oMPLKCxaIFv(s.Item2));
				level2.Name = text3;
				hashSet.Add(text3);
				list2.Add(level2);
				jArray.Add(new JObject
				{
					["id"] = level2.Id.bqynAg4Pog4(),
					["name"] = text3,
					["elevation_mm"] = s.Item2
				});
			}
			else
			{
				jArray2.Add(new JObject
				{
					["id"] = level.Id.bqynAg4Pog4(),
					["name"] = level.Name
				});
			}
		}
		jobject_0["levels"] = jArray;
		jobject_0["reused"] = jArray2;
		return "Da tao " + jArray.Count + " Level moi, giu lai " + jArray2.Count + " Level trung cao do.";
	}

	public static string NrVLzmlcm5t(Document document_0, JToken jtoken_0, out JObject jobject_0)
	{
		jobject_0 = new JObject();
		if (document_0 == null)
		{
			throw new InvalidOperationException("Khong co tai lieu Revit nao dang mo.");
		}
		string text = (jtoken_0.Value<string>("view_type") ?? "floor").ToLowerInvariant();
		bool flag = text.Contains("floor") || text.Contains("both") || text == "plan" || string.IsNullOrWhiteSpace(text);
		bool flag2 = text.Contains("ceil") || text.Contains("both");
		if (!flag && !flag2)
		{
			flag = true;
		}
		List<Level> list = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		if (list.Count != 0)
		{
			List<Level> list2 = bdtLzN7TONq(document_0, list, (JObject)jtoken_0);
			if (list2.Count != 0)
			{
				ViewFamilyType viewFamilyType = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.FloorPlan);
				ViewFamilyType viewFamilyType2 = new FilteredElementCollector(document_0).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.CeilingPlan);
				if (!flag || viewFamilyType != null)
				{
					if (flag2 && viewFamilyType2 == null)
					{
						throw new InvalidOperationException("Khong tim thay ViewFamilyType CeilingPlan.");
					}
					List<ViewPlan> list_ = new FilteredElementCollector(document_0).OfClass(typeof(ViewPlan)).Cast<ViewPlan>().ToList();
					string string_ = jtoken_0.Value<string>("name_prefix") ?? string.Empty;
					int valueOrDefault = jtoken_0.Value<int?>("scale").GetValueOrDefault();
					int valueOrDefault2 = jtoken_0.Value<int?>("template_id").GetValueOrDefault();
					JArray jArray = new JArray();
					JArray jArray2 = new JArray();
					foreach (Level item in list2)
					{
						if (flag)
						{
							OhNLzjWdKGE(document_0, list_, jArray, jArray2, viewFamilyType, item, "FloorPlan", string_, valueOrDefault, valueOrDefault2);
						}
						if (flag2)
						{
							OhNLzjWdKGE(document_0, list_, jArray, jArray2, viewFamilyType2, item, "CeilingPlan", string_, valueOrDefault, valueOrDefault2);
						}
					}
					jobject_0["views"] = jArray;
					jobject_0["skipped"] = jArray2;
					return "Da tao " + jArray.Count + " View moi, bo qua " + jArray2.Count + " View da ton tai.";
				}
				throw new InvalidOperationException("Khong tim thay ViewFamilyType FloorPlan.");
			}
			throw new InvalidOperationException("Khong tim thay Level nao khop voi level_ids / level_names.");
		}
		throw new InvalidOperationException("Du an chua co Level nao.");
	}

	private static void OhNLzjWdKGE(Document document_0, List<ViewPlan> list_0, JArray jarray_0, JArray jarray_1, Element element_0, Level level_0, string string_0, string string_1, int int_0, int int_1)
	{
		ViewPlan viewPlan = list_0.FirstOrDefault((ViewPlan v) =>
		{
			if (v.GenLevel != null && v.GenLevel.Id.Equals(level_0.Id))
			{
				if (string_0 == "FloorPlan" && v.ViewType == ViewType.FloorPlan)
				{
					return true;
				}
				if (string_0 != "FloorPlan")
				{
					return v.ViewType == ViewType.CeilingPlan;
				}
				return false;
			}
			return false;
		});
		if (viewPlan == null)
		{
			ViewPlan viewPlan2 = ViewPlan.Create(document_0, element_0.Id, level_0.Id);
			if (!string.IsNullOrWhiteSpace(string_1))
			{
				try
				{
					viewPlan2.Name = string_1 + level_0.Name;
				}
				catch
				{
				}
			}
			if (int_0 > 0)
			{
				try
				{
					viewPlan2.Scale = int_0;
				}
				catch
				{
				}
			}
			if (int_1 > 0)
			{
				try
				{
					viewPlan2.ViewTemplateId = ElementIdCompat.KSInAEUoaV8(int_1);
				}
				catch
				{
				}
			}
			list_0.Add(viewPlan2);
			jarray_0.Add(new JObject
			{
				["id"] = viewPlan2.Id.bqynAg4Pog4(),
				["name"] = viewPlan2.Name,
				["level"] = level_0.Name,
				["kind"] = string_0
			});
		}
		else
		{
			jarray_1.Add(new JObject
			{
				["id"] = viewPlan.Id.bqynAg4Pog4(),
				["name"] = viewPlan.Name
			});
		}
	}

	private static List<Level> bdtLzN7TONq(object object_1, List<Level> list_0, JObject jobject_0)
	{
		JArray jArray = jobject_0["level_ids"] as JArray;
		JArray jArray2 = jobject_0["level_names"] as JArray;
		if (jArray == null || jArray.Count <= 0)
		{
			if (jArray2 == null || jArray2.Count <= 0)
			{
				return new List<Level>(list_0);
			}
			HashSet<string> JkYPrOKZvn7 = new HashSet<string>(jArray2.Select((JToken t) => (t.Value<string>() ?? string.Empty).Trim()), StringComparer.OrdinalIgnoreCase);
			return list_0.Where((Level l) => JkYPrOKZvn7.Contains(l.Name)).ToList();
		}
		HashSet<int> QiHPr1kw1LZ = new HashSet<int>(jArray.Select((JToken t) => t.Value<int>()));
		return list_0.Where((Level l) => QiHPr1kw1LZ.Contains(l.Id.bqynAg4Pog4())).ToList();
	}

	private static List<double> K6nLzcMKtt9(object object_1, string string_0, object object_2, object object_3)
	{
		List<double> list = new List<double>();
		if (!(((JObject)object_1)[string_0] is JArray jArray))
		{
			int valueOrDefault = ((JToken)object_1).Value<int?>(object_2).GetValueOrDefault();
			double valueOrDefault2 = ((JToken)object_1).Value<double?>(object_3).GetValueOrDefault();
			if (valueOrDefault > 1 && valueOrDefault2 > 0.0)
			{
				for (int i = 0; i < valueOrDefault - 1; i++)
				{
					list.Add(valueOrDefault2);
				}
			}
			return list;
		}
		foreach (JToken item in jArray)
		{
			try
			{
				double num = item.Value<double>();
				if (num > 0.0)
				{
					list.Add(num);
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private static List<double> mqmLzTNEnwu(double double_0, List<double> list_0)
	{
		List<double> list = new List<double>();
		if (list_0.Count != 0)
		{
			double num = double_0;
			list.Add(num);
			{
				foreach (double item in list_0)
				{
					num += item;
					list.Add(num);
				}
				return list;
			}
		}
		return list;
	}

	private static string epXLz3bRbfq(string string_0, HashSet<string> hashSet_0)
	{
		if (hashSet_0.Contains(string_0))
		{
			int num = 2;
			while (hashSet_0.Contains(string_0 + "_" + num))
			{
				num++;
			}
			return string_0 + "_" + num;
		}
		return string_0;
	}

	private static string W8kLzZPBMuh(int int_0)
	{
		string text = string.Empty;
		int num = int_0;
		do
		{
			text = (char)(65 + num % 26) + text;
			num = num / 26 - 1;
		}
		while (num >= 0);
		return text;
	}

	internal static bool MWnomBwqt5dOemvpAuvT()
	{
		return iWINs5wqpIBUoWyN5ZxV == null;
	}
}
