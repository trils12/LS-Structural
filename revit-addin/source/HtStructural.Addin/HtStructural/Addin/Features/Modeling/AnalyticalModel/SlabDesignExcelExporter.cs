using System;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal class SlabDesignExcelExporter
{
	private static object hKHYJbQpiT9jKZtZAYbl;

	public static void YjG9h5dlEUH(object object_1, SlabMaterial slabMaterial_0, SlabDetailingConfig slabDetailingConfig_0, ObservableCollection<SlabSummaryRow> observableCollection_0)
	{
		if (observableCollection_0 == null || observableCollection_0.Count == 0)
		{
			MessageBox.Show("Không có dữ liệu để xuất Excel.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Excel Files|*.xlsx",
			Title = "Lưu Thuyết Minh Thiết Kế Sàn",
			FileName = $"ThuyetMinhSan_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		string fileName = saveFileDialog.FileName;
		Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
		if (!(typeFromProgID == null))
		{
			dynamic val = null;
			dynamic val2 = null;
			dynamic val3 = null;
			try
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				val3 = val2.Sheets[1];
				val3.Name = "TinhSan";
				val3.Cells.Font.Name = "Arial";
				val3.Cells.Font.Size = 10;
				val3.PageSetup.Orientation = 2;
				val3.PageSetup.Zoom = false;
				val3.PageSetup.FitToPagesWide = 1;
				val3.PageSetup.FitToPagesTall = false;
				val3.Range["A1:V1"].Merge();
				val3.Range["A2:V2"].Merge();
				val3.Cells[1, 1].Value2 = "PHỤ LỤC TÍNH TOÁN";
				val3.Cells[2, 1].Value2 = "THIẾT KẾ SÀN";
				dynamic val4 = val3.Range["A1:V2"];
				val4.Font.Bold = true;
				val4.Font.Size = 14;
				val4.Font.Color = ColorTranslator.ToOle(Color.Blue);
				val4.HorizontalAlignment = -4108;
				val4.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
				Enum.TryParse<ConcreteGrade>(slabMaterial_0.ConcreteGrade, out var result);
				ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(result);
				string text = slabMaterial_0.SteelGradeMain.Replace("-", "");
				if (text == "CB240T")
				{
					text = "CB240T";
				}
				Enum.TryParse<RebarGrade>(text, out var result2);
				RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(result2);
				string text2 = slabMaterial_0.SteelGradeSub.Replace("-", "");
				if (text2 == "CB240T")
				{
					text2 = "CB240T";
				}
				Enum.TryParse<RebarGrade>(text2, out var result3);
				RebarProperties b05F6bjIu0jYBC0XB7u4 = MaterialPropertyTables.yBfjIkkTI0I(result3);
				val3.Cells[4, 1].Value2 = "1.Vật liệu";
				val3.Cells[4, 1].Font.Bold = true;
				val3.Cells[5, 2].Value2 = "*Bê tông :";
				val3.Cells[5, 2].Font.Bold = true;
				val3.Cells[5, 4].Value2 = slabMaterial_0.ConcreteGrade;
				val3.Cells[5, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
				val3.Cells[5, 4].Font.Bold = true;
				val3.Cells[5, 6].Value2 = "Rb =";
				val3.Cells[5, 7].Value2 = Math.Round(concrete.Rb, 1);
				val3.Cells[5, 8].Value2 = "MPa";
				val3.Cells[6, 6].Value2 = "Rbt =";
				val3.Cells[6, 7].Value2 = Math.Round(concrete.Rbt, 2);
				val3.Cells[6, 8].Value2 = "MPa";
				val3.Cells[7, 6].Value2 = "Rb,ser =";
				val3.Cells[7, 7].Value2 = Math.Round(concrete.Rbn, 2);
				val3.Cells[7, 8].Value2 = "MPa";
				val3.Cells[5, 10].Value2 = "Eb =";
				val3.Cells[5, 11].Value2 = Math.Round(concrete.Eb, 0);
				val3.Cells[5, 12].Value2 = "MPa";
				val3.Cells[6, 10].Value2 = "γb =";
				val3.Cells[6, 11].Value2 = slabMaterial_0.GammaB;
				val3.Cells[9, 2].Value2 = "*Cốt thép :";
				val3.Cells[9, 2].Font.Bold = true;
				val3.Cells[9, 3].Value2 = "φ ≥10";
				val3.Cells[9, 4].Value2 = slabMaterial_0.SteelGradeMain;
				val3.Cells[9, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
				val3.Cells[9, 4].Font.Bold = true;
				val3.Cells[9, 6].Value2 = "Rs =";
				val3.Cells[9, 7].Value2 = Math.Round(b05F6bjIu0jYBC0XB7u3.Rs, 0);
				val3.Cells[9, 8].Value2 = "MPa";
				val3.Cells[9, 10].Value2 = "Rsc =";
				val3.Cells[9, 11].Value2 = Math.Round(b05F6bjIu0jYBC0XB7u3.Rsc, 0);
				val3.Cells[9, 12].Value2 = "MPa";
				val3.Cells[9, 13].Value2 = "Rsw =";
				val3.Cells[9, 14].Value2 = Math.Round(b05F6bjIu0jYBC0XB7u3.Rsw, 0);
				val3.Cells[9, 15].Value2 = "MPa";
				val3.Cells[9, 17].Value2 = "Es =";
				val3.Cells[9, 18].Value2 = Math.Round(b05F6bjIu0jYBC0XB7u3.Es, 0);
				val3.Cells[9, 19].Value2 = "MPa";
				val3.Cells[10, 3].Value2 = "φ <10";
				val3.Cells[10, 4].Value2 = slabMaterial_0.SteelGradeSub;
				val3.Cells[10, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
				val3.Cells[10, 4].Font.Bold = true;
				val3.Cells[10, 6].Value2 = "Rs =";
				val3.Cells[10, 7].Value2 = Math.Round(b05F6bjIu0jYBC0XB7u4.Rs, 0);
				val3.Cells[10, 8].Value2 = "MPa";
				val3.Cells[10, 10].Value2 = "Rsc =";
				val3.Cells[10, 11].Value2 = Math.Round(b05F6bjIu0jYBC0XB7u4.Rsc, 0);
				val3.Cells[10, 12].Value2 = "MPa";
				val3.Cells[10, 13].Value2 = "Rsw =";
				val3.Cells[10, 14].Value2 = Math.Round(b05F6bjIu0jYBC0XB7u4.Rsw, 0);
				val3.Cells[10, 15].Value2 = "MPa";
				val3.Cells[10, 17].Value2 = "Es =";
				val3.Cells[10, 18].Value2 = Math.Round(b05F6bjIu0jYBC0XB7u4.Es, 0);
				val3.Cells[10, 19].Value2 = "MPa";
				val3.Cells[12, 2].Value2 = "*Môi trường :";
				val3.Cells[12, 2].Font.Bold = true;
				val3.Cells[12, 4].Value2 = slabDetailingConfig_0.Humidity;
				val3.Cells[12, 4].Font.Color = ColorTranslator.ToOle(Color.Blue);
				val3.Cells[12, 4].Font.Bold = true;
				val3.Cells[13, 2].Value2 = "*Vết nứt :";
				val3.Cells[13, 2].Font.Bold = true;
				val3.Cells[12, 6].Value2 = "εb1,red =";
				val3.Cells[12, 7].Value2 = 0.0015;
				val3.Cells[12, 8].Value2 = "(ngắn hạn)";
				val3.Cells[12, 10].Value2 = "εb1,red =";
				val3.Cells[12, 11].Value2 = 0.0028;
				val3.Cells[12, 12].Value2 = "(dài hạn)";
				val3.Cells[12, 14].Value2 = "φb =";
				val3.Cells[12, 15].Value2 = 2.5;
				val3.Cells[13, 6].Value2 = "acrc1 =";
				val3.Cells[13, 7].Value2 = slabDetailingConfig_0.CrackLimitShort;
				val3.Cells[13, 7].Font.Color = ColorTranslator.ToOle(Color.Blue);
				val3.Cells[13, 8].Value2 = "(ngắn hạn)";
				val3.Cells[13, 10].Value2 = "acrc2 =";
				val3.Cells[13, 11].Value2 = slabDetailingConfig_0.CrackLimitLong;
				val3.Cells[13, 11].Font.Color = ColorTranslator.ToOle(Color.Blue);
				val3.Cells[13, 12].Value2 = "(dài hạn)";
				string[] array = new string[9] { "G5:G7", "K5:K6", "G9:G10", "K9:K10", "N9:N10", "R9:R10", "G12:G13", "K12:K13", "O12" };
				foreach (string text3 in array)
				{
					val3.Range[text3].Borders.LineStyle = 2;
					val3.Range[text3].HorizontalAlignment = -4108;
				}
				int num = 15;
				string[] array2 = new string[22]
				{
					"Tên tầng", "Combo", "Strip ID", "Tiết diện", "", "Trọng tâm", "", "Thép lớp trên", "", "",
					"", "", "Thép lớp dưới", "", "", "", "", "Kiểm tra vết nứt", "", "",
					"", ""
				};
				string[] array3 = new string[22]
				{
					"", "", "", "b", "hs", "aTop", "aBot", "MTop", "AsTop", "Bố trí thép",
					"AschTop", "Fs", "MBot", "AsBot", "Bố trí thép", "AschBot", "Fs", "Mnh", "Mdh", "acrcnh",
					"acrcdh", "Check"
				};
				string[] array4 = new string[22]
				{
					"",
					"",
					"",
					"mm",
					"mm",
					"mm",
					"mm",
					"kNm",
					"mm²",
					"-",
					"mm²",
					"-",
					"kNm",
					"mm²",
					"-",
					"mm²",
					"-",
					"kNm",
					"kNm",
					slabDetailingConfig_0.CrackLimitShort.ToString(),
					slabDetailingConfig_0.CrackLimitLong.ToString(),
					"-"
				};
				for (int j = 1; j <= 22; j++)
				{
					val3.Cells[num, j].Value2 = array2[j - 1];
					val3.Cells[num + 1, j].Value2 = array3[j - 1];
					val3.Cells[num + 2, j].Value2 = array4[j - 1];
				}
				val3.Cells[num + 1, 6].Characters(2, 3).Font.Superscript = true;
				val3.Cells[num + 1, 7].Characters(2, 3).Font.Superscript = true;
				val3.Cells[num + 1, 8].Characters(2, 3).Font.Superscript = true;
				val3.Cells[num + 1, 9].Characters(3, 3).Font.Superscript = true;
				val3.Cells[num + 1, 11].Characters(4, 3).Font.Superscript = true;
				val3.Cells[num + 1, 13].Characters(2, 3).Font.Superscript = true;
				val3.Cells[num + 1, 14].Characters(3, 3).Font.Superscript = true;
				val3.Cells[num + 1, 16].Characters(4, 3).Font.Superscript = true;
				val3.Cells[num + 1, 18].Characters(2, 2).Font.Superscript = true;
				val3.Cells[num + 1, 19].Characters(2, 2).Font.Superscript = true;
				val3.Cells[num + 1, 20].Characters(5, 2).Font.Superscript = true;
				val3.Cells[num + 1, 21].Characters(5, 2).Font.Superscript = true;
				val3.Cells[num + 2, 9].Characters(3, 1).Font.Superscript = true;
				val3.Cells[num + 2, 11].Characters(3, 1).Font.Superscript = true;
				val3.Cells[num + 2, 14].Characters(3, 1).Font.Superscript = true;
				val3.Cells[num + 2, 16].Characters(3, 1).Font.Superscript = true;
				val3.Range[val3.Cells[num, 1], val3.Cells[num + 2, 1]].Merge();
				val3.Range[val3.Cells[num, 2], val3.Cells[num + 2, 2]].Merge();
				val3.Range[val3.Cells[num, 3], val3.Cells[num + 2, 3]].Merge();
				val3.Range[val3.Cells[num, 4], val3.Cells[num, 5]].Merge();
				val3.Range[val3.Cells[num, 6], val3.Cells[num, 7]].Merge();
				val3.Range[val3.Cells[num, 8], val3.Cells[num, 12]].Merge();
				val3.Range[val3.Cells[num, 13], val3.Cells[num, 17]].Merge();
				val3.Range[val3.Cells[num, 18], val3.Cells[num, 22]].Merge();
				dynamic val5 = val3.Range[val3.Cells[num, 1], val3.Cells[num + 2, 22]];
				val5.Font.Bold = true;
				val5.HorizontalAlignment = -4108;
				val5.VerticalAlignment = -4108;
				val5.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(226, 239, 218));
				val5.Borders.LineStyle = 1;
				val3.Cells[num + 2, 20].Font.Color = ColorTranslator.ToOle(Color.Red);
				val3.Cells[num + 2, 21].Font.Color = ColorTranslator.ToOle(Color.Red);
				int num2 = num + 3;
				int count = observableCollection_0.Count;
				int num3 = 22;
				object[,] array5 = new object[count, 22];
				int num4 = 0;
				foreach (SlabSummaryRow item in observableCollection_0)
				{
					array5[num4, 0] = item.StoryName;
					array5[num4, 1] = item.ComboName;
					array5[num4, 2] = item.StripName;
					array5[num4, 3] = item.Width_b * 1000.0;
					array5[num4, 4] = item.Thickness_hs;
					array5[num4, 5] = item.a_Top;
					array5[num4, 6] = item.a_Bot;
					array5[num4, 7] = ((Math.Abs(item.M_Top) <= 0.0) ? "" : ((object)Math.Abs(item.M_Top)));
					array5[num4, 8] = ((Math.Round(item.AsReq_Top, 0) <= 0.0) ? "" : ((object)Math.Round(item.AsReq_Top, 0)));
					array5[num4, 9] = item.RebarLayout_Top;
					array5[num4, 10] = ((Math.Round(item.AsProv_Top, 0) <= 0.0) ? "" : ((object)Math.Round(item.AsProv_Top, 0)));
					array5[num4, 11] = ((!(item.Fs_Top == "-")) ? item.Fs_Top : "");
					array5[num4, 12] = ((Math.Abs(item.M_Bot) <= 0.0) ? "" : ((object)Math.Abs(item.M_Bot)));
					array5[num4, 13] = ((Math.Round(item.AsReq_Bot, 0) <= 0.0) ? "" : ((object)Math.Round(item.AsReq_Bot, 0)));
					array5[num4, 14] = item.RebarLayout_Bot;
					array5[num4, 15] = ((Math.Round(item.AsProv_Bot, 0) <= 0.0) ? "" : ((object)Math.Round(item.AsProv_Bot, 0)));
					array5[num4, 16] = ((!(item.Fs_Bot == "-")) ? item.Fs_Bot : "");
					array5[num4, 17] = ((item.M_Short <= 0.0) ? "" : ((object)item.M_Short));
					array5[num4, 18] = ((item.M_Long <= 0.0) ? "" : ((object)item.M_Long));
					double num5 = ((!double.TryParse(item.a_crc_Short, out var result4)) ? 0.0 : result4);
					array5[num4, 19] = ((num5 <= 0.0) ? "" : ((object)num5));
					double num6 = ((!double.TryParse(item.a_crc_Long, out var result5)) ? 0.0 : result5);
					array5[num4, 20] = ((num6 <= 0.0) ? "" : ((object)num6));
					ref object reference = ref array5[num4, 21];
					string text4;
					if (item.CrackCheckStatus == "ĐẠT")
					{
						text4 = "OK";
					}
					else
					{
						text4 = ((!(item.CrackCheckStatus == "KHÔNG ĐẠT")) ? "" : "NOT");
					}
					reference = text4;
					num4++;
				}
				dynamic val6 = val3.Range[val3.Cells[num2, 1], val3.Cells[num2 + count - 1, num3]];
				val6.Value2 = array5;
				val6.HorizontalAlignment = -4108;
				val6.VerticalAlignment = -4108;
				val6.Borders.LineStyle = 2;
				val6.BorderAround(1, 2);
				val3.Range[val3.Cells[num, 3], val3.Cells[num2 + count - 1, 3]].Borders[10].LineStyle = 1;
				val3.Range[val3.Cells[num, 5], val3.Cells[num2 + count - 1, 5]].Borders[10].LineStyle = 1;
				val3.Range[val3.Cells[num, 7], val3.Cells[num2 + count - 1, 7]].Borders[10].LineStyle = 1;
				val3.Range[val3.Cells[num, 12], val3.Cells[num2 + count - 1, 12]].Borders[10].LineStyle = 1;
				val3.Range[val3.Cells[num, 17], val3.Cells[num2 + count - 1, 17]].Borders[10].LineStyle = 1;
				val3.Range[val3.Cells[num2, 6], val3.Cells[num2 + count - 1, 7]].Font.Color = ColorTranslator.ToOle(Color.Blue);
				val3.Range[val3.Cells[num2, 8], val3.Cells[num2 + count - 1, 8]].Font.Color = ColorTranslator.ToOle(Color.Blue);
				dynamic val7 = val3.Range[val3.Cells[num2, 10], val3.Cells[num2 + count - 1, 10]];
				val7.Font.Color = ColorTranslator.ToOle(Color.Blue);
				val7.Font.Bold = true;
				val3.Range[val3.Cells[num2, 13], val3.Cells[num2 + count - 1, 13]].Font.Color = ColorTranslator.ToOle(Color.Blue);
				dynamic val8 = val3.Range[val3.Cells[num2, 15], val3.Cells[num2 + count - 1, 15]];
				val8.Font.Color = ColorTranslator.ToOle(Color.Blue);
				val8.Font.Bold = true;
				val3.Range[val3.Cells[num2, 20], val3.Cells[num2 + count - 1, 21]].Font.Color = ColorTranslator.ToOle(Color.Red);
				num4 = 0;
				int num7 = ColorTranslator.ToOle(Color.FromArgb(242, 242, 242));
				int num8 = ColorTranslator.ToOle(Color.Green);
				int num9 = ColorTranslator.ToOle(Color.Red);
				foreach (SlabSummaryRow item2 in observableCollection_0)
				{
					int num10 = num2 + num4;
					if (num4 % 2 == 1)
					{
						dynamic val9 = val3.Range[val3.Cells[num10, 1], val3.Cells[num10, num3]];
						val9.Interior.Color = num7;
					}
					if (item2.Fs_Top != "-")
					{
						val3.Cells[num10, 12].Font.Color = ((!item2.IsFsTopOk) ? num9 : num8);
					}
					if (item2.Fs_Bot != "-")
					{
						val3.Cells[num10, 17].Font.Color = ((!item2.IsFsBotOk) ? num9 : num8);
					}
					if (item2.CrackCheckStatus == "ĐẠT" || item2.CrackCheckStatus == "KHÔNG ĐẠT")
					{
						val3.Cells[num10, 22].Font.Color = ((!(item2.CrackCheckStatus == "ĐẠT")) ? num9 : num8);
					}
					num4++;
				}
				val3.Columns.AutoFit();
				val3.Columns[2].ColumnWidth = 8;
				val3.Columns[3].ColumnWidth = 10;
				val3.Columns[10].ColumnWidth = 18;
				val3.Columns[15].ColumnWidth = 18;
				val2.SaveAs(fileName, 51);
				MessageBox.Show("Đã xuất file Excel tính toán Sàn thành công: " + fileName, "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			finally
			{
				try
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
		}
		MessageBox.Show("Không tìm thấy Microsoft Excel trên máy tính này.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
	}

	internal static bool jFi1UwQpe0SwwAyNK8P1()
	{
		return hKHYJbQpiT9jKZtZAYbl == null;
	}
}
