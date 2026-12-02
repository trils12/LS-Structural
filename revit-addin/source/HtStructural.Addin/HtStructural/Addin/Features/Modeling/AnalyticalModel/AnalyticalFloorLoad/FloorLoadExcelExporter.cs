using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public static class FloorLoadExcelExporter
{
	public static void Export(object filePath, IList<DeadLoadConfig> configs, IList<LiveLoadConfig> liveConfigs = null)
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
				val3.Name = "TaiTrongSan";
				val3.Cells.Font.Name = "Times New Roman";
				val3.Cells.Font.Size = 11;
				val3.Columns[1].ColumnWidth = 6;
				val3.Columns[2].ColumnWidth = 32;
				val3.Columns[3].ColumnWidth = 10;
				val3.Columns[4].ColumnWidth = 12;
				val3.Columns[5].ColumnWidth = 8;
				val3.Columns[6].ColumnWidth = 14;
				val3.Columns[7].ColumnWidth = 14;
				int num = 1;
				foreach (DeadLoadConfig sEBBMV34KKM in configs.OrderBy((DeadLoadConfig c) => c.TenCauTao).ToList())
				{
					if (sEBBMV34KKM.Layers == null || sEBBMV34KKM.Layers.Count == 0)
					{
						continue;
					}
					val3.Cells[num, 1] = "SÀN " + sEBBMV34KKM.TenCauTao.ToUpper();
					dynamic val4 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]);
					val4.Merge();
					val4.Font.Bold = true;
					val4.Font.Size = 12;
					val4.Font.Name = "Times New Roman";
					val4.HorizontalAlignment = -4108;
					val4.Interior.Color = 14477041;
					val4.Borders.LineStyle = 1;
					num++;
					string[] array = new string[7] { "STT", "Các lớp vật liệu", "d\n(mm)", "g\n(kN/m³)", "γf", "qk,t\n(kN/m²)", "qd,t\n(kN/m²)" };
					for (int num2 = 0; num2 < array.Length; num2++)
					{
						val3.Cells[num, num2 + 1] = array[num2];
					}
					dynamic val5 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]);
					val5.Font.Bold = true;
					val5.Font.Name = "Times New Roman";
					val5.Interior.Color = 5210557;
					val5.Font.Color = 16777215;
					val5.HorizontalAlignment = -4108;
					val5.VerticalAlignment = -4108;
					val5.WrapText = true;
					val5.RowHeight = 30;
					val5.Borders.LineStyle = 1;
					num++;
					int num3 = 1;
					foreach (FloorLoadLayer layer in sEBBMV34KKM.Layers)
					{
						val3.Cells[num, 1] = num3++;
						val3.Cells[num, 2] = layer.Name;
						val3.Cells[num, 3] = ((layer.Thickness <= 0.0) ? "-" : ((object)layer.Thickness));
						val3.Cells[num, 4] = layer.UnitWeight;
						val3.Cells[num, 5] = layer.LoadFactor;
						val3.Cells[num, 6] = layer.Load;
						val3.Cells[num, 7] = layer.DesignLoad;
						val3.Cells[num, 3].NumberFormat = ((layer.Thickness <= 0.0) ? "@" : "#,##0");
						val3.Cells[num, 4].NumberFormat = "#,##0.0";
						val3.Cells[num, 5].NumberFormat = "0.0";
						val3.Cells[num, 6].NumberFormat = "0.00";
						val3.Cells[num, 7].NumberFormat = "0.00";
						val3.Cells[num, 1].HorizontalAlignment = -4108;
						val3.Cells[num, 3].HorizontalAlignment = -4108;
						val3.Cells[num, 4].HorizontalAlignment = -4108;
						val3.Cells[num, 5].HorizontalAlignment = -4108;
						val3.Cells[num, 6].HorizontalAlignment = -4108;
						val3.Cells[num, 7].HorizontalAlignment = -4108;
						val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]).Borders.LineStyle = 1;
						num++;
					}
					double num4 = sEBBMV34KKM.Layers.Sum((FloorLoadLayer l) => l.Load);
					double num5 = sEBBMV34KKM.Layers.Sum((FloorLoadLayer l) => l.DesignLoad);
					val3.Cells[num, 2] = "Tổng tải trọng phân bố trên sàn";
					val3.Cells[num, 6] = num4;
					val3.Cells[num, 7] = num5;
					val3.Cells[num, 6].NumberFormat = "0.00";
					val3.Cells[num, 7].NumberFormat = "0.00";
					dynamic val6 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]);
					val6.Font.Bold = true;
					val6.Font.Name = "Times New Roman";
					val6.Interior.Color = 16640473;
					val6.Borders.LineStyle = 1;
					val3.Range(val3.Cells[num, 1], val3.Cells[num, 5]).Merge();
					val3.Cells[num, 1].HorizontalAlignment = -4108;
					num++;
					LiveLoadConfig liveLoadConfig2 = null;
					if (liveConfigs != null && !string.IsNullOrEmpty(sEBBMV34KKM.AssociatedLiveLoadName))
					{
						liveLoadConfig2 = liveConfigs.FirstOrDefault((LiveLoadConfig x) => x.TenCongNang == sEBBMV34KKM.AssociatedLiveLoadName);
					}
					val3.Cells[num, 1] = "* Hoạt Tải (Tải trọng tạm thời):";
					val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]).Merge();
					val3.Cells[num, 1].Font.Italic = true;
					val3.Cells[num, 1].Font.Name = "Times New Roman";
					num++;
					string[] array2 = new string[7] { "STT", "Phân loại", "", "qk,t\n(kN/m²)", "γf", "h", "qd,t\n(kN/m²)" };
					for (int num6 = 0; num6 < array2.Length; num6++)
					{
						val3.Cells[num, num6 + 1] = array2[num6];
					}
					val3.Range(val3.Cells[num, 2], val3.Cells[num, 3]).Merge();
					dynamic val7 = val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]);
					val7.Font.Bold = true;
					val7.Font.Name = "Times New Roman";
					val7.Interior.Color = 15462878;
					val7.HorizontalAlignment = -4108;
					val7.VerticalAlignment = -4108;
					val7.WrapText = true;
					val7.RowHeight = 30;
					val7.Borders.LineStyle = 1;
					num++;
					if (liveLoadConfig2 == null)
					{
						val3.Cells[num, 1] = 1;
						val3.Cells[num, 2] = "(Chưa gán hoạt tải)";
						val3.Range(val3.Cells[num, 2], val3.Cells[num, 7]).Merge();
					}
					else
					{
						double num7 = liveLoadConfig2.GiaTriTieuChuan * liveLoadConfig2.HeSoVuotTai;
						val3.Cells[num, 1] = 1;
						val3.Cells[num, 2] = liveLoadConfig2.TenCongNang;
						val3.Range(val3.Cells[num, 2], val3.Cells[num, 3]).Merge();
						val3.Cells[num, 4] = liveLoadConfig2.GiaTriTieuChuan;
						val3.Cells[num, 5] = liveLoadConfig2.HeSoVuotTai;
						val3.Cells[num, 6] = "-";
						val3.Cells[num, 7] = num7;
						val3.Cells[num, 4].NumberFormat = "0.00";
						val3.Cells[num, 5].NumberFormat = "0.00";
						val3.Cells[num, 7].NumberFormat = "0.00";
						val3.Cells[num, 4].HorizontalAlignment = -4108;
						val3.Cells[num, 5].HorizontalAlignment = -4108;
						val3.Cells[num, 6].HorizontalAlignment = -4108;
						val3.Cells[num, 7].HorizontalAlignment = -4108;
					}
					val3.Cells[num, 1].HorizontalAlignment = -4108;
					val3.Range(val3.Cells[num, 1], val3.Cells[num, 7]).Borders.LineStyle = 1;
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
}
