using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemModelCommandExecutor
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public JObject ASoPudZf3Wt;

		private static _003C_003Ec__DisplayClass39_0 YcZW540Iqbw6O6tf9hab;

		internal bool J9aPuYnUssC(string fn)
		{
			return ASoPudZf3Wt?[fn] != null;
		}

		internal static bool SOPH840IgWm3iyjb41Lg()
		{
			return YcZW540Iqbw6O6tf9hab == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_1
	{
		public string UKvPuzq6uGm;

		public string[] eheP1VO3dYN;

		public string NrtP1n9dElt;

		public _003C_003Ec__DisplayClass39_0 ox9P1sjW1wJ;

		private static _003C_003Ec__DisplayClass39_1 XGAXu80IK4XqaqlXC6Gw;

		internal bool[] FECPup4qogU(bool[] current)
		{
			bool[] array = new bool[12];
			if (!string.IsNullOrWhiteSpace(UKvPuzq6uGm))
			{
				switch (UKvPuzq6uGm.ToLowerInvariant())
				{
				case "rigid":
					break;
				case "pinnedstart":
					array[4] = true;
					array[5] = true;
					break;
				case "truss":
					array[4] = true;
					array[5] = true;
					array[9] = true;
					array[10] = true;
					array[11] = true;
					break;
				case "pinnedboth":
					array[4] = true;
					array[5] = true;
					array[10] = true;
					array[11] = true;
					break;
				case "pinnedend":
					array[10] = true;
					array[11] = true;
					break;
				default:
					return null;
				}
			}
			else if (current != null)
			{
				Array.Copy(current, array, Math.Min(12, current.Length));
			}
			for (int i = 0; i < 12; i++)
			{
				if (ox9P1sjW1wJ.ASoPudZf3Wt?[eheP1VO3dYN[i]] != null)
				{
					array[i] = ox9P1sjW1wJ.ASoPudZf3Wt.Value<bool>(eheP1VO3dYN[i]);
				}
			}
			return array;
		}

		internal bool ARePut0Q2h0(HtBeam b)
		{
			return string.Equals(b.Dir, NrtP1n9dElt, StringComparison.OrdinalIgnoreCase);
		}

		internal static bool SrG5TX0IEyb6uJQacF9L()
		{
			return XGAXu80IK4XqaqlXC6Gw == null;
		}
	}

	internal static object sN8NGFwgGoYfLWInNDin;

	private static void Fail(McpToolResult result, string message)
	{
		result.Success = false;
		result.Error = message;
	}

	private static void pR8CHNif5o1(string string_0)
	{
		try
		{
			HTAnalysisViewModel.ActiveInstance?.y1dhwPJkOZZ(string_0);
		}
		catch
		{
		}
	}

	private static void bmjCHcJBnXh(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		yju4XAN5B8vaWQyoLta7_0.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(yju4XAN5B8vaWQyoLta7_0);
		HtAnalysisSession.T20N1I8wc0c();
	}

	private static string c4mCHTimobX(object object_1)
	{
		if (object_1 != null && ((JToken)object_1).Type != JTokenType.Null)
		{
			if (((JToken)object_1).Type == JTokenType.Float || ((JToken)object_1).Type == JTokenType.Integer)
			{
				return ((IEnumerable<JToken>)object_1).Value<double>().ToString("0.####", CultureInfo.InvariantCulture);
			}
			return object_1.ToString().Trim();
		}
		return null;
	}

	private static List<string> Ok1CH3RvgEb(JToken jtoken_0)
	{
		List<string> list = new List<string>();
		if (jtoken_0 == null || jtoken_0.Type == JTokenType.Null)
		{
			return list;
		}
		if (!(jtoken_0 is JArray jArray))
		{
			string text = c4mCHTimobX(jtoken_0);
			if (!string.IsNullOrWhiteSpace(text))
			{
				list.Add(text);
			}
		}
		else
		{
			foreach (JToken item in jArray)
			{
				string text2 = c4mCHTimobX(item);
				if (!string.IsNullOrWhiteSpace(text2))
				{
					list.Add(text2);
				}
			}
		}
		return list;
	}

	private static JArray tYwCHZLy0Jh(IEnumerable<string> ienumerable_0, int int_0 = 30)
	{
		List<string> list = ienumerable_0.ToList();
		JArray jArray = new JArray(list.Take(int_0));
		if (list.Count > int_0)
		{
			jArray.Add($"... (+{list.Count - int_0})");
		}
		return jArray;
	}

	private static JObject HWSCHPDhsyv(FemModelEditResult femModelEditResult_0)
	{
		IEnumerable<string> ienumerable_ = femModelEditResult_0.Columns.Select((HtColumn c) => c.Name).Concat(femModelEditResult_0.Beams.Select((HtBeam b) => b.Name)).Concat(femModelEditResult_0.Slabs.Select((HtSlab s) => s.Name))
			.Concat(femModelEditResult_0.Walls.Select((HtWall w) => w.Name));
		return new JObject
		{
			["created_columns"] = femModelEditResult_0.Columns.Count,
			["created_beams"] = femModelEditResult_0.Beams.Count,
			["created_slabs"] = femModelEditResult_0.Slabs.Count,
			["created_walls"] = femModelEditResult_0.Walls.Count,
			["created_names"] = tYwCHZLy0Jh(ienumerable_, 60),
			["skipped_count"] = femModelEditResult_0.Skipped.Count,
			["skipped"] = tYwCHZLy0Jh(femModelEditResult_0.Skipped, 10),
			["warnings"] = tYwCHZLy0Jh(femModelEditResult_0.Warnings),
			["errors"] = tYwCHZLy0Jh(femModelEditResult_0.Errors)
		};
	}

	private static void C03CHRRJhV2(HtFemEngine yju4XAN5B8vaWQyoLta7_0, FemModelEditResult femModelEditResult_0, McpToolResult mcpToolResult_0, string string_0)
	{
		if (femModelEditResult_0.CreatedCount > 0)
		{
			yju4XAN5B8vaWQyoLta7_0.WyaN5hvxMNv();
			bmjCHcJBnXh(yju4XAN5B8vaWQyoLta7_0);
		}
		JObject jObject = HWSCHPDhsyv(femModelEditResult_0);
		if (femModelEditResult_0.CreatedCount != 0 || femModelEditResult_0.Errors.Count <= 0)
		{
			jObject["message"] = $"{string_0}: tao {femModelEditResult_0.Columns.Count} cot, {femModelEditResult_0.Beams.Count} dam, {femModelEditResult_0.Slabs.Count} san, {femModelEditResult_0.Walls.Count} vach; bo qua {femModelEditResult_0.Skipped.Count} (da ton tai); {femModelEditResult_0.Errors.Count} loi.";
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = jObject;
		}
		else
		{
			mcpToolResult_0.Success = false;
			mcpToolResult_0.Error = string.Join(" | ", femModelEditResult_0.Errors.Take(5));
			mcpToolResult_0.Data = jObject;
		}
	}

	private static bool JraCHJjIxvF(HtSlab htSlab_0)
	{
		if (htSlab_0 != null)
		{
			if (htSlab_0.IsPureOpening)
			{
				return true;
			}
			if (htSlab_0.HasOpening)
			{
				if (!(htSlab_0.Thickness > 0.001))
				{
					return true;
				}
				return htSlab_0.Name.StartsWith("OP", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return false;
	}

	private static string DiyCHDJimAN(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0)
	{
		List<string> list;
		if (string_0 == "slab")
		{
			list = (from x in yju4XAN5B8vaWQyoLta7_0.Sections.Where(FemMaterialLibrary.IsSlab)
				select x.DisplayWithMaterial).ToList();
		}
		else
		{
			list = ((!(string_0 == "wall")) ? (from x in yju4XAN5B8vaWQyoLta7_0.Sections
				where !FemMaterialLibrary.IsSlab(x) && !FemMaterialLibrary.tDTNIhvDKXO(x)
				select x.DisplayWithMaterial).ToList() : (from x in yju4XAN5B8vaWQyoLta7_0.Sections.Where(FemMaterialLibrary.tDTNIhvDKXO)
				select x.DisplayWithMaterial).ToList());
		}
		if (list.Count > 0)
		{
			return " Tiet dien hien co: " + string.Join(", ", list) + ".";
		}
		return " Danh muc chua co tiet dien loai nay.";
	}

	private static bool v8VCHbaA0Ro(HtFemEngine yju4XAN5B8vaWQyoLta7_0, ref string string_0, out string string_1)
	{
		string_1 = string.Empty;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			string_0 = null;
			return true;
		}
		HtMaterialDefinition htMaterialDefinition2 = FemMaterialLibrary.qFMNIb6bvUq(yju4XAN5B8vaWQyoLta7_0, string_0);
		if (htMaterialDefinition2 == null)
		{
			string_1 = "Khong co vat lieu '" + string_0 + "'. Vat lieu hop le: " + string.Join(", ", from m in yju4XAN5B8vaWQyoLta7_0.Materials
				where m.Type != "Rebar"
				select m.Name) + ". Dinh nghia them bang fem_define_material.";
			return false;
		}
		string_0 = htMaterialDefinition2.Name;
		return true;
	}

	private static HtSectionCatalogItem wawCHvYVnwP(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0, string string_1, string string_2, out string string_3)
	{
		string_3 = string.Empty;
		if (string.IsNullOrWhiteSpace(string_0))
		{
			string_3 = "Thieu tham so 'section' (ten tiet dien trong danh muc hoac 'bxh' mm)." + DiyCHDJimAN(yju4XAN5B8vaWQyoLta7_0, "frame");
			return null;
		}
		if (v8VCHbaA0Ro(yju4XAN5B8vaWQyoLta7_0, ref string_2, out string_3))
		{
			HtSectionCatalogItem? htSectionCatalogItem = FemMaterialLibrary.Ed0NIOtk6c0(yju4XAN5B8vaWQyoLta7_0, string_1, string_0, string_2 ?? "B25", out string_3);
			if (htSectionCatalogItem == null)
			{
				string_3 += DiyCHDJimAN(yju4XAN5B8vaWQyoLta7_0, "frame");
			}
			return htSectionCatalogItem;
		}
		return null;
	}

	private static HtSectionCatalogItem VOYCHBFKDkt(HtFemEngine yju4XAN5B8vaWQyoLta7_0, JToken jtoken_0, out string string_0)
	{
		string_0 = string.Empty;
		string string_1 = jtoken_0?.Value<string>("material");
		if (v8VCHbaA0Ro(yju4XAN5B8vaWQyoLta7_0, ref string_1, out string_0))
		{
			string text = jtoken_0?.Value<string>("section");
			if (!string.IsNullOrWhiteSpace(text))
			{
				HtSectionCatalogItem htSectionCatalogItem = FemMaterialLibrary.Find(yju4XAN5B8vaWQyoLta7_0, text);
				if (htSectionCatalogItem == null || !FemMaterialLibrary.IsSlab(htSectionCatalogItem))
				{
					string text2 = text.Trim();
					if (text2.StartsWith("S", StringComparison.OrdinalIgnoreCase))
					{
						text2 = text2.Substring(1).Trim();
					}
					if (text2.EndsWith("mm", StringComparison.OrdinalIgnoreCase))
					{
						text2 = text2.Substring(0, text2.Length - 2).Trim();
					}
					if (!double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || result < 30.0 || !(result <= 2000.0))
					{
						string_0 = "Khong co tiet dien san '" + text + "'." + DiyCHDJimAN(yju4XAN5B8vaWQyoLta7_0, "slab");
						return null;
					}
					return FemMaterialLibrary.aLmNISU3BSZ(yju4XAN5B8vaWQyoLta7_0, result, string_1 ?? "B25");
				}
				return htSectionCatalogItem;
			}
			double? num = jtoken_0?.Value<double?>("thickness") ?? jtoken_0?.Value<double?>("thickness_mm");
			if (num.HasValue)
			{
				if (!(num.Value >= 30.0) || !(num.Value <= 2000.0))
				{
					string_0 = $"Chieu day san {num.Value} khong hop le - nhap theo mm (30..2000).";
					return null;
				}
				return FemMaterialLibrary.aLmNISU3BSZ(yju4XAN5B8vaWQyoLta7_0, num.Value, string_1 ?? "B25");
			}
			string_0 = "Thieu 'thickness' (mm) hoac 'section' cho san.";
			return null;
		}
		return null;
	}

	private static HtSectionCatalogItem vJJCHGf6tqp(HtFemEngine yju4XAN5B8vaWQyoLta7_0, JToken jtoken_0, string string_0, out string string_1)
	{
		string_1 = string.Empty;
		object obj;
		if (jtoken_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = jtoken_0.Value<string>("material");
			if (obj != null)
			{
				goto IL_0010;
			}
		}
		obj = string_0;
		goto IL_0010;
		IL_0010:
		string string_2 = (string)obj;
		if (!v8VCHbaA0Ro(yju4XAN5B8vaWQyoLta7_0, ref string_2, out string_1))
		{
			return null;
		}
		string text = string_2 ?? "B25";
		string text2 = jtoken_0?.Value<string>("section");
		if (string.IsNullOrWhiteSpace(text2))
		{
			double num = jtoken_0?.Value<double?>("thickness_mm") ?? jtoken_0?.Value<double?>("thickness") ?? 200.0;
			if (!(num >= 50.0) || !(num <= 3000.0))
			{
				string_1 = $"Chieu day vach {num} khong hop le - nhap theo mm (50..3000).";
				return null;
			}
			return FemMaterialLibrary.T4GNIWU48K8(yju4XAN5B8vaWQyoLta7_0, num, text);
		}
		HtSectionCatalogItem? htSectionCatalogItem = FemMaterialLibrary.Ed0NIOtk6c0(yju4XAN5B8vaWQyoLta7_0, "Wall", text2, text, out string_1);
		if (htSectionCatalogItem == null)
		{
			string_1 += DiyCHDJimAN(yju4XAN5B8vaWQyoLta7_0, "wall");
		}
		return htSectionCatalogItem;
	}

	private static HtLevel hX5CHhuQPJj(HtFemEngine yju4XAN5B8vaWQyoLta7_0, object object_1, out string string_0)
	{
		string_0 = string.Empty;
		string text = c4mCHTimobX(object_1);
		HtLevel? htLevel = FemGridHelper.YncNSCI2Lrq(yju4XAN5B8vaWQyoLta7_0, text);
		if (htLevel == null)
		{
			string_0 = "Khong co tang '" + text + "'. " + FemGridHelper.QobNSiJ8nWk(yju4XAN5B8vaWQyoLta7_0);
		}
		return htLevel;
	}

	private static List<HtLevel> ecZCHwnFPiR(HtFemEngine yju4XAN5B8vaWQyoLta7_0, JToken jtoken_0, out string string_0, bool bool_0 = false)
	{
		string_0 = string.Empty;
		List<HtLevel> list = FemGridHelper.wZVNSLFFZ1x(yju4XAN5B8vaWQyoLta7_0);
		if (bool_0 || list.Count >= 2)
		{
			if (!bool_0 || list.Count != 0)
			{
				if (jtoken_0 == null || jtoken_0.Type == JTokenType.Null || string.Equals(c4mCHTimobX(jtoken_0), "all", StringComparison.OrdinalIgnoreCase))
				{
					if (bool_0)
					{
						return list.ToList();
					}
					return list.Skip(1).ToList();
				}
				List<JToken> list2 = ((!(jtoken_0 is JArray source)) ? new List<JToken> { jtoken_0 } : source.ToList());
				if (list2.Count == 0 || list2.Any((JToken t) => string.Equals(c4mCHTimobX(t), "all", StringComparison.OrdinalIgnoreCase)))
				{
					if (bool_0)
					{
						return list.ToList();
					}
					return list.Skip(1).ToList();
				}
				List<HtLevel> list3 = new List<HtLevel>();
				{
					foreach (JToken item in list2)
					{
						HtLevel htLevel = hX5CHhuQPJj(yju4XAN5B8vaWQyoLta7_0, item, out string_0);
						if (htLevel != null)
						{
							if (!list3.Contains(htLevel))
							{
								list3.Add(htLevel);
							}
							continue;
						}
						return null;
					}
					return list3;
				}
			}
			string_0 = "Mo hinh chua co tang nao. Khai bao bang fem_define_grids_and_levels hoac fem_build_model.";
			return null;
		}
		string_0 = "Mo hinh can it nhat 2 tang. Khai bao bang fem_define_grids_and_levels hoac fem_build_model.";
		return null;
	}

	private static bool yeuCHQndhhh(HtFemEngine yju4XAN5B8vaWQyoLta7_0, JToken jtoken_0, out double double_0, out double double_1, out string string_0)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		string_0 = string.Empty;
		if (jtoken_0 is JArray { Count: >=2 } jArray)
		{
			double_0 = jArray[0].Value<double>();
			double_1 = jArray[1].Value<double>();
			return true;
		}
		if (!(jtoken_0 is JObject jObject) || jObject["x"] == null || jObject["y"] == null)
		{
			if (jtoken_0 == null || jtoken_0.Type != JTokenType.String)
			{
				string_0 = "Diem khong hop le - dung 'A-1' hoac '[x, y]' (m).";
				return false;
			}
			string text = jtoken_0.ToString().Trim();
			if (!FemGridHelper.ep6NSVkt6l9(yju4XAN5B8vaWQyoLta7_0, text, out double_0, out double_1, out string_0))
			{
				string[] array = text.Trim('[', ']', '(', ')').Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length != 2 || !double.TryParse(array[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !double.TryParse(array[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					return false;
				}
				double_0 = result;
				double_1 = result2;
				string_0 = string.Empty;
				return true;
			}
			return true;
		}
		double_0 = jObject.Value<double>("x");
		double_1 = jObject.Value<double>("y");
		return true;
	}

	private static bool uooCH6HMsJU(HtFemEngine yju4XAN5B8vaWQyoLta7_0, string string_0, string string_1, string string_2, out List<(double, double)> list_0, out string string_3)
	{
		list_0 = new List<(double, double)>();
		string_3 = string.Empty;
		HtGridLine htGridLine = FemGridHelper.LtmNytpln6D(yju4XAN5B8vaWQyoLta7_0, string_0);
		if (htGridLine != null)
		{
			double num = htGridLine.X2 - htGridLine.X1;
			double num2 = htGridLine.Y2 - htGridLine.Y1;
			if (num * num + num2 * num2 >= 1E-12)
			{
				List<(HtGridLine, double, double, double)> list = new List<(HtGridLine, double, double, double)>();
				foreach (HtGridLine grid in yju4XAN5B8vaWQyoLta7_0.Grids)
				{
					if (grid != htGridLine)
					{
						double num3 = grid.X2 - grid.X1;
						double num4 = grid.Y2 - grid.Y1;
						double num5 = num * num4 - num2 * num3;
						if (!(Math.Abs(num5) < 1E-09))
						{
							double num6 = ((grid.X1 - htGridLine.X1) * num4 - (grid.Y1 - htGridLine.Y1) * num3) / num5;
							double value = htGridLine.X1 + num6 * num;
							double value2 = htGridLine.Y1 + num6 * num2;
							list.Add((grid, num6, Math.Round(value, 4), Math.Round(value2, 4)));
						}
					}
				}
				list = list.OrderBy(((HtGridLine Grid, double T, double X, double Y) c) => c.T).ToList();
				if (list.Count >= 2)
				{
					int num7 = 0;
					int num8 = list.Count - 1;
					if (!string.IsNullOrWhiteSpace(string_1))
					{
						num7 = list.FindIndex(((HtGridLine Grid, double T, double X, double Y) c) => string.Equals(c.Grid.Name, string_1.Trim(), StringComparison.OrdinalIgnoreCase));
						if (num7 < 0)
						{
							string_3 = $"Truc '{string_1}' khong cat truc '{string_0}'. " + FemGridHelper.COCNyzYoqir(yju4XAN5B8vaWQyoLta7_0);
							return false;
						}
					}
					if (!string.IsNullOrWhiteSpace(string_2))
					{
						num8 = list.FindIndex(((HtGridLine Grid, double T, double X, double Y) c) => string.Equals(c.Grid.Name, string_2.Trim(), StringComparison.OrdinalIgnoreCase));
						if (num8 < 0)
						{
							string_3 = $"Truc '{string_2}' khong cat truc '{string_0}'. " + FemGridHelper.COCNyzYoqir(yju4XAN5B8vaWQyoLta7_0);
							return false;
						}
					}
					if (num7 > num8)
					{
						int num9 = num7;
						num7 = num8;
						num8 = num9;
					}
					if (num7 != num8)
					{
						for (int num10 = num7; num10 <= num8; num10++)
						{
							list_0.Add((list[num10].Item3, list[num10].Item4));
						}
						return true;
					}
					string_3 = "Diem dau va diem cuoi trung nhau.";
					return false;
				}
				string_3 = "Truc '" + string_0 + "' can it nhat 2 truc cat qua.";
				return false;
			}
			string_3 = "Truc '" + string_0 + "' co chieu dai bang 0.";
			return false;
		}
		string_3 = "Khong co truc '" + string_0 + "'. " + FemGridHelper.COCNyzYoqir(yju4XAN5B8vaWQyoLta7_0);
		return false;
	}

	private static JObject syuCHrPKUip(HtFemEngine yju4XAN5B8vaWQyoLta7_0, HtSectionCatalogItem htSectionCatalogItem_0)
	{
		string text;
		if (FemMaterialLibrary.tDTNIhvDKXO(htSectionCatalogItem_0))
		{
			text = "wall";
		}
		else if (FemMaterialLibrary.IsSlab(htSectionCatalogItem_0))
		{
			text = "slab";
		}
		else
		{
			text = ((!string.Equals(htSectionCatalogItem_0.Type, "Column", StringComparison.OrdinalIgnoreCase)) ? "beam" : "column");
		}
		JObject jObject = new JObject
		{
			["name"] = htSectionCatalogItem_0.SectionName,
			["role"] = text,
			["shape"] = htSectionCatalogItem_0.ShapeType.ToString(),
			["material"] = htSectionCatalogItem_0.MaterialName,
			["used_by"] = FemMaterialLibrary.GqpNIk74wRF(yju4XAN5B8vaWQyoLta7_0, htSectionCatalogItem_0)
		};
		if (!FemMaterialLibrary.IsSlab(htSectionCatalogItem_0) && !FemMaterialLibrary.tDTNIhvDKXO(htSectionCatalogItem_0))
		{
			jObject["b_mm"] = htSectionCatalogItem_0.WidthB;
			jObject["h_mm"] = htSectionCatalogItem_0.DepthH;
			if (!(htSectionCatalogItem_0.WebTw <= 0.0))
			{
				jObject["tw_mm"] = htSectionCatalogItem_0.WebTw;
			}
			if (!(htSectionCatalogItem_0.FlangeTf <= 0.0))
			{
				jObject["tf_mm"] = htSectionCatalogItem_0.FlangeTf;
			}
			if (!(htSectionCatalogItem_0.DiameterD <= 0.0))
			{
				jObject["d_mm"] = htSectionCatalogItem_0.DiameterD;
			}
			if (!(htSectionCatalogItem_0.WallThicknessT <= 0.0))
			{
				jObject["t_mm"] = htSectionCatalogItem_0.WallThicknessT;
			}
			jObject["area_cm2"] = Math.Round(htSectionCatalogItem_0.AreaA * 10000.0, 2);
			jObject["i3_cm4"] = Math.Round(htSectionCatalogItem_0.InertiaI3 * 100000000.0, 1);
			jObject["i2_cm4"] = Math.Round(htSectionCatalogItem_0.InertiaI2 * 100000000.0, 1);
			return jObject;
		}
		jObject["thickness_mm"] = htSectionCatalogItem_0.DepthH;
		return jObject;
	}

	private static string LevelName(HtFemEngine engine, int story)
	{
		HtLevel? htLevel = engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == story);
		object obj;
		if (htLevel != null)
		{
			obj = htLevel.Name;
			if (obj != null)
			{
				goto IL_0044;
			}
		}
		else
		{
			obj = null;
		}
		obj = story.ToString(CultureInfo.InvariantCulture);
		goto IL_0044;
		IL_0044:
		return (string)obj;
	}

	private static string WAVCHX7I7jY(object object_1, object object_2)
	{
		bool flag = object_2 != null && ((Array)object_2).Length != 0 && ((IEnumerable<double>)object_2).Any((double v) => v > 0.0);
		bool flag2 = object_1 != null && ((Array)object_1).Length >= 6 && ((IEnumerable<bool>)object_1).Any((bool v) => v);
		if (!flag || flag2)
		{
			if (flag & flag2)
			{
				return "Spring+Restraint";
			}
			if (object_1 == null || ((Array)object_1).Length < 6)
			{
				return "Auto";
			}
			if (((byte[])object_1)[0] == 0 || ((byte[])object_1)[1] == 0 || ((byte[])object_1)[2] == 0 || ((byte[])object_1)[3] == 0 || ((byte[])object_1)[4] == 0 || ((byte[])object_1)[5] == 0)
			{
				if (((byte[])object_1)[0] == 0 || ((byte[])object_1)[1] == 0 || ((byte[])object_1)[2] == 0 || ((byte[])object_1)[3] != 0 || ((byte[])object_1)[4] != 0 || ((byte[])object_1)[5] != 0)
				{
					if (((byte[])object_1)[0] != 0 || ((byte[])object_1)[1] == 0 || ((byte[])object_1)[2] == 0 || ((byte[])object_1)[3] != 0 || ((byte[])object_1)[4] != 0 || ((byte[])object_1)[5] != 0)
					{
						if (((byte[])object_1)[0] == 0 || ((byte[])object_1)[1] != 0 || ((byte[])object_1)[2] == 0 || ((byte[])object_1)[3] != 0 || ((byte[])object_1)[4] != 0 || ((byte[])object_1)[5] != 0)
						{
							if (((IEnumerable<bool>)object_1).Any((bool v) => v))
							{
								return "Custom";
							}
							return "Free";
						}
						return "RollerY";
					}
					return "RollerX";
				}
				return "Pinned";
			}
			return "Fixed";
		}
		return "Spring";
	}

	private static JArray nWDCH0u4ytN(object object_1)
	{
		JArray jArray = new JArray();
		if (object_1 == null || ((Array)object_1).Length == 0)
		{
			return jArray;
		}
		string[] array = new string[12]
		{
			"N_I", "V2_I", "V3_I", "T_I", "M2_I", "M3_I", "N_J", "V2_J", "V3_J", "T_J",
			"M2_J", "M3_J"
		};
		for (int i = 0; i < Math.Min(12, ((Array)object_1).Length); i++)
		{
			if (((byte[])object_1)[i] != 0)
			{
				jArray.Add(array[i]);
			}
		}
		return jArray;
	}

	private static void IwACH2tRMHC(HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		int JaAP5CFEFf6 = ((yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Count <= 0) ? 1 : (yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Max((HtRevitLoadCase c) => c.Id) + 1));
		bool flag = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Any((HtRevitLoadCase c) => c.IsSelfWeight || c.SelfWeightMultiplier > 0.0);
		HtRevitLoadCase htRevitLoadCase = yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => string.Equals(c.Name, "DEAD", StringComparison.OrdinalIgnoreCase));
		if (htRevitLoadCase != null)
		{
			if (!flag)
			{
				htRevitLoadCase.IsSelfWeight = true;
				htRevitLoadCase.SelfWeightMultiplier = 1.0;
			}
		}
		else
		{
			htRevitLoadCase = new HtRevitLoadCase
			{
				Id = JaAP5CFEFf6++,
				Name = "DEAD",
				Nature = "Dead",
				IsSelfWeight = !flag,
				SelfWeightMultiplier = (flag ? 0.0 : 1.0)
			};
			yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(htRevitLoadCase);
		}
		dsgCHYS1dxI("SDL", "Dead");
		dsgCHYS1dxI("WALL", "Dead");
		dsgCHYS1dxI("LIVE", "Live");
		void dsgCHYS1dxI(string string_0, string string_1)
		{
			if (!yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Any((HtRevitLoadCase c) => string.Equals(c.Name, string_0, StringComparison.OrdinalIgnoreCase)))
			{
				yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
				{
					Id = JaAP5CFEFf6++,
					Name = string_0,
					Nature = string_1,
					IsSelfWeight = false,
					SelfWeightMultiplier = 0.0
				});
			}
		}
	}

	private static void xmXCHfnCnSQ(HtFemEngine yju4XAN5B8vaWQyoLta7_0, IEnumerable<HtLevel> ienumerable_0, HtDiaphragmMode htDiaphragmMode_0, string string_0, bool bool_0, double double_0, double double_1)
	{
		string name = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "D1");
		foreach (HtLevel MViP5MlAqZo in ienumerable_0)
		{
			yju4XAN5B8vaWQyoLta7_0.Diaphragms.RemoveAll((StoryDiaphragm d) =>
			{
				if (d == null)
				{
					return false;
				}
				return d.Story == MViP5MlAqZo.StoryIndex || Math.Abs(d.Z - MViP5MlAqZo.Elevation) < 0.05;
			});
			if (htDiaphragmMode_0 != HtDiaphragmMode.None)
			{
				yju4XAN5B8vaWQyoLta7_0.Diaphragms.Add(new StoryDiaphragm
				{
					Name = name,
					Story = MViP5MlAqZo.StoryIndex,
					Z = MViP5MlAqZo.Elevation,
					Mode = htDiaphragmMode_0,
					AutoCenter = bool_0,
					MasterX = ((!bool_0) ? double_0 : 0.0),
					MasterY = ((!bool_0) ? double_1 : 0.0)
				});
			}
		}
	}

	private static double KMCCHIxF0Qv(IList<HtVec> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			HtVec htVec = ilist_0[i];
			HtVec htVec2 = ilist_0[(i + 1) % ilist_0.Count];
			num += htVec.X * htVec2.Y - htVec2.X * htVec.Y;
		}
		return Math.Abs(num) * 0.5;
	}

	private static bool S3OCHyNYS7O(double double_0, double double_1, IList<HtVec> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		int index = ilist_0.Count - 1;
		while (num < ilist_0.Count)
		{
			double x = ilist_0[num].X;
			double y = ilist_0[num].Y;
			double x2 = ilist_0[index].X;
			double y2 = ilist_0[index].Y;
			if (y > double_1 != y2 > double_1 && double_0 < (x2 - x) * (double_1 - y) / ((y2 - y != 0.0) ? (y2 - y) : 1E-12) + x)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	[McpToolAttribute("fem_get_modeling_guide", "DOC TRUOC KHI DUNG HINH FEM 3D: quy uoc don vi, cach goi truc / tang, dat ten tiet dien, dung cot / dam xien / san / vach cung / lo mo / tam cung / goi tua / giai phong lien ket va trinh tu V2 chuan ETABS.", "{ \"type\": \"object\", \"properties\": {} }", RequiresTransaction = false)]
	public void qBoCHSxXTno(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		mcpToolResult_0.Success = true;
		mcpToolResult_0.Data = new JObject { ["message"] = "QUY UOC DUNG HINH VA PHAN TICH FEM 3D V2 (HT-Analysis - ETABS Parity)\n1. Don vi co dinh: toa do va cao do = m; kich thuoc tiet dien va chieu day san/vach = mm; luc/tai = kN, kN/m, kN/m2, kNm; lo xo = kN/m, kNm/rad; E = GPa.\n2. Truc luoi: truc co X khong doi mang ten so (1, 2, 3...), truc co Y khong doi mang ten chu (A, B, C...). Giao diem viet 'A-1'.\n3. Tang (Levels): tang 0 o day la 'Mong' (chan cot/vach), cac tang tren la 'Tang 1', 'Tang 2'... Goi theo ten hoac cao do so ('3.6').\n4. Tiet dien = hinh dang + kich thuoc + vat lieu. Ten tu sinh: D220x400 (dam), C300x300 (cot), S120 (san), W200 (vach).\n   - Dung fem_define_material cho vat lieu tuy bien (mac chuan B15..B40, SS400, Q235, Q345, A36, A572 Gr50 co san).\n   - Dung fem_define_section (role = beam | column | slab | wall) cho thep hinh hoac tiet dien dat ten truoc.\n5. Trinh tu dung hinh chuan V2:\n   a) Khung deu 1 lenh: fem_build_model (ho tro grid_x_names, grid_y_names, level_names, diaphragm_mode='Rigid', tu tao DEAD/SDL/WALL/LIVE).\n   b) Khung tuy bien:\n      - Luoi & tang: fem_define_grids_and_levels\n      - Cot: fem_add_columns (at=['A-1', ...] hoac all_grid_intersections=true, from_level..to_level)\n      - Dam phang / dam xien 3D / giang: fem_add_beams (levels=['all'] cho dam phang; hoac from_level+to_level / z1+z2 / dz1+dz2 cho dam xien & thanh giang)\n      - San: fem_add_slabs (bays theo truc hoac da giac points, hoac all_bays=true)\n      - Vach cung / Loi thang may: fem_add_walls (along / from-to / x1,y1,x2,y2; gan pier_label='P1', spandrel_label, thickness_mm)\n      - Lo mo san & vach: fem_add_openings (target_type='slab' | 'wall', chi khoet Holes tren cau kien chu, khong xoa san chu)\n      - Tam cung tang: fem_assign_diaphragm (mode='Rigid' | 'SemiRigid' | 'None')\n      - Goi tua & lo xo nut: fem_assign_supports (Fixed | Pinned | RollerX | RollerY | Free | Spring)\n      - Giai phong dau thanh: fem_assign_releases (PinnedBoth | PinnedStart | PinnedEnd | Truss | Rigid hoac co chi tiet M2/M3/T/V2/V3/N)\n   c) Chinh sua & kiem tra: fem_get_model (detail='full') -> fem_assign_section / fem_delete_elements -> fem_validate_model.\n6. Tai trong, Gio TCVN 2737:2023, Dong dat, To hop & Giai V2:\n   - Truong hop tai: fem_define_load_case\n   - Tai thanh / tai dien / tai nut: fem_assign_frame_loads, fem_assign_area_loads, fem_assign_joint_loads\n   - Tai gio TCVN 2737:2023: fem_assign_wind_tcvn (assign_mode='perimeter_beams' hoac 'diaphragm_center'), hoac fem_assign_story_diaphragm_loads\n   - Dong dat & To hop tu dong: fem_assign_seismic_tcvn, fem_generate_auto_combos\n   - Giai & doc ket qua: fem_validate_model -> fem_run_analysis -> fem_get_pier_forces (noi luc P, V2, V3, M2, M3 cho vach cung).\n7. Tinh bat bien (Idempotent): goi lai cung tham so khong tao trung cau kien (bao trong 'skipped')." };
	}

	[McpToolAttribute("fem_get_model", "Doc mo hinh FEM 3D dang JSON co cau truc: tang, truc, vat lieu, tiet dien, tam cung (diaphragms), goi tua (supports), lo mo (openings), tam None (none_areas), vach cung (walls), truong hop tai, to hop tai; va khi detail='full' tra ve day du danh sach cot, dam, san, vach, lo mo, goi tua.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"detail\": { \"type\": \"string\", \"enum\": [\"summary\", \"full\"], \"description\": \"summary (mac dinh): danh muc + tom tat; full: chi tiet day du tung cau kien\" },\n                    \"level\": { \"type\": \"string\", \"description\": \"Chi lay cau kien cua tang nay (ten tang hoac cao do), dung voi detail='full'\" }\n                }\n            }", RequiresTransaction = false)]
	public void zSRCHW6Sgfe(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine LIoP5B7H3tp = HtAnalysisSession.IowN12jq6hx();
			FemMaterialLibrary.SSBNItimGwo(LIoP5B7H3tp);
			bool i4yP5Gl0kGp = string.Equals(jobject_0?.Value<string>("detail"), "full", StringComparison.OrdinalIgnoreCase);
			HtLevel xE2P5vd1VUM = null;
			if (jobject_0?["level"] != null)
			{
				xE2P5vd1VUM = hX5CHhuQPJj(LIoP5B7H3tp, jobject_0["level"], out var string_);
				if (xE2P5vd1VUM == null)
				{
					Fail(mcpToolResult_0, string_);
					return;
				}
			}
			List<HtSlab> list = LIoP5B7H3tp.Slabs.Where((HtSlab s) => !JraCHJjIxvF(s) && s.Thickness > 0.01).ToList();
			List<HtSlab> list2 = LIoP5B7H3tp.Slabs.Where(JraCHJjIxvF).ToList();
			int num = list.Sum((HtSlab s) => (s.Holes != null) ? s.Holes.Count : 0) + list2.Count;
			int num2 = LIoP5B7H3tp.Walls.Sum((HtWall w) => ((w.Holes != null) ? w.Holes.Count : 0) + ((w.Openings != null) ? w.Openings.Count : 0));
			List<HtNode> list3 = LIoP5B7H3tp.Nodes.Where((HtNode n) =>
			{
				if (n == null)
				{
					return false;
				}
				if (n.Restraints != null && n.Restraints.Length >= 6)
				{
					return true;
				}
				return n.Springs != null && n.Springs.Any((double v) => v > 0.0);
			}).ToList();
			JArray jArray = new JArray();
			foreach (HtSlab item in list)
			{
				if ((xE2P5vd1VUM != null && item.Story != xE2P5vd1VUM.StoryIndex) || item.Holes == null)
				{
					continue;
				}
				for (int num3 = 0; num3 < item.Holes.Count; num3++)
				{
					List<HtVec> list4 = item.Holes[num3];
					if (list4 == null || list4.Count < 3)
					{
						continue;
					}
					JObject jObject = new JObject
					{
						["target_type"] = "slab",
						["host_id"] = item.Id,
						["host_name"] = item.Name,
						["hole_index"] = num3,
						["level"] = LevelName(LIoP5B7H3tp, item.Story),
						["vertices"] = list4.Count,
						["x_min"] = Math.Round(list4.Min((HtVec p) => p.X), 3),
						["x_max"] = Math.Round(list4.Max((HtVec p) => p.X), 3),
						["y_min"] = Math.Round(list4.Min((HtVec p) => p.Y), 3),
						["y_max"] = Math.Round(list4.Max((HtVec p) => p.Y), 3)
					};
					if (i4yP5Gl0kGp)
					{
						jObject["points"] = new JArray(list4.Select((HtVec p) => new JArray(Math.Round(p.X, 3), Math.Round(p.Y, 3), Math.Round(p.Z, 3))));
					}
					jArray.Add(jObject);
				}
			}
			foreach (HtSlab item2 in list2)
			{
				if (xE2P5vd1VUM == null || item2.Story == xE2P5vd1VUM.StoryIndex)
				{
					jArray.Add(new JObject
					{
						["target_type"] = "slab_standalone",
						["id"] = item2.Id,
						["name"] = item2.Name,
						["level"] = LevelName(LIoP5B7H3tp, item2.Story),
						["x_min"] = Math.Round(Math.Min(item2.X1, item2.X2), 3),
						["x_max"] = Math.Round(Math.Max(item2.X1, item2.X2), 3),
						["y_min"] = Math.Round(Math.Min(item2.Y1, item2.Y2), 3),
						["y_max"] = Math.Round(Math.Max(item2.Y1, item2.Y2), 3)
					});
				}
			}
			foreach (HtWall wall in LIoP5B7H3tp.Walls)
			{
				if (xE2P5vd1VUM != null && wall.Story != xE2P5vd1VUM.StoryIndex)
				{
					continue;
				}
				if (wall.Holes != null)
				{
					for (int num4 = 0; num4 < wall.Holes.Count; num4++)
					{
						List<HtVec> list5 = wall.Holes[num4];
						if (list5 == null || list5.Count < 3)
						{
							continue;
						}
						JObject jObject2 = new JObject
						{
							["target_type"] = "wall",
							["host_id"] = wall.Id,
							["host_name"] = wall.Name,
							["pier_label"] = wall.PierLabel,
							["hole_index"] = num4,
							["level"] = LevelName(LIoP5B7H3tp, wall.Story),
							["vertices"] = list5.Count,
							["z_min"] = Math.Round(list5.Min((HtVec p) => p.Z), 3),
							["z_max"] = Math.Round(list5.Max((HtVec p) => p.Z), 3)
						};
						if (i4yP5Gl0kGp)
						{
							jObject2["points"] = new JArray(list5.Select((HtVec p) => new JArray(Math.Round(p.X, 3), Math.Round(p.Y, 3), Math.Round(p.Z, 3))));
						}
						jArray.Add(jObject2);
					}
				}
				if (wall.Openings == null)
				{
					continue;
				}
				for (int num5 = 0; num5 < wall.Openings.Count; num5++)
				{
					FemWallOpening femWallOpening = wall.Openings[num5];
					if (femWallOpening != null)
					{
						jArray.Add(new JObject
						{
							["target_type"] = "wall",
							["host_id"] = wall.Id,
							["host_name"] = wall.Name,
							["name"] = femWallOpening.Name,
							["opening_index"] = num5,
							["level"] = LevelName(LIoP5B7H3tp, wall.Story),
							["u1"] = Math.Round(femWallOpening.X1, 3),
							["u2"] = Math.Round(femWallOpening.X2, 3),
							["z1"] = Math.Round(femWallOpening.Z1, 3),
							["z2"] = Math.Round(femWallOpening.Z2, 3)
						});
					}
				}
			}
			JArray value = new JArray(list3.Where((HtNode n) => xE2P5vd1VUM == null || n.Story == xE2P5vd1VUM.StoryIndex).Take(i4yP5Gl0kGp ? 500 : 50).Select((HtNode n) =>
			{
				JObject jObject4 = new JObject
				{
					["node_id"] = n.Id,
					["level"] = LevelName(LIoP5B7H3tp, n.Story),
					["x"] = Math.Round(n.X, 3),
					["y"] = Math.Round(n.Y, 3),
					["z"] = Math.Round(n.Z, 3),
					["support_type"] = WAVCHX7I7jY(n.Restraints, n.Springs)
				};
				if (n.Restraints != null && n.Restraints.Length >= 6)
				{
					jObject4["restraints"] = new JArray(n.Restraints.Take(6).Select((Func<bool, object>)((bool v) => v)));
				}
				if (n.Springs != null && n.Springs.Any((double v) => v > 0.0))
				{
					jObject4["springs"] = new JArray(from v in n.Springs.Take(6)
						select Math.Round(v, 3));
				}
				return jObject4;
			}));
			JArray value2 = new JArray(LIoP5B7H3tp.Walls.Where((HtWall w) => xE2P5vd1VUM == null || w.Story == xE2P5vd1VUM.StoryIndex).Select((HtWall w) =>
			{
				JObject jObject4 = new JObject
				{
					["id"] = w.Id,
					["name"] = w.Name,
					["pier_label"] = w.PierLabel,
					["spandrel_label"] = w.SpandrelLabel,
					["level"] = LevelName(LIoP5B7H3tp, w.Story)
				};
				HtSectionCatalogItem? sectionItem = w.SectionItem;
				object obj;
				if (sectionItem == null)
				{
					obj = null;
				}
				else
				{
					obj = sectionItem.SectionName;
					if (obj != null)
					{
						goto IL_009f;
					}
				}
				obj = w.SectionName;
				goto IL_009f;
				IL_009f:
				jObject4["section"] = (string?)obj;
				jObject4["material"] = w.SectionItem?.MaterialName;
				jObject4["thickness_mm"] = Math.Round(w.Thickness * 1000.0, 1);
				JObject jObject5 = jObject4;
				if (i4yP5Gl0kGp)
				{
					jObject5["x1"] = Math.Round(w.X1, 3);
					jObject5["y1"] = Math.Round(w.Y1, 3);
					jObject5["x2"] = Math.Round(w.X2, 3);
					jObject5["y2"] = Math.Round(w.Y2, 3);
					jObject5["z_bottom"] = Math.Round(Math.Min(w.ZBot, w.ZTop), 3);
					jObject5["z_top"] = Math.Round(Math.Max(w.ZBot, w.ZTop), 3);
					jObject5["length_m"] = Math.Round(w.Length, 3);
					jObject5["height_m"] = Math.Round(w.Height, 3);
					jObject5["auto_restrain_base"] = w.AutoRestrainBase;
					jObject5["holes_count"] = ((w.Holes != null) ? w.Holes.Count : 0) + ((w.Openings != null) ? w.Openings.Count : 0);
				}
				return jObject5;
			}));
			JArray value3 = new JArray(LIoP5B7H3tp.NoneAreas.Select((FemLoadArea na) =>
			{
				JObject jObject4 = new JObject
				{
					["id"] = na.Id,
					["name"] = na.Name,
					["distribution_type"] = na.DistributionType,
					["is_normal_load"] = na.IsNormalLoad,
					["area_m2"] = Math.Round(na.GLaNGwgkphO(), 3),
					["vertices"] = ((na.Boundary != null) ? na.Boundary.Count : 0)
				};
				if (na.CaseLoads != null && na.CaseLoads.Count > 0)
				{
					JObject jObject5 = new JObject();
					foreach (KeyValuePair<string, double> caseLoad in na.CaseLoads)
					{
						jObject5[caseLoad.Key] = Math.Round(caseLoad.Value, 3);
					}
					jObject4["case_loads"] = jObject5;
				}
				if (i4yP5Gl0kGp && na.Boundary != null)
				{
					jObject4["points"] = new JArray(na.Boundary.Select((HtVec p) => new JArray(Math.Round(p.X, 3), Math.Round(p.Y, 3), Math.Round(p.Z, 3))));
				}
				return jObject4;
			}));
			JObject jObject3 = new JObject
			{
				["units"] = "toa do: m; tiet dien: mm; tai: kN, kN/m, kN/m2, kNm",
				["slab_distribution_mode"] = LIoP5B7H3tp.SlabDistributionMode.ToString(),
				["levels"] = new JArray(from l in FemGridHelper.wZVNSLFFZ1x(LIoP5B7H3tp)
					select new JObject
					{
						["name"] = l.Name,
						["elevation_m"] = Math.Round(l.Elevation, 3),
						["index"] = l.StoryIndex
					}),
				["grids"] = new JArray(LIoP5B7H3tp.Grids.Select((HtGridLine g) => new JObject
				{
					["name"] = g.Name,
					["axis"] = (FemGridHelper.aL5NyFijIPR(g) ? "X_const" : (FemGridHelper.QIhNyYfuVLW(g) ? "Y_const" : "angled")),
					["x1"] = Math.Round(g.X1, 3),
					["y1"] = Math.Round(g.Y1, 3),
					["x2"] = Math.Round(g.X2, 3),
					["y2"] = Math.Round(g.Y2, 3)
				})),
				["materials"] = new JArray(from m in LIoP5B7H3tp.Materials
					where m.Type != "Rebar"
					select new JObject
					{
						["name"] = m.Name,
						["type"] = m.Type,
						["e_gpa"] = Math.Round(m.E / 1000000.0, 2)
					}),
				["sections"] = new JArray(LIoP5B7H3tp.Sections.Select((HtSectionCatalogItem s) => syuCHrPKUip(LIoP5B7H3tp, s))),
				["diaphragms"] = new JArray(from d in LIoP5B7H3tp.Diaphragms.Where((StoryDiaphragm d) =>
					{
						if (d == null)
						{
							return false;
						}
						return xE2P5vd1VUM == null || d.Story == xE2P5vd1VUM.StoryIndex;
					})
					orderby d.Z
					select new JObject
					{
						["name"] = d.Name,
						["level"] = LevelName(LIoP5B7H3tp, d.Story),
						["story"] = d.Story,
						["z_m"] = Math.Round(d.Z, 3),
						["mode"] = d.Mode.ToString(),
						["auto_center"] = d.AutoCenter,
						["master_x"] = Math.Round(d.MasterX, 3),
						["master_y"] = Math.Round(d.MasterY, 3)
					}),
				["load_cases"] = new JArray(LIoP5B7H3tp.RevitLoadCases.Select((HtRevitLoadCase lc) => new JObject
				{
					["name"] = lc.Name,
					["nature"] = lc.Nature,
					["is_self_weight"] = lc.IsSelfWeight,
					["self_weight_multiplier"] = Math.Round(lc.SelfWeightMultiplier, 3)
				})),
				["load_combos"] = new JArray(LIoP5B7H3tp.RevitCombinations.Select((HtRevitLoadCombination cb) =>
				{
					JObject jObject4 = new JObject();
					foreach (KeyValuePair<string, double> component in cb.Components)
					{
						jObject4[component.Key] = Math.Round(component.Value, 3);
					}
					return new JObject
					{
						["name"] = cb.Name,
						["type"] = cb.Type,
						["state"] = cb.State,
						["is_run"] = cb.IsRun,
						["formula"] = cb.FormulaDisplay,
						["components"] = jObject4
					};
				})),
				["walls"] = value2,
				["openings"] = jArray,
				["none_areas"] = value3,
				["supports"] = value,
				["counts"] = new JObject
				{
					["columns"] = LIoP5B7H3tp.Columns.Count,
					["beams"] = LIoP5B7H3tp.Beams.Count,
					["slabs"] = list.Count,
					["walls"] = LIoP5B7H3tp.Walls.Count,
					["openings"] = num + num2,
					["none_areas"] = LIoP5B7H3tp.NoneAreas.Count,
					["diaphragms"] = LIoP5B7H3tp.Diaphragms.Count,
					["explicit_supports"] = list3.Count,
					["load_cases"] = LIoP5B7H3tp.RevitLoadCases.Count,
					["load_combos"] = LIoP5B7H3tp.RevitCombinations.Count,
					["nodes"] = LIoP5B7H3tp.Nodes.Count
				},
				["is_solved"] = LIoP5B7H3tp.CaseResultsCache.Count > 0
			};
			if (i4yP5Gl0kGp)
			{
				jObject3["columns"] = new JArray(LIoP5B7H3tp.Columns.Where((HtColumn c) =>
				{
					if (c.NBot == null || c.NTop == null)
					{
						return false;
					}
					return xE2P5vd1VUM == null || c.Story == xE2P5vd1VUM.StoryIndex;
				}).Select((HtColumn c) =>
				{
					JObject jObject4 = new JObject
					{
						["id"] = c.Id,
						["name"] = c.Name,
						["level"] = LevelName(LIoP5B7H3tp, c.Story),
						["x"] = Math.Round(c.NTop.X, 3),
						["y"] = Math.Round(c.NTop.Y, 3),
						["z_bottom"] = Math.Round(c.NBot.Z, 3),
						["z_top"] = Math.Round(c.NTop.Z, 3)
					};
					HtSectionCatalogItem? sectionItem = c.SectionItem;
					object obj;
					if (sectionItem != null)
					{
						obj = sectionItem.SectionName;
						if (obj != null)
						{
							goto IL_00f5;
						}
					}
					else
					{
						obj = null;
					}
					obj = c.SectionName;
					goto IL_00f5;
					IL_00f5:
					jObject4["section"] = (string?)obj;
					jObject4["material"] = c.SectionItem?.MaterialName;
					jObject4["rotation_deg"] = c.RotationDeg;
					JObject jObject5 = jObject4;
					if (c.Releases != null && c.Releases.Any((bool v) => v))
					{
						jObject5["releases"] = nWDCH0u4ytN(c.Releases);
					}
					return jObject5;
				}));
				jObject3["beams"] = new JArray(LIoP5B7H3tp.Beams.Where((HtBeam b) =>
				{
					if (b.N1 == null || b.N2 == null)
					{
						return false;
					}
					return xE2P5vd1VUM == null || b.Story == xE2P5vd1VUM.StoryIndex;
				}).Select((HtBeam b) =>
				{
					JObject jObject4 = new JObject
					{
						["id"] = b.Id,
						["name"] = b.Name,
						["level"] = LevelName(LIoP5B7H3tp, b.Story),
						["x1"] = Math.Round(b.N1.X, 3),
						["y1"] = Math.Round(b.N1.Y, 3),
						["z1"] = Math.Round(b.N1.Z, 3),
						["x2"] = Math.Round(b.N2.X, 3),
						["y2"] = Math.Round(b.N2.Y, 3),
						["z2"] = Math.Round(b.N2.Z, 3),
						["z"] = Math.Round(b.N1.Z, 3),
						["is_sloped"] = Math.Abs(b.N1.Z - b.N2.Z) > 0.001,
						["length_m"] = Math.Round(b.L, 3)
					};
					object obj;
					if (!b.IsNullSection)
					{
						HtSectionCatalogItem? sectionItem = b.SectionItem;
						if (sectionItem == null)
						{
							obj = null;
						}
						else
						{
							obj = sectionItem.SectionName;
							if (obj != null)
							{
								goto IL_01b9;
							}
						}
						obj = b.SectionName;
					}
					else
					{
						obj = "None";
					}
					goto IL_01b9;
					IL_01b9:
					jObject4["section"] = (string?)obj;
					jObject4["material"] = b.SectionItem?.MaterialName;
					JObject jObject5 = jObject4;
					if (b.Releases != null && b.Releases.Any((bool v) => v))
					{
						jObject5["releases"] = nWDCH0u4ytN(b.Releases);
					}
					return jObject5;
				}));
				jObject3["slabs"] = new JArray(from s in list
					where xE2P5vd1VUM == null || s.Story == xE2P5vd1VUM.StoryIndex
					select new JObject
					{
						["id"] = s.Id,
						["name"] = s.Name,
						["level"] = LevelName(LIoP5B7H3tp, s.Story),
						["section"] = s.SectionItem?.SectionName,
						["material"] = s.SectionItem?.MaterialName,
						["thickness_mm"] = Math.Round(s.Thickness * 1000.0),
						["x_min"] = Math.Round(s.X1, 3),
						["x_max"] = Math.Round(s.X2, 3),
						["y_min"] = Math.Round(s.Y1, 3),
						["y_max"] = Math.Round(s.Y2, 3),
						["vertices"] = s.Boundary.Count,
						["holes_count"] = ((s.Holes != null) ? s.Holes.Count : 0)
					});
			}
			jObject3["message"] = $"Mo hinh: {LIoP5B7H3tp.Levels.Count} tang, {LIoP5B7H3tp.Grids.Count} truc, {LIoP5B7H3tp.Columns.Count} cot, {LIoP5B7H3tp.Beams.Count} dam, {list.Count} san, {LIoP5B7H3tp.Walls.Count} vach, {num + num2} lo mo, {LIoP5B7H3tp.Diaphragms.Count} tam cung, {LIoP5B7H3tp.RevitLoadCases.Count} load cases, {LIoP5B7H3tp.RevitCombinations.Count} combos.";
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = jObject3;
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_define_material", "Dinh nghia hoac cap nhat mot vat lieu ket cau cua mo hinh FEM 3D. Cac mac chuan (B15..B40, SS400, Q235, Q345, A36, A572 Gr50) da co san - chi can tool nay cho vat lieu khac hoac de sua thong so.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten vat lieu, vi du 'B45', 'S355'\" },\n                    \"type\": { \"type\": \"string\", \"enum\": [\"concrete\", \"steel\"], \"description\": \"Loai vat lieu: concrete hoac steel\" },\n                    \"e_gpa\": { \"type\": \"number\", \"description\": \"Modun dan hoi (GPa), vi du 37.5 hoac 206\" },\n                    \"density_kn_m3\": { \"type\": \"number\", \"description\": \"Trong luong rieng (kN/m3); mac dinh 25 (be tong) / 78.5 (thep)\" },\n                    \"nu\": { \"type\": \"number\", \"description\": \"He so Poisson; mac dinh 0.2 / 0.3\" },\n                    \"rb_mpa\": { \"type\": \"number\", \"description\": \"Cuong do chiu nen tinh toan Rb (MPa)\" },\n                    \"rbt_mpa\": { \"type\": \"number\", \"description\": \"Cuong do chiu keo tinh toan Rbt (MPa)\" },\n                    \"fy_mpa\": { \"type\": \"number\", \"description\": \"Gioi han chay thep Fy (MPa)\" },\n                    \"fu_mpa\": { \"type\": \"number\", \"description\": \"Gioi han ben thep Fu (MPa)\" }\n                },\n                \"required\": [\"name\", \"type\", \"e_gpa\"]\n            }", RequiresTransaction = false)]
	public void oudCH8xd5dD(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			FemMaterialLibrary.DTRNIPNUej2(htFemEngine);
			string text = jobject_0?.Value<string>("name")?.Trim();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("type");
				if (obj != null)
				{
					goto IL_0023;
				}
			}
			obj = string.Empty;
			goto IL_0023;
			IL_0023:
			string text2 = ((string)obj).Trim().ToLowerInvariant();
			double? num = jobject_0?.Value<double?>("e_gpa");
			if (string.IsNullOrWhiteSpace(text))
			{
				Fail(mcpToolResult_0, "Thieu 'name'.");
				return;
			}
			if (text2 != "concrete" && text2 != "steel")
			{
				Fail(mcpToolResult_0, "'type' phai la 'concrete' hoac 'steel'.");
				return;
			}
			bool flag = text2 == "steel";
			if (num.HasValue && !(num.Value < 1.0) && num.Value <= 400.0)
			{
				pR8CHNif5o1("MCP: dinh nghia vat lieu");
				HtMaterialDefinition htMaterialDefinition2 = FemMaterialLibrary.qFMNIb6bvUq(htFemEngine, text);
				bool flag2;
				if (flag2 = htMaterialDefinition2 == null || !string.Equals(htMaterialDefinition2.Name, text, StringComparison.OrdinalIgnoreCase))
				{
					htMaterialDefinition2 = new HtMaterialDefinition
					{
						Name = text
					};
					htFemEngine.Materials.Add(htMaterialDefinition2);
				}
				htMaterialDefinition2.Type = (flag ? "Steel" : "Concrete");
				htMaterialDefinition2.E = num.Value * 1000000.0;
				htMaterialDefinition2.Nu = jobject_0?.Value<double?>("nu") ?? (flag ? 0.3 : 0.2);
				htMaterialDefinition2.Density = jobject_0?.Value<double?>("density_kn_m3") ?? ((!flag) ? 25.0 : 78.5);
				if (jobject_0 != null && jobject_0.Value<double?>("rb_mpa").HasValue)
				{
					htMaterialDefinition2.Rb = jobject_0.Value<double>("rb_mpa");
				}
				if (jobject_0 != null && jobject_0.Value<double?>("rbt_mpa").HasValue)
				{
					htMaterialDefinition2.Rbt = jobject_0.Value<double>("rbt_mpa");
				}
				if (jobject_0 != null && jobject_0.Value<double?>("fy_mpa").HasValue)
				{
					htMaterialDefinition2.Fy = jobject_0.Value<double>("fy_mpa");
				}
				if (jobject_0 != null && jobject_0.Value<double?>("fu_mpa").HasValue)
				{
					htMaterialDefinition2.Fu = jobject_0.Value<double>("fu_mpa");
				}
				FemMaterialLibrary.SSBNItimGwo(htFemEngine);
				htFemEngine.WyaN5hvxMNv();
				bmjCHcJBnXh(htFemEngine);
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = $"{(flag2 ? "Da them" : "Da cap nhat")} vat lieu {htMaterialDefinition2.Name} ({htMaterialDefinition2.Type}, E = {num.Value} GPa).",
					["name"] = htMaterialDefinition2.Name,
					["created"] = flag2
				};
			}
			else
			{
				Fail(mcpToolResult_0, "'e_gpa' khong hop le - nhap theo GPa (vi du 30 cho be tong, 206 cho thep).");
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_define_section", "Dinh nghia (luu vao danh muc) hoac cap nhat mot tiet dien cua mo hinh FEM 3D: dam, cot, san hoac vach cung (role = beam | column | slab | wall). Bat buoc dung truoc khi gan thep hinh. Sua tiet dien da co se tu dong cap nhat moi cau kien dang dung no.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten tiet dien; bo trong thi tu sinh (D220x400, C300x300, S120, W200, I450x200x9x14...)\" },\n                    \"role\": { \"type\": \"string\", \"enum\": [\"beam\", \"column\", \"slab\", \"wall\"], \"description\": \"Dung cho dam, cot, san hay vach cung\" },\n                    \"shape\": { \"type\": \"string\", \"enum\": [\"ConcreteRect\", \"ConcreteCircle\", \"ConcreteTee\", \"ConcreteI\", \"SteelI\", \"SteelBox\", \"SteelPipe\", \"SteelChannel\", \"SteelAngle\", \"SteelTee\", \"SteelDoubleAngle\", \"SteelDoubleChannel\", \"Slab\", \"Wall\"], \"description\": \"Mac dinh ConcreteRect (hoac Slab/Wall theo role)\" },\n                    \"material\": { \"type\": \"string\", \"description\": \"Ten vat lieu trong mo hinh, vi du B25, SS400. Mac dinh B25 cho be tong, SS400 cho thep\" },\n                    \"b\": { \"type\": \"number\", \"description\": \"Be rong b / be rong canh (mm)\" },\n                    \"h\": { \"type\": \"number\", \"description\": \"Chieu cao h (mm)\" },\n                    \"tw\": { \"type\": \"number\", \"description\": \"Chieu day bung (mm) - I, Channel, Tee, Box\" },\n                    \"tf\": { \"type\": \"number\", \"description\": \"Chieu day canh (mm) - I, Channel, Tee, Box\" },\n                    \"d\": { \"type\": \"number\", \"description\": \"Duong kinh ngoai (mm) - Circle, Pipe\" },\n                    \"t\": { \"type\": \"number\", \"description\": \"Chieu day thanh (mm) - Pipe, Angle\" },\n                    \"thickness\": { \"type\": \"number\", \"description\": \"Chieu day san hoac vach (mm) - khi role = slab hoac wall\" }\n                },\n                \"required\": [\"role\"]\n            }", RequiresTransaction = false)]
	public void IbNCH5Fm5F1(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			FemMaterialLibrary.DTRNIPNUej2(htFemEngine);
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("name");
				if (obj != null)
				{
					if (obj == null)
					{
						goto IL_001c;
					}
					goto IL_04a2;
				}
			}
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("section_name");
				if (obj != null)
				{
					goto IL_04a2;
				}
			}
			goto IL_001c;
			IL_001e:
			object obj2;
			string text = (string)obj2;
			object obj3;
			if (jobject_0 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = jobject_0.Value<string>("role");
				if (obj3 != null)
				{
					goto IL_002e;
				}
			}
			obj3 = "beam";
			goto IL_002e;
			IL_001c:
			obj2 = null;
			goto IL_001e;
			IL_04a2:
			obj2 = ((string)obj).Trim();
			goto IL_001e;
			IL_002e:
			string text2 = ((string)obj3).Trim().ToLowerInvariant();
			string text3 = jobject_0?.Value<string>("shape");
			string string_ = jobject_0?.Value<string>("material");
			double num = jobject_0?.Value<double?>("b") ?? (jobject_0?.Value<double?>("width")).GetValueOrDefault();
			double num2 = jobject_0?.Value<double?>("h") ?? (jobject_0?.Value<double?>("height")).GetValueOrDefault();
			double num3 = (jobject_0?.Value<double?>("tw")).GetValueOrDefault();
			double num4 = (jobject_0?.Value<double?>("tf")).GetValueOrDefault();
			double valueOrDefault = (jobject_0?.Value<double?>("d")).GetValueOrDefault();
			double valueOrDefault2 = (jobject_0?.Value<double?>("t")).GetValueOrDefault();
			if (!(text2 != "beam") || !(text2 != "column") || !(text2 != "slab") || !(text2 != "wall"))
			{
				HtSectionShapeType result = ((text2 == "slab") ? HtSectionShapeType.Slab : ((text2 == "wall") ? HtSectionShapeType.Wall : HtSectionShapeType.ConcreteRect));
				if (string.IsNullOrWhiteSpace(text3) || Enum.TryParse<HtSectionShapeType>(text3, ignoreCase: true, out result))
				{
					bool flag = result.ToString().StartsWith("Steel", StringComparison.Ordinal);
					if (string.IsNullOrWhiteSpace(string_))
					{
						string_ = (flag ? "SS400" : "B25");
					}
					if (!v8VCHbaA0Ro(htFemEngine, ref string_, out var string_2))
					{
						Fail(mcpToolResult_0, string_2);
						return;
					}
					pR8CHNif5o1("MCP: dinh nghia tiet dien");
					bool flag2 = false;
					HtSectionCatalogItem htSectionCatalogItem2;
					if (result == HtSectionShapeType.Wall || text2 == "wall")
					{
						double num5 = jobject_0?.Value<double?>("thickness") ?? jobject_0?.Value<double?>("thickness_mm") ?? ((!(valueOrDefault2 > 0.0)) ? num2 : valueOrDefault2);
						if (!(num5 >= 50.0) || num5 > 3000.0)
						{
							Fail(mcpToolResult_0, $"Chieu day vach {num5} khong hop le - nhap 'thickness' theo mm (50..3000).");
							return;
						}
						HtSectionCatalogItem htSectionCatalogItem = ((!string.IsNullOrWhiteSpace(text)) ? FemMaterialLibrary.Find(htFemEngine, text) : null);
						if (htSectionCatalogItem == null || !FemMaterialLibrary.tDTNIhvDKXO(htSectionCatalogItem))
						{
							htSectionCatalogItem2 = FemMaterialLibrary.T4GNIWU48K8(htFemEngine, num5, string_, text);
						}
						else
						{
							htSectionCatalogItem.DepthH = Math.Round(num5, 1);
							htSectionCatalogItem.MaterialName = string_;
							HtMaterialDefinition htMaterialDefinition2 = FemMaterialLibrary.qFMNIb6bvUq(htFemEngine, string_);
							if (htMaterialDefinition2 != null)
							{
								htSectionCatalogItem.MaterialKind = ((htMaterialDefinition2.Type == "Steel") ? HtMaterialKind.Steel : HtMaterialKind.Concrete);
								htSectionCatalogItem.ConcreteMaterial = htMaterialDefinition2.DisplayName;
							}
							htSectionCatalogItem2 = htSectionCatalogItem;
							flag2 = true;
						}
					}
					else if (result != HtSectionShapeType.Slab && !(text2 == "slab"))
					{
						string text4 = null;
						switch (result)
						{
						case HtSectionShapeType.SteelAngle:
						case HtSectionShapeType.SteelDoubleAngle:
							if (!(num >= 20.0) || num2 < 20.0 || valueOrDefault2 <= 0.0)
							{
								text4 = "Thep goc can b, h va t (mm).";
							}
							break;
						case HtSectionShapeType.ConcreteCircle:
							if (valueOrDefault < 50.0)
							{
								text4 = "Tiet dien tron can d (mm, >= 50).";
							}
							break;
						case HtSectionShapeType.ConcreteRect:
							if (!(num >= 50.0) || num2 < 50.0)
							{
								text4 = "Tiet dien chu nhat can b va h (mm, >= 50).";
							}
							break;
						default:
							if (num < 20.0 || num2 < 20.0 || num3 <= 0.0 || num4 <= 0.0 || !(num3 < num) || 2.0 * num4 >= num2)
							{
								text4 = $"Tiet dien {result} can b, h, tw, tf (mm).";
							}
							break;
						case HtSectionShapeType.SteelBox:
							if (!(num3 > 0.0))
							{
								num3 = valueOrDefault2;
							}
							if (!(num4 > 0.0))
							{
								num4 = valueOrDefault2;
							}
							if (num < 20.0 || num2 < 20.0 || num3 <= 0.0 || num4 <= 0.0 || !(2.0 * num3 < num) || !(2.0 * num4 < num2))
							{
								text4 = "Thep hop can b, h va t (hoac tw, tf) (mm).";
							}
							break;
						case HtSectionShapeType.SteelPipe:
							if (valueOrDefault < 20.0 || valueOrDefault2 <= 0.0 || 2.0 * valueOrDefault2 >= valueOrDefault)
							{
								text4 = "Thep ong can d va t (mm), 2t < d.";
							}
							break;
						}
						if (text4 != null)
						{
							Fail(mcpToolResult_0, text4);
							return;
						}
						if (num > 5000.0 || num2 > 5000.0 || !(valueOrDefault <= 5000.0))
						{
							Fail(mcpToolResult_0, "Kich thuoc qua lon - don vi la mm.");
							return;
						}
						HtSectionCatalogItem htSectionCatalogItem3 = new HtSectionCatalogItem
						{
							SectionName = (text ?? string.Empty),
							Type = ((text2 == "column") ? "Column" : "Beam"),
							ShapeType = result,
							MaterialName = string_,
							WidthB = num,
							DepthH = num2,
							WebTw = num3,
							FlangeTf = num4,
							DiameterD = valueOrDefault,
							WallThicknessT = ((!(valueOrDefault2 <= 0.0)) ? valueOrDefault2 : ((result != HtSectionShapeType.SteelBox) ? 0.0 : num3))
						};
						HtSectionCatalogItem htSectionCatalogItem4 = FemMaterialLibrary.Find(htFemEngine, text);
						if (htSectionCatalogItem4 == null || FemMaterialLibrary.IsSlab(htSectionCatalogItem4) || FemMaterialLibrary.tDTNIhvDKXO(htSectionCatalogItem4))
						{
							htSectionCatalogItem2 = FemMaterialLibrary.rmiNIfyS0m7(htFemEngine, htSectionCatalogItem3);
						}
						else
						{
							htSectionCatalogItem4.Type = htSectionCatalogItem3.Type;
							htSectionCatalogItem4.ShapeType = htSectionCatalogItem3.ShapeType;
							htSectionCatalogItem4.MaterialName = htSectionCatalogItem3.MaterialName;
							htSectionCatalogItem4.WidthB = htSectionCatalogItem3.WidthB;
							htSectionCatalogItem4.DepthH = htSectionCatalogItem3.DepthH;
							htSectionCatalogItem4.WebTw = htSectionCatalogItem3.WebTw;
							htSectionCatalogItem4.FlangeTf = htSectionCatalogItem3.FlangeTf;
							htSectionCatalogItem4.DiameterD = htSectionCatalogItem3.DiameterD;
							htSectionCatalogItem4.WallThicknessT = htSectionCatalogItem3.WallThicknessT;
							HtMaterialDefinition htMaterialDefinition3 = FemMaterialLibrary.qFMNIb6bvUq(htFemEngine, string_);
							htSectionCatalogItem4.MaterialKind = ((htMaterialDefinition3 != null && htMaterialDefinition3.Type == "Steel") ? HtMaterialKind.Steel : HtMaterialKind.Concrete);
							if (htMaterialDefinition3 != null)
							{
								htSectionCatalogItem4.ConcreteMaterial = htMaterialDefinition3.DisplayName;
							}
							htSectionCatalogItem2 = htSectionCatalogItem4;
							flag2 = true;
						}
					}
					else
					{
						double num6 = jobject_0?.Value<double?>("thickness") ?? jobject_0?.Value<double?>("thickness_mm") ?? num2;
						if (!(num6 >= 30.0) || !(num6 <= 2000.0))
						{
							Fail(mcpToolResult_0, $"Chieu day san {num6} khong hop le - nhap 'thickness' theo mm (30..2000).");
							return;
						}
						HtSectionCatalogItem htSectionCatalogItem5 = ((!string.IsNullOrWhiteSpace(text)) ? FemMaterialLibrary.Find(htFemEngine, text) : null);
						if (htSectionCatalogItem5 != null && FemMaterialLibrary.IsSlab(htSectionCatalogItem5))
						{
							htSectionCatalogItem5.DepthH = Math.Round(num6, 1);
							htSectionCatalogItem5.MaterialName = string_;
							HtMaterialDefinition htMaterialDefinition4 = FemMaterialLibrary.qFMNIb6bvUq(htFemEngine, string_);
							if (htMaterialDefinition4 != null)
							{
								htSectionCatalogItem5.MaterialKind = ((htMaterialDefinition4.Type == "Steel") ? HtMaterialKind.Steel : HtMaterialKind.Concrete);
								htSectionCatalogItem5.ConcreteMaterial = htMaterialDefinition4.DisplayName;
							}
							htSectionCatalogItem2 = htSectionCatalogItem5;
							flag2 = true;
						}
						else
						{
							htSectionCatalogItem2 = FemMaterialLibrary.aLmNISU3BSZ(htFemEngine, num6, string_);
						}
					}
					int num7 = FemMaterialLibrary.hUBNIofbGs0(htFemEngine, htSectionCatalogItem2);
					FemMaterialLibrary.SSBNItimGwo(htFemEngine);
					htFemEngine.WyaN5hvxMNv();
					bmjCHcJBnXh(htFemEngine);
					JObject jObject = syuCHrPKUip(htFemEngine, htSectionCatalogItem2);
					jObject["message"] = (flag2 ? "Da cap nhat" : "Da luu") + " tiet dien " + htSectionCatalogItem2.DisplayWithMaterial + " vao danh muc" + ((num7 <= 0) ? "." : $"; {num7} cau kien dang dung da cap nhat.");
					jObject["updated_existing"] = flag2;
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data = jObject;
				}
				else
				{
					Fail(mcpToolResult_0, "Hinh dang '" + text3 + "' khong hop le. Hop le: " + string.Join(", ", Enum.GetNames(typeof(HtSectionShapeType))));
				}
			}
			else
			{
				Fail(mcpToolResult_0, "'role' phai la beam, column, slab hoac wall.");
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	public void O6CCHuXSQGs(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine UttP5wFuD96 = HtAnalysisSession.IowN12jq6hx();
			FemMaterialLibrary.SSBNItimGwo(UttP5wFuD96);
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["sections"] = new JArray(UttP5wFuD96.Sections.Select((HtSectionCatalogItem s) => syuCHrPKUip(UttP5wFuD96, s))),
				["materials"] = new JArray(from m in UttP5wFuD96.Materials
					where m.Type != "Rebar"
					select m.Name),
				["message"] = $"Danh muc co {UttP5wFuD96.Sections.Count} tiet dien."
			};
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_add_columns", "Them NHIEU cot vao mo hinh FEM 3D trong mot lenh, theo giao truc ('A-1') hoac toa do '[x, y]' (m). Cot chay lien tuc tu from_level den to_level (moi tang mot doan). Cot da co duoc bo qua.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"at\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach vi tri cot: giao truc 'A-1' hoac toa do '[2.5, 3.0]' (m). Vi du: ['A-1', 'A-2', '[2.5, 3.0]']\" },\n                    \"all_grid_intersections\": { \"type\": \"boolean\", \"description\": \"true: dat cot tai moi giao truc (bo qua 'at')\" },\n                    \"section\": { \"type\": \"string\", \"description\": \"Ten tiet dien trong danh muc, hoac 'bxh' mm (vi du '300x300')\" },\n                    \"material\": { \"type\": \"string\", \"description\": \"Chi dung khi 'section' la 'bxh' chua co trong danh muc; mac dinh B25\" },\n                    \"from_level\": { \"type\": \"string\", \"description\": \"Tang chan cot (ten hoac cao do); mac dinh tang thap nhat\" },\n                    \"to_level\": { \"type\": \"string\", \"description\": \"Tang dinh cot; mac dinh tang cao nhat\" },\n                    \"rotation_deg\": { \"type\": \"number\", \"description\": \"Goc xoay tiet dien quanh truc Z (do), mac dinh 0\" }\n                },\n                \"required\": [\"section\"]\n            }", RequiresTransaction = false)]
	public void QwACH1Y0ge0(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine yju4XAN5B8vaWQyoLta7_ = HtAnalysisSession.IowN12jq6hx();
			List<HtLevel> list = FemGridHelper.wZVNSLFFZ1x(yju4XAN5B8vaWQyoLta7_);
			if (list.Count >= 2)
			{
				HtSectionCatalogItem htSectionCatalogItem = wawCHvYVnwP(yju4XAN5B8vaWQyoLta7_, jobject_0?.Value<string>("section"), "Column", jobject_0?.Value<string>("material"), out var string_);
				if (htSectionCatalogItem == null)
				{
					Fail(mcpToolResult_0, string_);
					return;
				}
				HtLevel htLevel = ((jobject_0?["from_level"] == null) ? list.First() : hX5CHhuQPJj(yju4XAN5B8vaWQyoLta7_, jobject_0["from_level"], out string_));
				if (htLevel != null)
				{
					HtLevel htLevel2 = ((jobject_0?["to_level"] == null) ? list.Last() : hX5CHhuQPJj(yju4XAN5B8vaWQyoLta7_, jobject_0["to_level"], out string_));
					if (htLevel2 != null)
					{
						double valueOrDefault = (jobject_0?.Value<double?>("rotation_deg")).GetValueOrDefault();
						List<double[]> list2 = new List<double[]>();
						FemModelEditResult femModelEditResult = new FemModelEditResult();
						if (jobject_0 == null || jobject_0.Value<bool?>("all_grid_intersections") != true)
						{
							if (!(jobject_0?["at"] is JArray { Count: not 0 } jArray))
							{
								Fail(mcpToolResult_0, "Thieu 'at' (danh sach vi tri) hoac 'all_grid_intersections'.");
								return;
							}
							foreach (JToken item in (jArray.Count == 2 && jArray.All((JToken v) => v.Type == JTokenType.Float || v.Type == JTokenType.Integer)) ? new List<JToken> { jArray } : jArray.ToList())
							{
								if (yeuCHQndhhh(yju4XAN5B8vaWQyoLta7_, item, out var double_, out var double_2, out var string_2))
								{
									list2.Add(new double[2] { double_, double_2 });
								}
								else
								{
									femModelEditResult.Errors.Add(string_2);
								}
							}
						}
						else
						{
							foreach (HtGridLine item2 in FemGridHelper.A8sNydk7Ufo(yju4XAN5B8vaWQyoLta7_))
							{
								foreach (HtGridLine item3 in FemGridHelper.VaJNypTGPlx(yju4XAN5B8vaWQyoLta7_))
								{
									list2.Add(new double[2] { item2.X1, item3.Y1 });
								}
							}
							if (list2.Count == 0)
							{
								Fail(mcpToolResult_0, "Mo hinh chua co luoi truc truc giao. " + FemGridHelper.COCNyzYoqir(yju4XAN5B8vaWQyoLta7_));
								return;
							}
						}
						pR8CHNif5o1("MCP: them cot");
						foreach (double[] item4 in list2)
						{
							femModelEditResult.Merge(FemGridHelper.wSxNSe721MG(yju4XAN5B8vaWQyoLta7_, item4[0], item4[1], htLevel, htLevel2, htSectionCatalogItem, valueOrDefault));
						}
						C03CHRRJhV2(yju4XAN5B8vaWQyoLta7_, femModelEditResult, mcpToolResult_0, $"Cot {htSectionCatalogItem.DisplayWithMaterial} tu '{htLevel.Name}' den '{htLevel2.Name}'");
					}
					else
					{
						Fail(mcpToolResult_0, string_);
					}
				}
				else
				{
					Fail(mcpToolResult_0, string_);
				}
			}
			else
			{
				Fail(mcpToolResult_0, "Mo hinh can it nhat 2 tang. Khai bao bang fem_define_grids_and_levels hoac fem_build_model.");
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_add_beams", "Them NHIEU dam phang hoac dam xien 3D / thanh giang cheo vao mo hinh FEM 3D. Khai bao theo truc ({along:'A', from:'1', to:'4'}), giua 2 diem ({from:'A-1', to:'B-2'}) hoac toa do ({x1,y1,x2,y2} m). Dam xien / giang 3D dung from_level + to_level hoac z1 + z2 (kem dz1, dz2 tuy chon).", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"lines\": {\n                        \"type\": \"array\",\n                        \"description\": \"Danh sach doan dam: [{'along':'A'}, {'along':'1','from':'A','to':'C'}, {'from':'A-1','to':'B-2'}, {'x1':0,'y1':2,'x2':5,'y2':2,'z1':3.6,'z2':7.2}]\",\n                        \"items\": {\n                            \"type\": \"object\",\n                            \"properties\": {\n                                \"along\": { \"type\": \"string\", \"description\": \"Ten truc chay doc dam (vi du 'A' hoac '1')\" },\n                                \"from\": { \"type\": \"string\", \"description\": \"Truc cat dau hoac giao truc/toa do dau (vi du '1', 'A-1', '[0, 2]')\" },\n                                \"to\": { \"type\": \"string\", \"description\": \"Truc cat cuoi hoac giao truc/toa do cuoi (vi du '4', 'B-2', '[5, 2]')\" },\n                                \"from_point\": { \"type\": \"array\", \"items\": { \"type\": \"number\" }, \"description\": \"Toa do diem dau [x, y] (m) tuy chon\" },\n                                \"to_point\": { \"type\": \"array\", \"items\": { \"type\": \"number\" }, \"description\": \"Toa do diem cuoi [x, y] (m) tuy chon\" },\n                                \"x1\": { \"type\": \"number\", \"description\": \"Toa do X diem dau (m)\" },\n                                \"y1\": { \"type\": \"number\", \"description\": \"Toa do Y diem dau (m)\" },\n                                \"z1\": { \"type\": \"number\", \"description\": \"Cao do Z diem dau tuyet doi (m) cho dam xien / giang\" },\n                                \"x2\": { \"type\": \"number\", \"description\": \"Toa do X diem cuoi (m)\" },\n                                \"y2\": { \"type\": \"number\", \"description\": \"Toa do Y diem cuoi (m)\" },\n                                \"z2\": { \"type\": \"number\", \"description\": \"Cao do Z diem cuoi tuyet doi (m) cho dam xien / giang\" },\n                                \"dz1\": { \"type\": \"number\", \"description\": \"Do lech cao do tai dau 1 (m)\" },\n                                \"dz2\": { \"type\": \"number\", \"description\": \"Do lech cao do tai dau 2 (m)\" },\n                                \"level\": { \"type\": \"string\", \"description\": \"Tang rieng tuy chon cua doan dam phang nay\" },\n                                \"from_level\": { \"type\": \"string\", \"description\": \"Tang diem dau cho dam xien 3D / thanh giang\" },\n                                \"to_level\": { \"type\": \"string\", \"description\": \"Tang diem cuoi cho dam xien 3D / thanh giang\" },\n                                \"section\": { \"type\": \"string\", \"description\": \"Tiet dien rieng tuy chon cho doan dam nay (vi du '220x400')\" },\n                                \"material\": { \"type\": \"string\", \"description\": \"Vat lieu rieng tuy chon\" },\n                                \"split_at_grids\": { \"type\": \"boolean\", \"description\": \"Chia nhip tai cac truc cat (ghi de split_at_grids chung)\" },\n                                \"name\": { \"type\": \"string\", \"description\": \"Ten dam tuy chon\" }\n                            }\n                        }\n                    },\n                    \"all_grids\": { \"type\": \"string\", \"enum\": [\"x\", \"y\", \"both\"], \"description\": \"Dat dam phang doc moi truc: 'x' (doc truc A, B...), 'y' (doc truc 1, 2...), 'both'\" },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach tang cho dam phang, hoac ['all'] (mac dinh: moi tang tren chan cot)\" },\n                    \"from_level\": { \"type\": \"string\", \"description\": \"Tang diem dau cho dam xien 3D / thanh giang cheo\" },\n                    \"to_level\": { \"type\": \"string\", \"description\": \"Tang diem cuoi cho dam xien 3D / thanh giang cheo\" },\n                    \"z1\": { \"type\": \"number\", \"description\": \"Cao do Z diem dau tuyet doi (m) cho dam xien / giang\" },\n                    \"z2\": { \"type\": \"number\", \"description\": \"Cao do Z diem cuoi tuyet doi (m) cho dam xien / giang\" },\n                    \"dz1\": { \"type\": \"number\", \"description\": \"Do lech cao do tai dau 1 (m, mac dinh 0)\" },\n                    \"dz2\": { \"type\": \"number\", \"description\": \"Do lech cao do tai dau 2 (m, mac dinh 0)\" },\n                    \"section\": { \"type\": \"string\", \"description\": \"Ten tiet dien trong danh muc, hoac 'bxh' mm (vi du '220x400')\" },\n                    \"material\": { \"type\": \"string\", \"description\": \"Chi dung khi 'section' la 'bxh' chua co trong danh muc; mac dinh B25\" },\n                    \"split_at_grids\": { \"type\": \"boolean\", \"description\": \"Chia dam doc truc thanh tung nhip tai truc cat (mac dinh true)\" },\n                    \"wall_load\": { \"type\": \"number\", \"description\": \"Tai tuong tren cac dam vua tao (kN/m), truong hop tai WALL\" }\n                },\n                \"required\": [\"section\"]\n            }", RequiresTransaction = false)]
	public void uIiCH70fpMN(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine HNQP56GlGdq = HtAnalysisSession.IowN12jq6hx();
			string text = jobject_0?.Value<string>("material");
			string text2 = jobject_0?.Value<string>("section");
			HtSectionCatalogItem htSectionCatalogItem = null;
			string string_ = string.Empty;
			if (!string.IsNullOrWhiteSpace(text2))
			{
				htSectionCatalogItem = wawCHvYVnwP(HNQP56GlGdq, text2, "Beam", text, out string_);
				if (htSectionCatalogItem == null)
				{
					Fail(mcpToolResult_0, string_);
					return;
				}
			}
			bool flag = jobject_0?.Value<bool?>("split_at_grids") ?? true;
			double valueOrDefault = (jobject_0?.Value<double?>("wall_load")).GetValueOrDefault();
			string text3 = jobject_0?.Value<string>("all_grids")?.Trim().ToLowerInvariant();
			JArray jArray = jobject_0?["lines"] as JArray;
			if (string.IsNullOrEmpty(text3) && (jArray == null || jArray.Count == 0))
			{
				Fail(mcpToolResult_0, "Thieu 'lines' hoac 'all_grids'.");
				return;
			}
			if (htSectionCatalogItem == null && (!string.IsNullOrEmpty(text3) || jArray == null || jArray.Any((JToken t) => !(t is JObject jObject4) || jObject4["section"] == null)))
			{
				Fail(mcpToolResult_0, "Thieu 'section' (vi du '220x400').");
				return;
			}
			bool flag2 = jobject_0?["z1"] != null || jobject_0?["z2"] != null || jobject_0?["from_level"] != null || jobject_0?["to_level"] != null;
			double vCZP5raDM5A = (jobject_0?.Value<double?>("dz1")).GetValueOrDefault();
			double BsvP5XTOIoR = (jobject_0?.Value<double?>("dz2")).GetValueOrDefault();
			bool flag3 = !(Math.Abs(vCZP5raDM5A) <= 1E-06) || Math.Abs(BsvP5XTOIoR) > 1E-06;
			List<HtLevel> list = null;
			if (flag2 || (string.IsNullOrEmpty(text3) && jArray != null && jArray.All((JToken t) =>
			{
				if (!(t is JObject jObject4))
				{
					return false;
				}
				return jObject4["z1"] != null || jObject4["z2"] != null || jObject4["from_level"] != null || jObject4["to_level"] != null || jObject4["level"] != null;
			})))
			{
				goto IL_0169;
			}
			HtFemEngine yju4XAN5B8vaWQyoLta7_ = HNQP56GlGdq;
			JObject jObject = jobject_0;
			object obj;
			if (jObject != null)
			{
				obj = jObject["levels"];
				if (obj != null)
				{
					goto IL_0ba8;
				}
			}
			else
			{
				obj = null;
			}
			obj = jobject_0?["level"];
			goto IL_0ba8;
			IL_0a6a:
			HtFemEngine yju4XAN5B8vaWQyoLta7_2;
			object obj2;
			list = ecZCHwnFPiR(yju4XAN5B8vaWQyoLta7_2, (JToken)obj2, out string_);
			if (list != null)
			{
				goto IL_018d;
			}
			Fail(mcpToolResult_0, string_);
			return;
			IL_02be:
			FemModelEditResult femModelEditResult;
			if (!(valueOrDefault <= 0.0))
			{
				IwACH2tRMHC(HNQP56GlGdq);
				foreach (HtBeam beam in femModelEditResult.Beams)
				{
					beam.CaseLineLoads["WALL"] = valueOrDefault;
					beam.QWall = valueOrDefault;
				}
			}
			C03CHRRJhV2(HNQP56GlGdq, femModelEditResult, mcpToolResult_0, (htSectionCatalogItem == null) ? "Dam" : ("Dam " + htSectionCatalogItem.DisplayWithMaterial));
			return;
			IL_018d:
			foreach (HtLevel item3 in list)
			{
				if (text3 == "x" || text3 == "both")
				{
					foreach (HtGridLine item4 in FemGridHelper.VaJNypTGPlx(HNQP56GlGdq))
					{
						femModelEditResult.Merge(FemGridHelper.VIiNSlqxhEP(HNQP56GlGdq, item4.Name, null, null, item3, htSectionCatalogItem, flag));
					}
				}
				if (!(text3 == "y") && !(text3 == "both"))
				{
					continue;
				}
				foreach (HtGridLine item5 in FemGridHelper.A8sNydk7Ufo(HNQP56GlGdq))
				{
					femModelEditResult.Merge(FemGridHelper.VIiNSlqxhEP(HNQP56GlGdq, item5.Name, null, null, item3, htSectionCatalogItem, flag));
				}
			}
			goto IL_02be;
			IL_0169:
			pR8CHNif5o1("MCP: them dam");
			femModelEditResult = new FemModelEditResult();
			if (!string.IsNullOrEmpty(text3))
			{
				if (list != null)
				{
					goto IL_018d;
				}
				yju4XAN5B8vaWQyoLta7_2 = HNQP56GlGdq;
				JObject jObject2 = jobject_0;
				if (jObject2 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = jObject2["levels"];
					if (obj2 != null)
					{
						goto IL_0a6a;
					}
				}
				obj2 = jobject_0?["level"];
				goto IL_0a6a;
			}
			if (jArray != null)
			{
				foreach (JToken item6 in jArray)
				{
					if (item6 is JObject jObject3)
					{
						string text4 = jObject3.Value<string>("name");
						bool bool_ = ((jObject3["split_at_grids"] != null) ? jObject3.Value<bool>("split_at_grids") : flag);
						HtSectionCatalogItem htSectionCatalogItem2 = htSectionCatalogItem;
						if (jObject3["section"] != null)
						{
							htSectionCatalogItem2 = wawCHvYVnwP(HNQP56GlGdq, jObject3.Value<string>("section"), "Beam", jObject3.Value<string>("material") ?? text, out var string_2);
							if (htSectionCatalogItem2 == null)
							{
								femModelEditResult.Errors.Add(string_2);
								continue;
							}
						}
						bool flag4 = (flag2 | flag3) || jObject3["z1"] != null || jObject3["z2"] != null || jObject3["from_level"] != null || jObject3["to_level"] != null || jObject3["dz1"] != null || jObject3["dz2"] != null;
						bool flag5 = flag2 || jObject3["z1"] != null || jObject3["z2"] != null || jObject3["from_level"] != null || jObject3["to_level"] != null || jObject3["level"] != null;
						if (flag4 || jObject3["level"] != null)
						{
							if (flag4 || jObject3["level"] == null)
							{
								if (NKGCHdDlR1O(jObject3, bool_, out var list_, out var string_3))
								{
									foreach (HtLevel item7 in flag5 ? new List<HtLevel> { null } : list)
									{
										if (zUWCHp4o4Bk(jObject3, item7, out var double_, out var double_2, out var string_4))
										{
											for (int num = 0; num < list_.Count; num++)
											{
												(double, double, double, double, double, double) tuple = list_[num];
												double double_3 = double_ + (double_2 - double_) * tuple.Item5;
												double double_4 = double_ + (double_2 - double_) * tuple.Item6;
												string name = ((string.IsNullOrWhiteSpace(text4) || list_.Count <= 1) ? text4 : $"{text4.Trim()}_{num + 1}");
												femModelEditResult.Merge(FemModelEditHelper.kDDNyBncNSE(HNQP56GlGdq, tuple.Item1, tuple.Item2, double_3, tuple.Item3, tuple.Item4, double_4, htSectionCatalogItem2, name));
											}
										}
										else
										{
											femModelEditResult.Errors.Add(string_4);
										}
									}
								}
								else
								{
									femModelEditResult.Errors.Add(string_3);
								}
								continue;
							}
							HtLevel htLevel = hX5CHhuQPJj(HNQP56GlGdq, jObject3["level"], out var string_5);
							if (htLevel == null)
							{
								femModelEditResult.Errors.Add(string_5);
								continue;
							}
							string text5 = c4mCHTimobX(jObject3["along"]);
							List<(double, double, double, double, double, double)> list_2;
							string string_6;
							if (!string.IsNullOrEmpty(text5))
							{
								femModelEditResult.Merge(FemGridHelper.VIiNSlqxhEP(HNQP56GlGdq, text5, c4mCHTimobX(jObject3["from"]), c4mCHTimobX(jObject3["to"]), htLevel, htSectionCatalogItem2, bool_));
							}
							else if (NKGCHdDlR1O(jObject3, bool_, out list_2, out string_6))
							{
								foreach (var item8 in list_2)
								{
									femModelEditResult.Merge(FemModelEditHelper.EYpNyvtJVBY(HNQP56GlGdq, item8.Item1, item8.Item2, item8.Item3, item8.Item4, htLevel.StoryIndex, htSectionCatalogItem2, text4));
								}
							}
							else
							{
								femModelEditResult.Errors.Add(string_6);
							}
							continue;
						}
						foreach (HtLevel item9 in list)
						{
							string text6 = c4mCHTimobX(jObject3["along"]);
							if (!string.IsNullOrEmpty(text6))
							{
								femModelEditResult.Merge(FemGridHelper.VIiNSlqxhEP(HNQP56GlGdq, text6, c4mCHTimobX(jObject3["from"]), c4mCHTimobX(jObject3["to"]), item9, htSectionCatalogItem2, bool_));
								continue;
							}
							if (NKGCHdDlR1O(jObject3, bool_, out var list_3, out var string_7))
							{
								foreach (var item10 in list_3)
								{
									femModelEditResult.Merge(FemModelEditHelper.EYpNyvtJVBY(HNQP56GlGdq, item10.Item1, item10.Item2, item10.Item3, item10.Item4, item9.StoryIndex, htSectionCatalogItem2, text4));
								}
								continue;
							}
							femModelEditResult.Errors.Add(string_7);
							break;
						}
					}
					else
					{
						femModelEditResult.Errors.Add("Moi phan tu cua 'lines' phai la object.");
					}
				}
			}
			goto IL_02be;
			IL_0ba8:
			list = ecZCHwnFPiR(yju4XAN5B8vaWQyoLta7_, (JToken)obj, out string_);
			if (list == null)
			{
				Fail(mcpToolResult_0, string_);
				return;
			}
			goto IL_0169;
			bool NKGCHdDlR1O(object object_1, bool flag6, out List<(double, double, double, double, double, double)> reference, out string reference2)
			{
				reference = new List<(double, double, double, double, double, double)>();
				reference2 = string.Empty;
				string text7 = c4mCHTimobX(((JObject)object_1)["along"]);
				if (!string.IsNullOrEmpty(text7))
				{
					if (!uooCH6HMsJU(HNQP56GlGdq, text7, c4mCHTimobX(((JObject)object_1)["from"]), c4mCHTimobX(((JObject)object_1)["to"]), out var list_4, out reference2))
					{
						return false;
					}
					(double, double) tuple2 = list_4[0];
					(double, double) tuple3 = list_4[list_4.Count - 1];
					double num2 = Math.Sqrt((tuple3.Item1 - tuple2.Item1) * (tuple3.Item1 - tuple2.Item1) + (tuple3.Item2 - tuple2.Item2) * (tuple3.Item2 - tuple2.Item2));
					if (flag6 && num2 >= 1E-06)
					{
						for (int i = 0; i + 1 < list_4.Count; i++)
						{
							double item = Math.Sqrt((list_4[i].Item1 - tuple2.Item1) * (list_4[i].Item1 - tuple2.Item1) + (list_4[i].Item2 - tuple2.Item2) * (list_4[i].Item2 - tuple2.Item2)) / num2;
							double item2 = Math.Sqrt((list_4[i + 1].Item1 - tuple2.Item1) * (list_4[i + 1].Item1 - tuple2.Item1) + (list_4[i + 1].Item2 - tuple2.Item2) * (list_4[i + 1].Item2 - tuple2.Item2)) / num2;
							reference.Add((list_4[i].Item1, list_4[i].Item2, list_4[i + 1].Item1, list_4[i + 1].Item2, item, item2));
						}
					}
					else
					{
						reference.Add((tuple2.Item1, tuple2.Item2, tuple3.Item1, tuple3.Item2, 0.0, 1.0));
					}
					return true;
				}
				double double_5;
				double double_6;
				double double_7;
				double double_8;
				if (((JObject)object_1)["x1"] == null || ((JObject)object_1)["y1"] == null || ((JObject)object_1)["x2"] == null || ((JObject)object_1)["y2"] == null)
				{
					JToken jtoken_ = ((JObject)object_1)["from"] ?? ((JObject)object_1)["from_point"];
					JToken jtoken_2 = ((JObject)object_1)["to"] ?? ((JObject)object_1)["to_point"];
					if (!yeuCHQndhhh(HNQP56GlGdq, jtoken_, out double_5, out double_6, out var string_8) | !yeuCHQndhhh(HNQP56GlGdq, jtoken_2, out double_7, out double_8, out var string_9))
					{
						reference2 = "Dam " + ((JToken)object_1).ToString(Formatting.None, Array.Empty<JsonConverter>()) + ": " + (string.IsNullOrEmpty(string_8) ? string_9 : string_8);
						return false;
					}
					reference.Add((double_5, double_6, double_7, double_8, 0.0, 1.0));
					return true;
				}
				double_5 = ((JToken)object_1).Value<double>((object)"x1");
				double_6 = ((JToken)object_1).Value<double>((object)"y1");
				double_7 = ((JToken)object_1).Value<double>((object)"x2");
				double_8 = ((JToken)object_1).Value<double>((object)"y2");
				reference.Add((double_5, double_6, double_7, double_8, 0.0, 1.0));
				return true;
			}
			bool zUWCHp4o4Bk(object object_1, HtLevel htLevel_0, out double reference, out double reference2, out string reference3)
			{
				reference = 0.0;
				reference2 = 0.0;
				reference3 = string.Empty;
				double num2 = ((((JObject)object_1)?["dz1"] != null) ? ((JToken)object_1).Value<double>((object)"dz1") : vCZP5raDM5A);
				double num3 = ((((JObject)object_1)?["dz2"] == null) ? BsvP5XTOIoR : ((JToken)object_1).Value<double>((object)"dz2"));
				object obj3;
				if (object_1 != null)
				{
					obj3 = ((JObject)object_1)["z1"];
					if (obj3 != null)
					{
						goto IL_0063;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = jobject_0?["z1"];
				goto IL_0063;
				IL_0085:
				object obj4;
				JToken jToken = (JToken)obj4;
				object obj5;
				if (object_1 != null)
				{
					obj5 = ((JObject)object_1)["from_level"];
					if (obj5 != null)
					{
						goto IL_009f;
					}
				}
				else
				{
					obj5 = null;
				}
				JObject jObject4 = jobject_0;
				if (jObject4 == null)
				{
					obj5 = null;
				}
				else
				{
					obj5 = jObject4["from_level"];
					if (obj5 != null)
					{
						goto IL_009f;
					}
				}
				obj5 = ((JObject)object_1)?["level"];
				goto IL_009f;
				IL_0063:
				JToken jToken2 = (JToken)obj3;
				if (object_1 == null)
				{
					obj4 = null;
				}
				else
				{
					obj4 = ((JObject)object_1)["z2"];
					if (obj4 != null)
					{
						goto IL_0085;
					}
				}
				obj4 = jobject_0?["z2"];
				goto IL_0085;
				IL_00cd:
				object obj6;
				JToken jToken3 = (JToken)obj6;
				JToken jToken4;
				if (jToken2 == null || jToken2.Type == JTokenType.Null)
				{
					if (jToken4 == null || jToken4.Type == JTokenType.Null)
					{
						if (htLevel_0 == null)
						{
							reference3 = "Thieu cao do dau dam (z1 hoac from_level).";
							return false;
						}
						reference = htLevel_0.Elevation;
					}
					else
					{
						HtLevel htLevel2 = hX5CHhuQPJj(HNQP56GlGdq, jToken4, out reference3);
						if (htLevel2 == null)
						{
							return false;
						}
						reference = htLevel2.Elevation;
					}
				}
				else
				{
					reference = jToken2.Value<double>();
				}
				if (jToken == null || jToken.Type == JTokenType.Null)
				{
					if (jToken3 != null && jToken3.Type != JTokenType.Null)
					{
						HtLevel htLevel3 = hX5CHhuQPJj(HNQP56GlGdq, jToken3, out reference3);
						if (htLevel3 == null)
						{
							return false;
						}
						reference2 = htLevel3.Elevation;
					}
					else if (htLevel_0 != null)
					{
						reference2 = htLevel_0.Elevation;
					}
					else
					{
						reference2 = reference;
					}
				}
				else
				{
					reference2 = jToken.Value<double>();
				}
				reference += num2;
				reference2 += num3;
				if (!(Math.Abs(reference) <= 1000.0) || Math.Abs(reference2) > 1000.0)
				{
					reference3 = "Cao do z1/z2 qua lon - don vi cao do la m (khong phai mm).";
					return false;
				}
				return true;
				IL_009f:
				jToken4 = (JToken)obj5;
				if (object_1 != null)
				{
					obj6 = ((JObject)object_1)["to_level"];
					if (obj6 != null)
					{
						goto IL_00cd;
					}
				}
				else
				{
					obj6 = null;
				}
				JObject jObject5 = jobject_0;
				if (jObject5 == null)
				{
					obj6 = null;
				}
				else
				{
					obj6 = jObject5["to_level"];
					if (obj6 != null)
					{
						goto IL_00cd;
					}
				}
				obj6 = ((JObject)object_1)?["level"];
				goto IL_00cd;
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_add_slabs", "Them NHIEU o san vao mo hinh FEM 3D trong mot lenh, tren mot hoac nhieu tang. Moi o khai bao theo 4 truc ({x:['1','2'], y:['A','B']}) hoac da giac ({points:[[x,y],...]} m). San da co duoc bo qua.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"bays\": {\n                        \"type\": \"array\",\n                        \"description\": \"Danh sach o san: [{'x':['1','2'],'y':['A','B']}, {'points':[[0,0],[5,0],[5,4],[0,4]]}]\",\n                        \"items\": {\n                            \"type\": \"object\",\n                            \"properties\": {\n                                \"x\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"2 truc gioi han phuong X, vi du ['1', '2']\" },\n                                \"y\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"2 truc gioi han phuong Y, vi du ['A', 'B']\" },\n                                \"points\": { \"type\": \"array\", \"items\": { \"type\": \"array\", \"items\": { \"type\": \"number\" } }, \"description\": \"Da giac bien san [[x, y], ...] (m, >= 3 dinh)\" },\n                                \"level\": { \"type\": \"string\", \"description\": \"Tang rieng tuy chon cua o san nay\" },\n                                \"section\": { \"type\": \"string\", \"description\": \"Ten tiet dien san rieng tuy chon (vi du 'S120')\" },\n                                \"thickness_mm\": { \"type\": \"number\", \"description\": \"Chieu day san rieng tuy chon (mm)\" },\n                                \"material\": { \"type\": \"string\", \"description\": \"Mac be tong san rieng tuy chon\" },\n                                \"name\": { \"type\": \"string\", \"description\": \"Ten o san tuy chon\" },\n                                \"dead_load\": { \"type\": \"number\", \"description\": \"Tinh tai hoan thien SDL rieng (kN/m2)\" },\n                                \"live_load\": { \"type\": \"number\", \"description\": \"Hoat tai LIVE rieng (kN/m2)\" }\n                            }\n                        }\n                    },\n                    \"all_bays\": { \"type\": \"boolean\", \"description\": \"true: tao san cho moi o giua cac truc lien ke (bo qua 'bays')\" },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach tang can tao san, hoac ['all'] (mac dinh: moi tang tren chan cot)\" },\n                    \"thickness\": { \"type\": \"number\", \"description\": \"Chieu day san (mm), vi du 120\" },\n                    \"section\": { \"type\": \"string\", \"description\": \"Hoac ten tiet dien san co san, vi du 'S120'\" },\n                    \"material\": { \"type\": \"string\", \"description\": \"Mac be tong san; mac dinh B25\" },\n                    \"dead_load\": { \"type\": \"number\", \"description\": \"Tinh tai hoan thien SDL (kN/m2)\" },\n                    \"live_load\": { \"type\": \"number\", \"description\": \"Hoat tai LIVE (kN/m2)\" }\n                }\n            }", RequiresTransaction = false)]
	public void EwaCHOjC4Zg(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine yju4XAN5B8vaWQyoLta7_ = HtAnalysisSession.IowN12jq6hx();
			bool flag = jobject_0?.Value<bool?>("all_bays").GetValueOrDefault() ?? false;
			JArray jArray = jobject_0?["bays"] as JArray;
			if (!flag && (jArray == null || jArray.Count == 0))
			{
				Fail(mcpToolResult_0, "Thieu 'bays' hoac 'all_bays'.");
				return;
			}
			bool num = jobject_0?["thickness"] != null || jobject_0?["thickness_mm"] != null || jobject_0?["section"] != null;
			HtSectionCatalogItem htSectionCatalogItem = null;
			string string_;
			if ((num | flag) || jArray == null || jArray.Any((JToken t) =>
			{
				if (!(t is JObject jObject2))
				{
					return true;
				}
				return jObject2["thickness_mm"] == null && jObject2["thickness"] == null && jObject2["section"] == null;
			}))
			{
				htSectionCatalogItem = VOYCHBFKDkt(yju4XAN5B8vaWQyoLta7_, jobject_0, out string_);
				if (htSectionCatalogItem == null)
				{
					Fail(mcpToolResult_0, string_);
					return;
				}
			}
			List<HtLevel> list = null;
			if (!flag && jArray != null && jArray.All((JToken t) => t is JObject jObject2 && jObject2["level"] != null))
			{
				goto IL_0532;
			}
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0["levels"];
				if (obj != null)
				{
					goto IL_057e;
				}
			}
			else
			{
				obj = null;
			}
			obj = jobject_0?["level"];
			goto IL_057e;
			IL_057e:
			list = ecZCHwnFPiR(yju4XAN5B8vaWQyoLta7_, (JToken)obj, out string_);
			if (list != null)
			{
				goto IL_0532;
			}
			Fail(mcpToolResult_0, string_);
			return;
			IL_0532:
			double? num2 = jobject_0?.Value<double?>("dead_load");
			double? num3 = jobject_0?.Value<double?>("live_load");
			bool num4 = num2.HasValue || num3.HasValue || (jArray != null && jArray.Any((JToken t) =>
			{
				if (!(t is JObject jObject2))
				{
					return false;
				}
				return jObject2["dead_load"] != null || jObject2["live_load"] != null;
			}));
			pR8CHNif5o1("MCP: them san");
			if (num4)
			{
				IwACH2tRMHC(yju4XAN5B8vaWQyoLta7_);
			}
			FemModelEditResult femModelEditResult = new FemModelEditResult();
			List<HtGridLine> list2 = FemGridHelper.A8sNydk7Ufo(yju4XAN5B8vaWQyoLta7_);
			List<HtGridLine> list3 = FemGridHelper.VaJNypTGPlx(yju4XAN5B8vaWQyoLta7_);
			if (!flag)
			{
				foreach (JToken item in jArray)
				{
					if (!(item is JObject jObject))
					{
						femModelEditResult.Errors.Add("Moi phan tu cua 'bays' phai la object.");
						continue;
					}
					HtSectionCatalogItem htSectionCatalogItem2 = htSectionCatalogItem;
					if (jObject["thickness_mm"] != null || jObject["thickness"] != null || jObject["section"] != null)
					{
						JObject jtoken_ = new JObject
						{
							["thickness"] = jObject["thickness"] ?? jObject["thickness_mm"],
							["thickness_mm"] = jObject["thickness_mm"] ?? jObject["thickness"],
							["section"] = jObject["section"],
							["material"] = jObject["material"] ?? jobject_0?["material"]
						};
						htSectionCatalogItem2 = VOYCHBFKDkt(yju4XAN5B8vaWQyoLta7_, jtoken_, out var string_2);
						if (htSectionCatalogItem2 == null)
						{
							femModelEditResult.Errors.Add(string_2);
							continue;
						}
					}
					List<HtLevel> list4 = list;
					if (jObject["level"] != null)
					{
						HtLevel htLevel = hX5CHhuQPJj(yju4XAN5B8vaWQyoLta7_, jObject["level"], out var string_3);
						if (htLevel == null)
						{
							femModelEditResult.Errors.Add(string_3);
							continue;
						}
						list4 = new List<HtLevel> { htLevel };
					}
					double? nullable_ = jObject.Value<double?>("dead_load") ?? num2;
					double? nullable_2 = jObject.Value<double?>("live_load") ?? num3;
					foreach (HtLevel item2 in list4)
					{
						if (jObject["points"] is JArray jArray2)
						{
							List<HtVec> list5 = new List<HtVec>();
							foreach (JToken item3 in jArray2)
							{
								if (!(item3 is JArray { Count: >=2 } jArray3))
								{
									if (yeuCHQndhhh(yju4XAN5B8vaWQyoLta7_, item3, out var double_, out var double_2, out var _))
									{
										list5.Add(new HtVec(double_, double_2));
									}
								}
								else
								{
									list5.Add(new HtVec(jArray3[0].Value<double>(), jArray3[1].Value<double>()));
								}
							}
							femModelEditResult.Merge(FemModelEditHelper.q9YNyQqpJMp(yju4XAN5B8vaWQyoLta7_, list5, item2.StoryIndex, htSectionCatalogItem2, nullable_, nullable_2, jObject.Value<string>("name")));
						}
						else
						{
							JArray jArray4 = jObject["x"] as JArray;
							JArray jArray5 = jObject["y"] as JArray;
							if (jArray4 == null || jArray5 == null || jArray4.Count != 2 || jArray5.Count != 2)
							{
								femModelEditResult.Errors.Add("O san " + jObject.ToString(Formatting.None) + ": can 'x':[truc, truc] va 'y':[truc, truc], hoac 'points'.");
								break;
							}
							femModelEditResult.Merge(FemGridHelper.uGCNSMh3V61(yju4XAN5B8vaWQyoLta7_, c4mCHTimobX(jArray4[0]), c4mCHTimobX(jArray4[1]), c4mCHTimobX(jArray5[0]), c4mCHTimobX(jArray5[1]), item2, htSectionCatalogItem2, nullable_, nullable_2));
						}
					}
				}
			}
			else
			{
				if (list2.Count < 2 || list3.Count < 2)
				{
					Fail(mcpToolResult_0, "'all_bays' can luoi truc truc giao (it nhat 2 truc moi phuong). " + FemGridHelper.COCNyzYoqir(yju4XAN5B8vaWQyoLta7_));
					return;
				}
				foreach (HtLevel item4 in list)
				{
					for (int num5 = 0; num5 + 1 < list2.Count; num5++)
					{
						for (int num6 = 0; num6 + 1 < list3.Count; num6++)
						{
							femModelEditResult.Merge(FemGridHelper.uGCNSMh3V61(yju4XAN5B8vaWQyoLta7_, list2[num5].Name, list2[num5 + 1].Name, list3[num6].Name, list3[num6 + 1].Name, item4, htSectionCatalogItem, num2, num3));
						}
					}
				}
			}
			C03CHRRJhV2(yju4XAN5B8vaWQyoLta7_, femModelEditResult, mcpToolResult_0, (htSectionCatalogItem != null) ? ("San " + htSectionCatalogItem.DisplayWithMaterial) : "San");
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_add_walls", "Them NHIEU vach cung BTCT / vach loi thang may (Shear Walls) vao mo hinh FEM 3D. Moi vach khai bao theo truc ({along:'1', from:'A', to:'B'}), giao truc ({from:'A-1', to:'B-1'}) hoac toa do ({x1,y1,x2,y2} m), chay theo levels hoac tu from_level den to_level (tu cat theo tang, gan pier_label de trich xuat noi luc Pier).", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"walls\": {\n                        \"type\": \"array\",\n                        \"description\": \"Danh sach doan vach: [{'along':'1','from':'A','to':'B','pier_label':'P1'}, {'from':'A-1','to':'B-1'}, {'x1':0,'y1':0,'x2':0,'y2':4}]\",\n                        \"items\": {\n                            \"type\": \"object\",\n                            \"properties\": {\n                                \"along\": { \"type\": \"string\", \"description\": \"Ten truc chay doc vach (vi du '1' hoac 'A')\" },\n                                \"from\": { \"type\": \"string\", \"description\": \"Truc cat dau hoac giao truc/toa do dau (vi du 'A', 'A-1', '[0, 0]')\" },\n                                \"to\": { \"type\": \"string\", \"description\": \"Truc cat cuoi hoac giao truc/toa do cuoi (vi du 'B', 'B-1', '[0, 4]')\" },\n                                \"x1\": { \"type\": \"number\", \"description\": \"Toa do X diem dau vach (m)\" },\n                                \"y1\": { \"type\": \"number\", \"description\": \"Toa do Y diem dau vach (m)\" },\n                                \"x2\": { \"type\": \"number\", \"description\": \"Toa do X diem cuoi vach (m)\" },\n                                \"y2\": { \"type\": \"number\", \"description\": \"Toa do Y diem cuoi vach (m)\" },\n                                \"z_bottom\": { \"type\": \"number\", \"description\": \"Cao do Z chan vach tuy chon (m)\" },\n                                \"z_top\": { \"type\": \"number\", \"description\": \"Cao do Z dinh vach tuy chon (m)\" },\n                                \"from_level\": { \"type\": \"string\", \"description\": \"Tang chan rieng tuy chon cua doan vach nay\" },\n                                \"to_level\": { \"type\": \"string\", \"description\": \"Tang dinh rieng tuy chon cua doan vach nay\" },\n                                \"section\": { \"type\": \"string\", \"description\": \"Ten tiet dien vach rieng tuy chon (vi du 'W250')\" },\n                                \"thickness_mm\": { \"type\": \"number\", \"description\": \"Chieu day vach rieng tuy chon (mm)\" },\n                                \"material\": { \"type\": \"string\", \"description\": \"Mac be tong vach rieng tuy chon\" },\n                                \"pier_label\": { \"type\": \"string\", \"description\": \"Nhan Pier rieng cho doan vach nay (vi du 'P1', 'CORE1')\" },\n                                \"spandrel_label\": { \"type\": \"string\", \"description\": \"Nhan Spandrel tuy chon\" },\n                                \"auto_restrain_base\": { \"type\": \"boolean\", \"description\": \"Ngam duong chan vach tai cao do day mo hinh\" },\n                                \"name\": { \"type\": \"string\", \"description\": \"Ten vach tuy chon\" }\n                            }\n                        }\n                    },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach tang can tao vach (moi tang tu tang duoi len tang do), vi du ['Tang 1', 'Tang 2'] hoac ['all']\" },\n                    \"from_level\": { \"type\": \"string\", \"description\": \"Tang chan vach (mac dinh tang thap nhat khi bo trong 'levels')\" },\n                    \"to_level\": { \"type\": \"string\", \"description\": \"Tang dinh vach (mac dinh tang cao nhat khi bo trong 'levels')\" },\n                    \"thickness_mm\": { \"type\": \"number\", \"description\": \"Chieu day vach (mm, mac dinh 200)\" },\n                    \"material\": { \"type\": \"string\", \"description\": \"Mac be tong vach (mac dinh B25)\" },\n                    \"section\": { \"type\": \"string\", \"description\": \"Ten tiet dien vach tuy chon trong danh muc (vi du 'W250')\" },\n                    \"pier_label\": { \"type\": \"string\", \"description\": \"Nhan Pier (vi du 'P1', 'CORE1') de tich phan noi luc P, V2, V3, M2, M3\" },\n                    \"spandrel_label\": { \"type\": \"string\", \"description\": \"Nhan Spandrel tuy chon cho dam lien ket vach\" },\n                    \"auto_restrain_base\": { \"type\": \"boolean\", \"description\": \"Tu dong ngam duong chan vach tai cao do day mo hinh (mac dinh true)\" }\n                },\n                \"required\": [\"walls\"]\n            }", RequiresTransaction = false)]
	public void Of9CHqqjvba(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			FemMaterialLibrary.DTRNIPNUej2(htFemEngine);
			List<HtLevel> list = FemGridHelper.wZVNSLFFZ1x(htFemEngine);
			object obj;
			if (list.Count >= 2)
			{
				if (jobject_0 != null)
				{
					obj = jobject_0["walls"];
					if (obj != null)
					{
						goto IL_003e;
					}
				}
				else
				{
					obj = null;
				}
				obj = jobject_0?["lines"];
				goto IL_003e;
			}
			Fail(mcpToolResult_0, "Mo hinh can it nhat 2 tang. Khai bao bang fem_define_grids_and_levels hoac fem_build_model.");
			return;
			IL_003e:
			if (!(obj is JArray { Count: not 0 } jArray))
			{
				Fail(mcpToolResult_0, "Thieu mang 'walls' khai bao cac doan vach tren mat bang.");
				return;
			}
			HtSectionCatalogItem htSectionCatalogItem = vJJCHGf6tqp(htFemEngine, jobject_0, "B25", out var string_);
			if (htSectionCatalogItem != null)
			{
				bool flag = jobject_0?["levels"] != null || jobject_0?["level"] != null;
				List<HtLevel> list2 = null;
				HtLevel htLevel = null;
				HtLevel htLevel2 = null;
				if (flag)
				{
					list2 = ecZCHwnFPiR(htFemEngine, jobject_0["levels"] ?? jobject_0["level"], out var string_2);
					if (list2 == null)
					{
						Fail(mcpToolResult_0, string_2);
						return;
					}
				}
				else
				{
					htLevel = ((jobject_0?["from_level"] == null) ? list.First() : hX5CHhuQPJj(htFemEngine, jobject_0["from_level"], out var _));
					if (htLevel == null)
					{
						Fail(mcpToolResult_0, (jobject_0?["from_level"] == null) ? "Thieu tang chan." : ("Khong co from_level '" + c4mCHTimobX(jobject_0["from_level"]) + "'. " + FemGridHelper.QobNSiJ8nWk(htFemEngine)));
						return;
					}
					htLevel2 = ((jobject_0?["to_level"] != null) ? hX5CHhuQPJj(htFemEngine, jobject_0["to_level"], out var _) : list.Last());
					if (htLevel2 == null)
					{
						Fail(mcpToolResult_0, (jobject_0?["to_level"] != null) ? ("Khong co to_level '" + c4mCHTimobX(jobject_0["to_level"]) + "'. " + FemGridHelper.QobNSiJ8nWk(htFemEngine)) : "Thieu tang dinh.");
						return;
					}
				}
				string text = jobject_0?.Value<string>("pier_label");
				string text2 = jobject_0?.Value<string>("spandrel_label");
				bool flag2 = jobject_0?.Value<bool?>("auto_restrain_base") ?? true;
				pR8CHNif5o1("MCP: them vach cung");
				FemModelEditResult femModelEditResult = new FemModelEditResult();
				int num = htFemEngine.Walls.Count + 1;
				foreach (JToken item in jArray)
				{
					if (item is JObject jObject)
					{
						HtSectionCatalogItem htSectionCatalogItem2 = htSectionCatalogItem;
						if (jObject["section"] != null || jObject["thickness_mm"] != null || jObject["thickness"] != null || jObject["material"] != null)
						{
							htSectionCatalogItem2 = vJJCHGf6tqp(htFemEngine, jObject, htSectionCatalogItem.MaterialName, out var string_5);
							if (htSectionCatalogItem2 == null)
							{
								femModelEditResult.Errors.Add(string_5);
								continue;
							}
						}
						string text3 = c4mCHTimobX(jObject["along"]);
						double double_;
						double double_2;
						double double_3;
						double double_4;
						if (!string.IsNullOrEmpty(text3))
						{
							if (!uooCH6HMsJU(htFemEngine, text3, c4mCHTimobX(jObject["from"]), c4mCHTimobX(jObject["to"]), out var list_, out var string_6))
							{
								femModelEditResult.Errors.Add(string_6);
								continue;
							}
							double_ = list_[0].Item1;
							double_2 = list_[0].Item2;
							double_3 = list_[list_.Count - 1].Item1;
							double_4 = list_[list_.Count - 1].Item2;
						}
						else if (jObject["x1"] == null || jObject["y1"] == null || jObject["x2"] == null || jObject["y2"] == null)
						{
							if (!yeuCHQndhhh(htFemEngine, jObject["from"], out double_, out double_2, out var string_7) | !yeuCHQndhhh(htFemEngine, jObject["to"], out double_3, out double_4, out var string_8))
							{
								femModelEditResult.Errors.Add("Vach " + jObject.ToString(Formatting.None) + ": " + ((!string.IsNullOrEmpty(string_7)) ? string_7 : string_8));
								continue;
							}
						}
						else
						{
							double_ = jObject.Value<double>("x1");
							double_2 = jObject.Value<double>("y1");
							double_3 = jObject.Value<double>("x2");
							double_4 = jObject.Value<double>("y2");
						}
						string text4 = jObject.Value<string>("name");
						string text5 = jObject.Value<string>("pier_label") ?? text;
						if (string.IsNullOrWhiteSpace(text5))
						{
							text5 = (string.IsNullOrWhiteSpace(text4) ? $"P{num++}" : text4.Trim());
						}
						string spandrelLabel = jObject.Value<string>("spandrel_label") ?? text2;
						bool autoRestrainBase = jObject.Value<bool?>("auto_restrain_base") ?? flag2;
						if (jObject["z_bottom"] == null || jObject["z_top"] == null)
						{
							if (jObject["from_level"] != null || jObject["to_level"] != null)
							{
								HtLevel htLevel3 = ((jObject["from_level"] != null) ? hX5CHhuQPJj(htFemEngine, jObject["from_level"], out var _) : (htLevel ?? list.First()));
								if (htLevel3 == null)
								{
									femModelEditResult.Errors.Add("Khong co from_level '" + c4mCHTimobX(jObject["from_level"]) + "'.");
									continue;
								}
								HtLevel htLevel4 = ((jObject["to_level"] == null) ? (htLevel2 ?? list.Last()) : hX5CHhuQPJj(htFemEngine, jObject["to_level"], out var _));
								if (htLevel4 != null)
								{
									femModelEditResult.Merge(FemModelEditHelper.AddWall(htFemEngine, double_, double_2, double_3, double_4, htLevel3.Elevation, htLevel4.Elevation, htSectionCatalogItem2, text5, spandrelLabel, autoRestrainBase, text4));
								}
								else
								{
									femModelEditResult.Errors.Add("Khong co to_level '" + c4mCHTimobX(jObject["to_level"]) + "'.");
								}
								continue;
							}
							if (!flag || list2 == null)
							{
								femModelEditResult.Merge(FemModelEditHelper.AddWall(htFemEngine, double_, double_2, double_3, double_4, htLevel.Elevation, htLevel2.Elevation, htSectionCatalogItem2, text5, spandrelLabel, autoRestrainBase, text4));
								continue;
							}
							foreach (HtLevel item2 in list2)
							{
								int num2 = list.IndexOf(item2);
								if (num2 > 0)
								{
									double elevation = list[num2 - 1].Elevation;
									double elevation2 = item2.Elevation;
									string name = ((string.IsNullOrWhiteSpace(text4) || list2.Count <= 1) ? text4 : $"{text4.Trim()}_S{item2.StoryIndex}");
									femModelEditResult.Merge(FemModelEditHelper.AddWall(htFemEngine, double_, double_2, double_3, double_4, elevation, elevation2, htSectionCatalogItem2, text5, spandrelLabel, autoRestrainBase, name));
								}
								else
								{
									femModelEditResult.Errors.Add("Tang '" + item2.Name + "' la tang day (khong co tang duoi de dung vach). Hay chon tang tren hoac dung from_level..to_level.");
								}
							}
						}
						else
						{
							double zBottom = jObject.Value<double>("z_bottom");
							double zTop = jObject.Value<double>("z_top");
							femModelEditResult.Merge(FemModelEditHelper.AddWall(htFemEngine, double_, double_2, double_3, double_4, zBottom, zTop, htSectionCatalogItem2, text5, spandrelLabel, autoRestrainBase, text4));
						}
					}
					else
					{
						femModelEditResult.Errors.Add("Moi phan tu cua 'walls' phai la object.");
					}
				}
				C03CHRRJhV2(htFemEngine, femModelEditResult, mcpToolResult_0, "Vach cung");
			}
			else
			{
				Fail(mcpToolResult_0, string_);
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_add_openings", "Khoet hoac xoa lo mo (Openings / Holes) tren San ('slab') hoac Vach cung ('wall'), chon chinh xac theo ids, names, pier_label hoac levels. Chi sua danh sach Holes cua cau kien chu (KHONG xoa san chu va KHONG doan cau kien khac khi sai ten).", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"target_type\": { \"type\": \"string\", \"enum\": [\"slab\", \"wall\"], \"description\": \"Khoet lo mo tren san ('slab') hoac vach cung ('wall')\" },\n                    \"action\": { \"type\": \"string\", \"enum\": [\"add\", \"clear\"], \"description\": \"add (mac dinh): khoet them lo mo; clear: xoa sach lo mo tren cac cau kien duoc chon\" },\n                    \"ids\": { \"type\": \"array\", \"items\": { \"type\": \"integer\" }, \"description\": \"Danh sach Id san hoac vach chu chinh xac\" },\n                    \"names\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach ten san hoac vach chu chinh xac (vi du ['S1'], ['W1'])\" },\n                    \"pier_label\": { \"type\": \"string\", \"description\": \"Loc vach chu theo nhan Pier chinh xac (chi dung khi target_type = wall)\" },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach tang cua san/vach chu (hoac ['all'])\" },\n                    \"openings\": {\n                        \"type\": \"array\",\n                        \"description\": \"Danh sach lo mo. Voi san: {'x1':1,'y1':1,'x2':3,'y2':2.5} hoac {'x':['1','2'],'y':['A','B']} hoac {'points':[[x,y],...]}. Voi vach: {'u1':1.0,'z1':0.0,'u2':2.2,'z2':2.2} hoac {'x1':..,'y1':..,'x2':..,'y2':..}\",\n                        \"items\": {\n                            \"type\": \"object\",\n                            \"properties\": {\n                                \"x\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"2 truc gioi han phuong X cho lo mo san, vi du ['1', '2']\" },\n                                \"y\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"2 truc gioi han phuong Y cho lo mo san, vi du ['A', 'B']\" },\n                                \"x1\": { \"type\": \"number\", \"description\": \"Toa do X1 (m) cua lo mo san hoac vi tri dau tren vach\" },\n                                \"y1\": { \"type\": \"number\", \"description\": \"Toa do Y1 (m) cua lo mo san\" },\n                                \"x2\": { \"type\": \"number\", \"description\": \"Toa do X2 (m) cua lo mo san hoac vi tri cuoi tren vach\" },\n                                \"y2\": { \"type\": \"number\", \"description\": \"Toa do Y2 (m) cua lo mo san\" },\n                                \"min_x\": { \"type\": \"number\", \"description\": \"Toa do X nho nhat (m) thay cho x1\" },\n                                \"min_y\": { \"type\": \"number\", \"description\": \"Toa do Y nho nhat (m) thay cho y1\" },\n                                \"max_x\": { \"type\": \"number\", \"description\": \"Toa do X lon nhat (m) thay cho x2\" },\n                                \"max_y\": { \"type\": \"number\", \"description\": \"Toa do Y lon nhat (m) thay cho y2\" },\n                                \"u1\": { \"type\": \"number\", \"description\": \"Khoang cach doc theo chieu dai vach tu dau 1 den mep dau lo mo (m)\" },\n                                \"u2\": { \"type\": \"number\", \"description\": \"Khoang cach doc theo chieu dai vach tu dau 1 den mep cuoi lo mo (m)\" },\n                                \"z1\": { \"type\": \"number\", \"description\": \"Cao do day lo mo vach (m, tuyet doi hoac tinh tu chan vach)\" },\n                                \"z2\": { \"type\": \"number\", \"description\": \"Cao do dinh lo mo vach (m, tuyet doi hoac tinh tu chan vach)\" },\n                                \"is_relative_z\": { \"type\": \"boolean\", \"description\": \"true: z1, z2 tinh tu cao do chan vach cua tang\" },\n                                \"points\": { \"type\": \"array\", \"items\": { \"type\": \"array\", \"items\": { \"type\": \"number\" } }, \"description\": \"Da giac dinh lo mo [[x, y], ...] (san) hoac [[u, z], ...] / [[x, y, z], ...] (vach)\" },\n                                \"name\": { \"type\": \"string\", \"description\": \"Ten dinh danh lo mo tuy chon\" },\n                                \"slab_id\": { \"type\": \"integer\", \"description\": \"Id san chu cu the cho lo mo nay (khi target_type = slab)\" },\n                                \"slab_name\": { \"type\": \"string\", \"description\": \"Ten san chu cu the cho lo mo nay (khi target_type = slab)\" },\n                                \"wall_id\": { \"type\": \"integer\", \"description\": \"Id vach chu cu the cho lo mo nay (khi target_type = wall)\" },\n                                \"wall_name\": { \"type\": \"string\", \"description\": \"Ten vach chu cu the cho lo mo nay (khi target_type = wall)\" },\n                                \"pier_label\": { \"type\": \"string\", \"description\": \"Nhan Pier cua vach chu cho lo mo nay (khi target_type = wall)\" },\n                                \"level\": { \"type\": \"string\", \"description\": \"Tang cua san/vach chu cho lo mo nay\" }\n                            }\n                        }\n                    }\n                },\n                \"required\": [\"target_type\"]\n            }", RequiresTransaction = false)]
	public void j0uCHgwFKfA(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("target_type");
				if (obj != null)
				{
					goto IL_0020;
				}
			}
			obj = string.Empty;
			goto IL_0020;
			IL_003a:
			object obj2;
			string text = ((string)obj2).Trim().ToLowerInvariant();
			string text2;
			if (text2 != "slab" && text2 != "wall")
			{
				Fail(mcpToolResult_0, "'target_type' phai la 'slab' hoac 'wall'.");
				return;
			}
			object obj4;
			if (!(text != "add") || !(text != "clear"))
			{
				JArray obj3 = jobject_0?["ids"] as JArray;
				if (obj3 != null)
				{
					obj4 = obj3.Select((JToken v) => v.Value<int>()).ToList();
					if (obj4 != null)
					{
						goto IL_2915;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = new List<int>();
				goto IL_2915;
			}
			Fail(mcpToolResult_0, "'action' phai la 'add' hoac 'clear'.");
			return;
			IL_2915:
			List<int> qBtP5WAhTJi = (List<int>)obj4;
			List<string> dqOP58cQT4o = Ok1CH3RvgEb(jobject_0?["names"]);
			string mgbP55Lfuf5 = jobject_0?.Value<string>("pier_label")?.Trim();
			object obj5;
			if (jobject_0 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = jobject_0["levels"];
				if (obj5 != null)
				{
					goto IL_26c1;
				}
			}
			obj5 = jobject_0?["level"];
			goto IL_26c1;
			IL_26c1:
			JToken jToken = (JToken)obj5;
			List<HtLevel> list = null;
			if (jToken != null && jToken.Type != JTokenType.Null)
			{
				list = ecZCHwnFPiR(htFemEngine, jToken, out var string_, bool_0: true);
				if (list == null)
				{
					Fail(mcpToolResult_0, string_);
					return;
				}
			}
			List<JObject> list2 = new List<JObject>();
			if (text == "add")
			{
				if (!(jobject_0?["openings"] is JArray { Count: >0 } jArray))
				{
					if (jobject_0 != null && (jobject_0["x1"] != null || jobject_0["min_x"] != null || jobject_0["u1"] != null || jobject_0["points"] != null || jobject_0["x"] != null || jobject_0["from"] != null))
					{
						list2.Add(jobject_0);
					}
				}
				else
				{
					foreach (JToken item2 in jArray)
					{
						if (item2 is JObject item)
						{
							list2.Add(item);
						}
					}
				}
				if (list2.Count == 0)
				{
					Fail(mcpToolResult_0, "Thieu 'openings' khai bao hinh hoc lo mo.");
					return;
				}
			}
			bool num = qBtP5WAhTJi.Count > 0 || dqOP58cQT4o.Count > 0 || !string.IsNullOrWhiteSpace(mgbP55Lfuf5) || list != null;
			bool flag = text == "add" && list2.Count > 0 && list2.All((JObject op) => op["slab_id"] != null || op["slab_name"] != null || op["wall_id"] != null || op["wall_name"] != null || op["pier_label"] != null || op["level"] != null);
			if (!num && !flag)
			{
				Fail(mcpToolResult_0, "Phai chi dinh cau kien chu bang 'ids', 'names', 'pier_label' hoac 'levels' (khong tu dong chon bua cau kien dau tien).");
				return;
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			if (text2 == "slab")
			{
				List<HtSlab> list5 = htFemEngine.Slabs.Where((HtSlab s) => !JraCHJjIxvF(s) && s.Thickness > 0.01).ToList();
				foreach (int cRnP51rb3VY in qBtP5WAhTJi)
				{
					if (!list5.Any((HtSlab s) => s.Id == cRnP51rb3VY))
					{
						Fail(mcpToolResult_0, $"Khong tim thay san co Id = {cRnP51rb3VY}. San hien co: " + string.Join(", ", list5.Select((HtSlab s) => $"{s.Name}(Id={s.Id})")));
						return;
					}
				}
				foreach (string UnVPuTqdSvB in dqOP58cQT4o)
				{
					if (!list5.Any((HtSlab s) => string.Equals(s.Name, UnVPuTqdSvB, StringComparison.OrdinalIgnoreCase)))
					{
						Fail(mcpToolResult_0, "Khong tim thay san '" + UnVPuTqdSvB + "'. San hien co: " + string.Join(", ", list5.Select((HtSlab s) => s.Name)));
						return;
					}
				}
				IEnumerable<HtSlab> source = list5;
				if (qBtP5WAhTJi.Count > 0)
				{
					source = source.Where((HtSlab s) => qBtP5WAhTJi.Contains(s.Id));
				}
				if (dqOP58cQT4o.Count > 0)
				{
					source = source.Where((HtSlab s) => dqOP58cQT4o.Contains(s.Name, StringComparer.OrdinalIgnoreCase));
				}
				if (list != null)
				{
					HashSet<int> sKFPuZrbc7w = new HashSet<int>(list.Select((HtLevel l) => l.StoryIndex));
					source = source.Where((HtSlab s) => sKFPuZrbc7w.Contains(s.Story));
				}
				List<HtSlab> list6 = source.ToList();
				if (list6.Count == 0)
				{
					Fail(mcpToolResult_0, "Khong co o san nao khop bo loc.");
					return;
				}
				pR8CHNif5o1("MCP: cap nhat lo mo san");
				if (!(text == "clear"))
				{
					foreach (JObject item3 in list2)
					{
						IEnumerable<HtSlab> source2 = list6;
						bool flag2 = qBtP5WAhTJi.Count > 0 || dqOP58cQT4o.Count > 0;
						if (item3["slab_id"] != null)
						{
							int h88PuQsw501 = item3.Value<int>("slab_id");
							if (!list5.Any((HtSlab s) => s.Id == h88PuQsw501))
							{
								list4.Add($"Khong tim thay san co slab_id = {h88PuQsw501}.");
								continue;
							}
							source2 = source2.Where((HtSlab s) => s.Id == h88PuQsw501);
							flag2 = true;
						}
						if (!string.IsNullOrWhiteSpace(item3.Value<string>("slab_name")))
						{
							string rb8PuXEQDhV = item3.Value<string>("slab_name").Trim();
							if (!list5.Any((HtSlab s) => string.Equals(s.Name, rb8PuXEQDhV, StringComparison.OrdinalIgnoreCase)))
							{
								list4.Add("Khong tim thay san '" + rb8PuXEQDhV + "'.");
								continue;
							}
							source2 = source2.Where((HtSlab s) => string.Equals(s.Name, rb8PuXEQDhV, StringComparison.OrdinalIgnoreCase));
							flag2 = true;
						}
						if (item3["level"] != null)
						{
							HtLevel xkvPu2Z2VUr = hX5CHhuQPJj(htFemEngine, item3["level"], out var string_2);
							if (xkvPu2Z2VUr == null)
							{
								list4.Add(string_2);
								continue;
							}
							source2 = source2.Where((HtSlab s) => s.Story == xkvPu2Z2VUr.StoryIndex);
						}
						List<HtSlab> list7 = source2.ToList();
						if (list7.Count != 0)
						{
							List<HtVec> jIgPuRgo3U2 = new List<HtVec>();
							if (!(item3["points"] is JArray { Count: >=3 } jArray2))
							{
								if (!(item3["x"] is JArray jArray3) || !(item3["y"] is JArray jArray4) || jArray3.Count != 2 || jArray4.Count != 2)
								{
									if ((item3["x1"] == null || item3["y1"] == null || item3["x2"] == null || item3["y2"] == null) && (item3["min_x"] == null || item3["min_y"] == null || item3["max_x"] == null || item3["max_y"] == null))
									{
										if (item3["from"] == null || item3["to"] == null || !yeuCHQndhhh(htFemEngine, item3["from"], out var double_, out var double_2, out var string_3) || !yeuCHQndhhh(htFemEngine, item3["to"], out var double_3, out var double_4, out string_3))
										{
											list4.Add("Lo mo san khong du toa do (can x1,y1,x2,y2 hoac min_x,min_y,max_x,max_y hoac x/y truc hoac points).");
											continue;
										}
										double x = Math.Min(double_, double_3);
										double x2 = Math.Max(double_, double_3);
										double y = Math.Min(double_2, double_4);
										double y2 = Math.Max(double_2, double_4);
										jIgPuRgo3U2.Add(new HtVec(x, y));
										jIgPuRgo3U2.Add(new HtVec(x2, y));
										jIgPuRgo3U2.Add(new HtVec(x2, y2));
										jIgPuRgo3U2.Add(new HtVec(x, y2));
									}
									else
									{
										double val = ((item3["x1"] != null) ? item3.Value<double>("x1") : item3.Value<double>("min_x"));
										double val2 = ((item3["y1"] == null) ? item3.Value<double>("min_y") : item3.Value<double>("y1"));
										double val3 = ((item3["x2"] == null) ? item3.Value<double>("max_x") : item3.Value<double>("x2"));
										double val4 = ((item3["y2"] != null) ? item3.Value<double>("y2") : item3.Value<double>("max_y"));
										double x3 = Math.Min(val, val3);
										double x4 = Math.Max(val, val3);
										double y3 = Math.Min(val2, val4);
										double y4 = Math.Max(val2, val4);
										jIgPuRgo3U2.Add(new HtVec(x3, y3));
										jIgPuRgo3U2.Add(new HtVec(x4, y3));
										jIgPuRgo3U2.Add(new HtVec(x4, y4));
										jIgPuRgo3U2.Add(new HtVec(x3, y4));
									}
								}
								else
								{
									bool flag3 = true;
									string[][] array = new string[4][]
									{
										new string[2]
										{
											c4mCHTimobX(jArray3[0]),
											c4mCHTimobX(jArray4[0])
										},
										new string[2]
										{
											c4mCHTimobX(jArray3[1]),
											c4mCHTimobX(jArray4[0])
										},
										new string[2]
										{
											c4mCHTimobX(jArray3[1]),
											c4mCHTimobX(jArray4[1])
										},
										new string[2]
										{
											c4mCHTimobX(jArray3[0]),
											c4mCHTimobX(jArray4[1])
										}
									};
									foreach (string[] array2 in array)
									{
										if (!FemGridHelper.ep6NSVkt6l9(htFemEngine, array2[0] + "-" + array2[1], out var double_5, out var double_6, out var string_4))
										{
											list4.Add(string_4);
											flag3 = false;
											break;
										}
										jIgPuRgo3U2.Add(new HtVec(double_5, double_6));
									}
									if (!flag3)
									{
										continue;
									}
								}
							}
							else
							{
								foreach (JToken item4 in jArray2)
								{
									if (item4 is JArray { Count: >=2 } jArray5)
									{
										jIgPuRgo3U2.Add(new HtVec(jArray5[0].Value<double>(), jArray5[1].Value<double>()));
									}
								}
							}
							double gutPuB5OuBf = KMCCHIxF0Qv(jIgPuRgo3U2);
							if (gutPuB5OuBf >= 0.01)
							{
								double BHjPuJQPMBC = jIgPuRgo3U2.Min((HtVec p) => p.X);
								double Gm4PuDLoGyV = jIgPuRgo3U2.Max((HtVec p) => p.X);
								double ROhPub7u3qF = jIgPuRgo3U2.Min((HtVec p) => p.Y);
								double t9fPuviiFos = jIgPuRgo3U2.Max((HtVec p) => p.Y);
								double double_7 = jIgPuRgo3U2.Average((HtVec p) => p.X);
								double double_8 = jIgPuRgo3U2.Average((HtVec p) => p.Y);
								int num6 = 0;
								foreach (HtSlab item5 in list7)
								{
									double num7 = Math.Min(item5.X1, item5.X2);
									double num8 = Math.Max(item5.X1, item5.X2);
									double num9 = Math.Min(item5.Y1, item5.Y2);
									double num10 = Math.Max(item5.Y1, item5.Y2);
									if (item5.Boundary != null && item5.Boundary.Count >= 3)
									{
										num7 = item5.Boundary.Min((HtVec p) => p.X);
										num8 = item5.Boundary.Max((HtVec p) => p.X);
										num9 = item5.Boundary.Min((HtVec p) => p.Y);
										num10 = item5.Boundary.Max((HtVec p) => p.Y);
									}
									bool flag4 = !(BHjPuJQPMBC < num7 - 0.05) && Gm4PuDLoGyV <= num8 + 0.05 && ROhPub7u3qF >= num9 - 0.05 && t9fPuviiFos <= num10 + 0.05;
									bool num11;
									if (item5.Boundary == null || item5.Boundary.Count < 3)
									{
										num11 = flag4;
									}
									else
									{
										if (!flag4)
										{
											goto IL_0c2c;
										}
										num11 = S3OCHyNYS7O(double_7, double_8, item5.Boundary);
									}
									if (num11)
									{
										num6++;
										if (item5.Holes == null)
										{
											item5.Holes = new List<List<HtVec>>();
										}
										if (!item5.Holes.Any((List<HtVec> existing) => existing != null && existing.Count == jIgPuRgo3U2.Count && Math.Abs(existing.Min((HtVec p) => p.X) - BHjPuJQPMBC) <= 0.02 && Math.Abs(existing.Max((HtVec p) => p.X) - Gm4PuDLoGyV) <= 0.02 && Math.Abs(existing.Min((HtVec p) => p.Y) - ROhPub7u3qF) <= 0.02 && Math.Abs(existing.Max((HtVec p) => p.Y) - t9fPuviiFos) <= 0.02 && Math.Abs(KMCCHIxF0Qv(existing) - gutPuB5OuBf) <= 0.02))
										{
											double oUiPuI4NxCs = FemModelEditHelper.mDWNyjNb8bM(htFemEngine, item5.Story);
											item5.Holes.Add(jIgPuRgo3U2.Select((HtVec p) => new HtVec(Math.Round(p.X, 4), Math.Round(p.Y, 4), oUiPuI4NxCs)).ToList());
											item5.IsPureOpening = false;
											num2++;
											if (!list3.Contains(item5.Name))
											{
												list3.Add(item5.Name);
											}
										}
										else
										{
											num4++;
										}
										continue;
									}
									goto IL_0c2c;
									IL_0c2c:
									if (flag2 && list7.Count == 1)
									{
										list4.Add($"Lo mo [{BHjPuJQPMBC:0.##}..{Gm4PuDLoGyV:0.##}, {ROhPub7u3qF:0.##}..{t9fPuviiFos:0.##}] nam ngoai bien san '{item5.Name}' [{num7:0.##}..{num8:0.##}, {num9:0.##}..{num10:0.##}].");
									}
								}
								if (num6 == 0 && !flag2)
								{
									list4.Add($"Khong tim thay o san nao chua lo mo [{BHjPuJQPMBC:0.##}..{Gm4PuDLoGyV:0.##}, {ROhPub7u3qF:0.##}..{t9fPuviiFos:0.##}] tren cac tang da chon.");
								}
							}
							else
							{
								list4.Add($"Dien tich lo mo san qua nho ({gutPuB5OuBf:0.###} m2).");
							}
						}
						else
						{
							list4.Add("Khong co o san nao khop bo loc cua lo mo nay.");
						}
					}
				}
				else
				{
					foreach (HtSlab item6 in list6)
					{
						if (item6.Holes != null && item6.Holes.Count > 0)
						{
							num3 += item6.Holes.Count;
							item6.Holes.Clear();
							item6.HasOpening = false;
							item6.IsPureOpening = false;
							list3.Add(item6.Name);
						}
					}
				}
			}
			else
			{
				foreach (int p5aPuSpDjTL in qBtP5WAhTJi)
				{
					if (!htFemEngine.Walls.Any((HtWall w) => w.Id == p5aPuSpDjTL))
					{
						Fail(mcpToolResult_0, $"Khong tim thay vach co Id = {p5aPuSpDjTL}. Vach hien co: " + string.Join(", ", htFemEngine.Walls.Select((HtWall w) => $"{w.Name}(Id={w.Id})")));
						return;
					}
				}
				foreach (string tIjP5ONuqWv in dqOP58cQT4o)
				{
					if (!htFemEngine.Walls.Any((HtWall w) => string.Equals(w.Name, tIjP5ONuqWv, StringComparison.OrdinalIgnoreCase)))
					{
						Fail(mcpToolResult_0, "Khong tim thay vach '" + tIjP5ONuqWv + "'. Vach hien co: " + string.Join(", ", htFemEngine.Walls.Select((HtWall w) => w.Name)));
						return;
					}
				}
				if (!string.IsNullOrWhiteSpace(mgbP55Lfuf5) && !htFemEngine.Walls.Any((HtWall w) => string.Equals(w.PierLabel, mgbP55Lfuf5, StringComparison.OrdinalIgnoreCase)))
				{
					Fail(mcpToolResult_0, "Khong tim thay vach mang pier_label = '" + mgbP55Lfuf5 + "'.");
					return;
				}
				IEnumerable<HtWall> source3 = htFemEngine.Walls;
				if (qBtP5WAhTJi.Count > 0)
				{
					source3 = source3.Where((HtWall w) => qBtP5WAhTJi.Contains(w.Id));
				}
				if (dqOP58cQT4o.Count > 0)
				{
					source3 = source3.Where((HtWall w) => dqOP58cQT4o.Contains(w.Name, StringComparer.OrdinalIgnoreCase));
				}
				if (!string.IsNullOrWhiteSpace(mgbP55Lfuf5))
				{
					source3 = source3.Where((HtWall w) => string.Equals(w.PierLabel, mgbP55Lfuf5, StringComparison.OrdinalIgnoreCase));
				}
				if (list != null)
				{
					HashSet<int> O8oP5gx4hnM = new HashSet<int>(list.Select((HtLevel l) => l.StoryIndex));
					source3 = source3.Where((HtWall w) => O8oP5gx4hnM.Contains(w.Story));
				}
				List<HtWall> list8 = source3.ToList();
				if (list8.Count == 0)
				{
					Fail(mcpToolResult_0, "Khong co vach nao khop bo loc.");
					return;
				}
				pR8CHNif5o1("MCP: cap nhat lo mo vach");
				if (!(text == "clear"))
				{
					foreach (JObject item7 in list2)
					{
						IEnumerable<HtWall> source4 = list8;
						if (item7["wall_id"] != null)
						{
							int QJKP5EX94eM = item7.Value<int>("wall_id");
							if (!htFemEngine.Walls.Any((HtWall w) => w.Id == QJKP5EX94eM))
							{
								list4.Add($"Khong tim thay vach co wall_id = {QJKP5EX94eM}.");
								continue;
							}
							source4 = source4.Where((HtWall w) => w.Id == QJKP5EX94eM);
						}
						if (!string.IsNullOrWhiteSpace(item7.Value<string>("wall_name")))
						{
							string mSfP5kT0h8J = item7.Value<string>("wall_name").Trim();
							if (!htFemEngine.Walls.Any((HtWall w) => string.Equals(w.Name, mSfP5kT0h8J, StringComparison.OrdinalIgnoreCase)))
							{
								list4.Add("Khong tim thay vach '" + mSfP5kT0h8J + "'.");
								continue;
							}
							source4 = source4.Where((HtWall w) => string.Equals(w.Name, mSfP5kT0h8J, StringComparison.OrdinalIgnoreCase));
						}
						if (!string.IsNullOrWhiteSpace(item7.Value<string>("pier_label")))
						{
							string GWaP5YlYtUq = item7.Value<string>("pier_label").Trim();
							if (!htFemEngine.Walls.Any((HtWall w) => string.Equals(w.PierLabel, GWaP5YlYtUq, StringComparison.OrdinalIgnoreCase)))
							{
								list4.Add("Khong tim thay vach mang pier_label = '" + GWaP5YlYtUq + "'.");
								continue;
							}
							source4 = source4.Where((HtWall w) => string.Equals(w.PierLabel, GWaP5YlYtUq, StringComparison.OrdinalIgnoreCase));
						}
						if (item7["level"] != null)
						{
							HtLevel qcVP5pEDxS5 = hX5CHhuQPJj(htFemEngine, item7["level"], out var string_5);
							if (qcVP5pEDxS5 == null)
							{
								list4.Add(string_5);
								continue;
							}
							source4 = source4.Where((HtWall w) => w.Story == qcVP5pEDxS5.StoryIndex);
						}
						List<HtWall> list9 = source4.ToList();
						if (list9.Count == 0)
						{
							list4.Add("Khong co vach nao khop bo loc cua lo mo nay.");
							continue;
						}
						foreach (HtWall LyRPuUr9Zbm in list9)
						{
							double length = LyRPuUr9Zbm.Length;
							double num12 = Math.Min(LyRPuUr9Zbm.ZBot, LyRPuUr9Zbm.ZTop);
							double num13 = Math.Max(LyRPuUr9Zbm.ZBot, LyRPuUr9Zbm.ZTop);
							double mqjPuLlDA8r = num13 - num12;
							if (length < 0.2 || mqjPuLlDA8r < 0.2)
							{
								continue;
							}
							double ddyPuCTcwi2 = (LyRPuUr9Zbm.X2 - LyRPuUr9Zbm.X1) / length;
							double AwTPui1EoZC = (LyRPuUr9Zbm.Y2 - LyRPuUr9Zbm.Y1) / length;
							List<HtVec> IuTPuepVAL4 = new List<HtVec>();
							double num14;
							double num15;
							int num20;
							double num21;
							double val5;
							double val6;
							if (!(item7["points"] is JArray { Count: >=3 } jArray6))
							{
								bool flag5 = item7["z1"] != null && item7["z2"] != null;
								bool flag6 = item7["x1"] != null && item7["y1"] != null && item7["x2"] != null && item7["y2"] != null;
								if (!(flag5 & flag6))
								{
									if ((item7["u1"] != null && item7["u2"] != null) & flag5)
									{
										val5 = Math.Min(item7.Value<double>("u1"), item7.Value<double>("u2"));
										val6 = Math.Max(item7.Value<double>("u1"), item7.Value<double>("u2"));
										num14 = Math.Min(item7.Value<double>("z1"), item7.Value<double>("z2"));
										num15 = Math.Max(item7.Value<double>("z1"), item7.Value<double>("z2"));
									}
									else if (!((item7["x1"] != null && item7["x2"] != null) & flag5))
									{
										if (!flag6 && (item7["min_x"] == null || item7["min_y"] == null || item7["max_x"] == null || item7["max_y"] == null))
										{
											list4.Add("Lo mo vach '" + LyRPuUr9Zbm.Name + "' thieu toa do (dung u1,z1,u2,z2 hoac x1,y1,x2,y2 hoac points).");
											continue;
										}
										double val7 = ((item7["x1"] == null) ? item7.Value<double>("min_x") : item7.Value<double>("x1"));
										double val8 = ((item7["y1"] == null) ? item7.Value<double>("min_y") : item7.Value<double>("y1"));
										double val9 = ((item7["x2"] != null) ? item7.Value<double>("x2") : item7.Value<double>("max_x"));
										double val10 = ((item7["y2"] == null) ? item7.Value<double>("max_y") : item7.Value<double>("y2"));
										val5 = Math.Min(val7, val9);
										val6 = Math.Max(val7, val9);
										num14 = Math.Min(val8, val10);
										num15 = Math.Max(val8, val10);
									}
									else
									{
										val5 = Math.Min(item7.Value<double>("x1"), item7.Value<double>("x2"));
										val6 = Math.Max(item7.Value<double>("x1"), item7.Value<double>("x2"));
										num14 = Math.Min(item7.Value<double>("z1"), item7.Value<double>("z2"));
										num15 = Math.Max(item7.Value<double>("z1"), item7.Value<double>("z2"));
									}
								}
								else
								{
									double num16 = item7.Value<double>("x1");
									double num17 = item7.Value<double>("y1");
									double num18 = item7.Value<double>("x2");
									double num19 = item7.Value<double>("y2");
									double val11 = (num16 - LyRPuUr9Zbm.X1) * ddyPuCTcwi2 + (num17 - LyRPuUr9Zbm.Y1) * AwTPui1EoZC;
									double val12 = (num18 - LyRPuUr9Zbm.X1) * ddyPuCTcwi2 + (num19 - LyRPuUr9Zbm.Y1) * AwTPui1EoZC;
									val5 = Math.Min(val11, val12);
									val6 = Math.Max(val11, val12);
									num14 = Math.Min(item7.Value<double>("z1"), item7.Value<double>("z2"));
									num15 = Math.Max(item7.Value<double>("z1"), item7.Value<double>("z2"));
								}
								if (item7.Value<bool?>("is_relative_z") != true)
								{
									if (num12 <= 0.05 || !(num14 >= -0.0001) || !(num15 <= mqjPuLlDA8r + 0.0001))
									{
										num20 = 0;
									}
									else
									{
										num20 = ((num15 < num12) ? 1 : 0);
										if (num20 != 0)
										{
											goto IL_1e95;
										}
									}
									num21 = num14;
									goto IL_1755;
								}
								num20 = 1;
								goto IL_1e95;
							}
							bool valueOrDefault = item7.Value<bool?>("is_relative_z") == true;
							foreach (JToken item8 in jArray6)
							{
								if (!(item8 is JArray jArray7))
								{
									continue;
								}
								if (jArray7.Count < 3)
								{
									if (jArray7.Count == 2)
									{
										double num22 = Math.Max(0.02, Math.Min(length - 0.02, jArray7[0].Value<double>()));
										double num23 = jArray7[1].Value<double>();
										double val13 = ((!valueOrDefault && (!(num12 > 0.05) || !(num23 <= mqjPuLlDA8r + 0.0001) || !jArray6.All((JToken q) => q is JArray { Count: >=2 } jArray8 && jArray8[1].Value<double>() <= mqjPuLlDA8r + 0.0001))) ? num23 : (num12 + num23));
										double value = Math.Max(num12 + 0.02, Math.Min(num13 - 0.02, val13));
										IuTPuepVAL4.Add(new HtVec(Math.Round(LyRPuUr9Zbm.X1 + ddyPuCTcwi2 * num22, 4), Math.Round(LyRPuUr9Zbm.Y1 + AwTPui1EoZC * num22, 4), Math.Round(value, 4)));
									}
								}
								else
								{
									double num24 = jArray7[0].Value<double>();
									double num25 = jArray7[1].Value<double>();
									double num26 = jArray7[2].Value<double>();
									double num27 = Math.Max(0.02, Math.Min(length - 0.02, (num24 - LyRPuUr9Zbm.X1) * ddyPuCTcwi2 + (num25 - LyRPuUr9Zbm.Y1) * AwTPui1EoZC));
									double value2 = Math.Max(num12 + 0.02, Math.Min(num13 - 0.02, valueOrDefault ? (num12 + num26) : num26));
									IuTPuepVAL4.Add(new HtVec(Math.Round(LyRPuUr9Zbm.X1 + ddyPuCTcwi2 * num27, 4), Math.Round(LyRPuUr9Zbm.Y1 + AwTPui1EoZC * num27, 4), Math.Round(value2, 4)));
								}
							}
							goto IL_18b2;
							IL_1755:
							double val14 = num21;
							double val15 = ((num20 == 0) ? num15 : (num12 + num15));
							val5 = Math.Max(0.02, Math.Min(length - 0.02, val5));
							val6 = Math.Max(0.02, Math.Min(length - 0.02, val6));
							val14 = Math.Max(num12 + 0.02, Math.Min(num13 - 0.02, val14));
							val15 = Math.Max(num12 + 0.02, Math.Min(num13 - 0.02, val15));
							if (!(val6 - val5 >= 0.05) || val15 - val14 < 0.05)
							{
								list4.Add($"Lo mo tren vach '{LyRPuUr9Zbm.Name}' qua nho hoac nam ngoai pham vi vach (chieu dai vach = {length:0.##}m, Z = {num12:0.##}..{num13:0.##}m).");
								continue;
							}
							IuTPuepVAL4.Add(new HtVec(Math.Round(LyRPuUr9Zbm.X1 + ddyPuCTcwi2 * val5, 4), Math.Round(LyRPuUr9Zbm.Y1 + AwTPui1EoZC * val5, 4), Math.Round(val14, 4)));
							IuTPuepVAL4.Add(new HtVec(Math.Round(LyRPuUr9Zbm.X1 + ddyPuCTcwi2 * val6, 4), Math.Round(LyRPuUr9Zbm.Y1 + AwTPui1EoZC * val6, 4), Math.Round(val14, 4)));
							IuTPuepVAL4.Add(new HtVec(Math.Round(LyRPuUr9Zbm.X1 + ddyPuCTcwi2 * val6, 4), Math.Round(LyRPuUr9Zbm.Y1 + AwTPui1EoZC * val6, 4), Math.Round(val15, 4)));
							IuTPuepVAL4.Add(new HtVec(Math.Round(LyRPuUr9Zbm.X1 + ddyPuCTcwi2 * val5, 4), Math.Round(LyRPuUr9Zbm.Y1 + AwTPui1EoZC * val5, 4), Math.Round(val15, 4)));
							goto IL_18b2;
							IL_18b2:
							if (IuTPuepVAL4.Count < 3)
							{
								continue;
							}
							if (LyRPuUr9Zbm.Holes == null)
							{
								LyRPuUr9Zbm.Holes = new List<List<HtVec>>();
							}
							double VcDPul1ehGX = IuTPuepVAL4.Min((HtVec p) => p.Z);
							double COgPuMNGuRt = IuTPuepVAL4.Max((HtVec p) => p.Z);
							double e9VPu98c3To = IuTPuepVAL4.Min((HtVec p) => (p.X - LyRPuUr9Zbm.X1) * ddyPuCTcwi2 + (p.Y - LyRPuUr9Zbm.Y1) * AwTPui1EoZC);
							double jnfPuxQbQXA = IuTPuepVAL4.Max((HtVec p) => (p.X - LyRPuUr9Zbm.X1) * ddyPuCTcwi2 + (p.Y - LyRPuUr9Zbm.Y1) * AwTPui1EoZC);
							if (LyRPuUr9Zbm.Holes.Any((List<HtVec> existing) => existing != null && existing.Count == IuTPuepVAL4.Count && Math.Abs(existing.Min((HtVec p) => p.Z) - VcDPul1ehGX) <= 0.02 && Math.Abs(existing.Max((HtVec p) => p.Z) - COgPuMNGuRt) <= 0.02 && Math.Abs(existing.Min((HtVec p) => (p.X - LyRPuUr9Zbm.X1) * ddyPuCTcwi2 + (p.Y - LyRPuUr9Zbm.Y1) * AwTPui1EoZC) - e9VPu98c3To) <= 0.02 && Math.Abs(existing.Max((HtVec p) => (p.X - LyRPuUr9Zbm.X1) * ddyPuCTcwi2 + (p.Y - LyRPuUr9Zbm.Y1) * AwTPui1EoZC) - jnfPuxQbQXA) <= 0.02))
							{
								num4++;
								continue;
							}
							LyRPuUr9Zbm.Holes.Add(IuTPuepVAL4);
							num2++;
							if (!list3.Contains(LyRPuUr9Zbm.Name))
							{
								list3.Add(LyRPuUr9Zbm.Name);
							}
							continue;
							IL_1e95:
							num21 = num12 + num14;
							goto IL_1755;
						}
					}
				}
				else
				{
					foreach (HtWall item9 in list8)
					{
						int num28 = ((item9.Holes != null) ? item9.Holes.Count : 0) + ((item9.Openings != null) ? item9.Openings.Count : 0);
						if (num28 > 0)
						{
							num3 += num28;
							item9.Holes?.Clear();
							item9.Openings?.Clear();
							list3.Add(item9.Name);
						}
					}
				}
			}
			if (num2 != 0 || num3 != 0 || num4 != 0 || list4.Count <= 0)
			{
				if (num2 > 0 || num3 > 0)
				{
					htFemEngine.WyaN5hvxMNv();
					bmjCHcJBnXh(htFemEngine);
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["target_type"] = text2,
					["action"] = text,
					["added_openings"] = num2,
					["cleared_openings"] = num3,
					["skipped_count"] = num4,
					["modified_hosts"] = tYwCHZLy0Jh(list3, 40),
					["errors"] = tYwCHZLy0Jh(list4, 20),
					["message"] = ((text == "clear") ? $"Da xoa {num3} lo mo tren {list3.Count} {text2}." : $"Da khoet {num2} lo mo tren {list3.Count} {text2} (bo qua {num4} trung lap, {list4.Count} loi).")
				};
			}
			else
			{
				Fail(mcpToolResult_0, string.Join(" | ", list4.Take(5)));
			}
			return;
			IL_0020:
			text2 = ((string)obj).Trim().ToLowerInvariant();
			if (jobject_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jobject_0.Value<string>("action");
				if (obj2 != null)
				{
					goto IL_003a;
				}
			}
			obj2 = "add";
			goto IL_003a;
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_assign_diaphragm", "Gan hoac go bo Tam cung tang (Floor Diaphragm: Rigid / SemiRigid / None) cho mot hoac nhieu tang trong mo hinh FEM 3D chuan ETABS (rang buoc Ux, Uy, Rz phuc vu tai gio va dong dat).", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"mode\": { \"type\": \"string\", \"enum\": [\"Rigid\", \"SemiRigid\", \"None\"], \"description\": \"Rigid (mac dinh): tam cung tuyet doi Ux,Uy,Rz; SemiRigid: tam mem theo do cung vo san; None: xoa tam cung\" },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach tang can gan, hoac ['all'] cho moi tang san tren mong (mac dinh ['all'])\" },\n                    \"name\": { \"type\": \"string\", \"description\": \"Ten tam cung (mac dinh 'D1')\" },\n                    \"auto_center\": { \"type\": \"boolean\", \"description\": \"Tu dong tinh tam hinh hoc Master (X, Y) cua tang san (mac dinh true)\" },\n                    \"master_x\": { \"type\": \"number\", \"description\": \"Toa do X nut Master tuy chon (m) khi auto_center = false\" },\n                    \"master_y\": { \"type\": \"number\", \"description\": \"Toa do Y nut Master tuy chon (m) khi auto_center = false\" }\n                }\n            }", RequiresTransaction = false)]
	public void En7CHaCZtqq(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine nvyPuuYrUo3 = HtAnalysisSession.IowN12jq6hx();
			HtFemEngine yju4XAN5B8vaWQyoLta7_ = nvyPuuYrUo3;
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0["levels"];
				if (obj != null)
				{
					goto IL_0036;
				}
			}
			else
			{
				obj = null;
			}
			obj = jobject_0?["level"];
			goto IL_0036;
			IL_0036:
			List<HtLevel> UNKPu5ZKD7l = ecZCHwnFPiR(yju4XAN5B8vaWQyoLta7_, (JToken)obj, out var string_);
			object obj2;
			if (UNKPu5ZKD7l != null)
			{
				if (jobject_0 != null)
				{
					obj2 = jobject_0.Value<string>("mode");
					if (obj2 != null)
					{
						goto IL_006a;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "Rigid";
				goto IL_006a;
			}
			Fail(mcpToolResult_0, string_);
			return;
			IL_006a:
			if (!Enum.TryParse<HtDiaphragmMode>(((string)obj2).Trim(), ignoreCase: true, out var result))
			{
				Fail(mcpToolResult_0, "'mode' phai la 'Rigid', 'SemiRigid' hoac 'None'.");
				return;
			}
			string text = jobject_0?.Value<string>("name");
			bool flag = jobject_0?["master_x"] != null && jobject_0?["master_y"] != null;
			bool bool_ = jobject_0?.Value<bool?>("auto_center") ?? (!flag);
			double valueOrDefault = (jobject_0?.Value<double?>("master_x")).GetValueOrDefault();
			double valueOrDefault2 = (jobject_0?.Value<double?>("master_y")).GetValueOrDefault();
			pR8CHNif5o1("MCP: gan tam cung tang");
			xmXCHfnCnSQ(nvyPuuYrUo3, UNKPu5ZKD7l, result, text, bool_, valueOrDefault, valueOrDefault2);
			nvyPuuYrUo3.WyaN5hvxMNv();
			bmjCHcJBnXh(nvyPuuYrUo3);
			List<JObject> content = (from d in nvyPuuYrUo3.Diaphragms
				where d != null && UNKPu5ZKD7l.Any((HtLevel l) => l.StoryIndex == d.Story)
				orderby d.Z
				select new JObject
				{
					["name"] = d.Name,
					["level"] = LevelName(nvyPuuYrUo3, d.Story),
					["story"] = d.Story,
					["z_m"] = Math.Round(d.Z, 3),
					["mode"] = d.Mode.ToString(),
					["auto_center"] = d.AutoCenter,
					["master_x"] = Math.Round(d.MasterX, 3),
					["master_y"] = Math.Round(d.MasterY, 3)
				}).ToList();
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["mode"] = result.ToString(),
				["updated_levels"] = new JArray(UNKPu5ZKD7l.Select((HtLevel l) => l.Name)),
				["diaphragms"] = new JArray(content),
				["message"] = ((result != HtDiaphragmMode.None) ? $"Da gan tam cung {result} ({((!string.IsNullOrWhiteSpace(text)) ? text.Trim() : "D1")}) cho {UNKPu5ZKD7l.Count} tang." : $"Da xoa tam cung khoi {UNKPu5ZKD7l.Count} tang.")
			};
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_assign_supports", "Gan dieu kien bien goi tua hoac lo xo dan hoi (Fixed / Pinned / RollerX / RollerY / Free / Spring) luu ben vung tren HtNode.Restraints & HtNode.Springs, chon theo giao truc ('at'), Id nut ('node_ids'), tang ('levels'), chan cot ('column_bases') hoac chan vach ('wall_bases').", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"support_type\": { \"type\": \"string\", \"enum\": [\"Fixed\", \"Pinned\", \"RollerX\", \"RollerY\", \"Free\", \"Spring\"], \"description\": \"Fixed (6 DOF), Pinned (UX,UY,UZ), RollerX (truot doc X: UY,UZ), RollerY (truot doc Y: UX,UZ), Free (tu do 6 DOF), Spring (lo xo kx..krz)\" },\n                    \"at\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Vi tri giao truc 'A-1' hoac toa do '[x, y]' (m); mac dinh ap o tang day neu bo trong 'levels'\" },\n                    \"node_ids\": { \"type\": \"array\", \"items\": { \"type\": \"integer\" }, \"description\": \"Danh sach Id nut chinh xac\" },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach tang (vi du ['Mong'])\" },\n                    \"column_bases\": { \"type\": \"boolean\", \"description\": \"true: chon moi nut chan cot o cao do day mo hinh\" },\n                    \"wall_bases\": { \"type\": \"boolean\", \"description\": \"true: chon moi nut va canh chan vach o cao do day mo hinh\" },\n                    \"kx\": { \"type\": \"number\", \"description\": \"Do cung lo xo tinh tien UX (kN/m)\" },\n                    \"ky\": { \"type\": \"number\", \"description\": \"Do cung lo xo tinh tien UY (kN/m)\" },\n                    \"kz\": { \"type\": \"number\", \"description\": \"Do cung lo xo tinh tien UZ (kN/m)\" },\n                    \"krx\": { \"type\": \"number\", \"description\": \"Do cung lo xo xoay RX (kNm/rad)\" },\n                    \"kry\": { \"type\": \"number\", \"description\": \"Do cung lo xo xoay RY (kNm/rad)\" },\n                    \"krz\": { \"type\": \"number\", \"description\": \"Do cung lo xo xoay RZ (kNm/rad)\" }\n                },\n                \"required\": [\"support_type\"]\n            }", RequiresTransaction = false)]
	public void BaRCHKBb5Sw(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("support_type");
				if (obj != null)
				{
					goto IL_001f;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_001f;
			IL_001f:
			string text = ((string)obj).Trim().ToLowerInvariant();
			bool[] array;
			double num;
			double num2;
			double num3;
			double num4;
			double num5;
			double num6;
			double[] array2;
			bool flag;
			JArray obj2;
			object obj3;
			JToken jToken;
			object obj4;
			List<HtLevel> list;
			List<int> list2;
			JArray jArray;
			bool flag2;
			bool flag3;
			switch (text)
			{
			case "free":
			case "spring":
				array = new bool[6];
				goto IL_008c;
			case "fixed":
				array = new bool[6] { true, true, true, true, true, true };
				goto IL_008c;
			default:
				Fail(mcpToolResult_0, "'support_type' phai la Fixed, Pinned, RollerX, RollerY, Free hoac Spring.");
				break;
			case "rollerx":
				array = new bool[6] { false, true, true, false, false, false };
				goto IL_008c;
			case "rollery":
				array = new bool[6] { true, false, true, false, false, false };
				goto IL_008c;
			case "pinned":
				{
					array = new bool[6] { true, true, true, false, false, false };
					goto IL_008c;
				}
				IL_008c:
				num = Math.Max(0.0, (jobject_0?.Value<double?>("kx")).GetValueOrDefault());
				num2 = Math.Max(0.0, (jobject_0?.Value<double?>("ky")).GetValueOrDefault());
				num3 = Math.Max(0.0, (jobject_0?.Value<double?>("kz")).GetValueOrDefault());
				num4 = Math.Max(0.0, (jobject_0?.Value<double?>("krx")).GetValueOrDefault());
				num5 = Math.Max(0.0, (jobject_0?.Value<double?>("kry")).GetValueOrDefault());
				num6 = Math.Max(0.0, (jobject_0?.Value<double?>("krz")).GetValueOrDefault());
				array2 = new double[6] { num, num2, num3, num4, num5, num6 };
				flag = array2.Any((double v) => v > 0.0);
				if (text == "spring" && !flag)
				{
					Fail(mcpToolResult_0, "Khi support_type = 'Spring', phai nhap it nhat mot he so lo xo > 0 (kx, ky, kz, krx, kry, krz).");
					break;
				}
				obj2 = jobject_0?["node_ids"] as JArray;
				if (obj2 != null)
				{
					obj3 = obj2.Select((JToken v) => v.Value<int>()).ToList();
					if (obj3 != null)
					{
						goto IL_0837;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = new List<int>();
				goto IL_0837;
				IL_07ca:
				jToken = (JToken)obj4;
				list = null;
				if (jToken != null && jToken.Type != JTokenType.Null)
				{
					list = ecZCHwnFPiR(htFemEngine, jToken, out var string_, bool_0: true);
					if (list == null)
					{
						Fail(mcpToolResult_0, string_);
						break;
					}
				}
				if (((list2.Count > 0 || (jArray != null && jArray.Count > 0)) | flag2 | flag3) || list != null)
				{
					double num7 = double.MaxValue;
					foreach (HtColumn column in htFemEngine.Columns)
					{
						if (column.NBot != null && column.NBot.Z < num7)
						{
							num7 = column.NBot.Z;
						}
					}
					foreach (HtWall wall in htFemEngine.Walls)
					{
						double num8 = Math.Min(wall.ZBot, wall.ZTop);
						if (num8 < num7)
						{
							num7 = num8;
						}
					}
					if (num7 == double.MaxValue)
					{
						List<HtLevel> list3 = FemGridHelper.wZVNSLFFZ1x(htFemEngine);
						if (list3.Count > 0)
						{
							num7 = list3[0].Elevation;
						}
						else
						{
							num7 = ((htFemEngine.Nodes.Count <= 0) ? 0.0 : htFemEngine.Nodes.Min((HtNode htNode2) => htNode2.Z));
						}
					}
					HashSet<HtNode> hashSet = new HashSet<HtNode>();
					List<HtWall> list4 = new List<HtWall>();
					List<string> list5 = new List<string>();
					foreach (int B4tPuO33VUS in list2)
					{
						HtNode htNode = htFemEngine.Nodes.FirstOrDefault((HtNode htNode2) => htNode2.Id == B4tPuO33VUS);
						if (htNode != null)
						{
							hashSet.Add(htNode);
							continue;
						}
						Fail(mcpToolResult_0, $"Khong tim thay nut co node_id = {B4tPuO33VUS}.");
						return;
					}
					if (jArray != null && jArray.Count > 0)
					{
						List<JToken> obj5 = ((jArray.Count == 2 && jArray.All((JToken v) => v.Type == JTokenType.Float || v.Type == JTokenType.Integer)) ? new List<JToken> { jArray } : jArray.ToList());
						List<double> list6 = ((list != null && list.Count > 0) ? list.Select((HtLevel l) => l.Elevation).ToList() : new List<double> { num7 });
						foreach (JToken item2 in obj5)
						{
							if (yeuCHQndhhh(htFemEngine, item2, out var double_, out var double_2, out var string_2))
							{
								foreach (double item3 in list6)
								{
									HtNode item = FemModelEditHelper.ewiNycSwZQ6(htFemEngine, double_, double_2, item3) ?? FemModelEditHelper.R24NyZQWngx(htFemEngine, double_, double_2, item3);
									hashSet.Add(item);
								}
							}
							else
							{
								list5.Add(string_2);
							}
						}
					}
					if (flag2)
					{
						foreach (HtColumn c in htFemEngine.Columns)
						{
							if (c.NBot != null && (list?.Any((HtLevel l) => Math.Abs(c.NBot.Z - l.Elevation) <= 0.05) ?? (Math.Abs(c.NBot.Z - num7) <= 0.05)))
							{
								hashSet.Add(c.NBot);
							}
						}
					}
					if (flag3)
					{
						foreach (HtWall wall2 in htFemEngine.Walls)
						{
							double Xg5PuapAexs = Math.Min(wall2.ZBot, wall2.ZTop);
							if (list?.Any((HtLevel l) => Math.Abs(Xg5PuapAexs - l.Elevation) <= 0.05) ?? (Math.Abs(Xg5PuapAexs - num7) <= 0.05))
							{
								list4.Add(wall2);
								hashSet.Add(FemModelEditHelper.R24NyZQWngx(htFemEngine, wall2.X1, wall2.Y1, Xg5PuapAexs));
								hashSet.Add(FemModelEditHelper.R24NyZQWngx(htFemEngine, wall2.X2, wall2.Y2, Xg5PuapAexs));
							}
						}
					}
					if (list != null && list2.Count == 0 && (jArray == null || jArray.Count == 0) && !flag2 && !flag3)
					{
						foreach (HtNode n in htFemEngine.Nodes)
						{
							if (list.Any((HtLevel l) => n.Story == l.StoryIndex || Math.Abs(n.Z - l.Elevation) <= 0.05))
							{
								hashSet.Add(n);
							}
						}
					}
					if (hashSet.Count != 0 || list4.Count != 0)
					{
						pR8CHNif5o1("MCP: gan goi tua");
						foreach (HtNode item4 in hashSet)
						{
							item4.Restraints = (bool[])array.Clone();
							item4.Springs = ((!flag) ? null : ((double[])array2.Clone()));
						}
						foreach (HtWall item5 in list4)
						{
							item5.AutoRestrainBase = text == "fixed" && !flag;
						}
						if (list4.Count > 0 && htFemEngine.FemModel != null)
						{
							foreach (HtWall item6 in list4)
							{
								double z = Math.Min(item6.ZBot, item6.ZTop);
								HtVec zV2Pu4Wl74w = new HtVec(item6.X1, item6.Y1, z);
								HtVec t9iPuo9Dmqx = new HtVec(item6.X2, item6.Y2, z);
								htFemEngine.FemModel.Supports.RemoveAll((FemSupport s) =>
								{
									if (s.Kind != 1 || s.S16NStV6GDI.Count < 2)
									{
										return false;
									}
									return (!((s.S16NStV6GDI[0] - zV2Pu4Wl74w).Length >= 0.05) && !((s.S16NStV6GDI[1] - t9iPuo9Dmqx).Length >= 0.05)) || (!((s.S16NStV6GDI[0] - t9iPuo9Dmqx).Length >= 0.05) && (s.S16NStV6GDI[1] - zV2Pu4Wl74w).Length < 0.05);
								});
							}
						}
						htFemEngine.WyaN5hvxMNv();
						htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
						if (list4.Count > 0 && htFemEngine.FemModel != null && text != "free")
						{
							foreach (HtWall item7 in list4)
							{
								double z2 = Math.Min(item7.ZBot, item7.ZTop);
								HtVec dtOPuAtewfw = new HtVec(item7.X1, item7.Y1, z2);
								HtVec UsSPuFjZYHQ = new HtVec(item7.X2, item7.Y2, z2);
								htFemEngine.FemModel.Supports.RemoveAll((FemSupport s) =>
								{
									if (s.Kind != 1 || s.S16NStV6GDI.Count < 2)
									{
										return false;
									}
									if ((s.S16NStV6GDI[0] - dtOPuAtewfw).Length < 0.05 && (s.S16NStV6GDI[1] - UsSPuFjZYHQ).Length < 0.05)
									{
										return true;
									}
									return !((s.S16NStV6GDI[0] - UsSPuFjZYHQ).Length >= 0.05) && (s.S16NStV6GDI[1] - dtOPuAtewfw).Length < 0.05;
								});
								htFemEngine.FemModel.Supports.Add(new FemSupport
								{
									Kind = 1,
									S16NStV6GDI = new List<HtVec> { dtOPuAtewfw, UsSPuFjZYHQ },
									Fixed = (bool[])array.Clone(),
									JaTNSzI5tB3 = ((!flag) ? new double[6] : ((double[])array2.Clone()))
								});
							}
						}
						HtAnalysisSession.T20N1I8wc0c();
						mcpToolResult_0.Success = true;
						mcpToolResult_0.Data = new JObject
						{
							["support_type"] = WAVCHX7I7jY(array, (!flag) ? null : array2),
							["updated_nodes"] = hashSet.Count,
							["updated_wall_bases"] = list4.Count,
							["node_ids"] = new JArray(from htNode2 in hashSet.OrderBy((HtNode htNode2) => htNode2.Id).Take(60)
								select htNode2.Id),
							["restraints"] = new JArray(((IEnumerable<bool>)array).Select((Func<bool, object>)((bool v) => v))),
							["springs"] = ((!flag) ? new JArray() : new JArray(array2.Select((double v) => Math.Round(v, 3)))),
							["errors"] = tYwCHZLy0Jh(list5, 10),
							["message"] = $"Da gan goi tua {WAVCHX7I7jY(array, (!flag) ? null : array2)} cho {hashSet.Count} nut" + ((list4.Count <= 0) ? "." : $" va {list4.Count} canh day vach.")
						};
					}
					else
					{
						Fail(mcpToolResult_0, (list5.Count <= 0) ? "Khong tim thay nut nao khop bo loc de gan goi tua." : string.Join(" | ", list5.Take(5)));
					}
				}
				else
				{
					Fail(mcpToolResult_0, "Chua chi dinh vi tri gan goi tua: dung 'at', 'node_ids', 'levels', 'column_bases' hoac 'wall_bases'.");
				}
				break;
				IL_0837:
				list2 = (List<int>)obj3;
				jArray = jobject_0?["at"] as JArray;
				flag2 = jobject_0?.Value<bool?>("column_bases").GetValueOrDefault() ?? false;
				flag3 = jobject_0?.Value<bool?>("wall_bases").GetValueOrDefault() ?? false;
				if (jobject_0 != null)
				{
					obj4 = jobject_0["levels"];
					if (obj4 != null)
					{
						goto IL_07ca;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = jobject_0?["level"];
				goto IL_07ca;
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_assign_releases", "Giai phong lien ket hai dau thanh (End Releases) cho Dam ('beam') hoac Cot ('column'), chon chinh xac theo ids, names, level/levels, current_section, direction hoac all. Ho tro preset nhanh (PinnedBoth, PinnedStart, PinnedEnd, Truss, Rigid) va cac co chi tiet M3, M2, T, V2, V3, N.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"target_type\": { \"type\": \"string\", \"enum\": [\"beam\", \"column\"], \"description\": \"Loai thanh can giai phong lien ket: beam hoac column\" },\n                    \"ids\": { \"type\": \"array\", \"items\": { \"type\": \"integer\" }, \"description\": \"Danh sach Id thanh chinh xac\" },\n                    \"names\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach ten thanh chinh xac (vi du ['B1', 'B2'])\" },\n                    \"level\": { \"type\": \"string\", \"description\": \"Chi thanh thuoc tang nay\" },\n                    \"levels\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Hoac danh sach nhieu tang\" },\n                    \"current_section\": { \"type\": \"string\", \"description\": \"Chi thanh dang mang tiet dien nay\" },\n                    \"direction\": { \"type\": \"string\", \"enum\": [\"X\", \"Y\"], \"description\": \"Chi dam theo phuong X hoac Y\" },\n                    \"all\": { \"type\": \"boolean\", \"description\": \"true: ap dung cho moi thanh cua target_type\" },\n                    \"preset\": { \"type\": \"string\", \"enum\": [\"PinnedBoth\", \"PinnedStart\", \"PinnedEnd\", \"Truss\", \"Rigid\"], \"description\": \"PinnedBoth (khop M2+M3 hai dau), PinnedStart (khop dau I), PinnedEnd (khop dau J), Truss (thanh giang chi chiu doc truc), Rigid (ngam cung 2 dau)\" },\n                    \"m3_start\": { \"type\": \"boolean\", \"description\": \"Giai phong mo men chinh M3 tai dau I\" },\n                    \"m3_end\": { \"type\": \"boolean\", \"description\": \"Giai phong mo men chinh M3 tai dau J\" },\n                    \"m2_start\": { \"type\": \"boolean\", \"description\": \"Giai phong mo men phu M2 tai dau I\" },\n                    \"m2_end\": { \"type\": \"boolean\", \"description\": \"Giai phong mo men phu M2 tai dau J\" },\n                    \"t_start\": { \"type\": \"boolean\", \"description\": \"Giai phong xoan T tai dau I (khong giai phong dong thoi ca 2 dau)\" },\n                    \"t_end\": { \"type\": \"boolean\", \"description\": \"Giai phong xoan T tai dau J\" },\n                    \"v2_start\": { \"type\": \"boolean\", \"description\": \"Giai phong luc cat V2 tai dau I\" },\n                    \"v2_end\": { \"type\": \"boolean\", \"description\": \"Giai phong luc cat V2 tai dau J\" },\n                    \"v3_start\": { \"type\": \"boolean\", \"description\": \"Giai phong luc cat V3 tai dau I\" },\n                    \"v3_end\": { \"type\": \"boolean\", \"description\": \"Giai phong luc cat V3 tai dau J\" },\n                    \"n_start\": { \"type\": \"boolean\", \"description\": \"Giai phong luc doc N tai dau I\" },\n                    \"n_end\": { \"type\": \"boolean\", \"description\": \"Giai phong luc doc N tai dau J\" }\n                },\n                \"required\": [\"target_type\"]\n            }", RequiresTransaction = false)]
	public void bu0CHEb5LmS(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		_003C_003Ec__DisplayClass39_0 obj = new _003C_003Ec__DisplayClass39_0();
		obj.ASoPudZf3Wt = jobject_0;
		try
		{
			_003C_003Ec__DisplayClass39_1 CS_0024_003C_003E8__locals23 = new _003C_003Ec__DisplayClass39_1();
			CS_0024_003C_003E8__locals23.ox9P1sjW1wJ = obj;
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			FemMaterialLibrary.SSBNItimGwo(htFemEngine);
			JObject jObject = CS_0024_003C_003E8__locals23.ox9P1sjW1wJ.ASoPudZf3Wt;
			object obj2;
			if (jObject == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = jObject.Value<string>("target_type");
				if (obj2 != null)
				{
					goto IL_005d;
				}
			}
			JObject jObject2 = CS_0024_003C_003E8__locals23.ox9P1sjW1wJ.ASoPudZf3Wt;
			if (jObject2 != null)
			{
				obj2 = jObject2.Value<string>("element_type");
				if (obj2 != null)
				{
					goto IL_005d;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = string.Empty;
			goto IL_005d;
			IL_005d:
			string text = ((string)obj2).Trim().ToLowerInvariant();
			if (!(text != "beam") || !(text != "column"))
			{
				CS_0024_003C_003E8__locals23.UKvPuzq6uGm = CS_0024_003C_003E8__locals23.ox9P1sjW1wJ.ASoPudZf3Wt?.Value<string>("preset")?.Trim();
				CS_0024_003C_003E8__locals23.eheP1VO3dYN = new string[12]
				{
					"n_start", "v2_start", "v3_start", "t_start", "m2_start", "m3_start", "n_end", "v2_end", "v3_end", "t_end",
					"m2_end", "m3_end"
				};
				bool flag = CS_0024_003C_003E8__locals23.eheP1VO3dYN.Any((string fn) => CS_0024_003C_003E8__locals23.ox9P1sjW1wJ.ASoPudZf3Wt?[fn] != null);
				if (!string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals23.UKvPuzq6uGm) || flag)
				{
					bool[] array = CS_0024_003C_003E8__locals23.FECPup4qogU(new bool[12]);
					if (array == null)
					{
						Fail(mcpToolResult_0, "Preset '" + CS_0024_003C_003E8__locals23.UKvPuzq6uGm + "' khong hop le. Dung: PinnedBoth, PinnedStart, PinnedEnd, Truss, Rigid.");
						return;
					}
					CS_0024_003C_003E8__locals23.NrtP1n9dElt = CS_0024_003C_003E8__locals23.ox9P1sjW1wJ.ASoPudZf3Wt?.Value<string>("direction")?.Trim().ToUpperInvariant();
					List<HtLevel> list = null;
					if (CS_0024_003C_003E8__locals23.ox9P1sjW1wJ.ASoPudZf3Wt?["levels"] != null)
					{
						list = ecZCHwnFPiR(htFemEngine, CS_0024_003C_003E8__locals23.ox9P1sjW1wJ.ASoPudZf3Wt["levels"], out var string_, bool_0: true);
						if (list == null)
						{
							Fail(mcpToolResult_0, string_);
							return;
						}
					}
					List<string> list2 = new List<string>();
					bool[] object_ = array;
					if (!(text == "beam"))
					{
						List<HtColumn> list3 = Pick(htFemEngine.Columns, CS_0024_003C_003E8__locals23.ox9P1sjW1wJ.ASoPudZf3Wt, (HtColumn c) => c.Id, (HtColumn c) => c.Name, (HtColumn c) => c.Story, (HtColumn c) =>
						{
							HtSectionCatalogItem? sectionItem = c.SectionItem;
							object obj3;
							if (sectionItem == null)
							{
								obj3 = null;
							}
							else
							{
								obj3 = sectionItem.SectionName;
								if (obj3 != null)
								{
									goto IL_001c;
								}
							}
							obj3 = c.SectionName;
							goto IL_001c;
							IL_001c:
							return (string)obj3;
						}, htFemEngine, out var hasFilter, out var error);
						if (list3 == null)
						{
							Fail(mcpToolResult_0, error);
							return;
						}
						if (list != null)
						{
							HashSet<int> YVgP1CBxYUp = new HashSet<int>(list.Select((HtLevel l) => l.StoryIndex));
							list3 = list3.Where((HtColumn c) => YVgP1CBxYUp.Contains(c.Story)).ToList();
							hasFilter = true;
						}
						if (!hasFilter)
						{
							Fail(mcpToolResult_0, "Chua chi dinh cot can giai phong: dung ids / names / level / levels / current_section, hoac all = true.");
							return;
						}
						foreach (HtColumn item in list3)
						{
							string text2 = G1QCHtnBYtu(CS_0024_003C_003E8__locals23.FECPup4qogU(item.Releases));
							if (text2 != null)
							{
								Fail(mcpToolResult_0, "Cot '" + item.Name + "': " + text2);
								return;
							}
						}
						if (list3.Count > 0)
						{
							pR8CHNif5o1("MCP: giai phong lien ket cot");
						}
						foreach (HtColumn item2 in list3)
						{
							item2.Releases = CS_0024_003C_003E8__locals23.FECPup4qogU(item2.Releases);
							object_ = item2.Releases;
							list2.Add(item2.Name);
						}
					}
					else
					{
						List<HtBeam> list4 = Pick(htFemEngine.Beams.Where((HtBeam b) => !b.IsNullSection), CS_0024_003C_003E8__locals23.ox9P1sjW1wJ.ASoPudZf3Wt, (HtBeam b) => b.Id, (HtBeam b) => b.Name, (HtBeam b) => b.Story, (HtBeam b) =>
						{
							HtSectionCatalogItem? sectionItem = b.SectionItem;
							object obj3;
							if (sectionItem == null)
							{
								obj3 = null;
							}
							else
							{
								obj3 = sectionItem.SectionName;
								if (obj3 != null)
								{
									goto IL_001c;
								}
							}
							obj3 = b.SectionName;
							goto IL_001c;
							IL_001c:
							return (string)obj3;
						}, htFemEngine, out var hasFilter2, out var error2);
						if (list4 == null)
						{
							Fail(mcpToolResult_0, error2);
							return;
						}
						if (list != null)
						{
							HashSet<int> HssP1UeFC40 = new HashSet<int>(list.Select((HtLevel l) => l.StoryIndex));
							list4 = list4.Where((HtBeam b) => HssP1UeFC40.Contains(b.Story)).ToList();
							hasFilter2 = true;
						}
						if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals23.NrtP1n9dElt))
						{
							list4 = list4.Where((HtBeam b) => string.Equals(b.Dir, CS_0024_003C_003E8__locals23.NrtP1n9dElt, StringComparison.OrdinalIgnoreCase)).ToList();
							hasFilter2 = true;
						}
						if (!hasFilter2)
						{
							Fail(mcpToolResult_0, "Chua chi dinh dam can giai phong: dung ids / names / level / levels / current_section / direction, hoac all = true.");
							return;
						}
						foreach (HtBeam item3 in list4)
						{
							string text3 = G1QCHtnBYtu(CS_0024_003C_003E8__locals23.FECPup4qogU(item3.Releases));
							if (text3 != null)
							{
								Fail(mcpToolResult_0, "Dam '" + item3.Name + "': " + text3);
								return;
							}
						}
						if (list4.Count > 0)
						{
							pR8CHNif5o1("MCP: giai phong lien ket dam");
						}
						foreach (HtBeam item4 in list4)
						{
							item4.Releases = CS_0024_003C_003E8__locals23.FECPup4qogU(item4.Releases);
							object_ = item4.Releases;
							list2.Add(item4.Name);
						}
					}
					if (list2.Count > 0)
					{
						htFemEngine.WyaN5hvxMNv();
						bmjCHcJBnXh(htFemEngine);
					}
					mcpToolResult_0.Success = true;
					mcpToolResult_0.Data = new JObject
					{
						["target_type"] = text,
						["updated_count"] = list2.Count,
						["updated_names"] = tYwCHZLy0Jh(list2, 60),
						["active_releases"] = nWDCH0u4ytN(object_),
						["message"] = ((list2.Count <= 0) ? "Khong co thanh nao khop bo loc - khong thay doi gi." : $"Da cap nhat giai phong lien ket cho {list2.Count} {text}.")
					};
				}
				else
				{
					Fail(mcpToolResult_0, "Phai cung cap 'preset' (PinnedBoth | PinnedStart | PinnedEnd | Truss | Rigid) hoac it nhat mot co giai phong (m3_start, m3_end...).");
				}
			}
			else
			{
				Fail(mcpToolResult_0, "'target_type' phai la 'beam' hoac 'column'.");
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	private static List<T> Pick<T>(IEnumerable<T> source, object p, Func<T, int> id, Func<T, string> name, Func<T, int> story, Func<T, string> section, HtFemEngine engine, out bool hasFilter, out string error)
	{
		error = string.Empty;
		JArray obj = ((JObject)p)?["ids"] as JArray;
		List<int> GnBP199xeHi = ((obj == null) ? null : obj.Select((JToken v) => v.Value<int>()).ToList());
		JArray obj2 = ((JObject)p)?["names"] as JArray;
		List<string> DYqP1mq1C3Q = ((obj2 == null) ? null : (from v in obj2
			select v.ToString().Trim() into s
			where s.Length > 0
			select s).ToList());
		string vweP13YU4KV = ((JToken)p)?.Value<string>((object)"current_section")?.Trim();
		HtLevel E5iP1cLk122 = null;
		if (((JObject)p)?["level"] != null)
		{
			E5iP1cLk122 = hX5CHhuQPJj(engine, ((JObject)p)["level"], out error);
			if (E5iP1cLk122 == null)
			{
				hasFilter = true;
				return null;
			}
		}
		bool flag = ((JToken)p)?.Value<bool?>((object)"all").GetValueOrDefault() ?? false;
		hasFilter = flag || (GnBP199xeHi != null && GnBP199xeHi.Count > 0) || (DYqP1mq1C3Q != null && DYqP1mq1C3Q.Count > 0) || E5iP1cLk122 != null || !string.IsNullOrEmpty(vweP13YU4KV);
		IEnumerable<T> source2 = source;
		if (GnBP199xeHi != null && GnBP199xeHi.Count > 0)
		{
			source2 = source2.Where((T x) => GnBP199xeHi.Contains(id(x)));
		}
		if (DYqP1mq1C3Q != null && DYqP1mq1C3Q.Count > 0)
		{
			source2 = source2.Where((T x) => DYqP1mq1C3Q.Contains(name(x), StringComparer.OrdinalIgnoreCase));
		}
		if (E5iP1cLk122 != null)
		{
			source2 = source2.Where((T x) => story(x) == E5iP1cLk122.StoryIndex);
		}
		if (!string.IsNullOrEmpty(vweP13YU4KV))
		{
			source2 = source2.Where((T x) => string.Equals(section(x), vweP13YU4KV, StringComparison.OrdinalIgnoreCase));
		}
		return source2.ToList();
	}

	[McpToolAttribute("fem_assign_section", "Gan tiet dien cho cot / dam / san / vach cung cua mo hinh FEM 3D, chon CHINH XAC theo Id, ten, tang, pier_label hoac tiet dien hien tai. Lay Id / ten bang fem_get_model (detail='full').", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"element_type\": { \"type\": \"string\", \"enum\": [\"beam\", \"column\", \"slab\", \"wall\"], \"description\": \"Loai cau kien: beam, column, slab hoac wall\" },\n                    \"section\": { \"type\": \"string\", \"description\": \"Tiet dien moi: ten trong danh muc, 'bxh' mm (dam/cot), 'S150'/'150' (san), hoac 'W250'/'250' (vach)\" },\n                    \"material\": { \"type\": \"string\", \"description\": \"Vat lieu khi tao nhanh tiet dien theo kich thuoc; mac dinh B25\" },\n                    \"ids\": { \"type\": \"array\", \"items\": { \"type\": \"integer\" }, \"description\": \"Danh sach Id chinh xac\" },\n                    \"names\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach ten chinh xac, vi du ['B3', 'B4']\" },\n                    \"pier_label\": { \"type\": \"string\", \"description\": \"Loc vach cung theo nhan Pier chinh xac (khi element_type = wall)\" },\n                    \"level\": { \"type\": \"string\", \"description\": \"Chi cau kien cua tang nay\" },\n                    \"current_section\": { \"type\": \"string\", \"description\": \"Chi cau kien dang mang tiet dien nay\" },\n                    \"direction\": { \"type\": \"string\", \"enum\": [\"X\", \"Y\"], \"description\": \"Chi dam theo phuong nay\" },\n                    \"all\": { \"type\": \"boolean\", \"description\": \"true: moi cau kien cua element_type (phai ghi ro khi khong co bo loc nao)\" }\n                },\n                \"required\": [\"element_type\", \"section\"]\n            }", RequiresTransaction = false)]
	public void z3HCH4X1CFQ(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			FemMaterialLibrary.SSBNItimGwo(htFemEngine);
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("element_type");
				if (obj != null)
				{
					goto IL_0021;
				}
			}
			obj = string.Empty;
			goto IL_0021;
			IL_0021:
			string text = ((string)obj).Trim().ToLowerInvariant();
			string text2 = jobject_0?.Value<string>("section");
			string string_ = jobject_0?.Value<string>("material");
			string qDuP1RBv66G = jobject_0?.Value<string>("direction")?.Trim().ToUpperInvariant();
			string UXwP1JdktxV = jobject_0?.Value<string>("pier_label")?.Trim();
			int num = 0;
			HtSectionCatalogItem htSectionCatalogItem;
			string string_2;
			bool hasFilter;
			switch (text)
			{
			case "beam":
				htSectionCatalogItem = wawCHvYVnwP(htFemEngine, text2, "Beam", string_, out string_2);
				if (htSectionCatalogItem != null)
				{
					List<HtBeam> list2 = Pick(htFemEngine.Beams.Where((HtBeam b) => !b.IsNullSection), jobject_0, (HtBeam b) => b.Id, (HtBeam b) => b.Name, (HtBeam b) => b.Story, (HtBeam b) =>
					{
						HtSectionCatalogItem? sectionItem = b.SectionItem;
						object obj2;
						if (sectionItem != null)
						{
							obj2 = sectionItem.SectionName;
							if (obj2 != null)
							{
								goto IL_001e;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = b.SectionName;
						goto IL_001e;
						IL_001e:
						return (string)obj2;
					}, htFemEngine, out hasFilter, out string_2);
					if (list2 == null)
					{
						Fail(mcpToolResult_0, string_2);
						break;
					}
					if (!string.IsNullOrEmpty(qDuP1RBv66G))
					{
						list2 = list2.Where((HtBeam b) => b.Dir == qDuP1RBv66G).ToList();
						hasFilter = true;
					}
					if (hasFilter)
					{
						if (list2.Count > 0)
						{
							pR8CHNif5o1("MCP: gan tiet dien dam");
						}
						foreach (HtBeam item in list2)
						{
							FemMaterialLibrary.Assign(htFemEngine, item, htSectionCatalogItem);
							num++;
						}
						goto IL_0191;
					}
					Fail(mcpToolResult_0, "Chua chi dinh cau kien: dung ids / names / level / current_section / direction, hoac all = true.");
					break;
				}
				Fail(mcpToolResult_0, string_2);
				break;
			default:
				Fail(mcpToolResult_0, "'element_type' phai la beam, column, slab hoac wall.");
				break;
			case "slab":
				if (v8VCHbaA0Ro(htFemEngine, ref string_, out string_2))
				{
					htSectionCatalogItem = FemMaterialLibrary.Find(htFemEngine, text2);
					if (htSectionCatalogItem == null || !FemMaterialLibrary.IsSlab(htSectionCatalogItem))
					{
						string text3 = (text2 ?? string.Empty).Trim();
						if (text3.StartsWith("S", StringComparison.OrdinalIgnoreCase))
						{
							text3 = text3.Substring(1).Trim();
						}
						if (text3.EndsWith("mm", StringComparison.OrdinalIgnoreCase))
						{
							text3 = text3.Substring(0, text3.Length - 2).Trim();
						}
						if (!double.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result >= 30.0) || !(result <= 2000.0))
						{
							Fail(mcpToolResult_0, "Khong co tiet dien san '" + text2 + "'." + DiyCHDJimAN(htFemEngine, "slab") + " Tao moi bang fem_define_section (role = slab) hoac nhap chieu day mm (vi du '150').");
							break;
						}
						htSectionCatalogItem = FemMaterialLibrary.aLmNISU3BSZ(htFemEngine, result, string_ ?? "B25");
					}
					List<HtSlab> list3 = Pick(htFemEngine.Slabs.Where((HtSlab s) => !JraCHJjIxvF(s) && s.Thickness > 0.01), jobject_0, (HtSlab s) => s.Id, (HtSlab s) => s.Name, (HtSlab s) => s.Story, (HtSlab s) =>
					{
						HtSectionCatalogItem? sectionItem = s.SectionItem;
						object obj2;
						if (sectionItem == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = sectionItem.SectionName;
							if (obj2 != null)
							{
								goto IL_001c;
							}
						}
						obj2 = s.SectionName;
						goto IL_001c;
						IL_001c:
						return (string)obj2;
					}, htFemEngine, out hasFilter, out string_2);
					if (list3 != null)
					{
						if (hasFilter)
						{
							if (list3.Count > 0)
							{
								pR8CHNif5o1("MCP: gan tiet dien san");
							}
							foreach (HtSlab item2 in list3)
							{
								FemMaterialLibrary.Assign(htFemEngine, item2, htSectionCatalogItem);
								num++;
							}
							goto IL_0191;
						}
						Fail(mcpToolResult_0, "Chua chi dinh cau kien: dung ids / names / level / current_section, hoac all = true.");
						break;
					}
					Fail(mcpToolResult_0, string_2);
					break;
				}
				Fail(mcpToolResult_0, string_2);
				break;
			case "column":
			{
				htSectionCatalogItem = wawCHvYVnwP(htFemEngine, text2, "Column", string_, out string_2);
				if (htSectionCatalogItem == null)
				{
					Fail(mcpToolResult_0, string_2);
					break;
				}
				List<HtColumn> list4 = Pick(htFemEngine.Columns, jobject_0, (HtColumn c) => c.Id, (HtColumn c) => c.Name, (HtColumn c) => c.Story, (HtColumn c) =>
				{
					HtSectionCatalogItem? sectionItem = c.SectionItem;
					object obj2;
					if (sectionItem == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = sectionItem.SectionName;
						if (obj2 != null)
						{
							goto IL_001c;
						}
					}
					obj2 = c.SectionName;
					goto IL_001c;
					IL_001c:
					return (string)obj2;
				}, htFemEngine, out hasFilter, out string_2);
				if (list4 != null)
				{
					if (hasFilter)
					{
						if (list4.Count > 0)
						{
							pR8CHNif5o1("MCP: gan tiet dien cot");
						}
						foreach (HtColumn item3 in list4)
						{
							FemMaterialLibrary.Assign(htFemEngine, item3, htSectionCatalogItem);
							num++;
						}
						goto IL_0191;
					}
					Fail(mcpToolResult_0, "Chua chi dinh cau kien: dung ids / names / level / current_section, hoac all = true.");
					break;
				}
				Fail(mcpToolResult_0, string_2);
				break;
			}
			case "wall":
				{
					if (!v8VCHbaA0Ro(htFemEngine, ref string_, out string_2))
					{
						Fail(mcpToolResult_0, string_2);
						break;
					}
					htSectionCatalogItem = FemMaterialLibrary.Ed0NIOtk6c0(htFemEngine, "Wall", text2, string_ ?? "B25", out string_2);
					if (htSectionCatalogItem == null)
					{
						Fail(mcpToolResult_0, string_2 + DiyCHDJimAN(htFemEngine, "wall"));
						break;
					}
					List<HtWall> list = Pick(htFemEngine.Walls, jobject_0, (HtWall w) => w.Id, (HtWall w) => w.Name, (HtWall w) => w.Story, (HtWall w) =>
					{
						HtSectionCatalogItem? sectionItem = w.SectionItem;
						object obj2;
						if (sectionItem == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = sectionItem.SectionName;
							if (obj2 != null)
							{
								goto IL_001c;
							}
						}
						obj2 = w.SectionName;
						goto IL_001c;
						IL_001c:
						return (string)obj2;
					}, htFemEngine, out hasFilter, out string_2);
					if (list == null)
					{
						Fail(mcpToolResult_0, string_2);
						break;
					}
					if (!string.IsNullOrWhiteSpace(UXwP1JdktxV))
					{
						list = list.Where((HtWall w) => string.Equals(w.PierLabel, UXwP1JdktxV, StringComparison.OrdinalIgnoreCase)).ToList();
						hasFilter = true;
					}
					if (hasFilter)
					{
						if (list.Count > 0)
						{
							pR8CHNif5o1("MCP: gan tiet dien vach");
						}
						foreach (HtWall item4 in list)
						{
							FemMaterialLibrary.Assign(htFemEngine, item4, htSectionCatalogItem);
							num++;
						}
						goto IL_0191;
					}
					Fail(mcpToolResult_0, "Chua chi dinh vach: dung ids / names / pier_label / level / current_section, hoac all = true.");
					break;
				}
				IL_0191:
				if (num > 0)
				{
					htFemEngine.WyaN5hvxMNv();
					bmjCHcJBnXh(htFemEngine);
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = ((num <= 0) ? "Khong co cau kien nao khop bo loc - khong thay doi gi." : $"Da gan {htSectionCatalogItem.DisplayWithMaterial} cho {num} {text}."),
					["updated_count"] = num,
					["section"] = htSectionCatalogItem.SectionName,
					["material"] = htSectionCatalogItem.MaterialName
				};
				break;
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_delete_elements", "Xoa cot / dam / san / vach cung / tam None / lo mo khoi mo hinh FEM 3D, chon CHINH XAC theo Id, ten, pier_label, tang hoac tiet dien hien tai. Nut khong con cau kien nao dung se duoc don sach.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"element_type\": { \"type\": \"string\", \"enum\": [\"beam\", \"column\", \"slab\", \"wall\", \"none_area\", \"opening\"], \"description\": \"Loai doi tuong can xoa: beam, column, slab, wall, none_area hoac opening\" },\n                    \"ids\": { \"type\": \"array\", \"items\": { \"type\": \"integer\" }, \"description\": \"Danh sach Id chinh xac\" },\n                    \"names\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Danh sach ten chinh xac\" },\n                    \"pier_label\": { \"type\": \"string\", \"description\": \"Xoa tat ca vach mang nhan Pier nay (khi element_type = wall)\" },\n                    \"level\": { \"type\": \"string\", \"description\": \"Chi xoa doi tuong tren tang nay\" },\n                    \"current_section\": { \"type\": \"string\", \"description\": \"Chi xoa doi tuong dang mang tiet dien nay\" },\n                    \"all\": { \"type\": \"boolean\", \"description\": \"true: xoa moi doi tuong cua element_type\" }\n                },\n                \"required\": [\"element_type\"]\n            }", RequiresTransaction = false)]
	public void ImZCHo1a1KL(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			object obj;
			if (jobject_0 != null)
			{
				obj = jobject_0.Value<string>("element_type");
				if (obj != null)
				{
					goto IL_0028;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_0028;
			IL_0028:
			string text = ((string)obj).Trim().ToLowerInvariant();
			string Xv8P1bWKfEO = jobject_0?.Value<string>("pier_label")?.Trim();
			List<string> list = new List<string>();
			string error;
			bool hasFilter;
			int value;
			switch (text)
			{
			case "beam":
			{
				List<HtBeam> list6 = Pick(htFemEngine.Beams, jobject_0, (HtBeam b) => b.Id, (HtBeam b) => b.Name, (HtBeam b) => b.Story, (HtBeam b) =>
				{
					HtSectionCatalogItem? sectionItem = b.SectionItem;
					object obj4;
					if (sectionItem == null)
					{
						obj4 = null;
					}
					else
					{
						obj4 = sectionItem.SectionName;
						if (obj4 != null)
						{
							goto IL_001c;
						}
					}
					obj4 = b.SectionName;
					goto IL_001c;
					IL_001c:
					return (string)obj4;
				}, htFemEngine, out hasFilter, out error);
				if (list6 == null)
				{
					Fail(mcpToolResult_0, error);
					break;
				}
				if (hasFilter)
				{
					if (list6.Count > 0)
					{
						pR8CHNif5o1("MCP: xoa dam");
					}
					foreach (HtBeam item in list6)
					{
						htFemEngine.Beams.Remove(item);
						list.Add(item.Name);
					}
					goto IL_012b;
				}
				Fail(mcpToolResult_0, "Chua chi dinh doi tuong can xoa: dung ids / names / pier_label / level / current_section, hoac all = true.");
				break;
			}
			case "wall":
			{
				List<HtWall> list5 = Pick(htFemEngine.Walls, jobject_0, (HtWall w) => w.Id, (HtWall w) => w.Name, (HtWall w) => w.Story, (HtWall w) =>
				{
					HtSectionCatalogItem? sectionItem = w.SectionItem;
					object obj4;
					if (sectionItem != null)
					{
						obj4 = sectionItem.SectionName;
						if (obj4 != null)
						{
							goto IL_001c;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = w.SectionName;
					goto IL_001c;
					IL_001c:
					return (string)obj4;
				}, htFemEngine, out hasFilter, out error);
				if (list5 != null)
				{
					if (!string.IsNullOrWhiteSpace(Xv8P1bWKfEO))
					{
						list5 = list5.Where((HtWall w) => string.Equals(w.PierLabel, Xv8P1bWKfEO, StringComparison.OrdinalIgnoreCase)).ToList();
						hasFilter = true;
					}
					if (hasFilter)
					{
						if (list5.Count > 0)
						{
							pR8CHNif5o1("MCP: xoa vach cung");
						}
						foreach (HtWall item2 in list5)
						{
							htFemEngine.Walls.Remove(item2);
							list.Add(item2.Name);
						}
						goto IL_012b;
					}
					Fail(mcpToolResult_0, "Chua chi dinh doi tuong can xoa: dung ids / names / pier_label / level / current_section, hoac all = true.");
					break;
				}
				Fail(mcpToolResult_0, error);
				break;
			}
			case "none_area":
			{
				JArray obj2 = jobject_0?["ids"] as JArray;
				List<int> GTYP1hmilMG = ((obj2 == null) ? null : obj2.Select((JToken v) => v.Value<int>()).ToList());
				List<string> DTcP1wplViW = Ok1CH3RvgEb(jobject_0?["names"]);
				HtLevel aWBP1QmgoQt = null;
				if (jobject_0?["level"] != null)
				{
					aWBP1QmgoQt = hX5CHhuQPJj(htFemEngine, jobject_0["level"], out error);
					if (aWBP1QmgoQt == null)
					{
						Fail(mcpToolResult_0, error);
						break;
					}
				}
				if (hasFilter = (jobject_0 != null && jobject_0.Value<bool?>("all") == true) || (GTYP1hmilMG != null && GTYP1hmilMG.Count > 0) || DTcP1wplViW.Count > 0 || aWBP1QmgoQt != null)
				{
					IEnumerable<FemLoadArea> source = htFemEngine.NoneAreas;
					if (GTYP1hmilMG != null && GTYP1hmilMG.Count > 0)
					{
						source = source.Where((FemLoadArea na) => GTYP1hmilMG.Contains(na.Id));
					}
					if (DTcP1wplViW.Count > 0)
					{
						source = source.Where((FemLoadArea na) => DTcP1wplViW.Contains(na.Name, StringComparer.OrdinalIgnoreCase));
					}
					if (aWBP1QmgoQt != null)
					{
						source = source.Where((FemLoadArea na) => na.Boundary != null && na.Boundary.Count > 0 && Math.Abs(na.Boundary.Average((HtVec p) => p.Z) - aWBP1QmgoQt.Elevation) <= 0.25);
					}
					List<FemLoadArea> list4 = source.ToList();
					if (list4.Count > 0)
					{
						pR8CHNif5o1("MCP: xoa tam None");
					}
					foreach (FemLoadArea item3 in list4)
					{
						htFemEngine.NoneAreas.Remove(item3);
						list.Add(item3.Name);
					}
					goto IL_012b;
				}
				Fail(mcpToolResult_0, "Chua chi dinh doi tuong can xoa: dung ids / names / pier_label / level / current_section, hoac all = true.");
				break;
			}
			case "opening":
			{
				JArray obj3 = jobject_0?["ids"] as JArray;
				List<int> fDwP1XyXe9e = ((obj3 != null) ? obj3.Select((JToken v) => v.Value<int>()).ToList() : null);
				List<string> EjNP10cram4 = Ok1CH3RvgEb(jobject_0?["names"]);
				HtLevel YvlP12TBnK2 = null;
				if (jobject_0?["level"] != null)
				{
					YvlP12TBnK2 = hX5CHhuQPJj(htFemEngine, jobject_0["level"], out error);
					if (YvlP12TBnK2 == null)
					{
						Fail(mcpToolResult_0, error);
						break;
					}
				}
				bool num4 = jobject_0?.Value<bool?>("all").GetValueOrDefault() ?? false;
				bool flag = num4;
				if (hasFilter = num4 || (fDwP1XyXe9e != null && fDwP1XyXe9e.Count > 0) || EjNP10cram4.Count > 0 || YvlP12TBnK2 != null)
				{
					pR8CHNif5o1("MCP: xoa lo mo");
					foreach (HtSlab item4 in htFemEngine.Slabs.Where(JraCHJjIxvF).Where((HtSlab s) =>
					{
						if ((fDwP1XyXe9e != null && fDwP1XyXe9e.Count != 0 && !fDwP1XyXe9e.Contains(s.Id)) || (EjNP10cram4.Count != 0 && !EjNP10cram4.Contains(s.Name, StringComparer.OrdinalIgnoreCase)))
						{
							return false;
						}
						return YvlP12TBnK2 == null || s.Story == YvlP12TBnK2.StoryIndex;
					}).ToList())
					{
						htFemEngine.Slabs.Remove(item4);
						list.Add((!string.IsNullOrEmpty(item4.Name)) ? item4.Name : $"OP{item4.Id}");
					}
					foreach (HtSlab item5 in htFemEngine.Slabs.Where((HtSlab s) => !JraCHJjIxvF(s) && s.Holes != null && s.Holes.Count > 0))
					{
						if ((flag || (fDwP1XyXe9e != null && fDwP1XyXe9e.Count > 0 && fDwP1XyXe9e.Contains(item5.Id)) || (EjNP10cram4.Count > 0 && EjNP10cram4.Contains(item5.Name, StringComparer.OrdinalIgnoreCase)) || (YvlP12TBnK2 != null && fDwP1XyXe9e == null && EjNP10cram4.Count == 0 && item5.Story == YvlP12TBnK2.StoryIndex)) && (YvlP12TBnK2 == null || item5.Story == YvlP12TBnK2.StoryIndex))
						{
							int count = item5.Holes.Count;
							item5.Holes.Clear();
							item5.HasOpening = false;
							for (int num5 = 0; num5 < count; num5++)
							{
								list.Add($"{item5.Name}#hole{num5 + 1}");
							}
						}
					}
					foreach (HtWall wall in htFemEngine.Walls)
					{
						if (YvlP12TBnK2 != null && wall.Story != YvlP12TBnK2.StoryIndex)
						{
							continue;
						}
						if (!flag && (fDwP1XyXe9e == null || fDwP1XyXe9e.Count <= 0 || !fDwP1XyXe9e.Contains(wall.Id)) && (EjNP10cram4.Count <= 0 || !EjNP10cram4.Contains(wall.Name, StringComparer.OrdinalIgnoreCase)) && (YvlP12TBnK2 == null || (fDwP1XyXe9e != null && fDwP1XyXe9e.Count != 0) || EjNP10cram4.Count != 0))
						{
							if (EjNP10cram4.Count <= 0 || wall.Openings == null || wall.Openings.Count <= 0)
							{
								continue;
							}
							foreach (FemWallOpening item6 in wall.Openings.Where((FemWallOpening wo) => wo != null && EjNP10cram4.Contains(wo.Name, StringComparer.OrdinalIgnoreCase)).ToList())
							{
								wall.Openings.Remove(item6);
								list.Add(item6.Name);
							}
							continue;
						}
						int num6 = ((wall.Holes != null) ? wall.Holes.Count : 0);
						int num7 = ((wall.Openings != null) ? wall.Openings.Count : 0);
						wall.Holes?.Clear();
						wall.Openings?.Clear();
						for (int num8 = 0; num8 < num6 + num7; num8++)
						{
							list.Add($"{wall.Name}#opening{num8 + 1}");
						}
					}
					goto IL_012b;
				}
				Fail(mcpToolResult_0, "Chua chi dinh doi tuong can xoa: dung ids / names / pier_label / level / current_section, hoac all = true.");
				break;
			}
			default:
				Fail(mcpToolResult_0, "'element_type' phai la beam, column, slab, wall, none_area hoac opening.");
				break;
			case "column":
			{
				List<HtColumn> list3 = Pick(htFemEngine.Columns, jobject_0, (HtColumn c) => c.Id, (HtColumn c) => c.Name, (HtColumn c) => c.Story, (HtColumn c) =>
				{
					HtSectionCatalogItem? sectionItem = c.SectionItem;
					object obj4;
					if (sectionItem == null)
					{
						obj4 = null;
					}
					else
					{
						obj4 = sectionItem.SectionName;
						if (obj4 != null)
						{
							goto IL_001c;
						}
					}
					obj4 = c.SectionName;
					goto IL_001c;
					IL_001c:
					return (string)obj4;
				}, htFemEngine, out hasFilter, out error);
				if (list3 != null)
				{
					if (hasFilter)
					{
						if (list3.Count > 0)
						{
							pR8CHNif5o1("MCP: xoa cot");
						}
						foreach (HtColumn item7 in list3)
						{
							htFemEngine.Columns.Remove(item7);
							list.Add(item7.Name);
						}
						goto IL_012b;
					}
					Fail(mcpToolResult_0, "Chua chi dinh doi tuong can xoa: dung ids / names / pier_label / level / current_section, hoac all = true.");
					break;
				}
				Fail(mcpToolResult_0, error);
				break;
			}
			case "slab":
				{
					List<HtSlab> list2 = Pick(htFemEngine.Slabs.Where((HtSlab s) => !JraCHJjIxvF(s)), jobject_0, (HtSlab s) => s.Id, (HtSlab s) => s.Name, (HtSlab s) => s.Story, (HtSlab s) =>
					{
						HtSectionCatalogItem? sectionItem = s.SectionItem;
						object obj4;
						if (sectionItem == null)
						{
							obj4 = null;
						}
						else
						{
							obj4 = sectionItem.SectionName;
							if (obj4 != null)
							{
								goto IL_001c;
							}
						}
						obj4 = s.SectionName;
						goto IL_001c;
						IL_001c:
						return (string)obj4;
					}, htFemEngine, out hasFilter, out error);
					if (list2 == null)
					{
						Fail(mcpToolResult_0, error);
						break;
					}
					if (!hasFilter)
					{
						Fail(mcpToolResult_0, "Chua chi dinh doi tuong can xoa: dung ids / names / pier_label / level / current_section, hoac all = true.");
						break;
					}
					if (list2.Count > 0)
					{
						pR8CHNif5o1("MCP: xoa san");
					}
					foreach (HtSlab item8 in list2)
					{
						htFemEngine.Slabs.Remove(item8);
						list.Add(item8.Name);
					}
					goto IL_012b;
				}
				IL_012b:
				value = 0;
				if (list.Count > 0)
				{
					HashSet<HtNode> CZxP1yY2ilO = new HashSet<HtNode>();
					foreach (HtBeam beam in htFemEngine.Beams)
					{
						if (beam.N1 != null)
						{
							CZxP1yY2ilO.Add(beam.N1);
						}
						if (beam.N2 != null)
						{
							CZxP1yY2ilO.Add(beam.N2);
						}
					}
					foreach (HtColumn column in htFemEngine.Columns)
					{
						if (column.NBot != null)
						{
							CZxP1yY2ilO.Add(column.NBot);
						}
						if (column.NTop != null)
						{
							CZxP1yY2ilO.Add(column.NTop);
						}
					}
					foreach (HtWall wall2 in htFemEngine.Walls)
					{
						double num = Math.Min(wall2.ZBot, wall2.ZTop);
						double num2 = Math.Max(wall2.ZBot, wall2.ZTop);
						double[][] array = new double[4][]
						{
							new double[3] { wall2.X1, wall2.Y1, num },
							new double[3] { wall2.X2, wall2.Y2, num },
							new double[3] { wall2.X2, wall2.Y2, num2 },
							new double[3] { wall2.X1, wall2.Y1, num2 }
						};
						foreach (double[] array2 in array)
						{
							HtNode htNode = FemModelEditHelper.ewiNycSwZQ6(htFemEngine, array2[0], array2[1], array2[2]);
							if (htNode != null)
							{
								CZxP1yY2ilO.Add(htNode);
							}
						}
					}
					value = htFemEngine.Nodes.RemoveAll((HtNode n) => !CZxP1yY2ilO.Contains(n));
					htFemEngine.WyaN5hvxMNv();
					bmjCHcJBnXh(htFemEngine);
				}
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["message"] = ((list.Count <= 0) ? "Khong co doi tuong nao khop bo loc - khong xoa gi." : $"Da xoa {list.Count} {text}; don {value} nut khong con dung."),
					["deleted_count"] = list.Count,
					["deleted_names"] = tYwCHZLy0Jh(list, 60)
				};
				break;
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_build_model", "DUNG MOT LAN mot khung deu trong FEM 3D: luoi truc (ho tro ten tuy chon) + cac tang + cot tai moi giao truc + dam doc moi truc + san moi o + tam cung tang (Rigid Diaphragm) + 4 Load Cases chuan (DEAD SW=1, SDL, WALL, LIVE) + ngam chan cot. Sau do tinh chinh bang fem_add_walls / fem_add_openings / fem_assign_section / fem_delete_elements.", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"grid_x\": { \"type\": \"array\", \"items\": { \"type\": \"number\" }, \"description\": \"Toa do X cac truc 1, 2, 3... (m), vi du [0, 5, 10]\" },\n                    \"grid_y\": { \"type\": \"array\", \"items\": { \"type\": \"number\" }, \"description\": \"Toa do Y cac truc A, B, C... (m), vi du [0, 4, 8]\" },\n                    \"level_elevations\": { \"type\": \"array\", \"items\": { \"type\": \"number\" }, \"description\": \"Cao do cac tang (m), phan tu dau la chan cot. Vi du [0, 3.6, 7.2, 10.8]\" },\n                    \"grid_x_names\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Ten tuy chon cho cac truc X (mac dinh '1', '2', '3'...)\" },\n                    \"grid_y_names\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Ten tuy chon cho cac truc Y (mac dinh 'A', 'B', 'C'...)\" },\n                    \"level_names\": { \"type\": \"array\", \"items\": { \"type\": \"string\" }, \"description\": \"Ten tuy chon cho cac tang tu thap den cao (mac dinh 'Mong', 'Tang 1', 'Tang 2'...)\" },\n                    \"column_section\": { \"type\": \"string\", \"description\": \"Ten trong danh muc hoac 'bxh' mm, vi du '300x300'\" },\n                    \"beam_section\": { \"type\": \"string\", \"description\": \"Tiet dien dam (ca 2 phuong), vi du '220x400'\" },\n                    \"beam_section_x\": { \"type\": \"string\", \"description\": \"Tiet dien rieng cho dam phuong X (doc truc A, B...)\" },\n                    \"beam_section_y\": { \"type\": \"string\", \"description\": \"Tiet dien rieng cho dam phuong Y (doc truc 1, 2...)\" },\n                    \"slab_thickness\": { \"type\": \"number\", \"description\": \"Chieu day san (mm); bo trong = khong tao san\" },\n                    \"material\": { \"type\": \"string\", \"description\": \"Mac be tong cho cac tiet dien 'bxh' va san; mac dinh B25\" },\n                    \"diaphragm_mode\": { \"type\": \"string\", \"enum\": [\"Rigid\", \"SemiRigid\", \"None\"], \"description\": \"Che do tam cung cho cac tang san tren mong (mac dinh 'Rigid')\" },\n                    \"slab_dead_load\": { \"type\": \"number\", \"description\": \"Tinh tai hoan thien san SDL (kN/m2)\" },\n                    \"slab_live_load\": { \"type\": \"number\", \"description\": \"Hoat tai san LIVE (kN/m2)\" },\n                    \"beam_wall_load\": { \"type\": \"number\", \"description\": \"Tai tuong tren moi dam (kN/m)\" },\n                    \"clear_existing\": { \"type\": \"boolean\", \"description\": \"Xoa hinh hoc hien co truoc khi dung (mac dinh true; danh muc tiet dien duoc giu)\" }\n                },\n                \"required\": [\"grid_x\", \"grid_y\", \"level_elevations\", \"column_section\"]\n            }", RequiresTransaction = false)]
	public void OenCHkqBjuR(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtAnalysisSession.O4PN1yfHtLE(uiapplication_0);
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			FemMaterialLibrary.DTRNIPNUej2(htFemEngine);
			string string_ = jobject_0?.Value<string>("material");
			if (!v8VCHbaA0Ro(htFemEngine, ref string_, out var string_2))
			{
				Fail(mcpToolResult_0, string_2);
				return;
			}
			JObject jObject = jobject_0;
			object obj;
			if (jObject != null)
			{
				obj = jObject.Value<string>("diaphragm_mode");
				if (obj != null)
				{
					goto IL_0642;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Rigid";
			goto IL_0642;
			IL_00ca:
			object obj2;
			string text = (string)obj2;
			JObject jObject2 = jobject_0;
			object obj3;
			if (jObject2 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = jObject2.Value<string>("beam_section_y");
				if (obj3 != null)
				{
					goto IL_00dd;
				}
			}
			string text2;
			obj3 = text2;
			goto IL_00dd;
			IL_00dd:
			string text3 = (string)obj3;
			if (string.IsNullOrWhiteSpace(text) && string.IsNullOrWhiteSpace(text3))
			{
				Fail(mcpToolResult_0, "Thieu tiet dien dam: beam_section (hoac beam_section_x / beam_section_y).");
				return;
			}
			FemFrameGenerationSpec femFrameGenerationSpec2;
			if (!string.IsNullOrWhiteSpace(text))
			{
				femFrameGenerationSpec2.BeamSectionX = wawCHvYVnwP(htFemEngine, text, "Beam", string_, out string_2);
				if (femFrameGenerationSpec2.BeamSectionX == null)
				{
					Fail(mcpToolResult_0, "beam_section_x: " + string_2);
					return;
				}
			}
			if (!string.IsNullOrWhiteSpace(text3))
			{
				femFrameGenerationSpec2.BeamSectionY = wawCHvYVnwP(htFemEngine, text3, "Beam", string_, out string_2);
				if (femFrameGenerationSpec2.BeamSectionY == null)
				{
					Fail(mcpToolResult_0, "beam_section_y: " + string_2);
					return;
				}
			}
			double? num = jobject_0?.Value<double?>("slab_thickness");
			if (num.HasValue)
			{
				if (num.Value < 30.0 || !(num.Value <= 2000.0))
				{
					Fail(mcpToolResult_0, $"slab_thickness = {num.Value} khong hop le - nhap theo mm (30..2000).");
					return;
				}
				femFrameGenerationSpec2.SlabSection = FemMaterialLibrary.aLmNISU3BSZ(htFemEngine, num.Value, string_ ?? "B25");
			}
			pR8CHNif5o1("MCP: dung mo hinh khung");
			FemModelEditResult femModelEditResult = FemGridHelper.ANYNS9jQvsa(htFemEngine, femFrameGenerationSpec2);
			HtDiaphragmMode result;
			if (femModelEditResult.Ok || femModelEditResult.CreatedCount != 0)
			{
				IwACH2tRMHC(htFemEngine);
				List<HtLevel> list = FemGridHelper.wZVNSLFFZ1x(htFemEngine).Skip(1).ToList();
				if (result != HtDiaphragmMode.None && list.Count > 0)
				{
					xmXCHfnCnSQ(htFemEngine, list, result, "D1", bool_0: true, 0.0, 0.0);
				}
				htFemEngine.WyaN5hvxMNv();
				htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
				int num2 = HtFemAnalysisRunner.oQtN5eTGKyn(htFemEngine);
				HtAnalysisSession.T20N1I8wc0c();
				JObject jObject3 = HWSCHPDhsyv(femModelEditResult);
				jObject3["supports_fixed"] = num2;
				jObject3["diaphragm_mode"] = result.ToString();
				jObject3["diaphragms_count"] = htFemEngine.Diaphragms.Count;
				jObject3["levels"] = new JArray(from l in FemGridHelper.wZVNSLFFZ1x(htFemEngine)
					select l.Name);
				jObject3["grids"] = new JArray(htFemEngine.Grids.Select((HtGridLine g) => g.Name));
				jObject3["load_cases"] = new JArray(htFemEngine.RevitLoadCases.Select((HtRevitLoadCase c) => c.Name));
				jObject3["message"] = $"Da dung khung: {femModelEditResult.Columns.Count} cot ({femFrameGenerationSpec2.ColumnSection.DisplayWithMaterial}), {femModelEditResult.Beams.Count} dam, {femModelEditResult.Slabs.Count} san, {htFemEngine.Diaphragms.Count} tam cung ({result}), {num2} chan cot ngam. Kiem tra lai bang fem_validate_model.";
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = jObject3;
			}
			else
			{
				Fail(mcpToolResult_0, string.Join(" | ", femModelEditResult.Errors.Take(5)));
			}
			return;
			IL_0642:
			if (!Enum.TryParse<HtDiaphragmMode>(((string)obj).Trim(), ignoreCase: true, out result))
			{
				Fail(mcpToolResult_0, "'diaphragm_mode' phai la 'Rigid', 'SemiRigid' hoac 'None'.");
				return;
			}
			List<string> list2 = Ok1CH3RvgEb(jobject_0?["grid_x_names"]);
			List<string> list3 = Ok1CH3RvgEb(jobject_0?["grid_y_names"]);
			List<string> list4 = Ok1CH3RvgEb(jobject_0?["level_names"]);
			femFrameGenerationSpec2 = new FemFrameGenerationSpec
			{
				GridX = txfCHzKXeG2("grid_x"),
				GridY = txfCHzKXeG2("grid_y"),
				LevelElevations = txfCHzKXeG2("level_elevations"),
				GridXNames = ((list2.Count <= 0) ? null : list2),
				GridYNames = ((list3.Count <= 0) ? null : list3),
				LevelNames = ((list4.Count <= 0) ? null : list4),
				SlabDeadLoad = jobject_0?.Value<double?>("slab_dead_load"),
				SlabLiveLoad = jobject_0?.Value<double?>("slab_live_load"),
				BeamWallLoad = (jobject_0?.Value<double?>("beam_wall_load")).GetValueOrDefault(),
				ClearExisting = (jobject_0?.Value<bool?>("clear_existing") ?? true)
			};
			if (femFrameGenerationSpec2.GridX.Count <= 0 || femFrameGenerationSpec2.GridX.Max() - femFrameGenerationSpec2.GridX.Min() <= 500.0)
			{
				if (femFrameGenerationSpec2.GridY.Count <= 0 || !(femFrameGenerationSpec2.GridY.Max() - femFrameGenerationSpec2.GridY.Min() > 500.0))
				{
					if (femFrameGenerationSpec2.LevelElevations.Count <= 0 || !(femFrameGenerationSpec2.LevelElevations.Max() - femFrameGenerationSpec2.LevelElevations.Min() > 1000.0))
					{
						femFrameGenerationSpec2.ColumnSection = wawCHvYVnwP(htFemEngine, jobject_0?.Value<string>("column_section"), "Column", string_, out string_2);
						if (femFrameGenerationSpec2.ColumnSection != null)
						{
							text2 = jobject_0?.Value<string>("beam_section");
							JObject jObject4 = jobject_0;
							if (jObject4 != null)
							{
								obj2 = jObject4.Value<string>("beam_section_x");
								if (obj2 != null)
								{
									goto IL_00ca;
								}
							}
							else
							{
								obj2 = null;
							}
							obj2 = text2;
							goto IL_00ca;
						}
						Fail(mcpToolResult_0, "column_section: " + string_2);
						return;
					}
					Fail(mcpToolResult_0, "level_elevations co ve dang o mm - don vi cao do la m.");
					return;
				}
				Fail(mcpToolResult_0, "grid_y co ve dang o mm - don vi toa do la m.");
				return;
			}
			Fail(mcpToolResult_0, "grid_x co ve dang o mm - don vi toa do la m.");
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
		List<double> txfCHzKXeG2(string propertyName)
		{
			JArray obj4 = jobject_0?[propertyName] as JArray;
			object obj5;
			if (obj4 != null)
			{
				obj5 = obj4.Select((JToken v) => v.Value<double>()).ToList();
				if (obj5 != null)
				{
					goto IL_0055;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = new List<double>();
			goto IL_0055;
			IL_0055:
			return (List<double>)obj5;
		}
	}

	[McpToolAttribute("fem_validate_model", "Kiem tra toan dien mo hinh FEM 3D truoc khi giai: cau kien thieu tiet dien, qua ngan, trung nhau, dam chong lap cung phuong (collinear overlap), cot/vach treo hoac chan day thieu goi tua, va tang co StoryDiaphragmLoads nhung thieu tam cung Diaphragm. Khong sua mo hinh.", "{ \"type\": \"object\", \"properties\": {} }", RequiresTransaction = false)]
	public void nj1CHA7nliY(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			List<FemValidationMessage> E9VP1WYr2Bf = FemGridHelper.Validate(htFemEngine);
			if (htFemEngine.Columns.Count > 0 || htFemEngine.Walls.Count > 0)
			{
				double num = double.MaxValue;
				foreach (HtColumn column in htFemEngine.Columns)
				{
					if (column.NBot != null && column.NBot.Z < num)
					{
						num = column.NBot.Z;
					}
				}
				foreach (HtWall wall in htFemEngine.Walls)
				{
					double num2 = Math.Min(wall.ZBot, wall.ZTop);
					if (num2 < num)
					{
						num = num2;
					}
				}
				if (num == double.MaxValue)
				{
					num = 0.0;
				}
				foreach (HtColumn column2 in htFemEngine.Columns)
				{
					if (column2.NBot != null && Math.Abs(column2.NBot.Z - num) <= 0.05 && column2.NBot.Restraints != null && column2.NBot.Restraints.Length >= 6 && !column2.NBot.Restraints.Any((bool v) => v) && (column2.NBot.Springs == null || !column2.NBot.Springs.Any((double v) => v > 0.0)))
					{
						HoeCUVZe7Yt("error", "support", column2.Name, "Chan cot tang day '" + column2.Name + "' dang bi gan Free (khong co goi tua hay lo xo).");
					}
				}
				foreach (HtWall sGjP11xaPlC in htFemEngine.Walls)
				{
					double UvMP179IOIk = Math.Min(sGjP11xaPlC.ZBot, sGjP11xaPlC.ZTop);
					if (Math.Abs(UvMP179IOIk - num) > 0.05)
					{
						bool flag = htFemEngine.Walls.Any((HtWall lw) =>
						{
							if (lw == sGjP11xaPlC || !(Math.Abs(Math.Max(lw.ZBot, lw.ZTop) - UvMP179IOIk) <= 0.05))
							{
								return false;
							}
							if ((!(Math.Abs(lw.X1 - sGjP11xaPlC.X1) > 0.1) && !(Math.Abs(lw.Y1 - sGjP11xaPlC.Y1) > 0.1)) || (!(Math.Abs(lw.X2 - sGjP11xaPlC.X2) > 0.1) && Math.Abs(lw.Y2 - sGjP11xaPlC.Y2) <= 0.1) || (!(Math.Abs(lw.X1 - sGjP11xaPlC.X2) > 0.1) && Math.Abs(lw.Y1 - sGjP11xaPlC.Y2) <= 0.1))
							{
								return true;
							}
							return Math.Abs(lw.X2 - sGjP11xaPlC.X1) <= 0.1 && Math.Abs(lw.Y2 - sGjP11xaPlC.Y1) <= 0.1;
						});
						bool flag2 = htFemEngine.Columns.Any((HtColumn c) =>
						{
							if (c.NTop == null || !(Math.Abs(c.NTop.Z - UvMP179IOIk) <= 0.05))
							{
								return false;
							}
							return (!(Math.Abs(c.NTop.X - sGjP11xaPlC.X1) > 0.15) && !(Math.Abs(c.NTop.Y - sGjP11xaPlC.Y1) > 0.15)) || (!(Math.Abs(c.NTop.X - sGjP11xaPlC.X2) > 0.15) && Math.Abs(c.NTop.Y - sGjP11xaPlC.Y2) <= 0.15);
						});
						bool flag3 = htFemEngine.Beams.Any((HtBeam b) => b.N1 != null && b.N2 != null && Math.Abs(0.5 * (b.N1.Z + b.N2.Z) - UvMP179IOIk) <= 0.05);
						if (!flag && !flag2 && !flag3)
						{
							HoeCUVZe7Yt("warning", "wall", sGjP11xaPlC.Name, $"Chan vach '{sGjP11xaPlC.Name}' o cao do {UvMP179IOIk:0.###} m khong co vach, cot hay dam do ben duoi.");
						}
					}
					else
					{
						HtNode htNode = FemModelEditHelper.ewiNycSwZQ6(htFemEngine, sGjP11xaPlC.X1, sGjP11xaPlC.Y1, UvMP179IOIk);
						HtNode htNode2 = FemModelEditHelper.ewiNycSwZQ6(htFemEngine, sGjP11xaPlC.X2, sGjP11xaPlC.Y2, UvMP179IOIk);
						bool flag4 = htNode != null && ((htNode.Restraints != null && htNode.Restraints.Any((bool v) => v)) || (htNode.Springs != null && htNode.Springs.Any((double v) => v > 0.0)));
						bool flag5 = htNode2 != null && ((htNode2.Restraints != null && htNode2.Restraints.Any((bool v) => v)) || (htNode2.Springs != null && htNode2.Springs.Any((double v) => v > 0.0)));
						bool flag6 = htNode != null && htNode.Restraints != null && htNode.Restraints.Length >= 6 && !flag4;
						bool flag7 = htNode2 != null && htNode2.Restraints != null && htNode2.Restraints.Length >= 6 && !flag5;
						if ((!sGjP11xaPlC.AutoRestrainBase && (!flag4 || !flag5)) | flag6 | flag7)
						{
							HoeCUVZe7Yt("error", "wall", sGjP11xaPlC.Name, "Chan vach tang day '" + sGjP11xaPlC.Name + "' chua co goi tua day du (bat auto_restrain_base hoac dung fem_assign_supports).");
						}
					}
				}
			}
			else if (htFemEngine.Beams.Count > 0 && !htFemEngine.Nodes.Any((HtNode n) =>
			{
				if (n.Restraints != null && n.Restraints.Any((bool v) => v))
				{
					return true;
				}
				return n.Springs != null && n.Springs.Any((double v) => v > 0.0);
			}))
			{
				HoeCUVZe7Yt("warning", "support", string.Empty, "Mo hinh chi co dam nhung chua gan goi tua (dung fem_assign_supports de khong bi co dinh tu dong moi nut thap nhat).");
			}
			if (htFemEngine.StoryDiaphragmLoads != null && htFemEngine.StoryDiaphragmLoads.Count > 0)
			{
				foreach (StoryDiaphragmLoad lyhP1q2slwg in (from sl in htFemEngine.StoryDiaphragmLoads.Where((StoryDiaphragmLoad sl) =>
					{
						if (sl == null)
						{
							return false;
						}
						return Math.Abs(sl.Fx) > 1E-06 || !(Math.Abs(sl.Fy) <= 1E-06) || Math.Abs(sl.Mz) > 1E-06;
					})
					group sl by sl.Story into g
					select g.First()).ToList())
				{
					StoryDiaphragm storyDiaphragm2 = htFemEngine.Diaphragms.FirstOrDefault((StoryDiaphragm d) =>
					{
						if (d == null)
						{
							return false;
						}
						return d.Story == lyhP1q2slwg.Story || Math.Abs(d.Z - lyhP1q2slwg.Z) < 0.25;
					});
					string text = LevelName(htFemEngine, lyhP1q2slwg.Story);
					if (storyDiaphragm2 == null || storyDiaphragm2.Mode == HtDiaphragmMode.None)
					{
						HoeCUVZe7Yt("warning", "diaphragm", text, "Tang '" + text + "' co tai ngang StoryDiaphragmLoads nhung chua gan Tam cung (dung fem_assign_diaphragm mode='Rigid').");
					}
					else if (storyDiaphragm2.Mode != HtDiaphragmMode.Rigid && Math.Abs(lyhP1q2slwg.Mz) > 0.0001)
					{
						HoeCUVZe7Yt("warning", "diaphragm", text, $"Tang '{text}' co mo men xoan ngau nhien Mz nhung tam cung dang la {storyDiaphragm2.Mode} (nen dung mode='Rigid').");
					}
				}
			}
			int num3 = Enumerable.Count(E9VP1WYr2Bf, (FemValidationMessage i) => i.Severity == "error");
			mcpToolResult_0.Success = true;
			mcpToolResult_0.Data = new JObject
			{
				["message"] = ((E9VP1WYr2Bf.Count == 0) ? "Mo hinh hop le: khong co loi hay canh bao." : $"Tim thay {num3} loi va {E9VP1WYr2Bf.Count - num3} canh bao."),
				["is_valid"] = num3 == 0,
				["error_count"] = num3,
				["warning_count"] = E9VP1WYr2Bf.Count - num3,
				["issues"] = new JArray(from i in E9VP1WYr2Bf.Take(100)
					select new JObject
					{
						["severity"] = i.Severity,
						["type"] = i.ElementType,
						["name"] = i.Name,
						["message"] = i.Message
					})
			};
			void HoeCUVZe7Yt(string string_0, string string_1, string string_2, string string_3)
			{
				E9VP1WYr2Bf.Add(new FemValidationMessage
				{
					Severity = string_0,
					ElementType = string_1,
					Name = string_2,
					Message = string_3
				});
			}
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[McpToolAttribute("fem_get_pier_forces", "Trich xuat bang noi luc Pier vach cung chuan ETABS (P, V2, V3, M2, M3 tai dinh Top va chan Bottom theo tung PierLabel va Tang). Tu dong chay giai to hop/load case neu chua co trong bo dem (tru khi solve_if_needed = false).", "{\n                \"type\": \"object\",\n                \"properties\": {\n                    \"combo_or_case\": { \"type\": \"string\", \"description\": \"Ten to hop hoac truong hop tai can doc (vi du 'BAO_ULS', 'UCOMBO1', 'WindX+'); bo trong = to hop dang chon / mac dinh\" },\n                    \"pier_label\": { \"type\": \"string\", \"description\": \"Loc theo nhan Pier cu the (vi du 'P1'); bo trong = lay tat ca Pier\" },\n                    \"solve_if_needed\": { \"type\": \"boolean\", \"description\": \"Tu dong giai FEM neu combo_or_case chua co trong cache (mac dinh true)\" }\n                }\n            }", RequiresTransaction = false)]
	public void EtiCHFlgvrG(JObject jobject_0, UIApplication uiapplication_0, Document document_0, McpToolResult mcpToolResult_0)
	{
		try
		{
			HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
			if (htFemEngine.Walls.Count == 0)
			{
				Fail(mcpToolResult_0, "Mo hinh chua co vach cung (Walls) nao. Tao vach bang fem_add_walls truoc khi doc noi luc Pier.");
				return;
			}
			object obj;
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("combo_or_case");
				if (obj != null)
				{
					if (obj == null)
					{
						goto IL_030f;
					}
					goto IL_0366;
				}
			}
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("load_case");
				if (obj != null)
				{
					if (obj == null)
					{
						goto IL_030f;
					}
					goto IL_0366;
				}
			}
			if (jobject_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = jobject_0.Value<string>("combo");
				if (obj != null)
				{
					goto IL_0366;
				}
			}
			goto IL_030f;
			IL_0366:
			object obj2 = ((string)obj).Trim();
			goto IL_0311;
			IL_0311:
			string text = jobject_0?.Value<string>("pier_label")?.Trim();
			bool flag = jobject_0?.Value<bool?>("solve_if_needed") ?? true;
			string text2 = (string)obj2;
			object obj3;
			if (string.IsNullOrWhiteSpace(text2))
			{
				string W77P1KZfTLt = HTAnalysisViewModel.ActiveInstance?.ActiveCase;
				if (string.IsNullOrWhiteSpace(W77P1KZfTLt) || (!htFemEngine.CaseResultsCache.ContainsKey(W77P1KZfTLt) && !htFemEngine.RevitCombinations.Any((HtRevitLoadCombination c) => string.Equals(c.Name, W77P1KZfTLt, StringComparison.OrdinalIgnoreCase)) && !htFemEngine.RevitLoadCases.Any((HtRevitLoadCase c) => string.Equals(c.Name, W77P1KZfTLt, StringComparison.OrdinalIgnoreCase))))
				{
					obj3 = htFemEngine.CaseResultsCache.Keys.FirstOrDefault();
					if (obj3 == null)
					{
						HtRevitLoadCombination? htRevitLoadCombination = htFemEngine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.IsRun);
						if (htRevitLoadCombination == null)
						{
							obj3 = null;
						}
						else
						{
							obj3 = htRevitLoadCombination.Name;
							if (obj3 != null)
							{
								goto IL_03a6;
							}
						}
						HtRevitLoadCase? htRevitLoadCase = htFemEngine.RevitLoadCases.FirstOrDefault();
						if (htRevitLoadCase != null)
						{
							obj3 = htRevitLoadCase.Name;
							if (obj3 != null)
							{
								goto IL_03a6;
							}
						}
						else
						{
							obj3 = null;
						}
						obj3 = "DEAD";
					}
					goto IL_03a6;
				}
				text2 = W77P1KZfTLt;
			}
			goto IL_0072;
			IL_0072:
			bool flag2;
			if ((flag2 = htFemEngine.CaseResultsCache.ContainsKey(text2)) || flag)
			{
				if (!flag2)
				{
					FemMaterialLibrary.SSBNItimGwo(htFemEngine);
					htFemEngine.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(htFemEngine);
				}
				List<HtPierForceResult> list = HtFemAnalysisRunner.VUkN5lOIgEy(htFemEngine, text2, text);
				if (!flag2 && htFemEngine.CaseResultsCache.ContainsKey(text2))
				{
					HtAnalysisSession.T20N1I8wc0c();
				}
				JArray value = new JArray(list.Select((HtPierForceResult pf) => new JObject
				{
					["pier_label"] = pf.PierLabel,
					["story"] = pf.Story,
					["level"] = pf.LevelName,
					["load_case"] = pf.LoadCase,
					["z_bottom_m"] = Math.Round(pf.ZBot, 3),
					["z_top_m"] = Math.Round(pf.ZTop, 3),
					["length_m"] = Math.Round(pf.Length, 3),
					["thickness_mm"] = Math.Round(pf.Thickness * 1000.0, 1),
					["p_bot_kn"] = Math.Round(pf.P_Bot, 2),
					["v2_bot_kn"] = Math.Round(pf.V2_Bot, 2),
					["v3_bot_kn"] = Math.Round(pf.V3_Bot, 2),
					["m2_bot_knm"] = Math.Round(pf.M2_Bot, 2),
					["m3_bot_knm"] = Math.Round(pf.M3_Bot, 2),
					["p_top_kn"] = Math.Round(pf.P_Top, 2),
					["v2_top_kn"] = Math.Round(pf.V2_Top, 2),
					["v3_top_kn"] = Math.Round(pf.V3_Top, 2),
					["m2_top_knm"] = Math.Round(pf.M2_Top, 2),
					["m3_top_knm"] = Math.Round(pf.M3_Top, 2),
					["bottom"] = new JObject
					{
						["p_kn"] = Math.Round(pf.P_Bot, 2),
						["v2_kn"] = Math.Round(pf.V2_Bot, 2),
						["v3_kn"] = Math.Round(pf.V3_Bot, 2),
						["m2_knm"] = Math.Round(pf.M2_Bot, 2),
						["m3_knm"] = Math.Round(pf.M3_Bot, 2)
					},
					["top"] = new JObject
					{
						["p_kn"] = Math.Round(pf.P_Top, 2),
						["v2_kn"] = Math.Round(pf.V2_Top, 2),
						["v3_kn"] = Math.Round(pf.V3_Top, 2),
						["m2_knm"] = Math.Round(pf.M2_Top, 2),
						["m3_knm"] = Math.Round(pf.M3_Top, 2)
					}
				}));
				double value2 = ((list.Count <= 0) ? 0.0 : list.Max((HtPierForceResult x) => Math.Max(Math.Abs(x.P_Bot), Math.Abs(x.P_Top))));
				double value3 = ((list.Count <= 0) ? 0.0 : list.Max((HtPierForceResult x) => Math.Max(Math.Abs(x.V2_Bot), Math.Abs(x.V2_Top))));
				double value4 = ((list.Count <= 0) ? 0.0 : list.Max((HtPierForceResult x) => Math.Max(Math.Abs(x.M3_Bot), Math.Abs(x.M3_Top))));
				mcpToolResult_0.Success = true;
				mcpToolResult_0.Data = new JObject
				{
					["combo_or_case"] = text2,
					["solved_on_demand"] = !flag2,
					["count"] = list.Count,
					["governing_summary"] = new JObject
					{
						["max_abs_p_kn"] = Math.Round(value2, 2),
						["max_abs_v2_kn"] = Math.Round(value3, 2),
						["max_abs_m3_knm"] = Math.Round(value4, 2)
					},
					["pier_forces"] = value,
					["message"] = ((list.Count <= 0) ? $"Khong co phan tu Pier nao khop '{text ?? "all"}' trong '{text2}'." : $"Da trich xuat {list.Count} dong noi luc Pier cho '{text2}' (|P|max={value2:0.#} kN, |V2|max={value3:0.#} kN, |M3|max={value4:0.#} kNm).")
				};
			}
			else
			{
				Fail(mcpToolResult_0, "Chua co ket qua giai cho '" + text2 + "' (solve_if_needed = false). Chay fem_run_analysis hoac dat solve_if_needed = true.");
			}
			return;
			IL_03a6:
			text2 = (string)obj3;
			goto IL_0072;
			IL_030f:
			obj2 = null;
			goto IL_0311;
		}
		catch (Exception ex)
		{
			Fail(mcpToolResult_0, ex.Message);
		}
	}

	[CompilerGenerated]
	internal static string G1QCHtnBYtu(object object_1)
	{
		if (((byte[])object_1)[0] == 0 || ((byte[])object_1)[6] == 0)
		{
			if (((byte[])object_1)[1] == 0 || ((byte[])object_1)[7] == 0)
			{
				if (((byte[])object_1)[2] != 0 && ((byte[])object_1)[8] != 0)
				{
					return "Khong the giai phong luc cat V3 o ca 2 dau thanh.";
				}
				if (((byte[])object_1)[3] == 0 || ((byte[])object_1)[9] == 0)
				{
					if ((((byte[])object_1)[1] != 0 || ((byte[])object_1)[7] != 0) && ((byte[])object_1)[5] != 0 && ((byte[])object_1)[11] != 0)
					{
						return "Khong the giai phong dong thoi luc cat V2 va mo men M3 o ca 2 dau.";
					}
					if ((((byte[])object_1)[2] != 0 || ((byte[])object_1)[8] != 0) && ((byte[])object_1)[4] != 0 && ((byte[])object_1)[10] != 0)
					{
						return "Khong the giai phong dong thoi luc cat V3 va mo men M2 o ca 2 dau.";
					}
					return null;
				}
				return "Khong the giai phong xoan T o ca 2 dau thanh (thanh tu xoay quanh truc doc). Chi giai phong t_start hoac t_end.";
			}
			return "Khong the giai phong luc cat V2 o ca 2 dau thanh.";
		}
		return "Khong the giai phong luc doc N o ca 2 dau thanh (gay bien hinh tuc thoi).";
	}

	internal static bool ITWRWUwghUmk8QPYBDFq()
	{
		return sN8NGFwgGoYfLWInNDin == null;
	}
}
