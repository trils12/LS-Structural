using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class BeamCalcExcelReport
{
	internal static object lkMGkt68SexWNi2aynk2;

	public static void Export(string filePath, IEnumerable<BeamBatchItem> items, BeamDesignInput input, bool exportCrack = false, List<BeamRebarTableRow> rebarConfigRows = null)
	{
		Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
		if (!(typeFromProgID == null))
		{
			dynamic val = null;
			dynamic val2 = null;
			try
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				dynamic val3 = val2.ActiveSheet;
				val3.Cells.Font.Name = "Arial";
				val3.Cells.Font.Size = 10;
				ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(input.ConcreteGrade);
				RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(input.LongitudinalRebarGrade);
				RebarProperties b05F6bjIu0jYBC0XB7u4 = MaterialPropertyTables.yBfjIkkTI0I(input.StirrupRebarGrade);
				BeamCalcExcelReport.RenderHeader(val3, input, concrete, b05F6bjIu0jYBC0XB7u3, b05F6bjIu0jYBC0XB7u4, exportCrack);
				int num = 14;
				BeamCalcExcelReport.RenderTableHeader(val3, num, exportCrack);
				int num2 = num + 3;
				if (items.Count() > 0)
				{
					BeamCalcExcelReport.RenderData(val3, num2, items, exportCrack);
				}
				try
				{
					val3.Name = "Phụ lục tính dầm";
				}
				catch
				{
				}
				if (rebarConfigRows != null && rebarConfigRows.Count > 0)
				{
					try
					{
						dynamic val4 = val2.Worksheets.Add(Missing.Value, val3);
						BeamConfigExcelExporter.RenderConfigSheet(val4, rebarConfigRows);
						val3.Activate();
					}
					catch
					{
					}
				}
				int num3 = ((!filePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) ? 56 : 51);
				val2.SaveAs(filePath, num3);
				return;
			}
			finally
			{
				BeamCalcExcelReport.CleanupExcel(val, val2);
			}
		}
		throw new InvalidOperationException("Microsoft Excel is not installed tren may cua ban.");
	}

	private static void RenderHeader(dynamic sheet, BeamDesignInput input, ConcreteProperties concrete, RebarProperties rebarMain, RebarProperties rebarStirrup, bool exportCrack)
	{
		int num = ((!exportCrack) ? 26 : 29);
		dynamic val = sheet.Range[sheet.Cells[1, 1], sheet.Cells[1, num]];
		val.Merge();
		val.Value2 = "PHỤ LỤC TÍNH TOÁN";
		val.Font.Bold = true;
		val.Font.Size = 14;
		val.Font.Color = ColorTranslator.ToOle(Color.Blue);
		val.HorizontalAlignment = -4108;
		dynamic val2 = sheet.Range[sheet.Cells[2, 1], sheet.Cells[2, num]];
		val2.Merge();
		val2.Value2 = "THIẾT KẾ DẦM";
		val2.Font.Bold = true;
		val2.Font.Size = 14;
		val2.Font.Color = ColorTranslator.ToOle(Color.Blue);
		val2.HorizontalAlignment = -4108;
		sheet.Range[sheet.Cells[1, 1], sheet.Cells[2, num]].Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		sheet.Cells[4, 1].Value2 = "1.Vật liệu";
		sheet.Cells[4, 1].Font.Bold = true;
		sheet.Cells[5, 2].Value2 = "*Bê tông :";
		sheet.Cells[5, 4].Value2 = input.ConcreteGrade.ToString();
		sheet.Cells[5, 4].Font.Bold = true;
		sheet.Cells[5, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[5, 6].Value2 = "Rb =";
		sheet.Cells[5, 7].Value2 = concrete.Rb;
		sheet.Cells[5, 8].Value2 = "MPa";
		sheet.Cells[5, 10].Value2 = "Eb =";
		sheet.Cells[5, 11].Value2 = concrete.Eb;
		sheet.Cells[5, 12].Value2 = "MPa";
		sheet.Cells[6, 6].Value2 = "Rbt =";
		sheet.Cells[6, 7].Value2 = concrete.Rbt;
		sheet.Cells[6, 8].Value2 = "MPa";
		sheet.Cells[6, 10].Value2 = "γb =";
		sheet.Cells[6, 11].Value2 = concrete.GammaB2;
		sheet.Cells[7, 6].Value2 = "Rbt,ser =";
		sheet.Cells[7, 7].Value2 = concrete.RbtSer;
		sheet.Cells[7, 8].Value2 = "MPa";
		sheet.Cells[9, 2].Value2 = "*Cốt thép :";
		sheet.Cells[10, 3].Value2 = "φ ≥ 10";
		sheet.Cells[10, 4].Value2 = input.LongitudinalRebarGrade.ToString();
		sheet.Cells[10, 6].Value2 = "Rs =";
		sheet.Cells[10, 7].Value2 = rebarMain.Rs;
		sheet.Cells[10, 8].Value2 = "MPa";
		sheet.Cells[10, 10].Value2 = "Rsc =";
		sheet.Cells[10, 11].Value2 = rebarMain.Rsc;
		sheet.Cells[10, 12].Value2 = "MPa";
		sheet.Cells[10, 14].Value2 = "Rsw =";
		sheet.Cells[10, 15].Value2 = rebarMain.Rsw;
		sheet.Cells[10, 16].Value2 = "MPa";
		sheet.Cells[10, 18].Value2 = "Es =";
		sheet.Cells[10, 19].Value2 = rebarMain.Es;
		sheet.Cells[10, 20].Value2 = "MPa";
		sheet.Cells[11, 3].Value2 = "φ < 10";
		sheet.Cells[11, 4].Value2 = input.StirrupRebarGrade.ToString();
		sheet.Cells[11, 6].Value2 = "Rs =";
		sheet.Cells[11, 7].Value2 = rebarStirrup.Rs;
		sheet.Cells[11, 8].Value2 = "MPa";
		sheet.Cells[11, 10].Value2 = "Rsc =";
		sheet.Cells[11, 11].Value2 = rebarStirrup.Rsc;
		sheet.Cells[11, 12].Value2 = "MPa";
		sheet.Cells[11, 14].Value2 = "Rsw =";
		sheet.Cells[11, 15].Value2 = rebarStirrup.Rsw;
		sheet.Cells[11, 16].Value2 = "MPa";
		sheet.Cells[11, 18].Value2 = "Es =";
		sheet.Cells[11, 19].Value2 = rebarStirrup.Es;
		sheet.Cells[11, 20].Value2 = "MPa";
		sheet.Cells[12, 2].Value2 = "*Môi trường :";
		sheet.Cells[12, 2].Font.Bold = true;
		sheet.Cells[12, 5].Value2 = "[40-75]";
		sheet.Cells[12, 5].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[12, 5].Font.Bold = true;
		sheet.Cells[12, 6].Value2 = "εb1,red =";
		sheet.Cells[12, 7].Value2 = 0.0015;
		sheet.Cells[12, 8].Value2 = "(ngắn hạn)";
		sheet.Cells[12, 10].Value2 = "εb1,red =";
		sheet.Cells[12, 11].Value2 = 0.0028;
		sheet.Cells[12, 12].Value2 = "(dài hạn)";
		sheet.Cells[12, 14].Value2 = "φb =";
		sheet.Cells[12, 15].Value2 = 2.5;
		sheet.Cells[13, 2].Value2 = "*Vết nứt :";
		sheet.Cells[13, 2].Font.Bold = true;
		sheet.Cells[13, 6].Value2 = "acrc1=";
		sheet.Cells[13, 7].Value2 = input.CrackLimitShort;
		sheet.Cells[13, 7].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[13, 7].Font.Bold = true;
		sheet.Cells[13, 8].Value2 = "(ngắn hạn)";
		sheet.Cells[13, 10].Value2 = "acrc2=";
		sheet.Cells[13, 11].Value2 = input.CrackLimitLong;
		sheet.Cells[13, 11].Font.Color = ColorTranslator.ToOle(Color.Blue);
		sheet.Cells[13, 11].Font.Bold = true;
		sheet.Cells[13, 12].Value2 = "(dài hạn)";
		string[] array = new string[18]
		{
			"G5", "K5", "G6", "K6", "G7", "G10", "K10", "O10", "S10", "G11",
			"K11", "O11", "S11", "G12", "K12", "O12", "G13", "K13"
		};
		foreach (string text in array)
		{
			dynamic val3 = sheet.Range[text];
			val3.Borders.LineStyle = -4115;
			val3.Borders.Weight = 2;
		}
	}

	private static void RenderTableHeader(dynamic sheet, int row, bool exportCrack)
	{
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 1], sheet.Cells[row + 2, 1]], "Nhóm");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 2], sheet.Cells[row + 2, 2]], "STT");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 3], sheet.Cells[row + 2, 3]], "Label");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 4], sheet.Cells[row, 5]], "Tiết diện");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 4], sheet.Cells[row + 1, 4]], "b");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 4], sheet.Cells[row + 2, 4]], "mm");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 5], sheet.Cells[row + 1, 5]], "h");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 5], sheet.Cells[row + 2, 5]], "mm");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 6], sheet.Cells[row + 2, 6]], "Vị trí");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 7], sheet.Cells[row, 8]], "Trọng tâm");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 7], sheet.Cells[row + 1, 7]], "att");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 7], sheet.Cells[row + 2, 7]], "mm");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 8], sheet.Cells[row + 1, 8]], "att(B)");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 8], sheet.Cells[row + 2, 8]], "mm");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 9], sheet.Cells[row, 14]], "Thép lớp trên");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 9], sheet.Cells[row + 1, 9]], "MTop");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 9], sheet.Cells[row + 2, 9]], "kNm");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 10], sheet.Cells[row + 1, 10]], "AsTop");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 10], sheet.Cells[row + 2, 10]], "mm2");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 11], sheet.Cells[row + 2, 11]], "Bố trí thép");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 12], sheet.Cells[row + 1, 12]], "AschTop");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 12], sheet.Cells[row + 2, 12]], "mm2");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 13], sheet.Cells[row + 2, 13]], "Fs");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 14], sheet.Cells[row + 2, 14]], "Check");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 15], sheet.Cells[row, 20]], "Thép lớp dưới");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 15], sheet.Cells[row + 1, 15]], "MBot");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 15], sheet.Cells[row + 2, 15]], "kNm");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 16], sheet.Cells[row + 1, 16]], "AsBot");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 16], sheet.Cells[row + 2, 16]], "mm2");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 17], sheet.Cells[row + 2, 17]], "Bố trí thép");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 18], sheet.Cells[row + 1, 18]], "AschBot");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 18], sheet.Cells[row + 2, 18]], "mm2");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 19], sheet.Cells[row + 2, 19]], "Fs");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 20], sheet.Cells[row + 2, 20]], "Check");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 21], sheet.Cells[row, 25]], "Thép đai");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 21], sheet.Cells[row + 1, 21]], "Q");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 21], sheet.Cells[row + 2, 21]], "KN");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 22], sheet.Cells[row + 2, 22]], "Nhánh nsw");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 23], sheet.Cells[row + 1, 23]], "d");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 23], sheet.Cells[row + 2, 23]], "mm");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 24], sheet.Cells[row + 1, 24]], "sw");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 24], sheet.Cells[row + 2, 24]], "mm");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 25], sheet.Cells[row + 1, 25]], "Qu");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 25], sheet.Cells[row + 2, 25]], "KN");
		BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 26], sheet.Cells[row + 2, 26]], "Check");
		if (exportCrack)
		{
			BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row, 27], sheet.Cells[row, 29]], "Kiểm tra Nứt");
			BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 27], sheet.Cells[row + 1, 27]], "w_Top");
			BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 27], sheet.Cells[row + 2, 27]], "mm");
			BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 28], sheet.Cells[row + 1, 28]], "w_Bot");
			BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 2, 28], sheet.Cells[row + 2, 28]], "mm");
			BeamCalcExcelReport.SetMergeAlignColor(sheet.Range[sheet.Cells[row + 1, 29], sheet.Cells[row + 2, 29]], "Check Nứt");
		}
		sheet.Rows[row].RowHeight = 25;
		sheet.Rows[row + 1].RowHeight = 25;
		sheet.Rows[row + 2].RowHeight = 25;
	}

	private static void SetMergeAlignColor(dynamic range, object text)
	{
		range.Merge();
		range.Value2 = (string)text;
		range.HorizontalAlignment = -4108;
		range.VerticalAlignment = -4108;
		range.Font.Bold = true;
		range.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
		range.Borders.LineStyle = 1;
		range.Borders.Weight = 2;
	}

	private static void RenderData(dynamic sheet, int startRow, IEnumerable<BeamBatchItem> items, bool exportCrack)
	{
		List<BeamBatchItem> list = items.ToList();
		int count = list.Count;
		int num = ((!exportCrack) ? 26 : 29);
		object[,] array = new object[count, num];
		string[] array2 = new string[count];
		string[] array3 = new string[count];
		foreach (IGrouping<string, BeamBatchItem> item in from b in list
			group b by b.GroupName ?? b.RevitBeamName)
		{
			if (!item.Any((BeamBatchItem x) => !string.IsNullOrEmpty(x.RevitBeamName)))
			{
				for (int num2 = 0; num2 < count; num2++)
				{
					if ((list[num2].GroupName ?? list[num2].RevitBeamName) == item.Key)
					{
						array2[num2] = list[num2].GroupDetailName;
						array3[num2] = (string.IsNullOrEmpty(list[num2].RevitBeamName) ? list[num2].EtabsName : list[num2].RevitBeamName);
					}
				}
				continue;
			}
			List<string> list2 = (from x in item
				select x.EtabsName into e
				where !string.IsNullOrEmpty(e)
				select e).Distinct().ToList();
			for (int num3 = 0; num3 < list2.Count; num3++)
			{
				string text = list2[num3];
				string text2 = $"Nhịp {num3 + 1}";
				for (int num4 = 0; num4 < count; num4++)
				{
					if (list[num4].EtabsName == text && (list[num4].GroupName ?? list[num4].RevitBeamName) == item.Key)
					{
						array2[num4] = text2;
						array3[num4] = list[num4].EtabsName;
					}
				}
			}
		}
		for (int num5 = 0; num5 < count; num5++)
		{
			BeamBatchItem beamBatchItem = list[num5];
			string text3 = (string.IsNullOrEmpty(array2[num5]) ? beamBatchItem.GroupDetailName : array2[num5]);
			string text4;
			if (string.IsNullOrEmpty(array3[num5]))
			{
				text4 = (string.IsNullOrEmpty(beamBatchItem.RevitBeamName) ? beamBatchItem.EtabsName : beamBatchItem.RevitBeamName);
			}
			else
			{
				text4 = array3[num5];
			}
			array[num5, 0] = beamBatchItem.GroupName ?? beamBatchItem.RevitBeamName;
			array[num5, 1] = text3;
			array[num5, 2] = text4;
			array[num5, 3] = beamBatchItem.b;
			array[num5, 4] = beamBatchItem.h;
			array[num5, 5] = beamBatchItem.Location;
			array[num5, 6] = Math.Round(beamBatchItem.ACalcTop, 1);
			array[num5, 7] = Math.Round(beamBatchItem.ACalcBot, 1);
			array[num5, 8] = Math.Round(beamBatchItem.MomentTop, 2);
			array[num5, 9] = Math.Round(beamBatchItem.AsRequiredTop, 2);
			array[num5, 10] = beamBatchItem.RebarProvidedTop;
			array[num5, 11] = Math.Round(beamBatchItem.AsProvidedTopArea, 2);
			array[num5, 12] = ((beamBatchItem.AsRequiredTop <= 0.0) ? 0.0 : Math.Round(beamBatchItem.AsProvidedTopArea / beamBatchItem.AsRequiredTop, 2));
			array[num5, 13] = ((!beamBatchItem.IsPassTop) ? "NOT" : "OK");
			array[num5, 14] = Math.Round(beamBatchItem.MomentBot, 2);
			array[num5, 15] = Math.Round(beamBatchItem.AsRequiredBot, 2);
			array[num5, 16] = beamBatchItem.RebarProvidedBot;
			array[num5, 17] = Math.Round(beamBatchItem.AsProvidedBotArea, 2);
			array[num5, 18] = ((beamBatchItem.AsRequiredBot <= 0.0) ? 0.0 : Math.Round(beamBatchItem.AsProvidedBotArea / beamBatchItem.AsRequiredBot, 2));
			array[num5, 19] = ((!beamBatchItem.IsPassBot) ? "NOT" : "OK");
			array[num5, 20] = Math.Round(beamBatchItem.ShearQ, 2);
			array[num5, 21] = beamBatchItem.StirrupLegs;
			array[num5, 22] = beamBatchItem.StirrupDiam;
			array[num5, 23] = beamBatchItem.StirrupSpacing;
			array[num5, 24] = Math.Round(beamBatchItem.QuProvided, 2);
			array[num5, 25] = ((!beamBatchItem.IsPassShear) ? "NOT" : "OK");
			if (exportCrack)
			{
				array[num5, 26] = beamBatchItem.CrackWidthTop;
				array[num5, 27] = beamBatchItem.CrackWidthBot;
				array[num5, 28] = ((!beamBatchItem.IsPassCrack) ? "NOT" : "OK");
			}
		}
		dynamic val = sheet.Range[sheet.Cells[startRow, 1], sheet.Cells[startRow + count - 1, num]];
		val.Value2 = array;
		val.Borders.LineStyle = 1;
		val.Borders.Weight = 2;
		val.HorizontalAlignment = -4108;
		val.VerticalAlignment = -4108;
		for (int num6 = 0; num6 < count; num6 += 3)
		{
			if (num6 + 2 < count)
			{
				sheet.Range[sheet.Cells[startRow + num6, 2], sheet.Cells[startRow + num6 + 2, 2]].Merge();
				sheet.Range[sheet.Cells[startRow + num6, 3], sheet.Cells[startRow + num6 + 2, 3]].Merge();
				sheet.Range[sheet.Cells[startRow + num6, 4], sheet.Cells[startRow + num6 + 2, 4]].Merge();
				sheet.Range[sheet.Cells[startRow + num6, 5], sheet.Cells[startRow + num6 + 2, 5]].Merge();
			}
		}
		int num7 = 0;
		while (num7 < count)
		{
			string text5 = list[num7].GroupName ?? list[num7].RevitBeamName;
			int num8;
			for (num8 = num7; num8 + 1 < count && (list[num8 + 1].GroupName ?? list[num8 + 1].RevitBeamName) == text5; num8++)
			{
			}
			if (num8 > num7)
			{
				sheet.Range[sheet.Cells[startRow + num7, 1], sheet.Cells[startRow + num8, 1]].Merge();
			}
			num7 = num8 + 1;
		}
		sheet.Columns.AutoFit();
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
		}
		catch
		{
		}
		finally
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}

	internal static bool zfk8Bv68WnChd9MrSg7N()
	{
		return lkMGkt68SexWNi2aynk2 == null;
	}
}
