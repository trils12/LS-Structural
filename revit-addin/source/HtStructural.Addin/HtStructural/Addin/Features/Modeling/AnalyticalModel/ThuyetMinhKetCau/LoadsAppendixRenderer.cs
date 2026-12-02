using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public static class LoadsAppendixRenderer
{
	internal static object rArUGt6BRYZXTKW0x9hP;

	public static string KJYm2lmYhve(LoadsSectionData loadsSectionData_0, EtabsReportConnector etabsReportConnector_0, string string_0 = null, ReportProjectInfo reportProjectInfo_0 = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ReportHtmlHelper.H2("Phụ lục 01", "TẢI TRỌNG VÀ TÁC ĐỘNG"));
		stringBuilder.AppendLine("<h3>1.1 TĨNH TẢI</h3>");
		string value = vQhm2jfvrks(reportProjectInfo_0, "PL01_Tuong", out var bool_);
		if (bool_ && !string.IsNullOrEmpty(value))
		{
			stringBuilder.AppendLine("<div class=\"landscape-section\" style=\"width: 100%;\">");
		}
		stringBuilder.AppendLine("<h4>a. Tải Tường</h4>");
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.AppendLine("<p><i>(Dữ liệu hệ số vượt tải và cấu tạo các lớp vật liệu phân bổ được trình bày chi tiết bên dưới)</i></p>");
			stringBuilder.AppendLine(value);
		}
		else
		{
			stringBuilder.AppendLine("<p>Tải tường được tính toán và qui đổi thành tải phân bố đều trên 1m dài dầm:</p>");
			stringBuilder.AppendLine("<div class=\"formula\">q<sub>tường</sub> = γ · b · H · 0.95 (kN/m)</div>");
			stringBuilder.AppendLine("<p class=\"note\">Hệ số 0.95 kể đến trừ lỗ cửa sổ ~5%.</p>");
			stringBuilder.AppendLine("<table class=\"p6-table\">");
			stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("STT", "Loại tường", "b (m)", "γ (kN/m³)", "H (m)", "q (kN/m)"));
			int num = 1;
			foreach (WallLoadItem item in loadsSectionData_0.DanhSachTaiTuong)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(83, 6, stringBuilder2);
				handler.AppendLiteral("<tr><td>");
				handler.AppendFormatted(num++);
				handler.AppendLiteral("</td><td class=\"left\">");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item.LoaiTuong));
				handler.AppendLiteral("</td>");
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.ChieuDay, "F2");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item.GammaTuong, "F1");
				handler.AppendLiteral("</td>");
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item.ChieuCaoTang, "F2");
				handler.AppendLiteral("</td><td><b>");
				handler.AppendFormatted(item.TaiPhanBo, "F2");
				handler.AppendLiteral("</b></td></tr>");
				stringBuilder3.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</table>");
		}
		if (bool_ && !string.IsNullOrEmpty(value))
		{
			stringBuilder.AppendLine("</div>");
		}
		string value2 = vQhm2jfvrks(reportProjectInfo_0, "PL01_San", out var bool_2);
		if (bool_2 && !string.IsNullOrEmpty(value2))
		{
			stringBuilder.AppendLine("<div class=\"landscape-section\" style=\"width: 100%;\">");
		}
		stringBuilder.AppendLine("<h4>b. Tải Sàn</h4>");
		stringBuilder.AppendLine("<p>Tải trọng sàn tĩnh tải hoàn thiện định mức (Đã bao gồm Hoạt Tải theo chức năng TCVN 2737:2023 nếu có):</p>");
		if (string.IsNullOrEmpty(value2))
		{
			stringBuilder.AppendLine("<table class=\"p6-table\">");
			stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("STT", "Khu vực / Công năng", "Tĩnh tải HT (kN/m²)", "Hoạt tải tc. (kN/m²)", "Tổng tt (kN/m²)"));
			int num2 = 1;
			foreach (ThuyetMinhKetCauFloorLoadItem item2 in loadsSectionData_0.DanhSachTaiSan)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(74, 5, stringBuilder2);
				handler.AppendLiteral("<tr><td>");
				handler.AppendFormatted(num2++);
				handler.AppendLiteral("</td><td class=\"left\">");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item2.KhuVuc));
				handler.AppendLiteral("</td>");
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item2.TinhTaiHoanThien, "F2");
				handler.AppendLiteral("</td>");
				handler.AppendLiteral("<td>");
				handler.AppendFormatted(item2.HoatTai, "F2");
				handler.AppendLiteral("</td>");
				handler.AppendLiteral("<td><b>");
				handler.AppendFormatted(item2.TongTinhTai, "F2");
				handler.AppendLiteral("</b></td></tr>");
				stringBuilder4.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</table>");
			stringBuilder.AppendLine("<p class=\"note\">Tổng tải tính toán = g_ht×(1.1~1.2) + p×1.3 (lấy theo hệ số độ tin cậy TCVN 2737:2023).</p>");
		}
		else
		{
			stringBuilder.AppendLine(value2);
		}
		if (bool_2 && !string.IsNullOrEmpty(value2))
		{
			stringBuilder.AppendLine("</div>");
		}
		stringBuilder.AppendLine("<h3>1.2 TẢI TRỌNG TẠM THỜI</h3>");
		string value3 = vQhm2jfvrks(reportProjectInfo_0, "PL01_Gio", out var bool_3);
		if (bool_3 && !string.IsNullOrEmpty(value3))
		{
			stringBuilder.AppendLine("<div class=\"landscape-section\" style=\"width: 100%;\">");
		}
		stringBuilder.AppendLine("<h4>a. Tải Gió (TCVN 2737:2023)</h4>");
		if (!string.IsNullOrEmpty(value3))
		{
			stringBuilder.AppendLine("<p><i>(Dữ liệu hệ số động lực học và áp lực gió các tầng tự động)</i></p>");
			stringBuilder.AppendLine(value3);
		}
		else
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(104, 3, stringBuilder2);
			handler.AppendLiteral("<p><b>Vùng gió:</b> ");
			handler.AppendFormatted(loadsSectionData_0.VungGio);
			handler.AppendLiteral(" &nbsp;|&nbsp; <b>W<sub>3s,10</sub></b> = ");
			handler.AppendFormatted(loadsSectionData_0.W0, "F2");
			handler.AppendLiteral(" kN/m² &nbsp;|&nbsp; <b>Địa hình:</b> ");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(loadsSectionData_0.DangDiaChinh));
			handler.AppendLiteral("</p>");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(130, 3, stringBuilder2);
			handler.AppendLiteral("<p><b>Chiều cao công trình:</b> H = ");
			handler.AppendFormatted(loadsSectionData_0.ChieuCaoCongTrinh, "F1");
			handler.AppendLiteral(" m &nbsp;|&nbsp; <b>Hệ số khí động:</b> C<sub>pe</sub> = ");
			handler.AppendFormatted(loadsSectionData_0.Cd, "F2");
			handler.AppendLiteral(" (đón), C<sub>pe</sub> = ");
			handler.AppendFormatted(loadsSectionData_0.Ce, "F2");
			handler.AppendLiteral(" (khuất)</p>");
			stringBuilder6.AppendLine(ref handler);
			List<WindPressureResult> list = omlm2xP04GC(loadsSectionData_0);
			loadsSectionData_0.KetQuaGio.Clear();
			foreach (WindPressureResult item3 in list)
			{
				loadsSectionData_0.KetQuaGio.Add(item3);
			}
			stringBuilder.AppendLine("<table class=\"p6-table\">");
			stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("Cao độ z (m)", "k(z)", "W<sub>d</sub> = W<sub>3s,10</sub>·k·C<sub>pe,đón</sub>", "W<sub>e</sub> = W<sub>3s,10</sub>·k·C<sub>pe,khuất</sub>"));
			foreach (WindPressureResult item4 in list)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(45, 4, stringBuilder2);
				handler.AppendLiteral("<tr><td>");
				handler.AppendFormatted(item4.CaoDo, "F1");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item4.Kz, "F3");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item4.Wd, "F3");
				handler.AppendLiteral("</td><td>");
				handler.AppendFormatted(item4.We, "F3");
				handler.AppendLiteral("</td></tr>");
				stringBuilder7.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("</table>");
		}
		if (bool_3 && !string.IsNullOrEmpty(value3))
		{
			stringBuilder.AppendLine("</div>");
		}
		if (loadsSectionData_0.CoTaiDongDat)
		{
			stringBuilder.AppendLine("<h4>b. Tải Động Đất (TCVN 9386:2012)</h4>");
			stringBuilder.AppendLine("<p>Tải trọng động đất được xác định theo phương pháp phổ phản ứng. Các thông số đầu vào theo hồ sơ khảo sát địa chấn khu vực.</p>");
			if (etabsReportConnector_0 != null && etabsReportConnector_0.IsConnected)
			{
				CsiApiAssemblyResolver.Dq7MaVQPbYH();
				z0Hm29aW8y0(etabsReportConnector_0, stringBuilder);
			}
			else
			{
				stringBuilder.AppendLine("<p class=\"note\">Chưa kết nối ETABS để xuất kết quả động đất tự động.</p>");
			}
		}
		stringBuilder.AppendLine(ReportHtmlHelper.RUBm6tHX05d("pl02"));
		stringBuilder.AppendLine(ReportHtmlHelper.H2("Phụ lục 02", "DỮ LIỆU ĐẦU VÀO PHÂN TÍCH KẾT CẤU (TỔ HỢP TẢI TRỌNG)"));
		bqOm2N0oKum(stringBuilder, loadsSectionData_0, etabsReportConnector_0);
		return stringBuilder.ToString();
	}

	public static string n1um2MZpfb5(ReportProjectInfo reportProjectInfo_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = vQhm2jfvrks(reportProjectInfo_0, "PL04_Cot", out var bool_);
		string value2 = vQhm2jfvrks(reportProjectInfo_0, "PL04_Dam", out var bool_2);
		string value3 = vQhm2jfvrks(reportProjectInfo_0, "PL04_NutVong", out var bool_3);
		if (!string.IsNullOrEmpty(value) || !string.IsNullOrEmpty(value2) || !string.IsNullOrEmpty(value3))
		{
			stringBuilder.AppendLine(ReportHtmlHelper.H2("Phụ lục 04", "TÍNH TOÁN THIẾT KẾ THÉP CỘT - DẦM"));
			if (!string.IsNullOrEmpty(value))
			{
				if (bool_)
				{
					stringBuilder.AppendLine("<div class=\"landscape-section\" style=\"width: 100%;\">");
				}
				stringBuilder.AppendLine("<h3>4.1 TÍNH TOÁN THIẾT KẾ THÉP CỘT</h3>");
				stringBuilder.AppendLine(value);
				if (bool_)
				{
					stringBuilder.AppendLine("</div>");
				}
			}
			if (!string.IsNullOrEmpty(value2))
			{
				if (bool_2)
				{
					stringBuilder.AppendLine("<div class=\"landscape-section\" style=\"width: 100%;\">");
				}
				stringBuilder.AppendLine("<h3>4.2 TÍNH TOÁN THIẾT KẾ THÉP DẦM</h3>");
				stringBuilder.AppendLine(value2);
				if (bool_2)
				{
					stringBuilder.AppendLine("</div>");
				}
			}
			if (!string.IsNullOrEmpty(value3))
			{
				if (bool_3)
				{
					stringBuilder.AppendLine("<div class=\"landscape-section\" style=\"width: 100%;\">");
				}
				stringBuilder.AppendLine("<h3>4.3 KIỂM TRA NỨT - VÕNG DẦM ĐIỂN HÌNH</h3>");
				stringBuilder.AppendLine(value3);
				if (bool_3)
				{
					stringBuilder.AppendLine("</div>");
				}
			}
		}
		string value4 = vQhm2jfvrks(reportProjectInfo_0, "PL05_Mong", out var bool_4);
		if (!string.IsNullOrEmpty(value4))
		{
			stringBuilder.AppendLine(ReportHtmlHelper.RUBm6tHX05d("pl05"));
			stringBuilder.AppendLine(ReportHtmlHelper.H2("Phụ lục 05", "TÍNH TOÁN THIẾT KẾ MÓNG"));
			if (bool_4)
			{
				stringBuilder.AppendLine("<div class=\"landscape-section\" style=\"width: 100%;\">");
			}
			stringBuilder.AppendLine(value4);
			if (bool_4)
			{
				stringBuilder.AppendLine("</div>");
			}
		}
		string value5 = vQhm2jfvrks(reportProjectInfo_0, "PL06_San", out var bool_5);
		if (!string.IsNullOrEmpty(value5))
		{
			stringBuilder.AppendLine(ReportHtmlHelper.RUBm6tHX05d("pl06"));
			stringBuilder.AppendLine(ReportHtmlHelper.H2("Phụ lục 06", "TÍNH TOÁN THIẾT KẾ THÉP SÀN"));
			if (bool_5)
			{
				stringBuilder.AppendLine("<div class=\"landscape-section\" style=\"width: 100%;\">");
			}
			stringBuilder.AppendLine(value5);
			if (bool_5)
			{
				stringBuilder.AppendLine("</div>");
			}
		}
		return stringBuilder.ToString();
	}

	private static void z0Hm29aW8y0(EtabsReportConnector etabsReportConnector_0, object object_1)
	{
		try
		{
			if (etabsReportConnector_0.gBEm6WbVh27() == null)
			{
			}
		}
		catch
		{
		}
	}

	private static List<WindPressureResult> omlm2xP04GC(LoadsSectionData loadsSectionData_0)
	{
		double[] object_ = new double[14]
		{
			5.0, 10.0, 15.0, 20.0, 30.0, 40.0, 50.0, 60.0, 80.0, 100.0,
			150.0, 200.0, 250.0, 300.0
		};
		double[] array = new double[14]
		{
			1.0, 1.18, 1.29, 1.37, 1.51, 1.57, 1.64, 1.69, 1.79, 1.87,
			2.01, 2.12, 2.22, 2.29
		};
		double[] array2 = new double[14]
		{
			0.67, 0.86, 0.98, 1.1, 1.22, 1.34, 1.42, 1.5, 1.62, 1.71,
			1.89, 2.01, 2.11, 2.21
		};
		double[] array3 = new double[14]
		{
			0.4, 0.53, 0.63, 0.74, 0.88, 1.02, 1.13, 1.22, 1.37, 1.49,
			1.73, 1.9, 2.04, 2.18
		};
		double[] array4 = new double[14]
		{
			0.27, 0.37, 0.44, 0.54, 0.67, 0.79, 0.9, 0.98, 1.13, 1.25,
			1.52, 1.72, 1.89, 2.04
		};
		double[] object_2 = (loadsSectionData_0.DangDiaChinh ?? "B").ToUpper() switch
		{
			"A" => array, 
			"C" => array3, 
			"D" => array4, 
			_ => array2, 
		};
		double chieuCaoCongTrinh = loadsSectionData_0.ChieuCaoCongTrinh;
		double num = ((!(chieuCaoCongTrinh > 20.0)) ? 5 : ((chieuCaoCongTrinh > 60.0) ? 20 : 10));
		List<WindPressureResult> list = new List<WindPressureResult>();
		for (double num2 = num; num2 <= chieuCaoCongTrinh + 0.01; num2 += num)
		{
			double num3 = Math.Min(num2, chieuCaoCongTrinh);
			double num4 = QVUm2mrsYDI(object_, object_2, num3);
			list.Add(new WindPressureResult
			{
				CaoDo = Math.Round(num3, 1),
				Kz = Math.Round(num4, 3),
				Wd = Math.Round(loadsSectionData_0.W0 * num4 * loadsSectionData_0.Cd, 3),
				We = Math.Round(loadsSectionData_0.W0 * num4 * loadsSectionData_0.Ce, 3)
			});
		}
		return list;
	}

	private static double QVUm2mrsYDI(object object_1, object object_2, double double_0)
	{
		if (double_0 > ((double[])object_1)[0])
		{
			if (double_0 < ((double[])object_1)[^1])
			{
				for (int i = 0; i < ((Array)object_1).Length - 1; i++)
				{
					if (!(double_0 < ((double[])object_1)[i]) && double_0 <= ((double[])object_1)[i + 1])
					{
						double num = (double_0 - ((double[])object_1)[i]) / (((double[])object_1)[i + 1] - ((double[])object_1)[i]);
						return ((double[])object_2)[i] + num * (((double[])object_2)[i + 1] - ((double[])object_2)[i]);
					}
				}
				return ((double[])object_2)[^1];
			}
			return ((double[])object_2)[((Array)object_1).Length - 1];
		}
		return ((double[])object_2)[0];
	}

	private static string vQhm2jfvrks(ReportProjectInfo reportProjectInfo_0, string string_0, out bool bool_0)
	{
		bool_0 = false;
		if (reportProjectInfo_0 != null && reportProjectInfo_0.HtmlMappings != null)
		{
			ReportSectionFile reportSectionFile2 = reportProjectInfo_0.HtmlMappings.FirstOrDefault((ReportSectionFile x) => x.SectionId == string_0);
			if (reportSectionFile2 != null && !string.IsNullOrWhiteSpace(reportSectionFile2.FilePath))
			{
				string text = "";
				if (File.Exists(reportSectionFile2.FilePath))
				{
					text = File.ReadAllText(reportSectionFile2.FilePath, Encoding.UTF8);
				}
				if (string.IsNullOrEmpty(text))
				{
					return "";
				}
				bool_0 = reportSectionFile2.IsLandscape;
				string text2 = "";
				int num = text.IndexOf("<style>");
				int num2 = text.IndexOf("</style>");
				if (num >= 0 && num2 > num)
				{
					text2 = text.Substring(num, num2 - num + 8);
					text2 = text2.Replace("table {", ".fragment-container table {").Replace("th, td {", ".fragment-container th, .fragment-container td {").Replace("th {", ".fragment-container th {")
						.Replace("tr:nth-child", ".fragment-container tr:nth-child")
						.Replace("tr.group-end", ".fragment-container tr.group-end")
						.Replace(".info-table", ".fragment-container .info-table");
				}
				string text3 = "";
				int num3 = text.IndexOf("<body>");
				int num4 = text.IndexOf("</body>");
				text3 = ((num3 >= 0 && num4 > num3) ? text.Substring(num3 + 6, num4 - num3 - 6) : text.Replace("<!DOCTYPE html>", "").Replace("<html>", "").Replace("</html>", ""));
				string text4 = "fragment-container";
				text3 = text3.Replace("<div class=\"container\">", "<div class=\"" + text4 + "\" style=\"width: 100%; padding: 0;\">");
				return text2 + "\n" + text3;
			}
			return "";
		}
		return "";
	}

	private static void bqOm2N0oKum(StringBuilder stringBuilder_0, LoadsSectionData loadsSectionData_0, object object_1)
	{
		LoadComboData comboData = loadsSectionData_0.ComboData;
		if (comboData == null || comboData.LoadCases.Count == 0 || comboData.UlsTable == null || comboData.UlsTable.Rows.Count == 0)
		{
			return;
		}
		stringBuilder_0.AppendLine("<div class=\"landscape-section\" style=\"width: 100%;\">");
		stringBuilder_0.AppendLine("<h3>PHỤ LỤC TÍNH TOÁN<br/>TỔ HỢP TẢI TRỌNG</h3>");
		stringBuilder_0.AppendLine("<p style=\"text-align:right; font-size:12px; color:#7f8c8d;\">QCVN 02:2022/BXD, TCVN 2737:2023, TCVN 9386:2012</p>");
		stringBuilder_0.AppendLine("<div style=\"text-align:center; font-size:14px; font-style:italic; margin-bottom:12px; padding:10px; background-color:#f4f6f7; border:1px solid #bdc3c7;\">");
		stringBuilder_0.AppendLine("<span style=\"margin-right:30px;\">C<sub>m</sub> = &gamma;<sub>n</sub> ( &Sigma;&gamma;<sub>f,j</sub> G<sub>k,j</sub> + &Sigma;&gamma;<sub>f,L</sub> &psi;<sub>L,j</sub> Q<sub>k,L,j</sub> + &Sigma;&gamma;<sub>f,m</sub> &psi;<sub>t,m</sub> Q<sub>k,t,m</sub> )</span>");
		stringBuilder_0.AppendLine("<span>C<sub>a</sub> = ( &Sigma;&gamma;<sub>f,j</sub> G<sub>k,j</sub> + &Sigma;&gamma;<sub>f,L</sub> &psi;<sub>L,j</sub> Q<sub>k,L,j</sub> + &Sigma;&gamma;<sub>f,m</sub> &psi;<sub>t,m</sub> Q<sub>k,t,m</sub> ) + A<sub>d</sub></span>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("<h4 style=\"color:#2c3e50;\">1. Thông tin công trình</h4>");
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(54, 1, stringBuilder);
		handler.AppendLiteral("<p>- Cấp hậu quả của công trình: <strong>");
		handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(comboData.CapCongTrinh));
		handler.AppendLiteral("</strong></p>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder_0.AppendLine("<p>- Hệ số tầm quan trọng &gamma;<sub>n</sub>:</p>");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 1, stringBuilder);
		handler.AppendLiteral("<p>&nbsp;&nbsp;+ Khi tính toán theo TTGH-I (ULS): <strong>");
		handler.AppendFormatted(comboData.GammaNUls, "F2");
		handler.AppendLiteral("</strong></p>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder4 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(72, 1, stringBuilder);
		handler.AppendLiteral("<p>&nbsp;&nbsp;+ Khi tính toán theo TTGH-II (SLS): <strong>");
		handler.AppendFormatted(comboData.GammaNSls, "F2");
		handler.AppendLiteral("</strong></p>");
		stringBuilder4.AppendLine(ref handler);
		if (comboData.LoadCases.Count > 0)
		{
			stringBuilder_0.AppendLine("<table style=\"width:100%; border-collapse:collapse; font-size:13px; margin-top:10px;\">");
			stringBuilder_0.AppendLine("<tr><th style=\"background-color:#dce6f1; color:#2c3e50; border:1px solid #bdc3c7; padding:6px;\">Type</th>");
			stringBuilder_0.AppendLine("<th style=\"background-color:#dce6f1; color:#2c3e50; border:1px solid #bdc3c7; padding:6px;\">Case</th>");
			stringBuilder_0.AppendLine("<th style=\"background-color:#dce6f1; color:#2c3e50; border:1px solid #bdc3c7; padding:6px;\">Mô tả</th>");
			stringBuilder_0.AppendLine("<th style=\"background-color:#dce6f1; color:#2c3e50; border:1px solid #bdc3c7; padding:6px;\">Ghi chú</th></tr>");
			Dictionary<string, List<LoadCaseItem>> dictionary = new Dictionary<string, List<LoadCaseItem>>();
			foreach (LoadCaseItem loadCase in comboData.LoadCases)
			{
				string type = loadCase.Type;
				if (!dictionary.ContainsKey(type))
				{
					dictionary[type] = new List<LoadCaseItem>();
				}
				dictionary[type].Add(loadCase);
			}
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>
			{
				{ "G", "Tải trọng thường xuyên, G" },
				{ "QL", "Tải trọng tạm thời dài hạn, Q<sub>L</sub>" },
				{ "Qt", "Tải trọng tạm thời ngắn hạn, Q<sub>t</sub>" },
				{ "A", "Tải trọng đặc biệt, A" }
			};
			foreach (KeyValuePair<string, List<LoadCaseItem>> item in dictionary)
			{
				string key = item.Key;
				List<LoadCaseItem> value = item.Value;
				string value2 = (dictionary2.ContainsKey(key) ? dictionary2[key] : key);
				for (int i = 0; i < value.Count; i++)
				{
					stringBuilder_0.AppendLine("<tr>");
					if (i == 0)
					{
						stringBuilder = stringBuilder_0;
						StringBuilder stringBuilder5 = stringBuilder;
						handler = new StringBuilder.AppendInterpolatedStringHandler(123, 2, stringBuilder);
						handler.AppendLiteral("<td rowspan=\"");
						handler.AppendFormatted(value.Count);
						handler.AppendLiteral("\" style=\"vertical-align:middle; text-align:left; border:1px solid #bdc3c7; padding:4px; font-size:12px;\">");
						handler.AppendFormatted(value2);
						handler.AppendLiteral("</td>");
						stringBuilder5.AppendLine(ref handler);
					}
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder6 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(74, 1, stringBuilder);
					handler.AppendLiteral("<td style=\"border:1px solid #bdc3c7; padding:4px; font-weight:bold;\">");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(value[i].CaseName));
					handler.AppendLiteral("</td>");
					stringBuilder6.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder7 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(73, 1, stringBuilder);
					handler.AppendLiteral("<td style=\"border:1px solid #bdc3c7; padding:4px; text-align:left;\">");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(value[i].Description));
					handler.AppendLiteral("</td>");
					stringBuilder7.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder8 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(107, 1, stringBuilder);
					handler.AppendLiteral("<td style=\"border:1px solid #bdc3c7; padding:4px; text-align:left; font-style:italic; color:#2980b9;\">");
					handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(value[i].Note));
					handler.AppendLiteral("</td>");
					stringBuilder8.AppendLine(ref handler);
					stringBuilder_0.AppendLine("</tr>");
				}
			}
			stringBuilder_0.AppendLine("</table>");
		}
		if (comboData.UlsTable != null && comboData.UlsTable.Rows.Count > 0)
		{
			stringBuilder_0.AppendLine("<h4 style=\"color:#2c3e50;\">2. Tổ hợp tính toán/ Ultimate limit state (TTGH1)</h4>");
			J5Um2ccebVW(stringBuilder_0, comboData.UlsTable, comboData.LoadCases, "ULS", comboData.EnvUlsName);
		}
		if (comboData.SlsTable != null && comboData.SlsTable.Rows.Count > 0)
		{
			stringBuilder_0.AppendLine("<h4 style=\"color:#2c3e50;\">3. Tổ hợp tiêu chuẩn/ Serviceability limit state (TTGH2)</h4>");
			J5Um2ccebVW(stringBuilder_0, comboData.SlsTable, comboData.LoadCases, "SLS", comboData.EnvSlsName);
		}
		stringBuilder_0.AppendLine("</div>");
	}

	private static void J5Um2ccebVW(StringBuilder stringBuilder_0, DataTable dataTable_0, ObservableCollection<LoadCaseItem> observableCollection_0, string string_0, string string_1)
	{
		int count = observableCollection_0.Count;
		stringBuilder_0.AppendLine("<table style=\"width:100%; border-collapse:collapse; font-size:12px; margin-top:8px;\">");
		stringBuilder_0.AppendLine("<tr>");
		stringBuilder_0.AppendLine("<th rowspan=\"2\" style=\"background-color:#dce6f1; color:#2c3e50; border:1px solid #bdc3c7; padding:4px; width:30px;\">STT</th>");
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(121, 1, stringBuilder);
		handler.AppendLiteral("<th rowspan=\"2\" style=\"background-color:#dce6f1; color:#2c3e50; border:1px solid #bdc3c7; padding:4px;\">Combo<br/>(");
		handler.AppendFormatted(string_0);
		handler.AppendLiteral(")</th>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder_0.AppendLine("<th rowspan=\"2\" style=\"background-color:#dce6f1; color:#2c3e50; border:1px solid #bdc3c7; padding:4px;\">Hệ số tầm<br/>quan trọng, γ<sub>n</sub></th>");
		List<(string, int)> list = new List<(string, int)>();
		string text = "";
		int num = 0;
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "G", "Tải trọng thường xuyên, G" },
			{ "QL", "Tải trọng tạm thời dài hạn, Q<sub>L</sub>" },
			{ "Qt", "Tải trọng tạm thời ngắn hạn, Q<sub>t</sub>" },
			{ "A", "Tải trọng đặc biệt, A" }
		};
		foreach (LoadCaseItem item in observableCollection_0)
		{
			if (!(item.Type != text))
			{
				num++;
				continue;
			}
			if (num > 0)
			{
				list.Add((text, num));
			}
			text = item.Type;
			num = 1;
		}
		if (num > 0)
		{
			list.Add((text, num));
		}
		foreach (var item2 in list)
		{
			string text2;
			if (dictionary.ContainsKey(item2.Item1))
			{
				text2 = dictionary[item2.Item1];
			}
			else
			{
				(text2, _) = item2;
			}
			string value = text2;
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder3 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(108, 2, stringBuilder);
			handler.AppendLiteral("<th colspan=\"");
			handler.AppendFormatted(item2.Item2);
			handler.AppendLiteral("\" style=\"background-color:#dce6f1; color:#2c3e50; border:1px solid #bdc3c7; padding:4px;\">");
			handler.AppendFormatted(value);
			handler.AppendLiteral("</th>");
			stringBuilder3.AppendLine(ref handler);
		}
		stringBuilder_0.AppendLine("<th rowspan=\"2\" style=\"background-color:#dce6f1; color:#2c3e50; border:1px solid #bdc3c7; padding:4px; max-width:80px;\">Đặc biệt,<br/>A</th>");
		stringBuilder_0.AppendLine("</tr>");
		stringBuilder_0.AppendLine("<tr>");
		foreach (LoadCaseItem item3 in observableCollection_0)
		{
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder4 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(115, 1, stringBuilder);
			handler.AppendLiteral("<th style=\"background-color:#dce6f1; color:#2c3e50; border:1px solid #bdc3c7; padding:3px; font-weight:bold;\">");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(item3.CaseName));
			handler.AppendLiteral("</th>");
			stringBuilder4.AppendLine(ref handler);
		}
		stringBuilder_0.AppendLine("</tr>");
		string string_3;
		object obj6;
		StringBuilder stringBuilder10;
		for (int i = 0; i < dataTable_0.Rows.Count; string_3 = (string)obj6, stringBuilder = stringBuilder_0, stringBuilder10 = stringBuilder, handler = new StringBuilder.AppendInterpolatedStringHandler(108, 1, stringBuilder), handler.AppendLiteral("<td style=\"border:1px solid #bdc3c7; padding:3px; text-align:left; font-style:italic; font-size:11px;\">"), handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(string_3)), handler.AppendLiteral("</td>"), stringBuilder10.AppendLine(ref handler), stringBuilder_0.AppendLine("</tr>"), i++)
		{
			DataRow dataRow = dataTable_0.Rows[i];
			object obj2;
			if (dataRow.Table.Columns.Contains("Combo"))
			{
				object obj = dataRow["Combo"];
				if (obj != null)
				{
					obj2 = obj.ToString();
					if (obj2 != null)
					{
						goto IL_02f4;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "";
			}
			else
			{
				obj2 = "";
			}
			goto IL_02f4;
			IL_02f4:
			string string_2 = (string)obj2;
			double result = 1.0;
			if (dataRow.Table.Columns.Contains("γn"))
			{
				double.TryParse(dataRow["γn"]?.ToString(), out result);
			}
			string value2 = ((i % 2 != 1) ? " background-color:#ffffff;" : " background-color:#f8f9f9;");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder5 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder);
			handler.AppendLiteral("<tr style=\"");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\">");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder6 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(75, 1, stringBuilder);
			handler.AppendLiteral("<td style=\"border:1px solid #bdc3c7; padding:3px; text-align:center;\">");
			handler.AppendFormatted(i + 1);
			handler.AppendLiteral("</td>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder7 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder);
			handler.AppendLiteral("<td style=\"border:1px solid #bdc3c7; padding:3px; text-align:center; font-weight:bold;\">");
			handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(string_2));
			handler.AppendLiteral("</td>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder8 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder);
			handler.AppendLiteral("<td style=\"border:1px solid #bdc3c7; padding:3px; text-align:center; color:#2980b9;\">");
			handler.AppendFormatted(result, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder8.AppendLine(ref handler);
			for (int num2 = 0; num2 < count; num2++)
			{
				string caseName = observableCollection_0[num2].CaseName;
				object obj4;
				if (dataTable_0.Columns.Contains(caseName))
				{
					object obj3 = dataRow[caseName];
					if (obj3 != null)
					{
						obj4 = obj3.ToString();
						if (obj4 != null)
						{
							goto IL_04d8;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "";
				}
				else
				{
					obj4 = "";
				}
				goto IL_04d8;
				IL_04d8:
				string text3 = (string)obj4;
				string text4 = "border:1px solid #bdc3c7; padding:3px; text-align:center;";
				if (!string.IsNullOrEmpty(text3))
				{
					text4 += " color:#1b7a2b; font-weight:bold;";
				}
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder9 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder);
				handler.AppendLiteral("<td style=\"");
				handler.AppendFormatted(text4);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(ReportHtmlHelper.VtCm6pDU8Db(text3));
				handler.AppendLiteral("</td>");
				stringBuilder9.AppendLine(ref handler);
			}
			if (dataTable_0.Columns.Contains("Ghi chú"))
			{
				object obj5 = dataRow["Ghi chú"];
				if (obj5 != null)
				{
					obj6 = obj5.ToString();
					if (obj6 != null)
					{
						continue;
					}
				}
				else
				{
					obj6 = null;
				}
				obj6 = "";
			}
			else
			{
				obj6 = "";
			}
		}
		if (!string.IsNullOrEmpty(string_1))
		{
			stringBuilder_0.AppendLine("<tr style=\"background-color:#fdf2e9; font-weight:bold;\">");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder11 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(75, 1, stringBuilder);
			handler.AppendLiteral("<td style=\"border:1px solid #bdc3c7; padding:3px; text-align:center;\">");
			handler.AppendFormatted(dataTable_0.Rows.Count + 1);
			handler.AppendLiteral("</td>");
			stringBuilder11.AppendLine(ref handler);
			string value3 = $"{string_1} = ENVELOPE({string_0}1, ..., {string_0}{dataTable_0.Rows.Count})";
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder12 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(99, 2, stringBuilder);
			handler.AppendLiteral("<td colspan=\"");
			handler.AppendFormatted(count + 3);
			handler.AppendLiteral("\" style=\"border:1px solid #bdc3c7; padding:3px; text-align:left; color:#d35400;\">");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("</td>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder_0.AppendLine("</tr>");
		}
		stringBuilder_0.AppendLine("</table>");
	}

	internal static bool ciBuIq6BJGen9xxuLT7W()
	{
		return rArUGt6BRYZXTKW0x9hP == null;
	}
}
