using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

internal static class WallLoadExcelExporter
{
	private static readonly int[] uET9R0Aw0Sb;

	internal static object hUunt6QY88abaFoGTDBj;

	public static void Export(object filePath, IList<AnalyticalWallLoadConfig> configs, IList<WallLoadAltWallLoadLevelItem> levelItems = null)
	{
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
				dynamic val3 = val2.Worksheets[1];
				val3.Name = "TaiTrongTuong";
				val3.Cells.Font.Name = "Times New Roman";
				val3.Cells.Font.Size = 11;
				val3.Columns[1].ColumnWidth = 6;
				val3.Columns[2].ColumnWidth = 28;
				val3.Columns[3].ColumnWidth = 11;
				val3.Columns[4].ColumnWidth = 12;
				val3.Columns[5].ColumnWidth = 8;
				val3.Columns[6].ColumnWidth = 14;
				val3.Columns[7].ColumnWidth = 14;
				val3.Columns[8].ColumnWidth = 14;
				val3.Columns[9].ColumnWidth = 14;
				int num = 1;
				List<AnalyticalWallLoadConfig> list = configs.OrderBy((AnalyticalWallLoadConfig c) => c.TenCauTao).ToList();
				List<WallLoadAltWallLoadLevelItem> list2 = levelItems?.Where((WallLoadAltWallLoadLevelItem l) => l.IsChecked).OrderBy((WallLoadAltWallLoadLevelItem l) => l.Elevation).ToList();
				bool flag = list2 != null && list2.Count > 0;
				foreach (AnalyticalWallLoadConfig item in list)
				{
					double dayVuaTrat = item.DayVuaTrat;
					double num2 = dayVuaTrat / 1000.0 * item.TrongLuongRiengVua;
					double num3 = num2 * item.HeSoVuotTaiVua;
					double num4 = item.DayGachMem / 1000.0 * item.TrongLuongRiengGach;
					double num5 = num4 * item.HeSoVuotTaiGach;
					double num6 = num2 + num4;
					double num7 = num3 + num5;
					double num8 = num6 * 0.8;
					double num9 = num7 * 0.8;
					val3.Cells[num, 1] = "Tường xây " + item.TenCauTao;
					dynamic val4 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 9]);
					val4.Merge();
					val4.Font.Bold = true;
					val4.Font.Size = 12;
					val4.Font.Name = "Times New Roman";
					val4.HorizontalAlignment = -4108;
					val4.Interior.Color = 14477041;
					val4.Borders.LineStyle = 1;
					num++;
					WallLoadExcelExporter.WriteHeaderRow(val3, num, new string[7] { "STT", "Các lớp vật liệu", "d\n(mm)", "g\n(kN/m³)", "γf", "qk,t\n(kN/m²)", "qd,t\n(kN/m²)" }, 5210557, 16777215);
					num++;
					WallLoadExcelExporter.WriteDataRow(val3, num, 1, "Vữa trát (2 bên)", dayVuaTrat, item.TrongLuongRiengVua, item.HeSoVuotTaiVua, num2, num3);
					num++;
					WallLoadExcelExporter.WriteDataRow(val3, num, 2, $"Gạch rỗng {(int)item.DayGachMem}", item.DayGachMem, item.TrongLuongRiengGach, item.HeSoVuotTaiGach, num4, num5);
					num++;
					val3.Cells[num, 2] = "Tổng tải trọng trên 1m²";
					val3.Cells[num, 6] = num6;
					val3.Cells[num, 7] = num7;
					val3.Cells[num, 6].NumberFormat = "0.00";
					val3.Cells[num, 7].NumberFormat = "0.00";
					dynamic val5 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]);
					val5.Font.Bold = true;
					val5.Font.Name = "Times New Roman";
					val5.Interior.Color = 16640473;
					val5.Borders.LineStyle = 1;
					val3.Range(val3.Cells[num, 1], val3.Cells[num, 5]).Merge();
					val3.Cells[num, 1].HorizontalAlignment = -4108;
					num += 2;
					val3.Cells[num, 1] = "* Tổng tải trọng trên 1m² có tính đến hệ số lỗ mở :";
					val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]).Merge();
					val3.Cells[num, 1].Font.Italic = true;
					val3.Cells[num, 1].Font.Name = "Times New Roman";
					num++;
					WallLoadExcelExporter.WriteHeaderRow4Col(val3, num, new string[4] { "STT", "Hệ số lỗ mở", "qk,t\n(kN/m²)", "qd,t\n(kN/m²)" }, 15462878, 0);
					num++;
					val3.Cells[num, 1] = 1;
					val3.Cells[num, 2] = 0.8;
					val3.Cells[num, 3] = num8;
					val3.Cells[num, 4] = num9;
					val3.Range(val3.Cells[num, 5], val3.Cells[num, 7]).Merge();
					val3.Cells[num, 2].NumberFormat = "0.0";
					val3.Cells[num, 3].NumberFormat = "0.00";
					val3.Cells[num, 4].NumberFormat = "0.00";
					val3.Cells[num, 1].HorizontalAlignment = -4108;
					val3.Cells[num, 2].HorizontalAlignment = -4108;
					val3.Cells[num, 3].HorizontalAlignment = -4108;
					val3.Cells[num, 4].HorizontalAlignment = -4108;
					val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]).Borders.LineStyle = 1;
					num += 2;
					val3.Cells[num, 1] = "* Tải trọng phân bố quy đổi theo chiều dài";
					val3.Range(val3.Cells[num, 1], val3.Cells[num, 9]).Merge();
					val3.Cells[num, 1].Font.Italic = true;
					val3.Cells[num, 1].Font.Name = "Times New Roman";
					num++;
					if (!flag)
					{
						val3.Cells[num, 1] = "STT";
						val3.Cells[num, 2] = "H\n(mm)";
						val3.Cells[num, 3] = "Hệ số\nlỗ mở";
						val3.Cells[num, 4] = "Không có cửa";
						val3.Cells[num, 6] = "Có cửa";
						val3.Range(val3.Cells[num, 4], val3.Cells[num, 5]).Merge();
						val3.Range(val3.Cells[num, 6], val3.Cells[num, 7]).Merge();
						val3.Range(val3.Cells[num, 1], val3.Cells[num + 1, 1]).Merge();
						val3.Range(val3.Cells[num, 2], val3.Cells[num + 1, 2]).Merge();
						val3.Range(val3.Cells[num, 3], val3.Cells[num + 1, 3]).Merge();
						dynamic val6 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]);
						val6.Font.Bold = true;
						val6.Font.Name = "Times New Roman";
						val6.Interior.Color = 9286882;
						val6.Font.Color = 16777215;
						val6.HorizontalAlignment = -4108;
						val6.VerticalAlignment = -4108;
						val6.WrapText = true;
						val6.Borders.LineStyle = 1;
						num++;
						val3.Cells[num, 4] = "qk,t\n(kN/m)";
						val3.Cells[num, 5] = "qd,t\n(kN/m)";
						val3.Cells[num, 6] = "qk,t\n(kN/m)";
						val3.Cells[num, 7] = "qd,t\n(kN/m)";
						dynamic val7 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]);
						val7.Font.Bold = true;
						val7.Font.Name = "Times New Roman";
						val7.Interior.Color = 9286882;
						val7.Font.Color = 16777215;
						val7.HorizontalAlignment = -4108;
						val7.VerticalAlignment = -4108;
						val7.WrapText = true;
						val7.RowHeight = 30;
						val7.Borders.LineStyle = 1;
						num++;
						for (int num10 = 0; num10 < uET9R0Aw0Sb.Length; num10++)
						{
							int num11 = uET9R0Aw0Sb[num10];
							double num12 = (double)num11 / 1000.0;
							val3.Cells[num, 1] = num10 + 1;
							val3.Cells[num, 2] = num11;
							val3.Cells[num, 3] = 0.8;
							val3.Cells[num, 4] = num6 * num12;
							val3.Cells[num, 5] = num7 * num12;
							val3.Cells[num, 6] = num6 * 0.8 * num12;
							val3.Cells[num, 7] = num7 * 0.8 * num12;
							val3.Cells[num, 2].NumberFormat = "#,##0";
							val3.Cells[num, 3].NumberFormat = "0.0";
							val3.Cells[num, 4].NumberFormat = "0.00";
							val3.Cells[num, 5].NumberFormat = "0.00";
							val3.Cells[num, 6].NumberFormat = "0.00";
							val3.Cells[num, 7].NumberFormat = "0.00";
							val3.Cells[num, 1].HorizontalAlignment = -4108;
							val3.Cells[num, 2].HorizontalAlignment = -4108;
							val3.Cells[num, 3].HorizontalAlignment = -4108;
							val3.Cells[num, 4].HorizontalAlignment = -4108;
							val3.Cells[num, 5].HorizontalAlignment = -4108;
							val3.Cells[num, 6].HorizontalAlignment = -4108;
							val3.Cells[num, 7].HorizontalAlignment = -4108;
							if (num10 % 2 == 1)
							{
								val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]).Interior.Color = 15921906;
							}
							val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]).Borders.LineStyle = 1;
							num++;
						}
					}
					else
					{
						val3.Cells[num, 1] = "STT";
						val3.Cells[num, 2] = "Tên tầng";
						val3.Cells[num, 3] = "C.Cao Tầng\n(mm)";
						val3.Cells[num, 4] = "C.Cao Tường\n(mm)";
						val3.Cells[num, 5] = "Hệ số\nlỗ mở";
						val3.Cells[num, 6] = "Không có cửa";
						val3.Cells[num, 8] = "Có cửa";
						val3.Range(val3.Cells[num, 6], val3.Cells[num, 7]).Merge();
						val3.Range(val3.Cells[num, 8], val3.Cells[num, 9]).Merge();
						val3.Range(val3.Cells[num, 1], val3.Cells[num + 1, 1]).Merge();
						val3.Range(val3.Cells[num, 2], val3.Cells[num + 1, 2]).Merge();
						val3.Range(val3.Cells[num, 3], val3.Cells[num + 1, 3]).Merge();
						val3.Range(val3.Cells[num, 4], val3.Cells[num + 1, 4]).Merge();
						val3.Range(val3.Cells[num, 5], val3.Cells[num + 1, 5]).Merge();
						dynamic val8 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 9]);
						val8.Font.Bold = true;
						val8.Font.Name = "Times New Roman";
						val8.Interior.Color = 9286882;
						val8.Font.Color = 16777215;
						val8.HorizontalAlignment = -4108;
						val8.VerticalAlignment = -4108;
						val8.WrapText = true;
						val8.Borders.LineStyle = 1;
						num++;
						val3.Cells[num, 6] = "qk,t\n(kN/m)";
						val3.Cells[num, 7] = "qd,t\n(kN/m)";
						val3.Cells[num, 8] = "qk,t\n(kN/m)";
						val3.Cells[num, 9] = "qd,t\n(kN/m)";
						dynamic val9 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 9]);
						val9.Font.Bold = true;
						val9.Font.Name = "Times New Roman";
						val9.Interior.Color = 9286882;
						val9.Font.Color = 16777215;
						val9.HorizontalAlignment = -4108;
						val9.VerticalAlignment = -4108;
						val9.WrapText = true;
						val9.RowHeight = 30;
						val9.Borders.LineStyle = 1;
						num++;
						for (int num13 = 0; num13 < list2.Count; num13++)
						{
							WallLoadAltWallLoadLevelItem wallLoadAltWallLoadLevelItem2 = list2[num13];
							double num14 = wallLoadAltWallLoadLevelItem2.WallHeight / 1000.0;
							double num15 = num6 * num14;
							double num16 = num7 * num14;
							double num17 = num6 * 0.8 * num14;
							double num18 = num7 * 0.8 * num14;
							val3.Cells[num, 1] = num13 + 1;
							val3.Cells[num, 2] = wallLoadAltWallLoadLevelItem2.LevelName;
							val3.Cells[num, 3] = wallLoadAltWallLoadLevelItem2.StoryHeight;
							val3.Cells[num, 4] = wallLoadAltWallLoadLevelItem2.WallHeight;
							val3.Cells[num, 5] = 0.8;
							val3.Cells[num, 6] = num15;
							val3.Cells[num, 7] = num16;
							val3.Cells[num, 8] = num17;
							val3.Cells[num, 9] = num18;
							val3.Cells[num, 3].NumberFormat = "#,##0";
							val3.Cells[num, 4].NumberFormat = "#,##0";
							val3.Cells[num, 5].NumberFormat = "0.0";
							val3.Cells[num, 6].NumberFormat = "0.00";
							val3.Cells[num, 7].NumberFormat = "0.00";
							val3.Cells[num, 8].NumberFormat = "0.00";
							val3.Cells[num, 9].NumberFormat = "0.00";
							val3.Cells[num, 1].HorizontalAlignment = -4108;
							val3.Cells[num, 2].HorizontalAlignment = -4108;
							val3.Cells[num, 3].HorizontalAlignment = -4108;
							val3.Cells[num, 4].HorizontalAlignment = -4108;
							val3.Cells[num, 5].HorizontalAlignment = -4108;
							val3.Cells[num, 6].HorizontalAlignment = -4108;
							val3.Cells[num, 7].HorizontalAlignment = -4108;
							val3.Cells[num, 8].HorizontalAlignment = -4108;
							val3.Cells[num, 9].HorizontalAlignment = -4108;
							if (num13 % 2 == 1)
							{
								val3.Range(val3.Cells[num, 1], val3.Cells[num, 9]).Interior.Color = 15921906;
							}
							val3.Range(val3.Cells[num, 1], val3.Cells[num, 9]).Borders.LineStyle = 1;
							num++;
						}
					}
					num += 3;
				}
				val2.SaveAs((string)filePath);
				return;
			}
			throw new Exception("Microsoft Excel chưa được cài đặt trên máy này.");
		}
		catch (Exception ex)
		{
			throw new Exception("Lỗi xuất Excel: " + ex.Message);
		}
		finally
		{
			if (val2 != null)
			{
				try
				{
					val2.Close(false);
				}
				catch
				{
				}
				Marshal.FinalReleaseComObject(val2);
			}
			if (val != null)
			{
				try
				{
					val.Quit();
				}
				catch
				{
				}
				Marshal.FinalReleaseComObject(val);
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}

	private static void WriteHeaderRow(dynamic ws, int row, object headers, int bgColor, int fontColor)
	{
		for (int i = 0; i < ((Array)headers).Length; i++)
		{
			ws.Cells[row, i + 1] = (string)((object[])headers)[i];
		}
		dynamic val = ws.Range(ws.Cells[row, 1], ws.Cells[row, ((Array)headers).Length]);
		val.Font.Bold = true;
		val.Font.Name = "Times New Roman";
		val.Interior.Color = bgColor;
		val.Font.Color = fontColor;
		val.HorizontalAlignment = -4108;
		val.VerticalAlignment = -4108;
		val.WrapText = true;
		val.RowHeight = 30;
		val.Borders.LineStyle = 1;
	}

	private static void WriteHeaderRow4Col(dynamic ws, int row, object headers, int bgColor, int fontColor)
	{
		for (int i = 0; i < ((Array)headers).Length; i++)
		{
			ws.Cells[row, i + 1] = (string)((object[])headers)[i];
		}
		ws.Range(ws.Cells[row, 5], ws.Cells[row, 7]).Merge();
		dynamic val = ws.Range(ws.Cells[row, 1], ws.Cells[row, 7]);
		val.Font.Bold = true;
		val.Font.Name = "Times New Roman";
		val.Interior.Color = bgColor;
		val.Font.Color = fontColor;
		val.HorizontalAlignment = -4108;
		val.VerticalAlignment = -4108;
		val.WrapText = true;
		val.RowHeight = 30;
		val.Borders.LineStyle = 1;
	}

	private static void WriteDataRow(dynamic ws, int row, int stt, object tenLop, double d, double g, double gf, double qkt, double qdt)
	{
		ws.Cells[row, 1] = stt;
		ws.Cells[row, 2] = (string)tenLop;
		ws.Cells[row, 3] = d;
		ws.Cells[row, 4] = g;
		ws.Cells[row, 5] = gf;
		ws.Cells[row, 6] = qkt;
		ws.Cells[row, 7] = qdt;
		ws.Cells[row, 3].NumberFormat = "#,##0";
		ws.Cells[row, 4].NumberFormat = "#,##0.0";
		ws.Cells[row, 5].NumberFormat = "0.0";
		ws.Cells[row, 6].NumberFormat = "0.00";
		ws.Cells[row, 7].NumberFormat = "0.00";
		ws.Cells[row, 1].HorizontalAlignment = -4108;
		ws.Cells[row, 3].HorizontalAlignment = -4108;
		ws.Cells[row, 4].HorizontalAlignment = -4108;
		ws.Cells[row, 5].HorizontalAlignment = -4108;
		ws.Cells[row, 6].HorizontalAlignment = -4108;
		ws.Cells[row, 7].HorizontalAlignment = -4108;
		ws.Range(ws.Cells[row, 1], ws.Cells[row, 7]).Borders.LineStyle = 1;
	}

	static WallLoadExcelExporter()
	{
		uET9R0Aw0Sb = new int[5] { 2800, 3500, 3000, 1500, 1100 };
	}

	internal static bool CZOgRNQY5jEP6rbe669X()
	{
		return hUunt6QY88abaFoGTDBj == null;
	}
}
