using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public static class ThuyetMinhExporter
{
	private static object z23mM96BXlcdvTtVTm8F;

	public static async Task<string> cwDm24wkMLQ(ReportProjectInfo reportProjectInfo_0, DesignBasisData designBasisData_0, CalculationTheoryOptions calculationTheoryOptions_0, EtabsCaptureViewModel etabsCaptureViewModel_0, SampleMemberCalcData sampleMemberCalcData_0, LoadsSectionData loadsSectionData_0, IList<ReportModuleItem> ilist_0, EtabsReportConnector etabsReportConnector_0, IProgress<(int, string)> iprogress_0, string string_0 = null)
	{
		iprogress_0?.Report((0, "Bắt đầu xuất thuyết minh..."));
		string outputFolder = reportProjectInfo_0.OutputFolder;
		if (string.IsNullOrWhiteSpace(outputFolder) || !Directory.Exists(outputFolder))
		{
			Directory.CreateDirectory(outputFolder);
		}
		string value = sZlm2kaHoCg(reportProjectInfo_0.TenCongTrinh);
		string value2 = reportProjectInfo_0.NgayThang.ToString("yyyyMMdd");
		string text = Path.Combine(outputFolder, $"ThuyetMinh_{value}_{value2}.html");
		iprogress_0?.Report((5, "Chuẩn bị nội dung HTML..."));
		List<(string, string, string)> list = new List<(string, string, string)>();
		int num = 0;
		bool flag = ilist_0.Count > 0 && ilist_0[0].IsEnabled;
		bool num2 = ilist_0.Count > 1 && ilist_0[1].IsEnabled;
		bool flag2 = ilist_0.Count > 2 && ilist_0[2].IsEnabled;
		bool flag3 = ilist_0.Count > 3 && ilist_0[3].IsEnabled;
		bool flag4 = ilist_0.Count > 4 && ilist_0[4].IsEnabled;
		bool flag5 = ilist_0.Count > 5 && ilist_0[5].IsEnabled;
		if (num2)
		{
			iprogress_0?.Report((10, "Xử lý P2 - Thuyết minh kết cấu..."));
			string item = DesignBasisSectionRenderer.Render(designBasisData_0, etabsReportConnector_0, reportProjectInfo_0);
			list.Add(("p2", "Thuyết Minh Kết Cấu", item));
			num++;
		}
		if (flag2)
		{
			iprogress_0?.Report((20, "Xử lý P3 - Lý thuyết tính toán..."));
			string item2 = CalculationTheoryRenderer.Render(calculationTheoryOptions_0);
			list.Add(("p3", "Lý Thuyết Tính Toán", item2));
			num++;
		}
		string item3 = null;
		if (flag3)
		{
			iprogress_0?.Report((35, "Xử lý P4 - Xuất bản vẽ ETABS..."));
			string object_ = Path.Combine(outputFolder, "P4_BanVeETABS");
			item3 = AnalysisModelAppendixRenderer.b8qmX1ASWaT(etabsCaptureViewModel_0, etabsReportConnector_0, object_);
			num++;
		}
		string item4 = null;
		if (flag4)
		{
			iprogress_0?.Report((55, "Xử lý P5 - Phụ lục tính toán..."));
			item4 = SampleMemberAppendixRenderer.Render(sampleMemberCalcData_0, etabsReportConnector_0);
		}
		if (flag5)
		{
			iprogress_0?.Report((70, "Xử lý P6 (Phần 1) - Tải trọng..."));
			string item5 = LoadsAppendixRenderer.KJYm2lmYhve(loadsSectionData_0, etabsReportConnector_0, string_0, reportProjectInfo_0);
			list.Add(("p6_1", "Thuyết Minh Tải Trọng 1/2", item5));
		}
		if (flag3)
		{
			list.Add(("p4", "Bản Vẽ Từ ETABS", item3));
		}
		if (flag5)
		{
			iprogress_0?.Report((75, "Xử lý P6 (Phần 2) - Tải trọng..."));
			string item6 = LoadsAppendixRenderer.n1um2MZpfb5(reportProjectInfo_0);
			list.Add(("p6_2", "Thuyết Minh Tải Trọng 2/2", item6));
		}
		if (flag4)
		{
			list.Add(("p5", "Phụ Lục Tính Toán", item4));
		}
		string value3 = "";
		if (flag)
		{
			iprogress_0?.Report((80, "Xử lý P1 - Trang bìa và mục lục..."));
			value3 = CoverPageRenderer.Render(reportProjectInfo_0, list);
		}
		iprogress_0?.Report((85, "Ghép HTML và xuất PDF..."));
		StringBuilder stringBuilder = new StringBuilder();
		if (flag && !string.IsNullOrEmpty(value3))
		{
			stringBuilder.AppendLine(value3);
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (!((i > 0) | flag))
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(17, 1, stringBuilder2);
				handler.AppendLiteral("<div id=\"");
				handler.AppendFormatted(list[i].Item1);
				handler.AppendLiteral("\"></div>");
				stringBuilder2.AppendLine(ref handler);
			}
			else
			{
				stringBuilder.AppendLine(ReportHtmlHelper.RUBm6tHX05d(list[i].Item1));
			}
			stringBuilder.AppendLine(list[i].Item3);
		}
		string contents = ReportHtmlHelper.aPAm6dRReWf("Thuyết Minh Kết Cấu - " + reportProjectInfo_0.TenCongTrinh, stringBuilder.ToString(), reportProjectInfo_0);
		File.WriteAllText(text, contents, Encoding.UTF8);
		try
		{
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			iprogress_0?.Report((100, "Lỗi mở file: " + ex.Message));
		}
		iprogress_0?.Report((100, "Hoàn tất."));
		return text;
	}

	public static async Task<List<TableOfContentsEntry>> EZ1m2omE4ny(ReportProjectInfo reportProjectInfo_0, DesignBasisData designBasisData_0, CalculationTheoryOptions calculationTheoryOptions_0, EtabsCaptureViewModel etabsCaptureViewModel_0, SampleMemberCalcData sampleMemberCalcData_0, LoadsSectionData loadsSectionData_0, IList<ReportModuleItem> ilist_0, EtabsReportConnector etabsReportConnector_0, IProgress<(int, string)> iprogress_0, string string_0 = null)
	{
		List<TableOfContentsEntry> L0AvKJ43fYv = new List<TableOfContentsEntry>();
		await Task.Run(() =>
		{
			iprogress_0?.Report((10, "Bắt đầu thu thập HTML của các thành phần..."));
			List<(string, string, string)> list = new List<(string, string, string)>();
			bool num = ilist_0.Count > 1 && ilist_0[1].IsEnabled;
			bool flag = ilist_0.Count > 2 && ilist_0[2].IsEnabled;
			bool flag2 = ilist_0.Count > 3 && ilist_0[3].IsEnabled;
			bool flag3 = ilist_0.Count > 4 && ilist_0[4].IsEnabled;
			bool flag4 = ilist_0.Count > 5 && ilist_0[5].IsEnabled;
			if (num)
			{
				iprogress_0?.Report((20, "Quét P2..."));
				list.Add(("p2", "Thuyết Minh Kết Cấu", DesignBasisSectionRenderer.Render(designBasisData_0, etabsReportConnector_0, reportProjectInfo_0)));
			}
			if (flag)
			{
				iprogress_0?.Report((30, "Quét P3..."));
				list.Add(("p3", "Lý Thuyết Tính Toán", CalculationTheoryRenderer.Render(calculationTheoryOptions_0)));
			}
			if (flag4)
			{
				iprogress_0?.Report((50, "Quét P6 (Phần 1)..."));
				list.Add(("p6_1", "Thuyết Minh Tải Trọng 1/2", LoadsAppendixRenderer.KJYm2lmYhve(loadsSectionData_0, etabsReportConnector_0, string_0, reportProjectInfo_0)));
			}
			if (flag2)
			{
				iprogress_0?.Report((60, "Quét P4..."));
				string text = reportProjectInfo_0.OutputFolder;
				if (string.IsNullOrWhiteSpace(text))
				{
					text = Path.GetTempPath();
				}
				string object_ = Path.Combine(text, "P4_BanVeETABS");
				string item = AnalysisModelAppendixRenderer.b8qmX1ASWaT(etabsCaptureViewModel_0, etabsReportConnector_0, object_);
				list.Add(("p4", "Bản Vẽ Từ ETABS", item));
			}
			if (flag4)
			{
				iprogress_0?.Report((70, "Quét P6 (Phần 2)..."));
				list.Add(("p6_2", "Thuyết Minh Tải Trọng 2/2", LoadsAppendixRenderer.n1um2MZpfb5(reportProjectInfo_0)));
			}
			if (flag3)
			{
				iprogress_0?.Report((80, "Quét P5..."));
				list.Add(("p5", "Phụ Lục Tính Toán", SampleMemberAppendixRenderer.Render(sampleMemberCalcData_0, etabsReportConnector_0)));
			}
			iprogress_0?.Report((90, "Phân tích Tiêu đề..."));
			foreach (Match item2 in Regex.Matches(string.Join("\n", list.Select(((string id, string title, string html) s) => s.html)), "<(h[23])[^>]*>(.*?)</\\1>", RegexOptions.IgnoreCase | RegexOptions.Singleline))
			{
				string text2 = item2.Groups[1].Value.ToUpper();
				string text3 = Regex.Replace(item2.Groups[2].Value, "<.*?>", string.Empty);
				text3 = text3.Replace("&nbsp;", " ").Trim();
				text3 = WebUtility.HtmlDecode(text3);
				if (!string.IsNullOrWhiteSpace(text3) && (!(text2 == "H2") || Regex.IsMatch(text3, "^(phần|phụ lục)\\s+", RegexOptions.IgnoreCase)) && (!(text2 == "H3") || Regex.IsMatch(text3, "^\\s*\\d+(\\.\\d+|/)")))
				{
					L0AvKJ43fYv.Add(new TableOfContentsEntry
					{
						Level = text2,
						Title = text3
					});
				}
			}
		});
		iprogress_0?.Report((100, "Truy xuất thành công!"));
		return L0AvKJ43fYv;
	}

	private static string sZlm2kaHoCg(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				string_0 = string_0.Replace(oldChar, '_');
			}
			if (string_0.Length <= 50)
			{
				return string_0;
			}
			return string_0.Substring(0, 50);
		}
		return "NoName";
	}

	internal static bool qgouRy6B0hIqZTKpYHuJ()
	{
		return z23mM96BXlcdvTtVTm8F == null;
	}
}
