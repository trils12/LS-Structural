using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class FemCalcReportExporter
{
	private static object LcBcTQ6YdpqOJJL5xDpW;

	public static string rQvNOlPIlke(HTAnalysisViewModel hTAnalysisViewModel_0, FemReportOptions? options = null, string? outputHtmlPath = null, bool bool_0 = false)
	{
		string contents;
		object obj;
		if (hTAnalysisViewModel_0 != null)
		{
			if (options == null)
			{
				options = new FemReportOptions
				{
					ExportWordMaster = false,
					ExportHtmlInteractive = true,
					ExportColumns = true,
					ExportBeams = true,
					ExportSlabs = true,
					ExportFoundations = true,
					ExportFigures = true,
					ExportQuantities = true
				};
			}
			if (options.ExportFigures)
			{
				try
				{
					FemReportFigureExporter.ghnN7EJKQNx(hTAnalysisViewModel_0, options);
				}
				catch (Exception)
				{
				}
			}
			contents = StructuralCalcReportExporter.hgLNOGvgsHJ(hTAnalysisViewModel_0, options);
			if (string.IsNullOrWhiteSpace(outputHtmlPath))
			{
				UIDocument? uIDoc = hTAnalysisViewModel_0.UIDoc;
				if (uIDoc == null)
				{
					obj = null;
				}
				else
				{
					Document document = uIDoc.Document;
					if (document != null)
					{
						obj = document.Title;
						if (obj != null)
						{
							goto IL_003f;
						}
					}
					else
					{
						obj = null;
					}
				}
				obj = "HT-Analysis";
				goto IL_003f;
			}
			string directoryName = Path.GetDirectoryName(outputHtmlPath);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			goto IL_00c6;
		}
		throw new ArgumentNullException("vm");
		IL_00c6:
		File.WriteAllText(outputHtmlPath, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		if (bool_0 && File.Exists(outputHtmlPath))
		{
			try
			{
				Process.Start(new ProcessStartInfo(outputHtmlPath)
				{
					UseShellExecute = true
				});
			}
			catch (Exception)
			{
			}
		}
		return outputHtmlPath;
		IL_003f:
		string value = Regex.Replace((string)obj, "[\\\\/:*?\"<>|]", "_");
		string path = $"ThuyetMinh_FEM3D_{value}_{DateTime.Now:yyyyMMdd_HHmm}.html";
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "HT_Reports");
		Directory.CreateDirectory(text);
		outputHtmlPath = Path.Combine(text, path);
		goto IL_00c6;
	}

	public static void w6PNOMDo61W(HTAnalysisViewModel hTAnalysisViewModel_0, string string_0 = "ALL")
	{
		if (hTAnalysisViewModel_0 == null)
		{
			return;
		}
		FemReportOptionsWindow femReportOptionsWindow2 = new FemReportOptionsWindow(hTAnalysisViewModel_0, string_0);
		FemReportOptions options;
		object obj;
		if (femReportOptionsWindow2.ShowDialog() == true)
		{
			options = femReportOptionsWindow2.Options;
			UIDocument? uIDoc = hTAnalysisViewModel_0.UIDoc;
			if (uIDoc != null)
			{
				Document document = uIDoc.Document;
				if (document != null)
				{
					obj = document.Title;
					if (obj != null)
					{
						goto IL_0052;
					}
				}
				else
				{
					obj = null;
				}
			}
			else
			{
				obj = null;
			}
			obj = "HT-Analysis";
			goto IL_0052;
		}
		hTAnalysisViewModel_0.StatusMessage = "Đã hủy xuất thuyết minh kết cấu.";
		return;
		IL_0052:
		string value = Regex.Replace((string)obj, "[\\\\/:*?\"<>|]", "_");
		string fileName = $"ThuyetMinh_FEM3D_{value}_{DateTime.Now:yyyyMMdd_HHmm}.html";
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "Chọn nơi lưu Thuyết Minh Tính Toán Kết Cấu (TCVN 5574:2018)",
			Filter = "HTML File (*.html)|*.html|All Files (*.*)|*.*",
			FileName = fileName
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			hTAnalysisViewModel_0.StatusMessage = "Đã hủy lưu tệp thuyết minh.";
			return;
		}
		string fileName2 = saveFileDialog.FileName;
		try
		{
			hTAnalysisViewModel_0.StatusMessage = "Đang tổng hợp dữ liệu, chụp hình ảnh mô hình và kết xuất thuyết minh...";
			rQvNOlPIlke(hTAnalysisViewModel_0, options, fileName2, bool_0: true);
			hTAnalysisViewModel_0.StatusMessage = "Đã xuất thành công Thuyết Minh Tính Toán Kết Cấu!";
			MessageBox.Show("ĐÃ XUẤT THÀNH CÔNG BÁO CÁO THUYẾT MINH TÍNH TOÁN KẾT CẤU!\n(Định dạng HTML A4 chuẩn in ấn / xuất PDF qua Ctrl+P)\n\n• " + fileName2, "Hoàn Tất Xuất Thuyết Minh", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			hTAnalysisViewModel_0.StatusMessage = "Lỗi khi xuất thuyết minh: " + ex.Message;
			MessageBox.Show("Lỗi trong quá trình xuất thuyết minh:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	internal static bool C83DIj6YpF4E4JyKWd1S()
	{
		return LcBcTQ6YdpqOJJL5xDpW == null;
	}
}
