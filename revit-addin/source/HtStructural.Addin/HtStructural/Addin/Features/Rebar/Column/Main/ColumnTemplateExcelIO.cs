using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public static class ColumnTemplateExcelIO
{
	private static readonly string[] sKnn0G0wxlO;

	private static object iH9cYYhFb1HQQEV31SIU;

	public static void dZkn0NkigLA(string string_1)
	{
		gqKn0cKsqjc(string_1, null);
	}

	public static void gqKn0cKsqjc(string string_1, List<ColumnRebarTemplate> list_0)
	{
		if (!string_1.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) && !string_1.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
		{
			string_1 = Path.ChangeExtension(string_1, ".xlsx");
		}
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				dynamic val3 = val2.ActiveSheet;
				val3.Name = "QuickLayout";
				for (int i = 0; i < sKnn0G0wxlO.Length; i++)
				{
					val3.Cells[1, i + 1].Value2 = sKnn0G0wxlO[i];
					val3.Cells[1, i + 1].Font.Bold = true;
					val3.Cells[1, i + 1].Font.Color = 16777215;
					val3.Cells[1, i + 1].Interior.Color = 6576709;
				}
				List<ColumnRebarTemplate> list = ((list_0 != null && list_0.Count > 0) ? list_0 : new List<ColumnRebarTemplate>
				{
					new ColumnRebarTemplate
					{
						Name = "C1",
						StoryName = "TANG 1",
						StoryHeight = 3200.0,
						SectionType = "Vuong",
						SectionB = 300.0,
						SectionH = 300.0,
						MainDiameter = "D20",
						QuantityB = 3,
						QuantityH = 3,
						StirrupDistType = "ThreeZone",
						StirrupSupportDia = "D8",
						StirrupSupportSpacing = 100.0,
						StirrupCenterDia = "D8",
						StirrupCenterSpacing = 200.0,
						DowelHorizontalBend = 400.0,
						FoundationHeight = 700.0,
						TopAnchorLength = 300.0,
						IsDowel = true,
						Cover = 25.0,
						LapLengthMultiplier = 40.0,
						CutRebarLapMultiplier = 30.0,
						CutRebarBendMultiplier = 30.0,
						StirrupOffset = 50.0,
						SupportZoneDivisor = 4.0
					},
					new ColumnRebarTemplate
					{
						Name = "C1",
						StoryName = "TANG 2",
						StoryHeight = 3200.0,
						SectionType = "Vuong",
						SectionB = 300.0,
						SectionH = 300.0,
						MainDiameter = "D20",
						QuantityB = 3,
						QuantityH = 3,
						StirrupDistType = "ThreeZone",
						StirrupSupportDia = "D8",
						StirrupSupportSpacing = 100.0,
						StirrupCenterDia = "D8",
						StirrupCenterSpacing = 200.0,
						HasTopAnchor = true,
						Cover = 25.0,
						LapLengthMultiplier = 40.0,
						CutRebarLapMultiplier = 30.0,
						CutRebarBendMultiplier = 30.0,
						StirrupOffset = 50.0,
						SupportZoneDivisor = 4.0
					}
				});
				int num = 16777215;
				int num2 = 16642787;
				string text = null;
				int num3 = 0;
				int num4 = 2;
				for (int j = 0; j < list.Count; j++)
				{
					ColumnRebarTemplate columnRebarTemplate = list[j];
					int num5 = j + 2;
					if (text != null && !string.Equals(text, columnRebarTemplate.Name, StringComparison.OrdinalIgnoreCase))
					{
						ColumnTemplateExcelIO.ApplyGroupBorder(val3, num4, num5 - 1, sKnn0G0wxlO.Length);
						num3 = 1 - num3;
						num4 = num5;
					}
					text = columnRebarTemplate.Name;
					string[] array = hcdn0BrBEDk(columnRebarTemplate);
					int num6 = ((num3 != 0) ? num2 : num);
					for (int k = 0; k < array.Length; k++)
					{
						dynamic val4 = val3.Cells[num5, k + 1];
						if (double.TryParse(array[k], out var result))
						{
							val4.Value2 = result;
						}
						else
						{
							val4.Value2 = array[k];
						}
						val4.Interior.Color = num6;
					}
				}
				if (list.Count > 0)
				{
					ColumnTemplateExcelIO.ApplyGroupBorder(val3, num4, list.Count + 1, sKnn0G0wxlO.Length);
				}
				try
				{
					int num7 = 12;
					int num8 = list.Count + 1;
					dynamic val5 = val3.Range[val3.Cells[2, num7], val3.Cells[num8, num7]];
					val5.Validation.Delete();
					val5.Validation.Add(3, 1, 1, "ThreeZone,TwoZone,Uniform,LapZone");
					val5.Validation.InCellDropdown = true;
					val5.Validation.ErrorMessage = "Chi chon: ThreeZone, TwoZone, Uniform, LapZone";
				}
				catch
				{
				}
				val3.Columns.AutoFit();
				if (File.Exists(string_1))
				{
					File.Delete(string_1);
				}
				int num9 = ((!string_1.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) ? 56 : 51);
				val2.SaveAs(string_1, num9);
				return;
			}
			throw new InvalidOperationException("Microsoft Excel chua duoc cai dat tren may nay.");
		}
		finally
		{
			ColumnTemplateExcelIO.CleanupExcel(val, val2);
		}
	}

	private static void ApplyGroupBorder(dynamic sheet, int startRow, int endRow, int colCount)
	{
		try
		{
			dynamic val = sheet.Range[sheet.Cells[endRow, 1], sheet.Cells[endRow, colCount]];
			dynamic val2 = val.Borders[9];
			val2.LineStyle = 1;
			val2.Weight = -4138;
			val2.Color = 0;
		}
		catch
		{
		}
	}

	private static void CleanupExcel(dynamic excelApp, dynamic workbook)
	{
		try
		{
			if (workbook != null)
			{
				workbook.Close(false);
				Marshal.FinalReleaseComObject(workbook);
			}
			if (excelApp != null)
			{
				excelApp.Quit();
				Marshal.FinalReleaseComObject(excelApp);
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
		catch
		{
		}
	}

	private static string s7mn0T3ecP8(string string_1, double double_0)
	{
		if (!string.IsNullOrEmpty(string_1) && double_0 > 0.0)
		{
			return $"{string_1}a{double_0:F0}";
		}
		return "";
	}

	public static List<ColumnRebarTemplate> ut3n03MKpxL(string string_1)
	{
		List<ColumnRebarTemplate> list = new List<ColumnRebarTemplate>();
		try
		{
			if (!File.Exists(string_1))
			{
				return list;
			}
			string text = Path.GetExtension(string_1).ToLowerInvariant();
			if (text == ".xlsx" || text == ".xls")
			{
				list = bKgn0P8m4VH(string_1);
			}
			else
			{
				string[] array = File.ReadAllLines(string_1, Encoding.UTF8);
				for (int i = 1; i < array.Length; i++)
				{
					if (!string.IsNullOrWhiteSpace(array[i]))
					{
						ColumnRebarTemplate columnRebarTemplate = nGQn0RBNEYX(array[i]);
						if (columnRebarTemplate != null)
						{
							list.Add(columnRebarTemplate);
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public static List<ColumnRebarTemplate> t1Rn0Z7XHg6(string string_1)
	{
		return ut3n03MKpxL(string_1);
	}

	private static List<ColumnRebarTemplate> bKgn0P8m4VH(object object_1)
	{
		List<ColumnRebarTemplate> list = new List<ColumnRebarTemplate>();
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (typeFromProgID == null)
			{
				return list;
			}
			val = Activator.CreateInstance(typeFromProgID);
			val.Visible = false;
			val.DisplayAlerts = false;
			val2 = val.Workbooks.Open((string)object_1);
			dynamic val3 = val2.Worksheets[1];
			dynamic val4 = val3.UsedRange;
			object[,] array = (object[,])val4.Value2;
			if (array == null)
			{
				return list;
			}
			int length = array.GetLength(0);
			int length2 = array.GetLength(1);
			for (int i = 2; i <= length; i++)
			{
				List<string> list2 = new List<string>();
				string item;
				object obj2;
				for (int j = 1; j <= Math.Min(length2, sKnn0G0wxlO.Length); item = (string)obj2, list2.Add(item), j++)
				{
					object obj = array[i, j];
					if (obj != null)
					{
						string? text = obj.ToString();
						if (text != null)
						{
							obj2 = text.Trim();
							if (obj2 != null)
							{
								continue;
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
					obj2 = "";
				}
				ColumnRebarTemplate columnRebarTemplate = nGQn0RBNEYX(string.Join(",", list2));
				if (columnRebarTemplate != null)
				{
					list.Add(columnRebarTemplate);
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			ColumnTemplateExcelIO.CleanupExcel(val, val2);
		}
		return list;
	}

	private static ColumnRebarTemplate nGQn0RBNEYX(string string_1)
	{
		try
		{
			List<string> list = uFQn0bgGoQZ(string_1);
			if (list.Count >= 10)
			{
				ColumnRebarTemplate columnRebarTemplate = new ColumnRebarTemplate();
				columnRebarTemplate.Name = EWRn0v231V3(list, 0, "");
				columnRebarTemplate.StoryName = EWRn0v231V3(list, 1, "");
				double.TryParse(EWRn0v231V3(list, 2, "0"), out var result);
				columnRebarTemplate.StoryHeight = result;
				columnRebarTemplate.SectionType = EWRn0v231V3(list, 3, "");
				double.TryParse(EWRn0v231V3(list, 4, "0"), out var result2);
				columnRebarTemplate.SectionB = result2;
				double.TryParse(EWRn0v231V3(list, 5, "0"), out var result3);
				columnRebarTemplate.SectionH = result3;
				if (!(columnRebarTemplate.SectionB > 0.0) || !(columnRebarTemplate.SectionH > 0.0))
				{
					return null;
				}
				columnRebarTemplate.MainDiameter = EWRn0v231V3(list, 6, "");
				columnRebarTemplate.SideBDiameter = EWRn0v231V3(list, 7, "");
				columnRebarTemplate.SideHDiameter = EWRn0v231V3(list, 8, "");
				int.TryParse(EWRn0v231V3(list, 9, "0"), out var result4);
				columnRebarTemplate.QuantityB = ((result4 > 0) ? result4 : 0);
				int.TryParse(EWRn0v231V3(list, 10, "0"), out var result5);
				columnRebarTemplate.QuantityH = ((result5 > 0) ? result5 : 0);
				columnRebarTemplate.StirrupDistType = EWRn0v231V3(list, 11, "");
				(columnRebarTemplate.StirrupSupportDia, columnRebarTemplate.StirrupSupportSpacing) = t4tn0JxH43n(EWRn0v231V3(list, 12, ""));
				(columnRebarTemplate.StirrupCenterDia, columnRebarTemplate.StirrupCenterSpacing) = t4tn0JxH43n(EWRn0v231V3(list, 13, ""));
				double.TryParse(EWRn0v231V3(list, 14, "0"), out var result6);
				columnRebarTemplate.DowelHorizontalBend = result6;
				double.TryParse(EWRn0v231V3(list, 15, "0"), out var result7);
				columnRebarTemplate.FoundationHeight = result7;
				double.TryParse(EWRn0v231V3(list, 16, "0"), out var result8);
				columnRebarTemplate.TopAnchorLength = result8;
				columnRebarTemplate.IsDowel = EWRn0v231V3(list, 17, "0") == "1";
				columnRebarTemplate.HasTopAnchor = EWRn0v231V3(list, 18, "0") == "1";
				double.TryParse(EWRn0v231V3(list, 19, "0"), out var result9);
				columnRebarTemplate.Cover = result9;
				double.TryParse(EWRn0v231V3(list, 20, "0"), out var result10);
				columnRebarTemplate.LapLengthMultiplier = result10;
				double.TryParse(EWRn0v231V3(list, 21, "0"), out var result11);
				columnRebarTemplate.CutRebarLapMultiplier = result11;
				double.TryParse(EWRn0v231V3(list, 22, "0"), out var result12);
				columnRebarTemplate.CutRebarBendMultiplier = result12;
				double.TryParse(EWRn0v231V3(list, 23, "0"), out var result13);
				columnRebarTemplate.StirrupOffset = result13;
				double.TryParse(EWRn0v231V3(list, 24, "0"), out var result14);
				columnRebarTemplate.SupportZoneDivisor = result14;
				columnRebarTemplate.SeparateFoundationDowels = EWRn0v231V3(list, 25, "0") == "1";
				columnRebarTemplate.EnableSoleSplicing = EWRn0v231V3(list, 26, "0") == "1";
				return columnRebarTemplate;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public static (string, double) t4tn0JxH43n(string string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			Match match = Regex.Match(string_1.Trim(), "^(D?\\d+)[aA](\\d+)$", RegexOptions.IgnoreCase);
			if (!match.Success)
			{
				return ("", 0.0);
			}
			string text = match.Groups[1].Value;
			if (!text.StartsWith("D", StringComparison.OrdinalIgnoreCase))
			{
				text = "D" + text;
			}
			double.TryParse(match.Groups[2].Value, out var result);
			return (text, (result <= 0.0) ? 0.0 : result);
		}
		return ("", 0.0);
	}

	public static List<ColumnRebarTemplate> RKRn0DQPuev(List<ColumnRebarTemplate> list_0, double double_0, double double_1)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new List<ColumnRebarTemplate>();
		}
		List<ColumnRebarTemplate> list = list_0.Where((ColumnRebarTemplate t) => !(Math.Abs(t.SectionB - double_0) > 5.0) && Math.Abs(t.SectionH - double_1) <= 5.0).ToList();
		if (list.Count <= 0)
		{
			List<ColumnRebarTemplate> list2 = list_0.Where((ColumnRebarTemplate t) => !(Math.Abs(t.SectionB - double_1) > 5.0) && Math.Abs(t.SectionH - double_0) <= 5.0).ToList();
			if (list2.Count <= 0)
			{
				return (from t in list_0
					where !(t.SectionB > double_0 + 5.0) && t.SectionH <= double_1 + 5.0
					orderby t.SectionB * t.SectionH descending
					select t).Take(3).ToList();
			}
			return list2;
		}
		return list;
	}

	private static List<string> uFQn0bgGoQZ(string string_1)
	{
		List<string> list = new List<string>();
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_1)
		{
			if (c != '"')
			{
				if (c != ',' || flag)
				{
					stringBuilder.Append(c);
					continue;
				}
				list.Add(stringBuilder.ToString().Trim());
				stringBuilder.Clear();
			}
			else
			{
				flag = !flag;
			}
		}
		list.Add(stringBuilder.ToString().Trim());
		return list;
	}

	private static string EWRn0v231V3(List<string> list_0, int int_0, object object_1)
	{
		if (int_0 >= list_0.Count || string.IsNullOrWhiteSpace(list_0[int_0]))
		{
			return (string)object_1;
		}
		return list_0[int_0].Trim();
	}

	private static string[] hcdn0BrBEDk(ColumnRebarTemplate columnRebarTemplate_0)
	{
		return new string[27]
		{
			columnRebarTemplate_0.Name ?? "",
			columnRebarTemplate_0.StoryName ?? "",
			(columnRebarTemplate_0.StoryHeight <= 0.0) ? "" : columnRebarTemplate_0.StoryHeight.ToString("F0"),
			columnRebarTemplate_0.SectionType ?? "",
			columnRebarTemplate_0.SectionB.ToString("F0"),
			columnRebarTemplate_0.SectionH.ToString("F0"),
			columnRebarTemplate_0.MainDiameter ?? "",
			columnRebarTemplate_0.SideBDiameter ?? "",
			columnRebarTemplate_0.SideHDiameter ?? "",
			(columnRebarTemplate_0.QuantityB <= 0) ? "" : columnRebarTemplate_0.QuantityB.ToString(),
			(columnRebarTemplate_0.QuantityH <= 0) ? "" : columnRebarTemplate_0.QuantityH.ToString(),
			columnRebarTemplate_0.StirrupDistType ?? "",
			s7mn0T3ecP8(columnRebarTemplate_0.StirrupSupportDia, columnRebarTemplate_0.StirrupSupportSpacing),
			s7mn0T3ecP8(columnRebarTemplate_0.StirrupCenterDia, columnRebarTemplate_0.StirrupCenterSpacing),
			(columnRebarTemplate_0.DowelHorizontalBend <= 0.0) ? "" : columnRebarTemplate_0.DowelHorizontalBend.ToString("F0"),
			(columnRebarTemplate_0.FoundationHeight <= 0.0) ? "" : columnRebarTemplate_0.FoundationHeight.ToString("F0"),
			(columnRebarTemplate_0.TopAnchorLength <= 0.0) ? "" : columnRebarTemplate_0.TopAnchorLength.ToString("F0"),
			columnRebarTemplate_0.IsDowel ? "1" : "0",
			columnRebarTemplate_0.HasTopAnchor ? "1" : "0",
			(columnRebarTemplate_0.Cover <= 0.0) ? "" : columnRebarTemplate_0.Cover.ToString("F0"),
			(columnRebarTemplate_0.LapLengthMultiplier <= 0.0) ? "" : columnRebarTemplate_0.LapLengthMultiplier.ToString("F0"),
			(columnRebarTemplate_0.CutRebarLapMultiplier <= 0.0) ? "" : columnRebarTemplate_0.CutRebarLapMultiplier.ToString("F0"),
			(columnRebarTemplate_0.CutRebarBendMultiplier <= 0.0) ? "" : columnRebarTemplate_0.CutRebarBendMultiplier.ToString("F0"),
			(columnRebarTemplate_0.StirrupOffset <= 0.0) ? "" : columnRebarTemplate_0.StirrupOffset.ToString("F0"),
			(columnRebarTemplate_0.SupportZoneDivisor <= 0.0) ? "" : columnRebarTemplate_0.SupportZoneDivisor.ToString(),
			(!columnRebarTemplate_0.SeparateFoundationDowels) ? "0" : "1",
			(!columnRebarTemplate_0.EnableSoleSplicing) ? "0" : "1"
		};
	}

	static ColumnTemplateExcelIO()
	{
		sKnn0G0wxlO = new string[27]
		{
			"Tên Cột", "Tầng", "Cao (mm)", "Tiết diện", "b", "h", "Ø Chủ", "Ø Cạnh b", "Ø Cạnh h", "Nb",
			"Nh", "Kiểu đai", "Đai Gối", "Đai Nhịp", "Bẻ ke Móng", "Chờ Móng", "Neo đỉnh", "Chờ (0/1)", "Neo (0/1)", "Bảo vệ",
			"Nối xD", "Cắt xD", "Bẻ xD", "Offset đai", "CVG", "Tách (0/1)", "Sole (0/1)"
		};
	}

	internal static bool WHfG4XhFv5VupWl0AXOC()
	{
		return iH9cYYhFb1HQQEV31SIU == null;
	}
}
