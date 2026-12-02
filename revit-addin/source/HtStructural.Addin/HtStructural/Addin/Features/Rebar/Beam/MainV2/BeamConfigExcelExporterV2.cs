using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using HtStructural.Addin.Models.V2;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public static class BeamConfigExcelExporterV2
{
	private static readonly string[] n6bsxF0mjk6;

	private static readonly string[] dH9sxYsfOJu;

	private static object YonpK4wCV9bBaRNn9xNM;

	public static void l01sx4PZ4hS(BeamDetailingModelV2 beamDetailingModelV2_0, string string_2)
	{
		List<BeamConfigExcelRow> list = new List<BeamConfigExcelRow>();
		if (beamDetailingModelV2_0 == null || beamDetailingModelV2_0.BeamGroups == null)
		{
			return;
		}
		foreach (BeamGroupModelV2 beamGroup in beamDetailingModelV2_0.BeamGroups)
		{
			if (beamGroup.Spans == null)
			{
				continue;
			}
			string value;
			string[] array = (value = beamGroup.Name)?.Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array != null && array.Length != 0)
			{
				string text = array[0];
				int num = text.LastIndexOf('-');
				value = ((num <= 0) ? text : text.Substring(0, num));
			}
			int jXt3m8o4Z27;
			for (jXt3m8o4Z27 = 0; jXt3m8o4Z27 < beamGroup.Spans.Count; jXt3m8o4Z27++)
			{
				BeamSpanModelV2 beamSpanModelV22 = beamGroup.Spans[jXt3m8o4Z27];
				string sTT;
				if (string.IsNullOrEmpty(beamSpanModelV22.Mark))
				{
					sTT = ((array == null || jXt3m8o4Z27 >= array.Length) ? $"{value}-{jXt3m8o4Z27 + 1}" : array[jXt3m8o4Z27]);
				}
				else
				{
					sTT = beamSpanModelV22.Mark;
				}
				BeamConfigExcelRow beamConfigExcelRow = new BeamConfigExcelRow
				{
					UniqueId = beamGroup.HostElement?.UniqueId,
					BeamMark = beamGroup.Name,
					STT = sTT,
					SpanName = $"Nhịp {beamSpanModelV22.Index + 1}",
					Dimension = $"{(int)Math.Round(beamSpanModelV22.Width)}x{(int)Math.Round(beamSpanModelV22.Height)}"
				};
				if (jXt3m8o4Z27 == 0)
				{
					RebarSetModel rebarSetModel = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 1);
					if (rebarSetModel != null)
					{
						beamConfigExcelRow.Main1Top = $"{rebarSetModel.Quantity}{rebarSetModel.Diameter}";
					}
					RebarSetModel rebarSetModel2 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 2);
					if (rebarSetModel2 != null)
					{
						beamConfigExcelRow.Main2Top = $"{rebarSetModel2.Quantity}{rebarSetModel2.Diameter}";
					}
					RebarSetModel rebarSetModel3 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 3);
					if (rebarSetModel3 != null)
					{
						beamConfigExcelRow.Main3Top = $"{rebarSetModel3.Quantity}{rebarSetModel3.Diameter}";
					}
					RebarSetModel rebarSetModel4 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 1);
					if (rebarSetModel4 != null)
					{
						beamConfigExcelRow.Main1Bot = $"{rebarSetModel4.Quantity}{rebarSetModel4.Diameter}";
					}
					RebarSetModel rebarSetModel5 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 2);
					if (rebarSetModel5 != null)
					{
						beamConfigExcelRow.Main2Bot = $"{rebarSetModel5.Quantity}{rebarSetModel5.Diameter}";
					}
					RebarSetModel rebarSetModel6 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 3);
					if (rebarSetModel6 != null)
					{
						beamConfigExcelRow.Main3Bot = $"{rebarSetModel6.Quantity}{rebarSetModel6.Diameter}";
					}
				}
				RebarSetModel rebarSetModel7 = beamGroup.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == jXt3m8o4Z27).ToList().FirstOrDefault();
				if (rebarSetModel7 != null)
				{
					string value2 = ((rebarSetModel7.Quantity <= 2) ? "" : $"({rebarSetModel7.Quantity}s)");
					beamConfigExcelRow.StirrupLeft = $"{rebarSetModel7.Diameter}a{rebarSetModel7.SpacingSupport}{value2}";
					beamConfigExcelRow.StirrupMiddle = $"{rebarSetModel7.Diameter}a{rebarSetModel7.SpacingCenter}{value2}";
				}
				RebarSetModel rebarSetModel8 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 1 && x.StartSupportIndex == jXt3m8o4Z27);
				if (rebarSetModel8 != null)
				{
					beamConfigExcelRow.AddL1LeftTop = $"{rebarSetModel8.Quantity}{rebarSetModel8.Diameter}";
				}
				RebarSetModel rebarSetModel9 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 2 && x.StartSupportIndex == jXt3m8o4Z27);
				if (rebarSetModel9 != null)
				{
					beamConfigExcelRow.AddL2LeftTop = $"{rebarSetModel9.Quantity}{rebarSetModel9.Diameter}";
				}
				RebarSetModel rebarSetModel10 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 3 && x.StartSupportIndex == jXt3m8o4Z27);
				if (rebarSetModel10 != null)
				{
					beamConfigExcelRow.AddL3LeftTop = $"{rebarSetModel10.Quantity}{rebarSetModel10.Diameter}";
				}
				RebarSetModel rebarSetModel11 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 1 && x.StartSupportIndex == jXt3m8o4Z27 + 1);
				if (rebarSetModel11 != null)
				{
					beamConfigExcelRow.AddL1RightTop = $"{rebarSetModel11.Quantity}{rebarSetModel11.Diameter}";
				}
				RebarSetModel rebarSetModel12 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 2 && x.StartSupportIndex == jXt3m8o4Z27 + 1);
				if (rebarSetModel12 != null)
				{
					beamConfigExcelRow.AddL2RightTop = $"{rebarSetModel12.Quantity}{rebarSetModel12.Diameter}";
				}
				RebarSetModel rebarSetModel13 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 3 && x.StartSupportIndex == jXt3m8o4Z27 + 1);
				if (rebarSetModel13 != null)
				{
					beamConfigExcelRow.AddL3RightTop = $"{rebarSetModel13.Quantity}{rebarSetModel13.Diameter}";
				}
				RebarSetModel rebarSetModel14 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomAdd && x.LayerIndex == 1 && x.StartSupportIndex == jXt3m8o4Z27);
				if (rebarSetModel14 != null)
				{
					beamConfigExcelRow.AddL1MidBot = $"{rebarSetModel14.Quantity}{rebarSetModel14.Diameter}";
				}
				RebarSetModel rebarSetModel15 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomAdd && x.LayerIndex == 2 && x.StartSupportIndex == jXt3m8o4Z27);
				if (rebarSetModel15 != null)
				{
					beamConfigExcelRow.AddL2MidBot = $"{rebarSetModel15.Quantity}{rebarSetModel15.Diameter}";
				}
				RebarSetModel rebarSetModel16 = beamGroup.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomAdd && x.LayerIndex == 3 && x.StartSupportIndex == jXt3m8o4Z27);
				if (rebarSetModel16 != null)
				{
					beamConfigExcelRow.AddL3MidBot = $"{rebarSetModel16.Quantity}{rebarSetModel16.Diameter}";
				}
				list.Add(beamConfigExcelRow);
			}
		}
		tw0sxo1Sk9x(string_2, list);
	}

	public static void tw0sxo1Sk9x(string string_2, List<BeamConfigExcelRow> list_0)
	{
		if (!string_2.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) && !string_2.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
		{
			string_2 = Path.ChangeExtension(string_2, ".xlsx");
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
				val3.Name = "Beam Rebar Config";
				for (int i = 0; i < n6bsxF0mjk6.Length; i++)
				{
					dynamic val4 = val3.Cells[1, i + 1];
					val4.Value2 = n6bsxF0mjk6[i];
					val4.Font.Bold = true;
					val4.Font.Color = 16777215;
					val4.Interior.Color = 9072187;
					dynamic val5 = val3.Cells[2, i + 1];
					val5.Value2 = dH9sxYsfOJu[i];
					val5.Font.Bold = true;
					val5.Font.Color = 0;
					val5.Interior.Color = 15918032;
				}
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 2, 1, 4);
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 6, 1, 7);
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 8, 1, 9);
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 10, 1, 11);
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 12, 1, 14);
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 15, 1, 17);
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 18, 1, 20);
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 21, 1, 23);
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 24, 1, 25);
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 1, 2, 1);
				BeamConfigExcelExporterV2.MergeCells(val3, 1, 5, 2, 5);
				if (list_0 == null)
				{
					list_0 = new List<BeamConfigExcelRow>();
				}
				int num = 16777215;
				int num2 = 16642787;
				string text = null;
				int num3 = 0;
				int num4 = 3;
				for (int j = 0; j < list_0.Count; j++)
				{
					BeamConfigExcelRow beamConfigExcelRow = list_0[j];
					int num5 = j + 3;
					string text2 = (string.IsNullOrEmpty(beamConfigExcelRow.UniqueId) ? beamConfigExcelRow.BeamMark : beamConfigExcelRow.UniqueId);
					if (text != null && !string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
					{
						BeamConfigExcelExporterV2.ApplyGroupBorder(val3, num4, num5 - 1, n6bsxF0mjk6.Length);
						BeamConfigExcelExporterV2.MergeVerticalGroup(val3, num4, num5 - 1, new int[8] { 1, 2, 6, 7, 8, 9, 10, 11 });
						num3 = 1 - num3;
						num4 = num5;
					}
					text = text2;
					int num6 = ((num3 != 0) ? num2 : num);
					string[] array = mm4sxkM1uMK(beamConfigExcelRow);
					for (int k = 0; k < array.Length; k++)
					{
						dynamic val6 = val3.Cells[num5, k + 1];
						val6.Value2 = array[k];
						val6.Interior.Color = num6;
						val6.HorizontalAlignment = -4108;
					}
				}
				if (list_0.Count > 0)
				{
					BeamConfigExcelExporterV2.ApplyGroupBorder(val3, num4, list_0.Count + 2, n6bsxF0mjk6.Length);
					BeamConfigExcelExporterV2.MergeVerticalGroup(val3, num4, list_0.Count + 2, new int[8] { 1, 2, 6, 7, 8, 9, 10, 11 });
				}
				dynamic val7 = val3.Range[val3.Cells[1, 1], val3.Cells[Math.Max(3, list_0.Count + 2), n6bsxF0mjk6.Length]];
				dynamic val8 = val7.Borders;
				val8.LineStyle = 1;
				val8.Color = 0;
				val3.Columns.AutoFit();
				for (int l = 1; l <= 25; l++)
				{
					if (val3.Columns[l].ColumnWidth < 8)
					{
						val3.Columns[l].ColumnWidth = 8;
					}
				}
				if (File.Exists(string_2))
				{
					File.Delete(string_2);
				}
				int num7 = ((!string_2.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) ? 56 : 51);
				val2.SaveAs(string_2, num7);
				return;
			}
			throw new InvalidOperationException("Microsoft Excel is not installed.");
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close(false);
				Marshal.FinalReleaseComObject(val2);
			}
			if (val != null)
			{
				val.Quit();
				Marshal.FinalReleaseComObject(val);
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}

	private static void MergeCells(dynamic sheet, int row1, int col1, int row2, int col2)
	{
		try
		{
			dynamic val = sheet.Range[sheet.Cells[row1, col1], sheet.Cells[row2, col2]];
			val.Merge();
			val.HorizontalAlignment = -4108;
			val.VerticalAlignment = -4108;
		}
		catch
		{
		}
	}

	private static void MergeVerticalGroup(dynamic sheet, int startRow, int endRow, int[] columnsToMerge)
	{
		if (startRow >= endRow)
		{
			return;
		}
		try
		{
			foreach (int num in columnsToMerge)
			{
				dynamic val = sheet.Range[sheet.Cells[startRow, num], sheet.Cells[endRow, num]];
				val.Merge();
				val.VerticalAlignment = -4108;
			}
		}
		catch
		{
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

	private static string[] mm4sxkM1uMK(BeamConfigExcelRow beamConfigExcelRow_0)
	{
		return new string[25]
		{
			beamConfigExcelRow_0.UniqueId ?? "",
			beamConfigExcelRow_0.BeamMark ?? "",
			beamConfigExcelRow_0.STT ?? "",
			beamConfigExcelRow_0.SpanName ?? "",
			beamConfigExcelRow_0.Dimension ?? "",
			beamConfigExcelRow_0.Main1Top ?? "-",
			beamConfigExcelRow_0.Main1Bot ?? "-",
			beamConfigExcelRow_0.Main2Top ?? "-",
			beamConfigExcelRow_0.Main2Bot ?? "-",
			beamConfigExcelRow_0.Main3Top ?? "-",
			beamConfigExcelRow_0.Main3Bot ?? "-",
			beamConfigExcelRow_0.StirrupLeft ?? "-",
			beamConfigExcelRow_0.StirrupMiddle ?? "-",
			beamConfigExcelRow_0.StirrupRight ?? "-",
			beamConfigExcelRow_0.AddL1LeftTop ?? "-",
			beamConfigExcelRow_0.AddL1MidBot ?? "-",
			beamConfigExcelRow_0.AddL1RightTop ?? "-",
			beamConfigExcelRow_0.AddL2LeftTop ?? "-",
			beamConfigExcelRow_0.AddL2MidBot ?? "-",
			beamConfigExcelRow_0.AddL2RightTop ?? "-",
			beamConfigExcelRow_0.AddL3LeftTop ?? "-",
			beamConfigExcelRow_0.AddL3MidBot ?? "-",
			beamConfigExcelRow_0.AddL3RightTop ?? "-",
			beamConfigExcelRow_0.SuspensionStirrup ?? "-",
			beamConfigExcelRow_0.SuspensionVShape ?? "-"
		};
	}

	public static List<BeamConfigExcelRow> isnsxAeyomD(object object_1)
	{
		List<BeamConfigExcelRow> list = new List<BeamConfigExcelRow>();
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
			array.GetLength(1);
			string text = "";
			string text2 = "";
			string text3 = "";
			string[] array2 = new string[6] { "", "", "", "", "", "" };
			for (int i = 3; i <= length; i++)
			{
				string text4 = GetValue(array, i, 1);
				if (string.IsNullOrWhiteSpace(text4))
				{
					text4 = text;
				}
				else
				{
					text = text4;
				}
				string text5 = GetValue(array, i, 2);
				if (string.IsNullOrWhiteSpace(text5))
				{
					text5 = text2;
				}
				else
				{
					text2 = text5;
				}
				if (string.IsNullOrWhiteSpace(text5))
				{
					continue;
				}
				string value = GetValue(array, i, 3);
				string value2 = GetValue(array, i, 4);
				string text6 = GetValue(array, i, 5);
				if (string.IsNullOrWhiteSpace(text6))
				{
					text6 = text3;
				}
				else
				{
					text3 = text6;
				}
				string[] array3 = new string[6];
				for (int j = 0; j < 6; j++)
				{
					string value3 = GetValue(array, i, 6 + j);
					if (!string.IsNullOrWhiteSpace(value3))
					{
						array2[j] = value3;
					}
					array3[j] = array2[j];
				}
				BeamConfigExcelRow item = new BeamConfigExcelRow
				{
					UniqueId = text4,
					BeamMark = text5,
					STT = value,
					SpanName = value2,
					Dimension = text6,
					Main1Top = array3[0],
					Main1Bot = array3[1],
					Main2Top = array3[2],
					Main2Bot = array3[3],
					Main3Top = array3[4],
					Main3Bot = array3[5],
					StirrupLeft = GetValue(array, i, 12),
					StirrupMiddle = GetValue(array, i, 13),
					StirrupRight = GetValue(array, i, 14),
					AddL1LeftTop = GetValue(array, i, 15),
					AddL1MidBot = GetValue(array, i, 16),
					AddL1RightTop = GetValue(array, i, 17),
					AddL2LeftTop = GetValue(array, i, 18),
					AddL2MidBot = GetValue(array, i, 19),
					AddL2RightTop = GetValue(array, i, 20),
					AddL3LeftTop = GetValue(array, i, 21),
					AddL3MidBot = GetValue(array, i, 22),
					AddL3RightTop = GetValue(array, i, 23),
					SuspensionStirrup = GetValue(array, i, 24),
					SuspensionVShape = GetValue(array, i, 25)
				};
				list.Add(item);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close(false);
				Marshal.FinalReleaseComObject(val2);
			}
			if (val != null)
			{
				val.Quit();
				Marshal.FinalReleaseComObject(val);
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
		return list;
	}

	private static string GetValue(object values, int r, int c)
	{
		object obj2;
		if (c <= ((Array)values).GetLength(1))
		{
			object obj = ((object[,])values)[r, c];
			if (obj != null)
			{
				string? text = obj.ToString();
				if (text == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = text.Trim();
					if (obj2 != null)
					{
						goto IL_0025;
					}
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_0025;
		}
		return "";
		IL_0025:
		return (string)obj2;
	}

	static BeamConfigExcelExporterV2()
	{
		n6bsxF0mjk6 = new string[25]
		{
			"ID", "Beam Name", "Beam Name", "Beam Name", "Dimension", "Main Rebar 1", "Main Rebar 1", "Main Rebar 2", "Main Rebar 2", "Main Rebar 3",
			"Main Rebar 3", "Stirrup", "Stirrup", "Stirrup", "Add Rebar - L1", "Add Rebar - L1", "Add Rebar - L1", "Add Rebar - L2", "Add Rebar - L2", "Add Rebar - L2",
			"Add Rebar - L3", "Add Rebar - L3", "Add Rebar - L3", "Suspension", "Suspension"
		};
		dH9sxYsfOJu = new string[25]
		{
			"ID", "Beam", "STT", "Span", "bxh (mm)", "Top", "Bot", "Top", "Bot", "Top",
			"Bot", "Left", "Middle", "Right", "Left - Top", "Middle - Bot", "Right - Top", "Left - Top", "Middle - Bot", "Right - Top",
			"Left - Top", "Middle - Bot", "Right - Top", "Stirrup", "V Shape"
		};
	}

	internal static bool PSoWS0wCn7i0MioBZNAo()
	{
		return YonpK4wCV9bBaRNn9xNM == null;
	}
}
