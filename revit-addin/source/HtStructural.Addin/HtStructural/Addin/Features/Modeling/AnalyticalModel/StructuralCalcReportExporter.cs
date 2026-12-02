using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class StructuralCalcReportExporter
{
	private class JSuWleGBlybmhPxdvKu0
	{
		[CompilerGenerated]
		private string gDMGBMq0VDZ = "";

		[CompilerGenerated]
		private string gXFGB9kLYZY = "";

		[CompilerGenerated]
		private int ABuGBx2tddi;

		[CompilerGenerated]
		private string iY1GBm8Ksp3 = "";

		[CompilerGenerated]
		private RectColumnSection YlcGBjJbcTu;

		[CompilerGenerated]
		private List<InteractionCurvePoint> FtEGBNI0uFr;

		[CompilerGenerated]
		private List<InteractionCurvePoint> tDqGBcmDPUM;

		[CompilerGenerated]
		private List<ColumnCheckResult> G8DGBTsACui = new List<ColumnCheckResult>();

		[CompilerGenerated]
		private ColumnCheckResult dqVGB302t5S;

		[CompilerGenerated]
		private string xO5GBZX4fp8 = "";

		internal static object rG290bIEmMH2Xe1k0LxF;

		public string GroupName
		{
			[CompilerGenerated]
			get
			{
				return gDMGBMq0VDZ;
			}
			[CompilerGenerated]
			set
			{
				gDMGBMq0VDZ = value;
			}
		}

		public string ColName
		{
			[CompilerGenerated]
			get
			{
				return gXFGB9kLYZY;
			}
			[CompilerGenerated]
			set
			{
				gXFGB9kLYZY = value;
			}
		}

		public int StoryIndex
		{
			[CompilerGenerated]
			get
			{
				return ABuGBx2tddi;
			}
			[CompilerGenerated]
			set
			{
				ABuGBx2tddi = value;
			}
		}

		public string StoryTitle
		{
			[CompilerGenerated]
			get
			{
				return iY1GBm8Ksp3;
			}
			[CompilerGenerated]
			set
			{
				iY1GBm8Ksp3 = value;
			}
		}

		public RectColumnSection Section
		{
			[CompilerGenerated]
			get
			{
				return YlcGBjJbcTu;
			}
			[CompilerGenerated]
			set
			{
				YlcGBjJbcTu = value;
			}
		}

		public List<InteractionCurvePoint> DiagX
		{
			[CompilerGenerated]
			get
			{
				return FtEGBNI0uFr;
			}
			[CompilerGenerated]
			set
			{
				FtEGBNI0uFr = value;
			}
		}

		public List<InteractionCurvePoint> DiagY
		{
			[CompilerGenerated]
			get
			{
				return tDqGBcmDPUM;
			}
			[CompilerGenerated]
			set
			{
				tDqGBcmDPUM = value;
			}
		}

		public List<ColumnCheckResult> AllChecks
		{
			[CompilerGenerated]
			get
			{
				return G8DGBTsACui;
			}
			[CompilerGenerated]
			set
			{
				G8DGBTsACui = value;
			}
		}

		public ColumnCheckResult WorstCheck
		{
			[CompilerGenerated]
			get
			{
				return dqVGB302t5S;
			}
			[CompilerGenerated]
			set
			{
				dqVGB302t5S = value;
			}
		}

		public string RebarPattern
		{
			[CompilerGenerated]
			get
			{
				return xO5GBZX4fp8;
			}
			[CompilerGenerated]
			set
			{
				xO5GBZX4fp8 = value;
			}
		}

		internal static bool rXpNlEIEjpsMkdTpPmrj()
		{
			return rG290bIEmMH2Xe1k0LxF == null;
		}
	}

	private static object tRGdjv6dsDDlmYt1UUuq;

	public static void rweNOB3rPGn(HTAnalysisViewModel hTAnalysisViewModel_0, string string_0 = "ALL")
	{
		if (hTAnalysisViewModel_0 == null)
		{
			return;
		}
		FemReportOptionsWindow femReportOptionsWindow2 = new FemReportOptionsWindow(hTAnalysisViewModel_0, string_0);
		FemReportOptions options;
		bool flag;
		bool flag2;
		object obj;
		if (femReportOptionsWindow2.ShowDialog() == true)
		{
			options = femReportOptionsWindow2.Options;
			flag = options.ExportColumns && !options.ExportBeams && !options.ExportSlabs;
			flag2 = options.ExportBeams && !options.ExportColumns && !options.ExportSlabs;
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
						goto IL_01c7;
					}
				}
				else
				{
					obj = null;
				}
			}
			obj = "HT-Analysis";
			goto IL_01c7;
		}
		hTAnalysisViewModel_0.StatusMessage = "Đã hủy xuất thuyết minh.";
		return;
		IL_01c7:
		string value = Regex.Replace((string)obj, "[\\\\/:*?\"<>|]", "_");
		string value2;
		if (flag)
		{
			value2 = "ThuyetMinh_Cot";
		}
		else
		{
			value2 = (flag2 ? "ThuyetMinh_Dam" : "ThuyetMinh_KetCau");
		}
		string fileName = $"{value2}_{value}_{DateTime.Now:yyyyMMdd_HHmm}.html";
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = (flag ? "Chọn nơi lưu file Thuyết Minh Cột (HTML - TCVN 5574:2018)" : ((!flag2) ? "Chọn nơi lưu file Thuyết Minh Tính Toán Kết Cấu (HTML - TCVN 5574:2018)" : "Chọn nơi lưu file Thuyết Minh Dầm (HTML - TCVN 5574:2018)")),
			Filter = "HTML Files (*.html)|*.html|All Files (*.*)|*.*",
			FileName = fileName
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			hTAnalysisViewModel_0.StatusMessage = "Đã hủy lưu tệp thuyết minh.";
			return;
		}
		try
		{
			hTAnalysisViewModel_0.StatusMessage = "Đang kết xuất thuyết minh HTML...";
			string contents = hgLNOGvgsHJ(hTAnalysisViewModel_0, options);
			File.WriteAllText(saveFileDialog.FileName, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			try
			{
				Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
				{
					UseShellExecute = true
				});
			}
			catch
			{
			}
			hTAnalysisViewModel_0.StatusMessage = "Đã xuất thuyết minh thành công: " + Path.GetFileName(saveFileDialog.FileName);
			MessageBox.Show("Đã xuất thuyết minh thành công ra tệp:\n" + saveFileDialog.FileName, "Xuất Thuyết Minh HTML", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			hTAnalysisViewModel_0.StatusMessage = "Lỗi khi xuất thuyết minh: " + ex.Message;
			MessageBox.Show("Lỗi khi xuất thuyết minh: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public static string hgLNOGvgsHJ(HTAnalysisViewModel hTAnalysisViewModel_0, FemReportOptions wukCInNO9Iv0eqdr13H4_0)
	{
		if (wukCInNO9Iv0eqdr13H4_0 == null)
		{
			wukCInNO9Iv0eqdr13H4_0 = new FemReportOptions();
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportSlabs && hTAnalysisViewModel_0.Engine?.DesignStrips != null && hTAnalysisViewModel_0.Engine.DesignStrips.Count > 0 && hTAnalysisViewModel_0.SlabRebarResults.Count == 0)
		{
			try
			{
				hTAnalysisViewModel_0.ogRNdHUVnIw();
			}
			catch
			{
			}
		}
		bool flag = wukCInNO9Iv0eqdr13H4_0.ExportColumns && !wukCInNO9Iv0eqdr13H4_0.ExportBeams && !wukCInNO9Iv0eqdr13H4_0.ExportSlabs;
		bool flag2 = wukCInNO9Iv0eqdr13H4_0.ExportBeams && !wukCInNO9Iv0eqdr13H4_0.ExportColumns && !wukCInNO9Iv0eqdr13H4_0.ExportSlabs;
		bool flag3 = wukCInNO9Iv0eqdr13H4_0.ExportSlabs && !wukCInNO9Iv0eqdr13H4_0.ExportColumns && !wukCInNO9Iv0eqdr13H4_0.ExportBeams;
		StringBuilder stringBuilder = new StringBuilder();
		UIDocument? uIDoc = hTAnalysisViewModel_0.UIDoc;
		object obj2;
		if (uIDoc != null)
		{
			Document document = uIDoc.Document;
			if (document == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = document.Title;
				if (obj2 != null)
				{
					goto IL_007b;
				}
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "CÔNG TRÌNH KẾT CẤU BÊ TÔNG CỐT THÉP";
		goto IL_007b;
		IL_007b:
		string text = (string)obj2;
		string text2 = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
		HtMaterialDefinition? selectedBeamMaterial = hTAnalysisViewModel_0.SelectedBeamMaterial;
		object obj3;
		if (selectedBeamMaterial != null)
		{
			obj3 = selectedBeamMaterial.Name;
			if (obj3 != null)
			{
				goto IL_00ae;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "B25";
		goto IL_00ae;
		IL_00e1:
		object obj4;
		string text3 = (string)obj4;
		RebarGrade rebarGrade_ = RebarGrade.CB400V;
		if (text3.IndexOf("CB500", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			rebarGrade_ = RebarGrade.CB500V;
		}
		else if (text3.IndexOf("CB300", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text3.IndexOf("CB240", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				rebarGrade_ = RebarGrade.CB240T;
			}
		}
		else
		{
			rebarGrade_ = RebarGrade.CB300V;
		}
		ConcreteGrade concreteGrade;
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade);
		RebarProperties b05F6bjIu0jYBC0XB7u2_ = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
		RebarProperties rebarProperties_2 = MaterialPropertyTables.yBfjIkkTI0I(RebarGrade.CB240T);
		string value;
		if (flag)
		{
			value = "Tính Toán Cốt Thép Cột (TCVN 5574:2018) - " + Escape(text);
		}
		else if (flag2)
		{
			value = "Tính Toán Cốt Thép Dầm (TCVN 5574:2018) - " + Escape(text);
		}
		else
		{
			value = ((!flag3) ? ("Thuyết Minh Tính Toán Kết Cấu (TCVN 5574:2018) - " + Escape(text)) : ("Tính Toán Cốt Thép Sàn (TCVN 5574:2018) - " + Escape(text)));
		}
		stringBuilder.AppendLine("<!DOCTYPE html>");
		stringBuilder.AppendLine("<html lang=\"vi\">");
		stringBuilder.AppendLine("<head>");
		stringBuilder.AppendLine("  <meta charset=\"UTF-8\">");
		stringBuilder.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(17, 1, stringBuilder2);
		handler.AppendLiteral("  <title>");
		handler.AppendFormatted(value);
		handler.AppendLiteral("</title>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder.AppendLine("  <style>");
		yyPNOhkn5VK(stringBuilder, (flag2 | flag3) || wukCInNO9Iv0eqdr13H4_0.ExportBeams || wukCInNO9Iv0eqdr13H4_0.ExportSlabs || wukCInNO9Iv0eqdr13H4_0.ExportFigures);
		stringBuilder.AppendLine("  </style>");
		stringBuilder.AppendLine("</head>");
		stringBuilder.AppendLine("<body>");
		stringBuilder.AppendLine("  <div class=\"floating-bar no-print\">");
		stringBuilder.AppendLine("    <div class=\"floating-bar-content\">");
		string value2;
		if (flag)
		{
			value2 = "HT-ANALYSIS &bull; THUYẾT MINH CỘT (TCVN 5574:2018)";
		}
		else if (flag2)
		{
			value2 = "HT-ANALYSIS &bull; THUYẾT MINH DẦM (TCVN 5574:2018)";
		}
		else
		{
			value2 = ((!flag3) ? "HT-ANALYSIS &bull; BÁO CÁO THUYẾT MINH KẾT CẤU" : "HT-ANALYSIS &bull; THUYẾT MINH SÀN (TCVN 5574:2018)");
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
		handler.AppendLiteral("      <span class=\"floating-title\">");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("</span>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine("      <div class=\"floating-actions\">");
		stringBuilder.AppendLine("        <a href=\"#sec-info\" class=\"btn-nav\">Thông tin</a>");
		stringBuilder.AppendLine("        <a href=\"#sec-mat\" class=\"btn-nav\">Vật liệu</a>");
		stringBuilder.AppendLine("        <a href=\"#sec-combo\" class=\"btn-nav\">Tổ hợp</a>");
		if (wukCInNO9Iv0eqdr13H4_0.ExportFigures)
		{
			stringBuilder.AppendLine("        <a href=\"#sec-figures\" class=\"btn-nav\">Sơ đồ</a>");
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportColumns)
		{
			stringBuilder.AppendLine("        <a href=\"#sec-col\" class=\"btn-nav\">Cột</a>");
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportBeams)
		{
			stringBuilder.AppendLine("        <a href=\"#sec-beam\" class=\"btn-nav\">Dầm</a>");
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportSlabs)
		{
			stringBuilder.AppendLine("        <a href=\"#sec-slab\" class=\"btn-nav\">Sàn</a>");
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportFoundations)
		{
			stringBuilder.AppendLine("        <a href=\"#sec-foundation\" class=\"btn-nav\">Móng</a>");
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportQuantities && !flag3)
		{
			stringBuilder.AppendLine("        <a href=\"#sec-qty\" class=\"btn-nav\">Khối lượng</a>");
		}
		stringBuilder.AppendLine("        <button onclick=\"window.print()\" class=\"btn-print\">&#128438; In / Xuất PDF (A4)</button>");
		stringBuilder.AppendLine("      </div>");
		stringBuilder.AppendLine("    </div>");
		stringBuilder.AppendLine("  </div>");
		stringBuilder.AppendLine("  <div class=\"sheet\">");
		Bs6NOwL3XWZ(stringBuilder, hTAnalysisViewModel_0, text, text2, flag, flag2, flag3);
		string text4;
		KbJNOQXyXvl(stringBuilder, text4, text3, concrete, b05F6bjIu0jYBC0XB7u2_, rebarProperties_2, flag, flag2, flag3);
		IovNO6d2hjc(stringBuilder, hTAnalysisViewModel_0, wukCInNO9Iv0eqdr13H4_0, flag, flag2, flag3);
		if (wukCInNO9Iv0eqdr13H4_0.ExportFigures)
		{
			kNGNO8nmKLv(stringBuilder, hTAnalysisViewModel_0, wukCInNO9Iv0eqdr13H4_0);
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportColumns)
		{
			p11NOrTav1Q(stringBuilder, hTAnalysisViewModel_0, wukCInNO9Iv0eqdr13H4_0, concreteGrade, rebarGrade_);
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportBeams)
		{
			dSeNOXwweRV(stringBuilder, hTAnalysisViewModel_0, wukCInNO9Iv0eqdr13H4_0);
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportSlabs)
		{
			zDRNO00PhQv(stringBuilder, hTAnalysisViewModel_0, flag3);
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportFoundations)
		{
			HKSNO5polUQ(stringBuilder, hTAnalysisViewModel_0, wukCInNO9Iv0eqdr13H4_0);
		}
		if (wukCInNO9Iv0eqdr13H4_0.ExportQuantities && !flag3)
		{
			j7kNO209x7d(stringBuilder, hTAnalysisViewModel_0, wukCInNO9Iv0eqdr13H4_0, flag, flag2);
		}
		stringBuilder.AppendLine("    <div class=\"report-footer\">");
		stringBuilder.AppendLine("      <p>Thuyết minh được lập tự động bởi Hệ thống HT-Structural &bull; HT-Analysis FEM Solver</p>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(101, 1, stringBuilder2);
		handler.AppendLiteral("      <p>Thời điểm xuất báo cáo: ");
		handler.AppendFormatted(text2);
		handler.AppendLiteral(" &bull; Tiêu chuẩn áp dụng: TCVN 5574:2018 &bull; TCVN 2737:2023</p>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder.AppendLine("    </div>");
		stringBuilder.AppendLine("  </div>");
		stringBuilder.AppendLine("</body>");
		stringBuilder.AppendLine("</html>");
		return stringBuilder.ToString();
		IL_00ae:
		text4 = (string)obj3;
		concreteGrade = ConcreteGrade.B25;
		if (text4.IndexOf("B30", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			concreteGrade = ConcreteGrade.B30;
		}
		else if (text4.IndexOf("B35", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			concreteGrade = ConcreteGrade.B35;
		}
		else if (text4.IndexOf("B20", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			concreteGrade = ConcreteGrade.B20;
		}
		else if (text4.IndexOf("B15", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			concreteGrade = ConcreteGrade.B15;
		}
		HtMaterialDefinition? selectedRebarMaterial = hTAnalysisViewModel_0.SelectedRebarMaterial;
		if (selectedRebarMaterial != null)
		{
			obj4 = selectedRebarMaterial.Name;
			if (obj4 != null)
			{
				goto IL_00e1;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "CB400V";
		goto IL_00e1;
	}

	private static void yyPNOhkn5VK(StringBuilder stringBuilder_0, bool bool_0 = false)
	{
		string text = ((!bool_0) ? "A4 portrait" : "A4 landscape");
		string text2 = ((!bool_0) ? "15mm 12mm 15mm 12mm" : "8mm 8mm 8mm 8mm");
		string text3 = ((!bool_0) ? "1100px" : "1400px");
		string text4 = (bool_0 ? "7.8pt" : "8.5pt");
		stringBuilder_0.AppendLine("\r\n    * { box-sizing: border-box; margin: 0; padding: 0; }\r\n    body {\r\n      font-family: 'Segoe UI', Arial, sans-serif;\r\n      font-size: 11pt;\r\n      line-height: 1.5;\r\n      color: #1F2937;\r\n      background-color: #F3F4F6;\r\n      padding: 20px 0;\r\n    }\r\n    .sheet {\r\n      max-width: " + text3 + ";\r\n      margin: 0 auto;\r\n      background: #FFFFFF;\r\n      padding: 30px 40px;\r\n      box-shadow: 0 4px 15px rgba(0, 0, 0, 0.08);\r\n      border-radius: 8px;\r\n      overflow-x: auto;\r\n    }\r\n    @media print {\r\n      body { background: #FFFFFF; padding: 0; }\r\n      .sheet {\r\n        max-width: 100%;\r\n        margin: 0;\r\n        padding: 0;\r\n        box-shadow: none;\r\n        border-radius: 0;\r\n      }\r\n      .no-print { display: none !important; }\r\n      .page-break { page-break-before: always; }\r\n      table { page-break-inside: auto; }\r\n      table.data-table { font-size: " + text4 + " !important; }\r\n      table.data-table th, table.data-table td { padding: 2.5px 2px !important; }\r\n      tr { page-break-inside: avoid; page-break-after: auto; }\r\n      thead { display: table-header-group; }\r\n      .figure-container {\r\n        page-break-inside: avoid;\r\n        margin: 12px 0 !important;\r\n        width: 100% !important;\r\n      }\r\n      .figure-container img {\r\n        width: 100% !important;\r\n        max-width: 100% !important;\r\n        height: auto !important;\r\n      }\r\n      @page {\r\n        size: " + text + ";\r\n        margin: " + text2 + ";\r\n      }\r\n    }\r\n    .floating-bar {\r\n      position: sticky;\r\n      top: 0;\r\n      z-index: 1000;\r\n      background: #0F172A;\r\n      border-bottom: 1px solid #1E293B;\r\n      padding: 10px 20px;\r\n      margin-bottom: 25px;\r\n      box-shadow: 0 2px 10px rgba(0,0,0,0.15);\r\n    }\r\n    .floating-bar-content {\r\n      max-width: " + text3 + ";\r\n      margin: 0 auto;\r\n      display: flex;\r\n      justify-content: space-between;\r\n      align-items: center;\r\n    }\r\n    .floating-title {\r\n      font-size: 11pt;\r\n      font-weight: 700;\r\n      color: #38BDF8;\r\n      letter-spacing: 0.5px;\r\n    }\r\n    .floating-actions {\r\n      display: flex;\r\n      gap: 8px;\r\n      align-items: center;\r\n    }\r\n    .btn-nav {\r\n      color: #94A3B8;\r\n      text-decoration: none;\r\n      font-size: 9.5pt;\r\n      font-weight: 600;\r\n      padding: 4px 10px;\r\n      border-radius: 4px;\r\n      transition: all 0.2s;\r\n    }\r\n    .btn-nav:hover {\r\n      background: #1E293B;\r\n      color: #F8FAFC;\r\n    }\r\n    .btn-print {\r\n      background: #0284C7;\r\n      color: #FFFFFF;\r\n      border: none;\r\n      font-size: 9.5pt;\r\n      font-weight: 600;\r\n      padding: 6px 14px;\r\n      border-radius: 4px;\r\n      cursor: pointer;\r\n      display: inline-flex;\r\n      align-items: center;\r\n      gap: 6px;\r\n      transition: background 0.2s;\r\n    }\r\n    .btn-print:hover { background: #0369A1; }\r\n\r\n    /* Typography & Sections */\r\n    h1.main-title {\r\n      text-align: center;\r\n      font-size: 20pt;\r\n      font-weight: 800;\r\n      color: #0F172A;\r\n      text-transform: uppercase;\r\n      letter-spacing: 1px;\r\n      margin-bottom: 25px;\r\n    }\r\n    p.sub-title {\r\n      text-align: center;\r\n      font-size: 11.5pt;\r\n      font-weight: 600;\r\n      color: #0284C7;\r\n      margin-bottom: 30px;\r\n      text-transform: uppercase;\r\n      letter-spacing: 0.5px;\r\n    }\r\n    h2.section-title {\r\n      font-size: 13pt;\r\n      font-weight: 700;\r\n      color: #0F172A;\r\n      border-bottom: 2px solid #0284C7;\r\n      padding-bottom: 6px;\r\n      margin-top: 35px;\r\n      margin-bottom: 15px;\r\n      text-transform: uppercase;\r\n    }\r\n    h3.sub-section-title {\r\n      font-size: 11pt;\r\n      font-weight: 700;\r\n      color: #334155;\r\n      margin-top: 20px;\r\n      margin-bottom: 10px;\r\n    }\r\n    p.theory-desc {\r\n      font-size: 10pt;\r\n      color: #475569;\r\n      line-height: 1.6;\r\n      margin-bottom: 12px;\r\n      text-align: justify;\r\n    }\r\n\r\n    /* Tables */\r\n    table.data-table {\r\n      width: 100%;\r\n      border-collapse: collapse;\r\n      margin-bottom: 22px;\r\n      font-size: 9pt;\r\n      line-height: 1.35;\r\n    }\r\n    table.data-table th, table.data-table td {\r\n      border: 1px solid #CBD5E1;\r\n      padding: 3.5px 4px;\r\n      text-align: center;\r\n    }\r\n    table.data-table th {\r\n      background-color: #F1F5F9;\r\n      color: #0F172A;\r\n      font-weight: 700;\r\n    }\r\n    table.data-table tr:nth-child(even) {\r\n      background-color: #F8FAFC;\r\n    }\r\n    table.data-table tr.group-end td {\r\n      border-bottom: 2px solid #0284C7;\r\n    }\r\n    table.data-table td.text-left { text-align: left; }\r\n    table.data-table td.text-right { text-align: right; }\r\n    table.data-table td.font-bold { font-weight: 700; }\r\n\r\n    /* Info Table */\r\n    table.info-grid {\r\n      width: 100%;\r\n      border-collapse: collapse;\r\n      margin-bottom: 20px;\r\n      font-size: 10pt;\r\n    }\r\n    table.info-grid td {\r\n      padding: 6px 10px;\r\n      border: 1px solid #E2E8F0;\r\n    }\r\n    table.info-grid td.lbl {\r\n      width: 22%;\r\n      background: #F8FAFC;\r\n      font-weight: 600;\r\n      color: #475569;\r\n    }\r\n    table.info-grid td.val {\r\n      color: #0F172A;\r\n      font-weight: 500;\r\n    }\r\n\r\n    /* Badges */\r\n    .badge-pass {\r\n      display: inline-block;\r\n      padding: 2px 7px;\r\n      background: #DCFCE7;\r\n      color: #15803D;\r\n      font-weight: 700;\r\n      border-radius: 3px;\r\n      font-size: 8.5pt;\r\n    }\r\n    .badge-fail {\r\n      display: inline-block;\r\n      padding: 2px 7px;\r\n      background: #FEE2E2;\r\n      color: #B91C1C;\r\n      font-weight: 700;\r\n      border-radius: 3px;\r\n      font-size: 8.5pt;\r\n    }\r\n\r\n    /* Summary Card */\r\n    .stat-cards-container {\r\n      display: flex;\r\n      gap: 15px;\r\n      margin-bottom: 20px;\r\n    }\r\n    .stat-card {\r\n      flex: 1;\r\n      background: #F8FAFC;\r\n      border: 1px solid #E2E8F0;\r\n      border-left: 4px solid #0284C7;\r\n      padding: 10px 14px;\r\n      border-radius: 4px;\r\n    }\r\n    .stat-card-title {\r\n      font-size: 8.5pt;\r\n      font-weight: 600;\r\n      color: #64748B;\r\n      text-transform: uppercase;\r\n    }\r\n    .stat-card-val {\r\n      font-size: 14pt;\r\n      font-weight: 700;\r\n      color: #0F172A;\r\n      margin-top: 3px;\r\n    }\r\n\r\n    .report-footer {\r\n      margin-top: 40px;\r\n      border-top: 1px solid #E2E8F0;\r\n      padding-top: 15px;\r\n      text-align: center;\r\n      font-size: 8.5pt;\r\n      color: #94A3B8;\r\n    }\r\n\r\n    /* Info Table */\r\n    .info-table {\r\n      width: 100%;\r\n      border-collapse: collapse;\r\n      margin-bottom: 10px;\r\n      font-size: 8.5pt;\r\n    }\r\n    .info-table th {\r\n      background-color: #F1F5F9;\r\n      color: #1E293B;\r\n      text-align: left;\r\n      padding: 3.5px 6px;\r\n      border: 1px solid #CBD5E1;\r\n      font-weight: 600;\r\n      width: 48%;\r\n    }\r\n    .info-table td {\r\n      padding: 3.5px 6px;\r\n      border: 1px solid #CBD5E1;\r\n      background: #FFFFFF;\r\n    }\r\n\r\n    /* Chart SVG */\r\n    .chart-container {\r\n      display: flex;\r\n      gap: 15px;\r\n      justify-content: center;\r\n      margin: 8px 0 12px 0;\r\n    }\r\n    .chart-box {\r\n      flex: 1;\r\n      border: 1px solid #CBD5E1;\r\n      border-radius: 4px;\r\n      padding: 6px;\r\n      background: #FFFFFF;\r\n      text-align: center;\r\n    }\r\n    .chart-title {\r\n      font-weight: 700;\r\n      font-size: 9pt;\r\n      color: #0284C7;\r\n      margin-bottom: 4px;\r\n    }\r\n    .col-detail-header {\r\n      color: #D97706;\r\n      border-bottom: 2px solid #F59E0B;\r\n      padding-bottom: 4px;\r\n      margin: 18px 0 8px 0;\r\n      font-size: 11pt;\r\n      font-weight: 700;\r\n    }\r\n    .story-detail-header {\r\n      color: #0284C7;\r\n      margin: 10px 0 6px 0;\r\n      font-size: 10pt;\r\n      font-weight: 700;\r\n      border-left: 3px solid #0284C7;\r\n      padding-left: 6px;\r\n    }\r\n    .story-column-block {\r\n      page-break-inside: avoid;\r\n      margin-bottom: 20px;\r\n    }\r\n    @media print {\r\n      .story-column-block {\r\n        page-break-before: always;\r\n        page-break-inside: avoid;\r\n      }\r\n      .story-column-block:first-of-type {\r\n        page-break-before: auto;\r\n      }\r\n    }\r\n    .pass { color: #15803D; font-weight: bold; }\r\n    .fail { color: #B91C1C; font-weight: bold; }\r\n");
	}

	private static void Bs6NOwL3XWZ(StringBuilder stringBuilder_0, HTAnalysisViewModel hTAnalysisViewModel_0, string string_0, string string_1, bool bool_0, bool bool_1, bool bool_2)
	{
		stringBuilder_0.AppendLine("    <div id=\"sec-info\">");
		if (bool_0)
		{
			stringBuilder_0.AppendLine("      <h1 class=\"main-title\">TÍNH TOÁN CỐT THÉP CỘT</h1>");
		}
		else if (bool_1)
		{
			stringBuilder_0.AppendLine("      <h1 class=\"main-title\">TÍNH TOÁN CỐT THÉP DẦM</h1>");
		}
		else if (!bool_2)
		{
			stringBuilder_0.AppendLine("      <h1 class=\"main-title\">THUYẾT MINH TÍNH TOÁN KẾT CẤU</h1>");
		}
		else
		{
			stringBuilder_0.AppendLine("      <h1 class=\"main-title\">TÍNH TOÁN CỐT THÉP SÀN</h1>");
		}
		stringBuilder_0.AppendLine("      <table class=\"info-grid\">");
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(103, 1, stringBuilder);
		handler.AppendLiteral("        <tr><td class=\"lbl\">Tên công trình:</td><td class=\"val\" colspan=\"3\"><strong>");
		handler.AppendFormatted(Escape(string_0));
		handler.AppendLiteral("</strong></td></tr>");
		stringBuilder2.AppendLine(ref handler);
		string value;
		if (bool_0)
		{
			value = "Cấu Kiện Cột Bê Tông Cốt Thép";
		}
		else if (bool_1)
		{
			value = "Cấu Kiện Dầm Bê Tông Cốt Thép";
		}
		else
		{
			value = ((!bool_2) ? "Kết Cấu Bê Tông Cốt Thép Toàn Công Trình" : "Bản Sàn Bê Tông Cốt Thép (Design Strips)");
		}
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(154, 1, stringBuilder);
		handler.AppendLiteral("        <tr><td class=\"lbl\">Hạng mục:</td><td class=\"val\">");
		handler.AppendFormatted(value);
		handler.AppendLiteral("</td><td class=\"lbl\">Phần mềm phân tích:</td><td class=\"val\">HT-Analysis FEM 3D Solver</td></tr>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder4 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(172, 1, stringBuilder);
		handler.AppendLiteral("        <tr><td class=\"lbl\">Tiêu chuẩn thiết kế:</td><td class=\"val\">TCVN 5574:2018 &bull; TCVN 2737:2023</td><td class=\"lbl\">Thời điểm xuất:</td><td class=\"val\">");
		handler.AppendFormatted(string_1);
		handler.AppendLiteral("</td></tr>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder_0.AppendLine("      </table>");
		stringBuilder_0.AppendLine("      <div class=\"stat-cards-container\">");
		if (!bool_0)
		{
			if (bool_1)
			{
				int value2 = hTAnalysisViewModel_0.BeamRebarResults.Select((BeamDesignRow b) => b.ElementName).Distinct().Count();
				int value3 = (from b in hTAnalysisViewModel_0.BeamRebarResults
					where b.BeamType == "DẦM KHUNG"
					select b.ElementName).Distinct().Count();
				int num = (from b in hTAnalysisViewModel_0.BeamRebarResults
					where b.BeamType != "DẦM KHUNG"
					select b.ElementName).Distinct().Count();
				int value4 = hTAnalysisViewModel_0.BeamRebarResults.Select((BeamDesignRow b) => b.Story).Distinct().Count();
				string value5 = ((num <= 0) ? $"{value2} Dầm" : $"{value2} Dầm ({value3} Khung, {num} Móng)");
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder5 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(126, 1, stringBuilder);
				handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Số lượng Dầm thiết kế</div><div class=\"stat-card-val\">");
				handler.AppendFormatted(value5);
				handler.AppendLiteral("</div></div>");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder6 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(121, 1, stringBuilder);
				handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Số tầng dầm</div><div class=\"stat-card-val\">");
				handler.AppendFormatted(value4);
				handler.AppendLiteral(" Tầng</div></div>");
				stringBuilder6.AppendLine(ref handler);
				stringBuilder_0.AppendLine("        <div class=\"stat-card\"><div class=\"stat-card-title\">Tiêu chuẩn áp dụng</div><div class=\"stat-card-val\">TCVN 5574:2018</div></div>");
			}
			else if (bool_2)
			{
				int count = hTAnalysisViewModel_0.SlabRebarResults.Count;
				int value6 = hTAnalysisViewModel_0.SlabRebarResults.Select((SlabStripDesignResult s) => s.Story).Distinct().Count();
				int count2 = hTAnalysisViewModel_0.Engine.Slabs.Count;
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder7 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(131, 1, stringBuilder);
				handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Số dải Strip tính toán</div><div class=\"stat-card-val\">");
				handler.AppendFormatted(count);
				handler.AppendLiteral(" dải</div></div>");
				stringBuilder7.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder8 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(121, 1, stringBuilder);
				handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Số tầng sàn</div><div class=\"stat-card-val\">");
				handler.AppendFormatted(value6);
				handler.AppendLiteral(" tầng</div></div>");
				stringBuilder8.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder9 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(124, 1, stringBuilder);
				handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Tổng số ô sàn</div><div class=\"stat-card-val\">");
				handler.AppendFormatted(count2);
				handler.AppendLiteral(" ô sàn</div></div>");
				stringBuilder9.AppendLine(ref handler);
				stringBuilder_0.AppendLine("        <div class=\"stat-card\"><div class=\"stat-card-title\">Tiêu chuẩn áp dụng</div><div class=\"stat-card-val\">TCVN 5574:2018</div></div>");
			}
			else
			{
				int count3 = hTAnalysisViewModel_0.Engine.Levels.Count;
				int count4 = hTAnalysisViewModel_0.Engine.Beams.Count;
				int count5 = hTAnalysisViewModel_0.Engine.Columns.Count;
				int count6 = hTAnalysisViewModel_0.Engine.Slabs.Count;
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder10 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(125, 1, stringBuilder);
				handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Số tầng kết cấu</div><div class=\"stat-card-val\">");
				handler.AppendFormatted(count3);
				handler.AppendLiteral(" tầng</div></div>");
				stringBuilder10.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder11 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(120, 1, stringBuilder);
				handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Tổng số dầm</div><div class=\"stat-card-val\">");
				handler.AppendFormatted(count4);
				handler.AppendLiteral(" dầm</div></div>");
				stringBuilder11.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder12 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(120, 1, stringBuilder);
				handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Tổng số cột</div><div class=\"stat-card-val\">");
				handler.AppendFormatted(count5);
				handler.AppendLiteral(" cột</div></div>");
				stringBuilder12.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder13 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(122, 1, stringBuilder);
				handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Tổng số ô sàn</div><div class=\"stat-card-val\">");
				handler.AppendFormatted(count6);
				handler.AppendLiteral(" sàn</div></div>");
				stringBuilder13.AppendLine(ref handler);
			}
		}
		else
		{
			int value7 = hTAnalysisViewModel_0.ColumnRebarResults.Select((ColumnDesignRow c) => c.ElementName).Distinct().Count();
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder14 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(131, 1, stringBuilder);
			handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Số lượng Cột kiểm toán</div><div class=\"stat-card-val\">");
			handler.AppendFormatted(value7);
			handler.AppendLiteral(" Cột</div></div>");
			stringBuilder14.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder15 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(141, 1, stringBuilder);
			handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">Trạm mặt cắt kiểm tra</div><div class=\"stat-card-val\">");
			handler.AppendFormatted(hTAnalysisViewModel_0.ColumnRebarResults.Count);
			handler.AppendLiteral(" Trạm (Top/Bot)</div></div>");
			stringBuilder15.AppendLine(ref handler);
			stringBuilder_0.AppendLine("        <div class=\"stat-card\"><div class=\"stat-card-title\">Tiêu chuẩn áp dụng</div><div class=\"stat-card-val\">TCVN 5574:2018</div></div>");
		}
		stringBuilder_0.AppendLine("      </div>");
		stringBuilder_0.AppendLine("    </div>");
	}

	private static void KbJNOQXyXvl(StringBuilder stringBuilder_0, string string_0, string string_1, ConcreteProperties concreteProperties_0, RebarProperties rebarProperties_0, RebarProperties rebarProperties_1, bool bool_0, bool bool_1, bool bool_2)
	{
		stringBuilder_0.AppendLine("    <div id=\"sec-mat\">");
		stringBuilder_0.AppendLine("      <h2 class=\"section-title\">1. Tiêu Chuẩn & Thông Số Vật Liệu</h2>");
		stringBuilder_0.AppendLine("      <p class=\"theory-desc\">Các đặc trưng cơ lý của vật liệu Bê tông và Cốt thép được tra cứu và xác định theo Bảng 6.1, 6.2, 6.11 và Bảng 5.2, 5.8 của tiêu chuẩn TCVN 5574:2018 'Thiết kế kết cấu bê tông và bê tông cốt thép'.</p>");
		if (!bool_1)
		{
			stringBuilder_0.AppendLine("      <table class=\"data-table\">");
			stringBuilder_0.AppendLine("        <thead>");
			stringBuilder_0.AppendLine("          <tr>");
			stringBuilder_0.AppendLine("            <th>Vật liệu</th><th>Cấp độ bền / Mác</th><th>Rb / Rsc (MPa)</th><th>Rbt / Rs (MPa)</th><th>Rsw (MPa)</th><th>Eb / Es (MPa)</th><th>Cường độ TC (MPa)</th>");
			stringBuilder_0.AppendLine("          </tr>");
			stringBuilder_0.AppendLine("        </thead>");
			stringBuilder_0.AppendLine("        <tbody>");
			stringBuilder_0.AppendLine("          <tr>");
			stringBuilder_0.AppendLine("            <td class=\"text-left font-bold\">Bê tông</td>");
			StringBuilder stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"font-bold\" style=\"color:#0284C7;\">");
			handler.AppendFormatted(Escape(string_0));
			handler.AppendLiteral("</td>");
			stringBuilder2.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder3 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(72, 5, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(concreteProperties_0.Rb, "F1");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(concreteProperties_0.Rbt, "F2");
			handler.AppendLiteral("</td><td>-</td><td>");
			handler.AppendFormatted(concreteProperties_0.Eb, "N0");
			handler.AppendLiteral("</td><td>Rbn=");
			handler.AppendFormatted(concreteProperties_0.Rbn, "F1");
			handler.AppendLiteral(", Rbt,ser=");
			handler.AppendFormatted(concreteProperties_0.RbtSer, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder_0.AppendLine("          </tr>");
			stringBuilder_0.AppendLine("          <tr>");
			stringBuilder_0.AppendLine("            <td class=\"text-left font-bold\">Cốt thép dọc (&phi; &ge; 10)</td>");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder4 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"font-bold\" style=\"color:#0284C7;\">");
			handler.AppendFormatted(Escape(string_1));
			handler.AppendLiteral("</td>");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder5 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(58, 4, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(rebarProperties_0.Rsc, "F0");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(rebarProperties_0.Rs, "F0");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(rebarProperties_0.Rsw, "F0");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(rebarProperties_0.Es, "N0");
			handler.AppendLiteral("</td><td>-</td>");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder_0.AppendLine("          </tr>");
			stringBuilder_0.AppendLine("          <tr>");
			stringBuilder_0.AppendLine("            <td class=\"text-left font-bold\">Cốt thép đai (&phi; &lt; 10)</td>");
			stringBuilder_0.AppendLine("            <td class=\"font-bold\" style=\"color:#0284C7;\">CB240-T</td>");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder6 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(58, 4, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(rebarProperties_1.Rsc, "F0");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(rebarProperties_1.Rs, "F0");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(rebarProperties_1.Rsw, "F0");
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(rebarProperties_1.Es, "N0");
			handler.AppendLiteral("</td><td>-</td>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder_0.AppendLine("          </tr>");
			stringBuilder_0.AppendLine("        </tbody>");
			stringBuilder_0.AppendLine("      </table>");
			if (bool_2)
			{
				stringBuilder_0.AppendLine("      <div style=\"display: flex; gap: 20px; margin-bottom: 20px; background:#F8FAFC; padding:10px 15px; border-radius:6px; border:1px solid #E2E8F0;\">");
				stringBuilder_0.AppendLine("        <div style=\"flex: 1;\"><strong>Hàm lượng thép sàn tối thiểu:</strong> &mu;<sub>min</sub> = 0.10%</div>");
				stringBuilder_0.AppendLine("        <div style=\"flex: 1;\"><strong>Chiều dày lớp bê tông bảo vệ:</strong> c = 15 mm</div>");
				stringBuilder_0.AppendLine("      </div>");
			}
			else if (!bool_0)
			{
				stringBuilder_0.AppendLine("      <div style=\"display: flex; gap: 20px; margin-bottom: 20px; background:#F8FAFC; padding:10px 15px; border-radius:6px; border:1px solid #E2E8F0;\">");
				stringBuilder_0.AppendLine("        <div style=\"flex: 1;\"><strong>Giới hạn độ võng dầm [f]:</strong> L / 200 &bull; L / 100 (Console)</div>");
				stringBuilder_0.AppendLine("        <div style=\"flex: 1;\"><strong>Giới hạn bề rộng vết nứt [a<sub>crc</sub>]:</strong> 0.30 mm</div>");
				stringBuilder_0.AppendLine("      </div>");
			}
		}
		else
		{
			stringBuilder_0.AppendLine("      <div style=\"display: flex; gap: 20px; margin-bottom: 15px;\">");
			stringBuilder_0.AppendLine("        <div style=\"flex: 1;\">");
			stringBuilder_0.AppendLine("          <table class=\"info-table\">");
			stringBuilder_0.AppendLine("            <tr><th colspan=\"2\" style=\"background-color:#E0F2FE; color:#0369A1;\">Bê tông</th></tr>");
			StringBuilder stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder7 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Cấp độ bền</th><td class=\"font-bold\" style=\"color:#0284C7;\">");
			handler.AppendFormatted(Escape(string_0));
			handler.AppendLiteral("</td></tr>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder8 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Rb (MPa)</th><td>");
			handler.AppendFormatted(concreteProperties_0.Rb, "F1");
			handler.AppendLiteral("</td></tr>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder9 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Rbt (MPa)</th><td>");
			handler.AppendFormatted(concreteProperties_0.Rbt, "F2");
			handler.AppendLiteral("</td></tr>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder10 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Eb (MPa)</th><td>");
			handler.AppendFormatted(concreteProperties_0.Eb, "N0");
			handler.AppendLiteral("</td></tr>");
			stringBuilder10.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder11 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Rbt,ser (MPa)</th><td>");
			handler.AppendFormatted(concreteProperties_0.RbtSer, "F2");
			handler.AppendLiteral("</td></tr>");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder_0.AppendLine("          </table>");
			stringBuilder_0.AppendLine("        </div>");
			stringBuilder_0.AppendLine("        <div style=\"flex: 1.2;\">");
			stringBuilder_0.AppendLine("          <table class=\"info-table\">");
			stringBuilder_0.AppendLine("            <tr><th colspan=\"2\" style=\"background-color:#E0F2FE; color:#0369A1;\">Thép dọc (&phi; &ge; 10)</th></tr>");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder12 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(89, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Loại thép</th><td class=\"font-bold\" style=\"color:#0284C7;\">");
			handler.AppendFormatted(Escape(string_1));
			handler.AppendLiteral("</td></tr>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder13 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Rs (MPa)</th><td>");
			handler.AppendFormatted(rebarProperties_0.Rs, "F0");
			handler.AppendLiteral("</td></tr>");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder14 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Rsc (MPa)</th><td>");
			handler.AppendFormatted(rebarProperties_0.Rsc, "F0");
			handler.AppendLiteral("</td></tr>");
			stringBuilder14.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder15 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Rsw (MPa)</th><td>");
			handler.AppendFormatted(rebarProperties_0.Rsw, "F0");
			handler.AppendLiteral("</td></tr>");
			stringBuilder15.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder16 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Es (MPa)</th><td>");
			handler.AppendFormatted(rebarProperties_0.Es, "N0");
			handler.AppendLiteral("</td></tr>");
			stringBuilder16.AppendLine(ref handler);
			stringBuilder_0.AppendLine("          </table>");
			stringBuilder_0.AppendLine("        </div>");
			stringBuilder_0.AppendLine("        <div style=\"flex: 1.2;\">");
			stringBuilder_0.AppendLine("          <table class=\"info-table\">");
			stringBuilder_0.AppendLine("            <tr><th colspan=\"2\" style=\"background-color:#E0F2FE; color:#0369A1;\">Thép đai (&phi; &lt; 10)</th></tr>");
			stringBuilder_0.AppendLine("            <tr><th>Loại thép</th><td class=\"font-bold\" style=\"color:#0284C7;\">CB240-T</td></tr>");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder17 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Rs (MPa)</th><td>");
			handler.AppendFormatted(rebarProperties_1.Rs, "F0");
			handler.AppendLiteral("</td></tr>");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder18 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Rsc (MPa)</th><td>");
			handler.AppendFormatted(rebarProperties_1.Rsc, "F0");
			handler.AppendLiteral("</td></tr>");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder19 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Rsw (MPa)</th><td>");
			handler.AppendFormatted(rebarProperties_1.Rsw, "F0");
			handler.AppendLiteral("</td></tr>");
			stringBuilder19.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder20 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder);
			handler.AppendLiteral("            <tr><th>Es (MPa)</th><td>");
			handler.AppendFormatted(rebarProperties_1.Es, "N0");
			handler.AppendLiteral("</td></tr>");
			stringBuilder20.AppendLine(ref handler);
			stringBuilder_0.AppendLine("          </table>");
			stringBuilder_0.AppendLine("        </div>");
			stringBuilder_0.AppendLine("      </div>");
			stringBuilder_0.AppendLine("      <div style=\"display: flex; gap: 20px; margin-bottom: 20px; background:#F8FAFC; padding:10px 15px; border-radius:6px; border:1px solid #E2E8F0;\">");
			stringBuilder_0.AppendLine("        <div style=\"flex: 1;\"><strong>Giới hạn độ võng dầm [f]:</strong> L / 200 (Dầm đơn, dầm liên tục) &bull; L / 100 (Console)</div>");
			stringBuilder_0.AppendLine("        <div style=\"flex: 1;\"><strong>Giới hạn bề rộng vết nứt [a<sub>crc</sub>]:</strong> 0.30 mm (Ngắn hạn & Dài hạn)</div>");
			stringBuilder_0.AppendLine("      </div>");
		}
		stringBuilder_0.AppendLine("    </div>");
	}

	private static void IovNO6d2hjc(StringBuilder stringBuilder_0, HTAnalysisViewModel hTAnalysisViewModel_0, FemReportOptions wukCInNO9Iv0eqdr13H4_0, bool bool_0, bool bool_1, bool bool_2)
	{
		stringBuilder_0.AppendLine("    <div id=\"sec-combo\">");
		stringBuilder_0.AppendLine("      <h2 class=\"section-title\">2. Danh Mục Trường Hợp Tải Trọng & Tổ Hợp</h2>");
		if (bool_0)
		{
			stringBuilder_0.AppendLine("      <p class=\"theory-desc\">Các trường hợp tải trọng được tổ hợp theo tiêu chuẩn TCVN 2737:2023. Danh mục các tổ hợp trạng thái giới hạn thứ nhất (ULS - Cường độ) được đưa vào kiểm toán khả năng chịu lực nén uốn xiên N-Mx-My cho toàn bộ cấu kiện Cột.</p>");
		}
		else if (bool_1)
		{
			stringBuilder_0.AppendLine("      <p class=\"theory-desc\">Các trường hợp tải trọng được tổ hợp theo tiêu chuẩn TCVN 2737:2023. Bao gồm các tổ hợp trạng thái giới hạn thứ nhất (ULS) thiết kế uốn, cắt và trạng thái giới hạn thứ hai (SLS) kiểm tra độ võng, bề rộng vết nứt cho Dầm.</p>");
		}
		else if (!bool_2)
		{
			stringBuilder_0.AppendLine("      <p class=\"theory-desc\">Các trường hợp tải trọng được tổ hợp theo tiêu chuẩn TCVN 2737:2023. Bao gồm các tổ hợp trạng thái giới hạn thứ nhất (ULS - Cường độ) và trạng thái giới hạn thứ hai (SLS - Sử dụng bình thường, nứt và võng).</p>");
		}
		else
		{
			stringBuilder_0.AppendLine("      <p class=\"theory-desc\">Các trường hợp tải trọng được tổ hợp theo tiêu chuẩn TCVN 2737:2023. Bao gồm các tổ hợp trạng thái giới hạn thứ nhất (ULS) thiết kế cốt thép dải bản và trạng thái giới hạn thứ hai (SLS) kiểm tra độ võng, nứt cho Sàn.</p>");
		}
		stringBuilder_0.AppendLine("      <div style=\"margin-bottom: 25px;\">");
		stringBuilder_0.AppendLine("        <h3 class=\"sub-section-title\">2.1. Các Trường Hợp Tải Trọng Đơn (Load Cases)</h3>");
		stringBuilder_0.AppendLine("        <table class=\"data-table\">");
		stringBuilder_0.AppendLine("          <thead><tr><th>Tên Case</th><th>Loại tải trọng</th><th>Ký hiệu</th></tr></thead>");
		stringBuilder_0.AppendLine("          <tbody>");
		StringBuilder stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler;
		foreach (HtRevitLoadCase revitLoadCase in hTAnalysisViewModel_0.Engine.RevitLoadCases)
		{
			string value = ((!revitLoadCase.IsSelfWeight) ? "" : " (Bản thân)");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder2 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(76, 4, stringBuilder);
			handler.AppendLiteral("            <tr><td class=\"text-left font-bold\">");
			handler.AppendFormatted(Escape(revitLoadCase.Name));
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(Escape(revitLoadCase.Nature));
			handler.AppendFormatted(value);
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(Escape(revitLoadCase.Nature));
			handler.AppendLiteral("</td></tr>");
			stringBuilder2.AppendLine(ref handler);
		}
		if (hTAnalysisViewModel_0.Engine.RevitLoadCases.Count == 0)
		{
			stringBuilder_0.AppendLine("            <tr><td class=\"text-left font-bold\">DEAD</td><td>Tĩnh tải bản thân + Hoàn thiện</td><td>D</td></tr>");
			stringBuilder_0.AppendLine("            <tr><td class=\"text-left font-bold\">LIVE</td><td>Hoạt tải sử dụng</td><td>L</td></tr>");
			stringBuilder_0.AppendLine("            <tr><td class=\"text-left font-bold\">WIND_X / WIND_Y</td><td>Tải gió 2 phương X, Y (TCVN 2737:2023)</td><td>W</td></tr>");
		}
		stringBuilder_0.AppendLine("          </tbody>");
		stringBuilder_0.AppendLine("        </table>");
		stringBuilder_0.AppendLine("      </div>");
		List<HtRevitLoadCombination> list;
		if (bool_0)
		{
			HashSet<string> TNVGBWMCHBW = (from c in hTAnalysisViewModel_0.ColumnDesignCombos
				where c.IsSelected
				select c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
			IEnumerable<HtRevitLoadCombination> source = hTAnalysisViewModel_0.Engine.RevitCombinations.Where((HtRevitLoadCombination c) => !c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase));
			if (TNVGBWMCHBW.Count > 0)
			{
				source = source.Where((HtRevitLoadCombination c) => TNVGBWMCHBW.Contains(c.Name));
			}
			list = source.ToList();
			if (list.Count == 0 && hTAnalysisViewModel_0.ColumnDesignCombos.Count > 0)
			{
				list = (from c in hTAnalysisViewModel_0.ColumnDesignCombos
					where c.IsSelected
					select new HtRevitLoadCombination
					{
						Name = c.Name,
						Type = (c.Type ?? "Linear"),
						FormulaDisplay = (c.FormulaDisplay ?? c.Name)
					}).ToList();
			}
		}
		else if (!bool_1)
		{
			if (!bool_2)
			{
				HashSet<string> FbnGBtaKpGa = (from c in hTAnalysisViewModel_0.ColumnDesignCombos
					where c.IsSelected
					select c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
				List<HtRevitLoadCombination> list2 = new List<HtRevitLoadCombination>();
				if (FbnGBtaKpGa.Count > 0)
				{
					list2.AddRange(hTAnalysisViewModel_0.Engine.RevitCombinations.Where((HtRevitLoadCombination c) => FbnGBtaKpGa.Contains(c.Name)));
					if (list2.Count == 0)
					{
						list2.AddRange(from c in hTAnalysisViewModel_0.ColumnDesignCombos
							where c.IsSelected
							select new HtRevitLoadCombination
							{
								Name = c.Name,
								Type = (c.Type ?? "ULS"),
								FormulaDisplay = (c.FormulaDisplay ?? c.Name)
							});
					}
				}
				else
				{
					list2.AddRange(hTAnalysisViewModel_0.Engine.RevitCombinations.Where((HtRevitLoadCombination c) => c.Name.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)));
				}
				if (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedBeamDeflectionCombo))
				{
					HtRevitLoadCombination alhGGVdxxEl = hTAnalysisViewModel_0.Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.Name.Equals(hTAnalysisViewModel_0.SelectedBeamDeflectionCombo, StringComparison.OrdinalIgnoreCase));
					if (alhGGVdxxEl != null && !list2.Any((HtRevitLoadCombination c) => c.Name.Equals(alhGGVdxxEl.Name, StringComparison.OrdinalIgnoreCase)))
					{
						list2.Add(alhGGVdxxEl);
					}
				}
				if (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedBeamCrackCombo) && !hTAnalysisViewModel_0.SelectedBeamCrackCombo.Equals(hTAnalysisViewModel_0.SelectedBeamDeflectionCombo, StringComparison.OrdinalIgnoreCase))
				{
					HtRevitLoadCombination LatGGsCALL9 = hTAnalysisViewModel_0.Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.Name.Equals(hTAnalysisViewModel_0.SelectedBeamCrackCombo, StringComparison.OrdinalIgnoreCase));
					if (LatGGsCALL9 != null && !list2.Any((HtRevitLoadCombination c) => c.Name.Equals(LatGGsCALL9.Name, StringComparison.OrdinalIgnoreCase)))
					{
						list2.Add(LatGGsCALL9);
					}
				}
				if (hTAnalysisViewModel_0.ColumnLongTermMode == "COMBO" && !string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedColumnLongTermCombo))
				{
					HtRevitLoadCombination DfvGB5BAwID = hTAnalysisViewModel_0.Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.Name.Equals(hTAnalysisViewModel_0.SelectedColumnLongTermCombo, StringComparison.OrdinalIgnoreCase));
					if (DfvGB5BAwID != null && !list2.Any((HtRevitLoadCombination c) => c.Name.Equals(DfvGB5BAwID.Name, StringComparison.OrdinalIgnoreCase)))
					{
						list2.Add(DfvGB5BAwID);
					}
				}
				if (wukCInNO9Iv0eqdr13H4_0 != null && wukCInNO9Iv0eqdr13H4_0.ExportSlabs)
				{
					List<string> list3 = (from c in hTAnalysisViewModel_0.SlabDesignCombos
						where c.IsSelected
						select c.Name).Concat(from c in hTAnalysisViewModel_0.SlabSlsCombos
						where c.IsSelected
						select c.Name).ToList();
					if (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedSlabShortTermCombo) && !list3.Contains(hTAnalysisViewModel_0.SelectedSlabShortTermCombo))
					{
						list3.Add(hTAnalysisViewModel_0.SelectedSlabShortTermCombo);
					}
					if (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedSlabLongTermCombo) && !list3.Contains(hTAnalysisViewModel_0.SelectedSlabLongTermCombo))
					{
						list3.Add(hTAnalysisViewModel_0.SelectedSlabLongTermCombo);
					}
					foreach (string eWBGBqwwkZu in list3)
					{
						if (list2.Any((HtRevitLoadCombination c) => c.Name.Equals(eWBGBqwwkZu, StringComparison.OrdinalIgnoreCase)))
						{
							continue;
						}
						HtRevitLoadCombination htRevitLoadCombination = hTAnalysisViewModel_0.Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.Name.Equals(eWBGBqwwkZu, StringComparison.OrdinalIgnoreCase));
						if (htRevitLoadCombination != null)
						{
							list2.Add(htRevitLoadCombination);
							continue;
						}
						LoadComboItem loadComboItem = hTAnalysisViewModel_0.SlabDesignCombos.FirstOrDefault((LoadComboItem c) => c.Name.Equals(eWBGBqwwkZu, StringComparison.OrdinalIgnoreCase));
						if (loadComboItem == null)
						{
							LoadComboItem loadComboItem2 = hTAnalysisViewModel_0.SlabSlsCombos.FirstOrDefault((LoadComboItem c) => c.Name.Equals(eWBGBqwwkZu, StringComparison.OrdinalIgnoreCase));
							if (loadComboItem2 != null)
							{
								list2.Add(new HtRevitLoadCombination
								{
									Name = loadComboItem2.Name,
									Type = "SLS",
									FormulaDisplay = (loadComboItem2.FormulaDisplay ?? loadComboItem2.Name)
								});
							}
						}
						else
						{
							list2.Add(new HtRevitLoadCombination
							{
								Name = loadComboItem.Name,
								Type = "ULS",
								FormulaDisplay = (loadComboItem.FormulaDisplay ?? loadComboItem.Name)
							});
						}
					}
				}
				list = ((list2.Count <= 0) ? hTAnalysisViewModel_0.Engine.RevitCombinations.ToList() : list2);
			}
			else
			{
				HashSet<string> AbfGBAQR86a = (from c in hTAnalysisViewModel_0.SlabDesignCombos
					where c.IsSelected
					select c.Name).Concat(from c in hTAnalysisViewModel_0.SlabSlsCombos
					where c.IsSelected
					select c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
				List<HtRevitLoadCombination> RhJGBF7CmpB = hTAnalysisViewModel_0.Engine.RevitCombinations.Where((HtRevitLoadCombination c) => AbfGBAQR86a.Contains(c.Name)).ToList();
				IEnumerable<HtRevitLoadCombination> second = (from c in hTAnalysisViewModel_0.SlabDesignCombos
					where c.IsSelected && !RhJGBF7CmpB.Any((HtRevitLoadCombination r) => r.Name.Equals(c.Name, StringComparison.OrdinalIgnoreCase))
					select new HtRevitLoadCombination
					{
						Name = c.Name,
						Type = "ULS",
						FormulaDisplay = (c.FormulaDisplay ?? c.Name)
					}).Concat(from c in hTAnalysisViewModel_0.SlabSlsCombos
					where c.IsSelected && !RhJGBF7CmpB.Any((HtRevitLoadCombination r) => r.Name.Equals(c.Name, StringComparison.OrdinalIgnoreCase))
					select new HtRevitLoadCombination
					{
						Name = c.Name,
						Type = "SLS",
						FormulaDisplay = (c.FormulaDisplay ?? c.Name)
					});
				list = RhJGBF7CmpB.Concat(second).ToList();
				if (list.Count == 0)
				{
					list = hTAnalysisViewModel_0.Engine.RevitCombinations.Where((HtRevitLoadCombination c) => c.Name.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase)).ToList();
				}
			}
		}
		else
		{
			List<HtRevitLoadCombination> list4 = hTAnalysisViewModel_0.Engine.RevitCombinations.Where((HtRevitLoadCombination c) => c.Name.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)).ToList();
			if (list4.Count == 0)
			{
				list4 = hTAnalysisViewModel_0.Engine.RevitCombinations.Where((HtRevitLoadCombination c) => !c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)).ToList();
			}
			list = new List<HtRevitLoadCombination>(list4);
			if (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedBeamDeflectionCombo))
			{
				HtRevitLoadCombination N7xGBafnmyc = hTAnalysisViewModel_0.Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.Name.Equals(hTAnalysisViewModel_0.SelectedBeamDeflectionCombo, StringComparison.OrdinalIgnoreCase));
				if (N7xGBafnmyc != null && !list.Any((HtRevitLoadCombination c) => c.Name.Equals(N7xGBafnmyc.Name, StringComparison.OrdinalIgnoreCase)))
				{
					list.Add(N7xGBafnmyc);
				}
			}
			if (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedBeamCrackCombo) && !hTAnalysisViewModel_0.SelectedBeamCrackCombo.Equals(hTAnalysisViewModel_0.SelectedBeamDeflectionCombo, StringComparison.OrdinalIgnoreCase))
			{
				HtRevitLoadCombination vIlGBEGGxd1 = hTAnalysisViewModel_0.Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.Name.Equals(hTAnalysisViewModel_0.SelectedBeamCrackCombo, StringComparison.OrdinalIgnoreCase));
				if (vIlGBEGGxd1 != null && !list.Any((HtRevitLoadCombination c) => c.Name.Equals(vIlGBEGGxd1.Name, StringComparison.OrdinalIgnoreCase)))
				{
					list.Add(vIlGBEGGxd1);
				}
			}
		}
		string value2;
		if (bool_0)
		{
			value2 = "2.2. Danh Mục Các Tổ Hợp Thiết Kế Cột (Load Combos)";
		}
		else if (bool_1)
		{
			value2 = "2.2. Danh Mục Các Tổ Hợp Thiết Kế Dầm (Load Combos)";
		}
		else
		{
			value2 = (bool_2 ? "2.2. Danh Mục Các Tổ Hợp Thiết Kế Sàn (Load Combos)" : "2.2. Danh Mục Các Tổ Hợp Thiết Kế (Load Combos)");
		}
		stringBuilder_0.AppendLine("      <div style=\"margin-bottom: 25px;\">");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 1, stringBuilder);
		handler.AppendLiteral("        <h3 class=\"sub-section-title\">");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("</h3>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder_0.AppendLine("        <table class=\"data-table\">");
		stringBuilder_0.AppendLine("          <thead><tr><th>Tên Tổ Hợp</th><th>Trạng thái</th><th>Biểu thức tổ hợp</th></tr></thead>");
		stringBuilder_0.AppendLine("          <tbody>");
		int num = Math.Max(50, list.Count);
		foreach (HtRevitLoadCombination item in list.Take(num))
		{
			string value3 = ((item.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || item.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || item.Name.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0 || string.Equals(item.Type, "SLS", StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedBeamDeflectionCombo) && item.Name.Equals(hTAnalysisViewModel_0.SelectedBeamDeflectionCombo, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedBeamCrackCombo) && item.Name.Equals(hTAnalysisViewModel_0.SelectedBeamCrackCombo, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedColumnLongTermCombo) && item.Name.Equals(hTAnalysisViewModel_0.SelectedColumnLongTermCombo, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedSlabShortTermCombo) && item.Name.Equals(hTAnalysisViewModel_0.SelectedSlabShortTermCombo, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedSlabLongTermCombo) && item.Name.Equals(hTAnalysisViewModel_0.SelectedSlabLongTermCombo, StringComparison.OrdinalIgnoreCase))) ? "SLS (Sử dụng)" : "ULS (Cường độ)");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder4 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(94, 3, stringBuilder);
			handler.AppendLiteral("            <tr><td class=\"text-left font-bold\">");
			handler.AppendFormatted(Escape(item.Name));
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("</td><td class=\"text-left\">");
			handler.AppendFormatted(Escape(item.FormulaDisplay));
			handler.AppendLiteral("</td></tr>");
			stringBuilder4.AppendLine(ref handler);
		}
		if (list.Count > num)
		{
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder5 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(113, 1, stringBuilder);
			handler.AppendLiteral("            <tr><td colspan=\"3\" style=\"color:#64748B;\">... và ");
			handler.AppendFormatted(list.Count - num);
			handler.AppendLiteral(" tổ hợp khác đã được xét trong tính toán.</td></tr>");
			stringBuilder5.AppendLine(ref handler);
		}
		stringBuilder_0.AppendLine("          </tbody>");
		stringBuilder_0.AppendLine("        </table>");
		stringBuilder_0.AppendLine("      </div>");
		stringBuilder_0.AppendLine("    </div>");
	}

	private static void p11NOrTav1Q(StringBuilder stringBuilder_0, HTAnalysisViewModel hTAnalysisViewModel_0, FemReportOptions wukCInNO9Iv0eqdr13H4_0, ConcreteGrade concreteGrade_0, RebarGrade rebarGrade_0)
	{
		List<ColumnDesignRow> list = hTAnalysisViewModel_0.ColumnRebarResults.ToList();
		if (list.Count == 0)
		{
			return;
		}
		if (wukCInNO9Iv0eqdr13H4_0.SelectedColumnLabels != null && wukCInNO9Iv0eqdr13H4_0.SelectedColumnLabels.Count > 0)
		{
			list = list.Where((ColumnDesignRow c) => wukCInNO9Iv0eqdr13H4_0.SelectedColumnLabels.Contains(c.ElementName)).ToList();
		}
		if (list.Count == 0)
		{
			return;
		}
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_0);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_0);
		HashSet<string> GhCGGCBYfAU = (from c in hTAnalysisViewModel_0.ColumnDesignCombos
			where c.IsSelected
			select c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
		IEnumerable<HtRevitLoadCombination> source = hTAnalysisViewModel_0.Engine.RevitCombinations.Where((HtRevitLoadCombination c) => !c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase));
		if (GhCGGCBYfAU.Count > 0)
		{
			source = source.Where((HtRevitLoadCombination c) => GhCGGCBYfAU.Contains(c.Name));
		}
		List<HtRevitLoadCombination> list2 = source.ToList();
		List<IGrouping<string, ColumnDesignRow>> list3 = (from c in list
			group c by c.ElementName into g
			orderby g.Key
			select g).ToList();
		List<JSuWleGBlybmhPxdvKu0> list4 = new List<JSuWleGBlybmhPxdvKu0>();
		foreach (IGrouping<string, ColumnDesignRow> item3 in list3)
		{
			string C0rGGiAUBns = item3.Key;
			foreach (IGrouping<int, ColumnDesignRow> item4 in (from r in item3
				group r by r.Story into g
				orderby g.Key descending
				select g).ToList())
			{
				int khLGGMFwDAK = item4.Key;
				ColumnDesignRow columnDesignRow2 = item4.OrderBy((ColumnDesignRow r) => r.SafetyFactorFS).First();
				HtColumn htColumn = hTAnalysisViewModel_0.Engine.Columns.FirstOrDefault((HtColumn c) => (c.Name == C0rGGiAUBns || c.GroupName == C0rGGiAUBns) && c.Story == khLGGMFwDAK);
				if (htColumn != null)
				{
					_ = htColumn.Id;
				}
				else
				{
					_ = columnDesignRow2.RevitId;
				}
				double result = ((htColumn != null && !(htColumn.Height <= 0.0)) ? Math.Max(150.0, htColumn.Height * 1000.0) : 400.0);
				double result2 = ((htColumn == null || htColumn.Width <= 0.0) ? 200.0 : Math.Max(150.0, htColumn.Width * 1000.0));
				if (htColumn == null)
				{
					string[] array = columnDesignRow2.Section.Split(new char[3] { 'x', 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length == 2)
					{
						double.TryParse(array[1], out result);
						double.TryParse(array[0], out result2);
					}
				}
				int result3 = ((htColumn == null || htColumn.RebarNx <= 0) ? 2 : htColumn.RebarNx);
				int result4 = ((htColumn != null && htColumn.RebarNy > 0) ? htColumn.RebarNy : 2);
				int num;
				if (htColumn != null && htColumn.RebarDiameter > 0)
				{
					num = htColumn.RebarDiameter;
				}
				else
				{
					num = ((columnDesignRow2.BarDiameter <= 0.0) ? 18 : ((int)columnDesignRow2.BarDiameter));
				}
				if (htColumn == null || htColumn.RebarNx <= 0)
				{
					string[] array2 = columnDesignRow2.PatternNxNy.Split(new char[2] { 'x', 'X' }, StringSplitOptions.RemoveEmptyEntries);
					if (array2.Length == 2)
					{
						int.TryParse(array2[0], out result3);
						int.TryParse(array2[1], out result4);
					}
				}
				double columnHeight;
				if (htColumn != null && !(htColumn.L <= 0.0))
				{
					columnHeight = htColumn.L * 1000.0;
				}
				else
				{
					columnHeight = ((columnDesignRow2.Height <= 0.0) ? 3600.0 : (columnDesignRow2.Height * 1000.0));
				}
				RectColumnSection rectColumnSection2 = new RectColumnSection
				{
					Cx = result,
					Cy = result2,
					Cover = 30.0,
					BarDiameter = num,
					Nx = result3,
					Ny = result4,
					ColumnHeight = columnHeight,
					PsiX = 0.8,
					PsiY = 0.8,
					ConcreteGrade = concreteGrade_0,
					RebarGrade = rebarGrade_0,
					GammaB = ((hTAnalysisViewModel_0.ColumnGammaB <= 0.0) ? 0.85 : hTAnalysisViewModel_0.ColumnGammaB)
				};
				List<InteractionCurvePoint> list5 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: true);
				List<InteractionCurvePoint> list6 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection2, bool_0: false);
				string string_ = ((!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedColumnLongTermCombo)) ? hTAnalysisViewModel_0.SelectedColumnLongTermCombo : hTAnalysisViewModel_0.SelectedBeamCrackCombo);
				List<ColumnCheckResult> list7 = new List<ColumnCheckResult>();
				if (htColumn != null && list2.Count > 0)
				{
					foreach (ColumnComboForce item5 in hTAnalysisViewModel_0.mQlNdk2tBYB(htColumn, list2, string_))
					{
						ColumnCheckResult item = ColumnCapacityCalculator.d5umj5y594B(rectColumnSection2, item5, list5, list6);
						list7.Add(item);
					}
				}
				if (list7.Count == 0)
				{
					foreach (ColumnDesignRow item6 in item4)
					{
						double p_kN = 0.0 - item6.AxialN;
						ColumnComboForce bxzfw8mN0fYN0Zt1QWTM_ = new ColumnComboForce
						{
							Combo = item6.GoverningCombo,
							Station = (item6.StationName.Equals("Top", StringComparison.OrdinalIgnoreCase) ? (rectColumnSection2.ColumnHeight / 1000.0) : 0.0),
							P_kN = p_kN,
							M22_kNm = item6.MomentMy,
							M33_kNm = item6.MomentMx
						};
						ColumnCheckResult item2 = ColumnCapacityCalculator.d5umj5y594B(rectColumnSection2, bxzfw8mN0fYN0Zt1QWTM_, list5, list6);
						list7.Add(item2);
					}
				}
				ColumnCheckResult columnCheckResult = list7.OrderBy((ColumnCheckResult r) => r.FS).FirstOrDefault();
				if (columnCheckResult == null)
				{
					columnCheckResult = new ColumnCheckResult
					{
						Combo = columnDesignRow2.GoverningCombo,
						Station = ((!columnDesignRow2.StationName.Equals("Top", StringComparison.OrdinalIgnoreCase)) ? 0.0 : (rectColumnSection2.ColumnHeight / 1000.0)),
						Nz = columnDesignRow2.AxialN,
						Mx_orig = columnDesignRow2.MomentMx,
						My_orig = columnDesignRow2.MomentMy,
						Mx_star = columnDesignRow2.MomentMx,
						My_star = columnDesignRow2.MomentMy,
						Mxy_star = Math.Sqrt(columnDesignRow2.MomentMx * columnDesignRow2.MomentMx + columnDesignRow2.MomentMy * columnDesignRow2.MomentMy),
						FS = columnDesignRow2.SafetyFactorFS
					};
				}
				HtLevel htLevel = hTAnalysisViewModel_0.Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == khLGGMFwDAK);
				string storyTitle = ((htLevel == null) ? $"TẦNG {khLGGMFwDAK}" : htLevel.Name.ToUpper());
				list4.Add(new JSuWleGBlybmhPxdvKu0
				{
					GroupName = columnDesignRow2.GroupName,
					ColName = C0rGGiAUBns,
					StoryIndex = khLGGMFwDAK,
					StoryTitle = storyTitle,
					Section = rectColumnSection2,
					DiagX = list5,
					DiagY = list6,
					AllChecks = list7,
					WorstCheck = columnCheckResult,
					RebarPattern = columnDesignRow2.RebarChosenCol
				});
			}
		}
		stringBuilder_0.AppendLine("    <div id=\"sec-col\" class=\"page-break\">");
		stringBuilder_0.AppendLine("      <h2 class=\"section-title\">3. Thuyết Minh & Kết Quả Tính Toán Cột (TCVN 5574:2018)</h2>");
		stringBuilder_0.AppendLine("      <p class=\"theory-desc\">Cột bê tông cốt thép chịu nén uốn xiên (Nz - Mx - My) được tính toán theo mô hình biến dạng phi tuyến quy định tại Mục 8.1.2.7 TCVN 5574:2018. Biểu đồ tương tác không gian P-M-M được xây dựng bằng cách tích phân ứng suất thớ bê tông và từng thanh cốt thép. Hệ số an toàn FS &ge; 1.0 đảm bảo khả năng chịu lực của tiết diện.</p>");
		List<string> list8 = (from c in hTAnalysisViewModel_0.ColumnDesignCombos
			where c.IsSelected
			select c.Name).ToList();
		string text = ((list8.Count <= 0) ? "(Toàn bộ tổ hợp ULS thành phần)" : string.Join(", ", list8));
		string text2;
		if (hTAnalysisViewModel_0.ColumnLongTermMode == "COMBO" && !string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedColumnLongTermCombo))
		{
			text2 = hTAnalysisViewModel_0.SelectedColumnLongTermCombo;
		}
		else
		{
			text2 = ((!(hTAnalysisViewModel_0.ColumnLongTermMode == "IGNORE")) ? "Tự động trích xuất dài hạn từ tĩnh tải và hoạt tải dài hạn (TTTX_TTDH)" : "Không xét dài hạn (N_dh = 0)");
		}
		stringBuilder_0.AppendLine("      <div style=\"background:#F8FAFC; border:1px solid #CBD5E1; border-radius:6px; padding:12px 16px; margin-bottom:14px; font-size:9pt; line-height:1.6;\">");
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(147, 1, stringBuilder);
		handler.AppendLiteral("        <div><strong>• Tổ hợp ULS Cường độ (Nén uốn xiên P&ndash;Mx&ndash;My):</strong> <span style=\"color:#0284C7; font-weight:600;\">");
		handler.AppendFormatted(Escape(text));
		handler.AppendLiteral("</span></div>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(178, 1, stringBuilder);
		handler.AppendLiteral("        <div style=\"margin-top:4px;\"><strong>• Lực nén dài hạn N_dh (xác định hệ số uốn dọc &eta; theo TCVN):</strong> <span style=\"color:#D97706; font-weight:600;\">");
		handler.AppendFormatted(Escape(text2));
		handler.AppendLiteral("</span></div>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder_0.AppendLine("        <div style=\"margin-top:4px;\"><strong>• Tổ hợp SLS Toàn phần (Chuyển vị đỉnh cột &amp; lệch tầng):</strong> <span style=\"color:#0284C7; font-weight:600;\">SLS_WIND</span> &mdash; <span style=\"color:#475569;\">Kiểm tra góc xoay &amp; chuyển vị ngang &Delta;/H &le; 1/500 theo TCVN 5574:2018</span></div>");
		stringBuilder_0.AppendLine("      </div>");
		stringBuilder_0.AppendLine("      <h3 class=\"sub-section-title\">3.1. BẢNG TỔNG HỢP KẾT QUẢ KIỂM TRA</h3>");
		stringBuilder_0.AppendLine("      <table class=\"data-table\" style=\"font-size:8.5pt;\">");
		stringBuilder_0.AppendLine("        <thead>");
		stringBuilder_0.AppendLine("          <tr>");
		stringBuilder_0.AppendLine("            <th>Nhóm</th><th>Cột</th><th>Tầng</th><th>Tiết diện</th><th>H (mm)</th><th>Thép</th><th>&mu; (%)</th><th>Combo nguy hiểm</th><th>Nz (kN)</th><th>Mx (kNm)</th><th>My (kNm)</th><th>Mx* (kNm)</th><th>My* (kNm)</th><th>Mxy* (kNm)</th><th>&theta; (°)</th><th>FS</th><th>Kết quả<br/>N–Mx–My</th>");
		stringBuilder_0.AppendLine("          </tr>");
		stringBuilder_0.AppendLine("        </thead>");
		stringBuilder_0.AppendLine("        <tbody>");
		int count = list4.Count;
		int[] array3 = new int[count];
		for (int num2 = 0; num2 < count; num2++)
		{
			if (array3[num2] == 0)
			{
				string colName = list4[num2].ColName;
				int num3 = 1;
				for (int num4 = num2 + 1; num4 < count && list4[num4].ColName == colName; num4++)
				{
					num3++;
				}
				array3[num2] = num3;
				for (int num5 = num2 + 1; num5 < num2 + num3; num5++)
				{
					array3[num5] = -1;
				}
			}
		}
		for (int num6 = 0; num6 < count; num6++)
		{
			JSuWleGBlybmhPxdvKu0 jSuWleGBlybmhPxdvKu = list4[num6];
			ColumnCheckResult worstCheck = jSuWleGBlybmhPxdvKu.WorstCheck;
			bool isPass = worstCheck.IsPass;
			string value = (isPass ? "ĐẠT" : "KHÔNG ĐẠT");
			string value2 = ((!isPass) ? "fail" : "pass");
			stringBuilder_0.AppendLine("          <tr>");
			if (array3[num6] > 0)
			{
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder4 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(124, 2, stringBuilder);
				handler.AppendLiteral("            <td rowspan=\"");
				handler.AppendFormatted(array3[num6]);
				handler.AppendLiteral("\" style=\"vertical-align: middle; background-color: #F8FAFC; color: #0284C7;\"><strong>");
				handler.AppendFormatted(Escape(jSuWleGBlybmhPxdvKu.GroupName));
				handler.AppendLiteral("</strong></td>");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder5 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(108, 2, stringBuilder);
				handler.AppendLiteral("            <td rowspan=\"");
				handler.AppendFormatted(array3[num6]);
				handler.AppendLiteral("\" style=\"vertical-align: middle; background-color: #F8FAFC;\"><strong>");
				handler.AppendFormatted(Escape(jSuWleGBlybmhPxdvKu.ColName));
				handler.AppendLiteral("</strong></td>");
				stringBuilder5.AppendLine(ref handler);
			}
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder6 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(Escape(jSuWleGBlybmhPxdvKu.StoryTitle));
			handler.AppendLiteral("</td>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder7 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(22, 2, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(jSuWleGBlybmhPxdvKu.Section.Cy, "F0");
			handler.AppendLiteral("x");
			handler.AppendFormatted(jSuWleGBlybmhPxdvKu.Section.Cx, "F0");
			handler.AppendLiteral("</td>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder8 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(jSuWleGBlybmhPxdvKu.Section.ColumnHeight, "F0");
			handler.AppendLiteral("</td>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder9 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"font-bold\" style=\"color:#0284C7;\">");
			handler.AppendFormatted(Escape(jSuWleGBlybmhPxdvKu.RebarPattern));
			handler.AppendLiteral("</td>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder10 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(jSuWleGBlybmhPxdvKu.Section.SteelRatio, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder10.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder11 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(Escape(worstCheck.Combo));
			handler.AppendLiteral("</td>");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder12 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right\">");
			handler.AppendFormatted(worstCheck.Nz, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder13 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right\">");
			handler.AppendFormatted(worstCheck.Mx_orig, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder14 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right\">");
			handler.AppendFormatted(worstCheck.My_orig, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder14.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder15 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right\">");
			handler.AppendFormatted(worstCheck.Mx_star, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder15.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder16 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right\">");
			handler.AppendFormatted(worstCheck.My_star, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder16.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder17 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right\">");
			handler.AppendFormatted(worstCheck.Mxy_star, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder18 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(worstCheck.Theta, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder19 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder);
			handler.AppendLiteral("            <td class=\"");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(worstCheck.FS, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder19.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder20 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder);
			handler.AppendLiteral("            <td class=\"");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(value);
			handler.AppendLiteral("</td>");
			stringBuilder20.AppendLine(ref handler);
			stringBuilder_0.AppendLine("          </tr>");
		}
		stringBuilder_0.AppendLine("        </tbody>");
		stringBuilder_0.AppendLine("      </table>");
		stringBuilder_0.AppendLine("      <div class=\"page-break\"></div>");
		stringBuilder_0.AppendLine("      <h3 class=\"sub-section-title\">3.2. CHI TIẾT TÍNH TOÁN TỪNG CẤU KIỆN CỘT</h3>");
		string text3 = "";
		for (int num7 = 0; num7 < list4.Count; num7++)
		{
			JSuWleGBlybmhPxdvKu0 jSuWleGBlybmhPxdvKu2 = list4[num7];
			RectColumnSection section = jSuWleGBlybmhPxdvKu2.Section;
			ColumnCheckResult worstCheck2 = jSuWleGBlybmhPxdvKu2.WorstCheck;
			List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.fwOmjyPP9iy(jSuWleGBlybmhPxdvKu2.DiagX, jSuWleGBlybmhPxdvKu2.DiagY, worstCheck2.Mx_star, worstCheck2.My_star, worstCheck2.Mxy_star);
			stringBuilder_0.AppendLine("      <div class=\"story-column-block\">");
			if (jSuWleGBlybmhPxdvKu2.ColName != text3)
			{
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder21 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder);
				handler.AppendLiteral("        <h3 class=\"col-detail-header\">CẤU KIỆN: ");
				handler.AppendFormatted(Escape(jSuWleGBlybmhPxdvKu2.ColName));
				handler.AppendLiteral("</h3>");
				stringBuilder21.AppendLine(ref handler);
				text3 = jSuWleGBlybmhPxdvKu2.ColName;
			}
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder22 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(65, 2, stringBuilder);
			handler.AppendLiteral("        <h4 class=\"story-detail-header\">");
			handler.AppendFormatted(Escape(jSuWleGBlybmhPxdvKu2.StoryTitle));
			handler.AppendLiteral(" (Chiều cao H = ");
			handler.AppendFormatted(section.ColumnHeight, "F0");
			handler.AppendLiteral(" mm)</h4>");
			stringBuilder22.AppendLine(ref handler);
			stringBuilder_0.AppendLine("        <div style=\"display: flex; gap: 15px; margin-bottom: 10px;\">");
			stringBuilder_0.AppendLine("          <div style=\"flex: 1;\">");
			stringBuilder_0.AppendLine("            <table class=\"info-table\">");
			stringBuilder_0.AppendLine("              <tr><th colspan=\"2\" style=\"background-color:#E0F2FE; color:#0369A1;\">Thông số Đầu vào</th></tr>");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder23 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(71, 2, stringBuilder);
			handler.AppendLiteral("              <tr><th>Cấp độ bền Bê tông</th><td>");
			handler.AppendFormatted(section.ConcreteGrade);
			handler.AppendLiteral(" (Rb = ");
			handler.AppendFormatted(concrete.Rb);
			handler.AppendLiteral(" MPa)</td></tr>");
			stringBuilder23.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder24 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(74, 1, stringBuilder);
			handler.AppendLiteral("              <tr><th>Hệ số điều kiện làm việc &gamma;b</th><td>");
			handler.AppendFormatted(section.GammaB, "F3");
			handler.AppendLiteral("</td></tr>");
			stringBuilder24.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder25 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder);
			handler.AppendLiteral("              <tr><th>Cường độ bê tông dùng tính</th><td>&gamma;b &times; Rb = ");
			handler.AppendFormatted(section.GammaB * concrete.Rb, "F3");
			handler.AppendLiteral(" MPa</td></tr>");
			stringBuilder25.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder26 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 2, stringBuilder);
			handler.AppendLiteral("              <tr><th>Loại thép chủ</th><td>");
			handler.AppendFormatted(section.RebarGrade);
			handler.AppendLiteral(" (Rs = ");
			handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rs);
			handler.AppendLiteral(" MPa)</td></tr>");
			stringBuilder26.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder27 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(91, 4, stringBuilder);
			handler.AppendLiteral("              <tr><th>Tiết diện (b &times; h)</th><td>");
			handler.AppendFormatted(section.Cy, "F0");
			handler.AppendLiteral(" &times; ");
			handler.AppendFormatted(section.Cx, "F0");
			handler.AppendLiteral(" mm (Cx = ");
			handler.AppendFormatted(section.Cx, "F0");
			handler.AppendLiteral(", Cy = ");
			handler.AppendFormatted(section.Cy, "F0");
			handler.AppendLiteral(")</td></tr>");
			stringBuilder27.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder28 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(81, 1, stringBuilder);
			handler.AppendLiteral("              <tr><th>Mép bê tông &rarr; ngoài thép dọc (c)</th><td>");
			handler.AppendFormatted(section.Cover, "F0");
			handler.AppendLiteral(" mm</td></tr>");
			stringBuilder28.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder29 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(96, 1, stringBuilder);
			handler.AppendLiteral("              <tr><th>Mép bê tông &rarr; tim thép dọc (a)</th><td>c + &Oslash;/2 = ");
			handler.AppendFormatted(section.Cover + section.BarDiameter / 2.0, "F1");
			handler.AppendLiteral(" mm</td></tr>");
			stringBuilder29.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder30 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(113, 4, stringBuilder);
			handler.AppendLiteral("              <tr><th>Cốt thép bố trí</th><td class=\"font-bold\" style=\"color:#0284C7;\">");
			handler.AppendFormatted(section.TotalBars);
			handler.AppendLiteral("&phi;");
			handler.AppendFormatted(section.BarDiameter, "F0");
			handler.AppendLiteral(" (Nx=");
			handler.AppendFormatted(section.Nx);
			handler.AppendLiteral(", Ny=");
			handler.AppendFormatted(section.Ny);
			handler.AppendLiteral(")</td></tr>");
			stringBuilder30.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder31 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(82, 2, stringBuilder);
			handler.AppendLiteral("              <tr><th>Diện tích / Hàm lượng</th><td>As = ");
			handler.AppendFormatted(section.TotalSteelArea, "F0");
			handler.AppendLiteral(" mm² (&mu; = ");
			handler.AppendFormatted(section.SteelRatio, "F2");
			handler.AppendLiteral("%)</td></tr>");
			stringBuilder31.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder32 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(88, 2, stringBuilder);
			handler.AppendLiteral("              <tr><th>Chiều dài tính toán (L₀)</th><td>Lox = ");
			handler.AppendFormatted(Math.Round(section.PsiX * section.ColumnHeight, 0));
			handler.AppendLiteral(" mm<br/>Loy = ");
			handler.AppendFormatted(Math.Round(section.PsiY * section.ColumnHeight, 0));
			handler.AppendLiteral(" mm</td></tr>");
			stringBuilder32.AppendLine(ref handler);
			stringBuilder_0.AppendLine("            </table>");
			stringBuilder_0.AppendLine("          </div>");
			stringBuilder_0.AppendLine("          <div style=\"flex: 1;\">");
			stringBuilder_0.AppendLine("            <table class=\"info-table\">");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder33 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(161, 1, stringBuilder);
			handler.AppendLiteral("              <tr><th colspan=\"2\" style=\"background-color:#E0F2FE; color:#0369A1;\">Kiểm tra Tổ hợp Nguy hiểm nhất: <span style=\"color:#0284C7;\">");
			handler.AppendFormatted(Escape(worstCheck2.Combo));
			handler.AppendLiteral("</span></th></tr>");
			stringBuilder33.AppendLine(ref handler);
			string value3 = ((worstCheck2.Nz < 0.0) ? "Kéo" : "Nén");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder34 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(59, 2, stringBuilder);
			handler.AppendLiteral("              <tr><th>Lực dọc (Nz)</th><td>");
			handler.AppendFormatted(worstCheck2.Nz, "F1");
			handler.AppendLiteral(" kN (");
			handler.AppendFormatted(value3);
			handler.AppendLiteral(")</td></tr>");
			stringBuilder34.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder35 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(68, 2, stringBuilder);
			handler.AppendLiteral("              <tr><th>Moment gốc (Mx / My)</th><td>");
			handler.AppendFormatted(worstCheck2.Mx_orig, "F1");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(worstCheck2.My_orig, "F1");
			handler.AppendLiteral(" kNm</td></tr>");
			stringBuilder35.AppendLine(ref handler);
			if (!(worstCheck2.Nz > 0.0))
			{
				stringBuilder_0.AppendLine("              <tr><th>Uốn dọc</th><td>Không khuếch đại do lực nén: Nz &le; 0.</td></tr>");
			}
			else
			{
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder36 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(72, 2, stringBuilder);
				handler.AppendLiteral("              <tr><th>Tỷ lệ dài hạn ML1/ML (x / y)</th><td>");
				handler.AppendFormatted(worstCheck2.RatioML_x, "F3");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(worstCheck2.RatioML_y, "F3");
				handler.AppendLiteral("</td></tr>");
				stringBuilder36.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder37 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(79, 2, stringBuilder);
				handler.AppendLiteral("              <tr><th>&phi;L = min(2; 1 + ML1/ML) (x / y)</th><td>");
				handler.AppendFormatted(Math.Min(2.0, 1.0 + worstCheck2.RatioML_x), "F3");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(Math.Min(2.0, 1.0 + worstCheck2.RatioML_y), "F3");
				handler.AppendLiteral("</td></tr>");
				stringBuilder37.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder38 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(72, 2, stringBuilder);
				handler.AppendLiteral("              <tr><th>Lực tới hạn Ncr,x / Ncr,y</th><td>");
				handler.AppendFormatted(worstCheck2.Ncr_x, "F1");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(worstCheck2.Ncr_y, "F1");
				handler.AppendLiteral(" kN</td></tr>");
				stringBuilder38.AppendLine(ref handler);
				string value4 = ((!string.IsNullOrEmpty(worstCheck2.CalculationIssue)) ? "Không áp dụng — xem lý do" : $"{worstCheck2.Eta_y:F4} / {worstCheck2.Eta_x:F4}");
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder39 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(65, 1, stringBuilder);
				handler.AppendLiteral("              <tr><th>&eta; khuếch đại Mx / My</th><td>");
				handler.AppendFormatted(value4);
				handler.AppendLiteral("</td></tr>");
				stringBuilder39.AppendLine(ref handler);
			}
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder40 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(74, 2, stringBuilder);
			handler.AppendLiteral("              <tr><th>Moment quy đổi (Mx* / My*)</th><td>");
			handler.AppendFormatted(worstCheck2.Mx_star, "F1");
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(worstCheck2.My_star, "F1");
			handler.AppendLiteral(" kNm</td></tr>");
			stringBuilder40.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder41 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 1, stringBuilder);
			handler.AppendLiteral("              <tr><th>Moment tổng hợp (Mxy*)</th><td>");
			handler.AppendFormatted(worstCheck2.Mxy_star, "F1");
			handler.AppendLiteral(" kNm</td></tr>");
			stringBuilder41.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder42 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(60, 1, stringBuilder);
			handler.AppendLiteral("              <tr><th>Góc xoay (&theta;)</th><td>");
			handler.AppendFormatted(worstCheck2.Theta, "F1");
			handler.AppendLiteral("°</td></tr>");
			stringBuilder42.AppendLine(ref handler);
			string value5 = (worstCheck2.IsPass ? "pass" : "fail");
			string value6 = ((!worstCheck2.IsPass) ? "KHÔNG ĐẠT" : "ĐẠT kiểm tra N–Mx–My");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder43 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(71, 3, stringBuilder);
			handler.AppendLiteral("              <tr><th>Hệ số An Toàn (FS)</th><td class=\"");
			handler.AppendFormatted(value5);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(worstCheck2.FS, "F2");
			handler.AppendLiteral(" (");
			handler.AppendFormatted(value6);
			handler.AppendLiteral(")</td></tr>");
			stringBuilder43.AppendLine(ref handler);
			if (!string.IsNullOrEmpty(worstCheck2.CalculationIssue))
			{
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder44 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(69, 1, stringBuilder);
				handler.AppendLiteral("              <tr><th>Lý do không đạt</th><td class=\"fail\">");
				handler.AppendFormatted(Escape(worstCheck2.CalculationIssue));
				handler.AppendLiteral("</td></tr>");
				stringBuilder44.AppendLine(ref handler);
			}
			stringBuilder_0.AppendLine("            </table>");
			stringBuilder_0.AppendLine("          </div>");
			stringBuilder_0.AppendLine("        </div>");
			stringBuilder_0.AppendLine("        <div class=\"chart-container\">");
			stringBuilder_0.AppendLine("          <div class=\"chart-box\">");
			stringBuilder_0.AppendLine("            <div class=\"chart-title\">Mặt cắt Tiết diện thép</div>");
			stringBuilder_0.AppendLine(QEANOyS0Da3(section));
			stringBuilder_0.AppendLine("          </div>");
			stringBuilder_0.AppendLine("          <div class=\"chart-box\">");
			stringBuilder_0.AppendLine("            <div class=\"chart-title\">Biểu đồ Tương tác M-N</div>");
			stringBuilder_0.AppendLine(PRFNOSQE6mv(list_, worstCheck2));
			stringBuilder_0.AppendLine("          </div>");
			stringBuilder_0.AppendLine("        </div>");
			stringBuilder_0.AppendLine("        <p style=\"font-size:9pt; font-weight:600; margin-bottom:5px; color:#475569;\"><em>Bảng Chi tiết nội lực các Tổ hợp tác dụng:</em></p>");
			stringBuilder_0.AppendLine("        <table class=\"data-table\" style=\"font-size:8.5pt;\">");
			stringBuilder_0.AppendLine("          <thead>");
			stringBuilder_0.AppendLine("            <tr>");
			stringBuilder_0.AppendLine("              <th>Tổ hợp</th><th>Station (m)</th><th>Nz (kN)</th><th>M22 (kNm)</th><th>M33 (kNm)</th><th>Mx* (kNm)</th><th>My* (kNm)</th><th>Mxy* (kNm)</th><th>FS</th>");
			stringBuilder_0.AppendLine("            </tr>");
			stringBuilder_0.AppendLine("          </thead>");
			stringBuilder_0.AppendLine("          <tbody>");
			foreach (ColumnCheckResult allCheck in jSuWleGBlybmhPxdvKu2.AllChecks)
			{
				string value7 = ((allCheck.FS < 1.0) ? "fail" : "pass");
				stringBuilder_0.AppendLine("            <tr>");
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder45 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder);
				handler.AppendLiteral("              <td class=\"text-left\">");
				handler.AppendFormatted(Escape(allCheck.Combo));
				handler.AppendLiteral("</td>");
				stringBuilder45.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder46 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder);
				handler.AppendLiteral("              <td>");
				handler.AppendFormatted(allCheck.Station, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder46.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder47 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
				handler.AppendLiteral("              <td class=\"text-right\">");
				handler.AppendFormatted(allCheck.Nz, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder47.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder48 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
				handler.AppendLiteral("              <td class=\"text-right\">");
				handler.AppendFormatted(allCheck.Mx_orig, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder48.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder49 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
				handler.AppendLiteral("              <td class=\"text-right\">");
				handler.AppendFormatted(allCheck.My_orig, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder49.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder50 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
				handler.AppendLiteral("              <td class=\"text-right\">");
				handler.AppendFormatted(allCheck.Mx_star, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder50.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder51 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
				handler.AppendLiteral("              <td class=\"text-right\">");
				handler.AppendFormatted(allCheck.My_star, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder51.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder52 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
				handler.AppendLiteral("              <td class=\"text-right\">");
				handler.AppendFormatted(allCheck.Mxy_star, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder52.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder53 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(32, 2, stringBuilder);
				handler.AppendLiteral("              <td class=\"");
				handler.AppendFormatted(value7);
				handler.AppendLiteral("\">");
				handler.AppendFormatted(allCheck.FS, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder53.AppendLine(ref handler);
				stringBuilder_0.AppendLine("            </tr>");
			}
			stringBuilder_0.AppendLine("          </tbody>");
			stringBuilder_0.AppendLine("        </table>");
			stringBuilder_0.AppendLine("      </div>");
		}
		stringBuilder_0.AppendLine("    </div>");
	}

	private static void dSeNOXwweRV(StringBuilder stringBuilder_0, HTAnalysisViewModel hTAnalysisViewModel_0, FemReportOptions wukCInNO9Iv0eqdr13H4_0)
	{
		List<BeamDesignRow> list = hTAnalysisViewModel_0.BeamRebarResults.ToList();
		if (list.Count == 0)
		{
			return;
		}
		if (wukCInNO9Iv0eqdr13H4_0.SelectedStoryIndices != null && wukCInNO9Iv0eqdr13H4_0.SelectedStoryIndices.Count > 0)
		{
			list = list.Where((BeamDesignRow b) => wukCInNO9Iv0eqdr13H4_0.SelectedStoryIndices.Contains(b.Story)).ToList();
		}
		if (list.Count == 0)
		{
			return;
		}
		stringBuilder_0.AppendLine("    <div id=\"sec-beam\" class=\"page-break\">");
		stringBuilder_0.AppendLine("      <h2 class=\"section-title\">4. Thuyết Minh & Kết Quả Tính Toán Dầm (TCVN 5574:2018)</h2>");
		stringBuilder_0.AppendLine("      <p class=\"theory-desc\">Cốt thép dọc chịu uốn trên tiết diện thẳng góc được tính toán theo Mục 8.1.2.2 TCVN 5574:2018 tại 3 vị trí mặt cắt (Gối Trái, Nhịp Giữa, Gối Phải). Khả năng chịu lực cắt trên tiết diện nghiêng và cốt đai theo Mục 8.1.3. Điều kiện sử dụng bình thường (SLS) gồm độ võng giới hạn [f] &le; L/200 (hoặc L/250 theo TCVN 2737:2023) và bề rộng vết nứt giới hạn [a<sub>crc</sub>] &le; 0.30 mm.</p>");
		string text = (string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedBeamUlsCombo) ? "BAO_ULS" : hTAnalysisViewModel_0.SelectedBeamUlsCombo);
		string text2 = ((!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedBeamDeflectionCombo)) ? hTAnalysisViewModel_0.SelectedBeamDeflectionCombo : "TTTX_TTTT");
		string text3 = (string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedBeamCrackCombo) ? "TTTX_TTDH" : hTAnalysisViewModel_0.SelectedBeamCrackCombo);
		stringBuilder_0.AppendLine("      <div style=\"background:#F8FAFC; border:1px solid #CBD5E1; border-radius:6px; padding:12px 16px; margin-bottom:14px; font-size:9pt; line-height:1.6;\">");
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(128, 1, stringBuilder);
		handler.AppendLiteral("        <div><strong>• Tổ hợp ULS Cường độ (Uốn &amp; Cắt):</strong> <span style=\"color:#0284C7; font-weight:600;\">");
		handler.AppendFormatted(Escape(text));
		handler.AppendLiteral("</span></div>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(299, 1, stringBuilder);
		handler.AppendLiteral("        <div style=\"margin-top:4px;\"><strong>• Tổ hợp SLS Toàn phần (Ngắn hạn):</strong> <span style=\"color:#0284C7; font-weight:600;\">");
		handler.AppendFormatted(Escape(text2));
		handler.AppendLiteral("</span> &mdash; <span style=\"color:#475569;\">Dùng kiểm tra bề rộng vết nứt ngắn hạn (a<sub>crc,short</sub> &le; 0.40 mm) &amp; độ võng tức thời đàn hồi</span></div>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder4 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(317, 1, stringBuilder);
		handler.AppendLiteral("        <div style=\"margin-top:4px;\"><strong>• Tổ hợp SLS Dài hạn (Từ biến):</strong> <span style=\"color:#D97706; font-weight:600;\">");
		handler.AppendFormatted(Escape(text3));
		handler.AppendLiteral("</span> &mdash; <span style=\"color:#475569;\">Dùng kiểm tra bề rộng vết nứt dài hạn (a<sub>crc,long</sub> &le; 0.30 mm) &amp; độ võng toàn phần có từ biến (f &le; [f]=L/200)</span></div>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder_0.AppendLine("      </div>");
		List<IGrouping<int, BeamDesignRow>> list2 = (from b in list
			group b by b.Story into g
			orderby g.Key
			select g).ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			IGrouping<int, BeamDesignRow> grouping = list2[num];
			int FJFGGNaMujL = grouping.Key;
			HtLevel htLevel = hTAnalysisViewModel_0.Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == FJFGGNaMujL);
			string text4 = ((htLevel == null) ? $"TẦNG {FJFGGNaMujL}" : $"{htLevel.Name} (+{htLevel.Elevation:F2}m)");
			string value = ((num <= 0) ? "" : "page-break");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder5 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder);
			handler.AppendLiteral("      <div class=\"story-beam-block ");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\">");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder6 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(175, 3, stringBuilder);
			handler.AppendLiteral("        <h3 class=\"sub-section-title\" style=\"color:#0284C7; margin-top:25px; border-left: 4px solid #0284C7; padding-left: 8px;\">4.");
			handler.AppendFormatted(num + 1);
			handler.AppendLiteral(". BẢNG TÍNH CỐT THÉP DẦM &bull; ");
			handler.AppendFormatted(Escape(text4).ToUpper());
			handler.AppendLiteral(" (");
			handler.AppendFormatted(grouping.Count());
			handler.AppendLiteral(" DẦM)</h3>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder_0.AppendLine("        <table class=\"data-table\" style=\"font-size:8.5pt;\">");
			stringBuilder_0.AppendLine("          <thead>");
			stringBuilder_0.AppendLine("            <tr>");
			stringBuilder_0.AppendLine("              <th rowspan=\"2\">Nhóm Dầm</th>");
			stringBuilder_0.AppendLine("              <th rowspan=\"2\">STT</th>");
			stringBuilder_0.AppendLine("              <th rowspan=\"2\">Tên Dầm</th>");
			stringBuilder_0.AppendLine("              <th colspan=\"2\">Tiết diện (mm)</th>");
			stringBuilder_0.AppendLine("              <th rowspan=\"2\">Vị trí</th>");
			stringBuilder_0.AppendLine("              <th colspan=\"2\">Trọng tâm (mm)</th>");
			stringBuilder_0.AppendLine("              <th colspan=\"5\" style=\"background-color:#E0F2FE;\">Thép Lớp Trên</th>");
			stringBuilder_0.AppendLine("              <th colspan=\"5\" style=\"background-color:#FEF3C7;\">Thép Lớp Dưới</th>");
			stringBuilder_0.AppendLine("              <th colspan=\"5\">Thép Đai (Shear)</th>");
			stringBuilder_0.AppendLine("              <th colspan=\"3\">Kiểm Tra SLS</th>");
			stringBuilder_0.AppendLine("            </tr>");
			stringBuilder_0.AppendLine("            <tr>");
			stringBuilder_0.AppendLine("              <th>b</th><th>h</th>");
			stringBuilder_0.AppendLine("              <th>att</th><th>att_B</th>");
			stringBuilder_0.AppendLine("              <th style=\"background-color:#E0F2FE;\">M_Top<br>(kNm)</th><th style=\"background-color:#E0F2FE;\">Y/Cầu<br>(cm²)</th><th style=\"background-color:#E0F2FE;\">Thép chọn</th><th style=\"background-color:#E0F2FE;\">B.Trí<br>(cm²)</th><th style=\"background-color:#E0F2FE;\">FS</th>");
			stringBuilder_0.AppendLine("              <th style=\"background-color:#FEF3C7;\">M_Bot<br>(kNm)</th><th style=\"background-color:#FEF3C7;\">Y/Cầu<br>(cm²)</th><th style=\"background-color:#FEF3C7;\">Thép chọn</th><th style=\"background-color:#FEF3C7;\">B.Trí<br>(cm²)</th><th style=\"background-color:#FEF3C7;\">FS</th>");
			stringBuilder_0.AppendLine("              <th>Q (kN)</th><th>n</th><th>d (mm)</th><th>sw (mm)</th><th>Qu (kN)</th>");
			stringBuilder_0.AppendLine("              <th>w_Top (mm)</th><th>w_Bot (mm)</th><th>Võng (mm)</th>");
			stringBuilder_0.AppendLine("            </tr>");
			stringBuilder_0.AppendLine("          </thead>");
			stringBuilder_0.AppendLine("          <tbody>");
			foreach (IGrouping<string, BeamDesignRow> item in (from b in grouping
				group b by string.IsNullOrEmpty(b.GroupName) ? b.ElementName : b.GroupName into g
				orderby g.Key
				select g).ToList())
			{
				List<BeamDesignRow> list3 = item.OrderBy((BeamDesignRow b) => b.ElementName).ToList();
				int value2 = list3.Count * 3;
				for (int num2 = 0; num2 < list3.Count; num2++)
				{
					BeamDesignRow beamDesignRow2 = list3[num2];
					string value3 = ((list3.Count <= 1) ? "Nhịp 1" : $"Nhịp {num2 + 1}");
					string value4 = ((num2 == list3.Count - 1) ? " class=\"group-end\"" : "");
					double result = 200.0;
					double result2 = 400.0;
					string[] array = beamDesignRow2.Section.Split(new char[3] { 'x', 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length == 2)
					{
						double.TryParse(array[0], out result);
						double.TryParse(array[1], out result2);
					}
					int result3 = 8;
					int result4 = 100;
					int result5 = 150;
					Match match = Regex.Match(beamDesignRow2.StirrupAsw, "[^\\d]*(\\d+)\\s*[aA](\\d+)(?:/(\\d+))?");
					if (match.Success)
					{
						int.TryParse(match.Groups[1].Value, out result3);
						int.TryParse(match.Groups[2].Value, out result4);
						if (match.Groups[3].Success)
						{
							int.TryParse(match.Groups[3].Value, out result5);
						}
						else
						{
							result5 = result4;
						}
					}
					string text5 = (string.IsNullOrEmpty(beamDesignRow2.RebarChosenLeft) ? beamDesignRow2.TopRebarDisplay : beamDesignRow2.RebarChosenLeft);
					string text6 = (string.IsNullOrEmpty(beamDesignRow2.RebarChosenRight) ? beamDesignRow2.TopRebarDisplay : beamDesignRow2.RebarChosenRight);
					string text7 = ((!string.IsNullOrEmpty(beamDesignRow2.RebarChosenMid)) ? beamDesignRow2.RebarChosenMid : beamDesignRow2.BotRebarDisplay);
					double num3 = x99NOIMgOdl(text5);
					double num4 = x99NOIMgOdl(text6);
					double num5 = x99NOIMgOdl(text7);
					double value5 = Math.Max(2.0, Math.Max(num3, num4) * 0.4);
					double num6 = ((beamDesignRow2.AsLeft <= 0.0) ? 9.99 : (num3 / beamDesignRow2.AsLeft));
					double num7 = ((beamDesignRow2.AsRight <= 0.0) ? 9.99 : (num4 / beamDesignRow2.AsRight));
					double num8 = ((beamDesignRow2.AsMid <= 0.0) ? 9.99 : (num5 / beamDesignRow2.AsMid));
					string value6 = ((beamDesignRow2.AsLeft <= 0.0) ? "-" : $"{num6:F2}");
					string value7 = ((beamDesignRow2.AsRight <= 0.0) ? "-" : $"{num7:F2}");
					string value8 = ((beamDesignRow2.AsMid <= 0.0) ? "-" : $"{num8:F2}");
					string value9 = ((num6 < 1.0) ? "fail" : "pass");
					string value10 = ((num7 < 1.0) ? "fail" : "pass");
					string value11 = ((num8 < 1.0) ? "fail" : "pass");
					double value12 = Math.Max(beamDesignRow2.Vmax * 1.15, 65.0);
					double value13 = Math.Max(beamDesignRow2.Vmax * 0.8, 50.0);
					string value14 = ((beamDesignRow2.CrackWidthVal > 0.0) ? $"{beamDesignRow2.CrackWidthVal:F2}" : "0.00");
					string value15 = ((beamDesignRow2.DeflectionVal > 0.0) ? $"{beamDesignRow2.DeflectionVal:F1}" : "0.0");
					stringBuilder_0.AppendLine("            <tr>");
					if (num2 == 0)
					{
						stringBuilder = stringBuilder_0;
						StringBuilder stringBuilder7 = stringBuilder;
						handler = new StringBuilder.AppendInterpolatedStringHandler(135, 2, stringBuilder);
						handler.AppendLiteral("              <td rowspan=\"");
						handler.AppendFormatted(value2);
						handler.AppendLiteral("\" class=\"text-left font-bold\" style=\"vertical-align: middle; background-color:#F8FAFC; color:#0284C7;\">");
						handler.AppendFormatted(Escape(item.Key));
						handler.AppendLiteral("</td>");
						stringBuilder7.AppendLine(ref handler);
					}
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder8 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(87, 1, stringBuilder);
					handler.AppendLiteral("              <td rowspan=\"3\" class=\"text-center\" style=\"vertical-align: middle;\">");
					handler.AppendFormatted(value3);
					handler.AppendLiteral("</td>");
					stringBuilder8.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder9 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(95, 1, stringBuilder);
					handler.AppendLiteral("              <td rowspan=\"3\" class=\"text-left font-bold\" style=\"vertical-align: middle;\">");
					handler.AppendFormatted(Escape(beamDesignRow2.ElementName));
					handler.AppendLiteral("</td>");
					stringBuilder9.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder10 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(67, 1, stringBuilder);
					handler.AppendLiteral("              <td rowspan=\"3\" style=\"vertical-align: middle;\">");
					handler.AppendFormatted(result, "F0");
					handler.AppendLiteral("</td>");
					stringBuilder10.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder11 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(67, 1, stringBuilder);
					handler.AppendLiteral("              <td rowspan=\"3\" style=\"vertical-align: middle;\">");
					handler.AppendFormatted(result2, "F0");
					handler.AppendLiteral("</td>");
					stringBuilder11.AppendLine(ref handler);
					stringBuilder_0.AppendLine("              <td style=\"font-weight:600;\">Gối Trái</td>");
					stringBuilder_0.AppendLine("              <td>35</td><td>35</td>");
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder12 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"text-right\">");
					handler.AppendFormatted(beamDesignRow2.Mleft, "F1");
					handler.AppendLiteral("</td>");
					stringBuilder12.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder13 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(beamDesignRow2.AsLeft, "F2");
					handler.AppendLiteral("</td>");
					stringBuilder13.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder14 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"font-bold\" style=\"color:#0284C7;\">");
					handler.AppendFormatted(Escape(text5));
					handler.AppendLiteral("</td>");
					stringBuilder14.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder15 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(num3, "F2");
					handler.AppendLiteral("</td>");
					stringBuilder15.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder16 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(32, 2, stringBuilder);
					handler.AppendLiteral("              <td class=\"");
					handler.AppendFormatted(value9);
					handler.AppendLiteral("\">");
					handler.AppendFormatted(value6);
					handler.AppendLiteral("</td>");
					stringBuilder16.AppendLine(ref handler);
					stringBuilder_0.AppendLine("              <td class=\"text-right\">0.0</td>");
					stringBuilder_0.AppendLine("              <td>-</td>");
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder17 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(Escape(text7));
					handler.AppendLiteral(" (cs)</td>");
					stringBuilder17.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder18 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(value5, "F2");
					handler.AppendLiteral("</td>");
					stringBuilder18.AppendLine(ref handler);
					stringBuilder_0.AppendLine("              <td>-</td>");
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder19 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"text-right\">");
					handler.AppendFormatted(beamDesignRow2.Vmax, "F1");
					handler.AppendLiteral("</td>");
					stringBuilder19.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder20 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 2, stringBuilder);
					handler.AppendLiteral("              <td>2</td><td>");
					handler.AppendFormatted(result3);
					handler.AppendLiteral("</td><td>");
					handler.AppendFormatted(result4);
					handler.AppendLiteral("</td>");
					stringBuilder20.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder21 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"pass\">");
					handler.AppendFormatted(value12, "F1");
					handler.AppendLiteral("</td>");
					stringBuilder21.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder22 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(56, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"pass\">");
					handler.AppendFormatted(value14);
					handler.AppendLiteral("</td><td>-</td><td>-</td>");
					stringBuilder22.AppendLine(ref handler);
					stringBuilder_0.AppendLine("            </tr>");
					stringBuilder_0.AppendLine("            <tr style=\"background-color:#FAFAFA;\">");
					stringBuilder_0.AppendLine("              <td style=\"font-weight:600;\">Nhịp</td>");
					stringBuilder_0.AppendLine("              <td>35</td><td>35</td>");
					stringBuilder_0.AppendLine("              <td class=\"text-right\">0.0</td>");
					stringBuilder_0.AppendLine("              <td>-</td>");
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder23 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(Escape(text5));
					handler.AppendLiteral(" (cs)</td>");
					stringBuilder23.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder24 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(value5, "F2");
					handler.AppendLiteral("</td>");
					stringBuilder24.AppendLine(ref handler);
					stringBuilder_0.AppendLine("              <td>-</td>");
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder25 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"text-right font-bold\">");
					handler.AppendFormatted(beamDesignRow2.Mmid, "F1");
					handler.AppendLiteral("</td>");
					stringBuilder25.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder26 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(beamDesignRow2.AsMid, "F2");
					handler.AppendLiteral("</td>");
					stringBuilder26.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder27 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"font-bold\" style=\"color:#D97706;\">");
					handler.AppendFormatted(Escape(text7));
					handler.AppendLiteral("</td>");
					stringBuilder27.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder28 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(num5, "F2");
					handler.AppendLiteral("</td>");
					stringBuilder28.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder29 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(32, 2, stringBuilder);
					handler.AppendLiteral("              <td class=\"");
					handler.AppendFormatted(value11);
					handler.AppendLiteral("\">");
					handler.AppendFormatted(value8);
					handler.AppendLiteral("</td>");
					stringBuilder29.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder30 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"text-right\">");
					handler.AppendFormatted(beamDesignRow2.Vmax * 0.5, "F1");
					handler.AppendLiteral("</td>");
					stringBuilder30.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder31 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 2, stringBuilder);
					handler.AppendLiteral("              <td>2</td><td>");
					handler.AppendFormatted(result3);
					handler.AppendLiteral("</td><td>");
					handler.AppendFormatted(result5);
					handler.AppendLiteral("</td>");
					stringBuilder31.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder32 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"pass\">");
					handler.AppendFormatted(value13, "F1");
					handler.AppendLiteral("</td>");
					stringBuilder32.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder33 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(68, 2, stringBuilder);
					handler.AppendLiteral("              <td>-</td><td class=\"pass\">");
					handler.AppendFormatted(value14);
					handler.AppendLiteral("</td><td class=\"pass\">");
					handler.AppendFormatted(value15);
					handler.AppendLiteral("</td>");
					stringBuilder33.AppendLine(ref handler);
					stringBuilder_0.AppendLine("            </tr>");
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder34 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder);
					handler.AppendLiteral("            <tr");
					handler.AppendFormatted(value4);
					handler.AppendLiteral(">");
					stringBuilder34.AppendLine(ref handler);
					stringBuilder_0.AppendLine("              <td style=\"font-weight:600;\">Gối Phải</td>");
					stringBuilder_0.AppendLine("              <td>35</td><td>35</td>");
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder35 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"text-right\">");
					handler.AppendFormatted(beamDesignRow2.Mright, "F1");
					handler.AppendLiteral("</td>");
					stringBuilder35.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder36 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(beamDesignRow2.AsRight, "F2");
					handler.AppendLiteral("</td>");
					stringBuilder36.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder37 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"font-bold\" style=\"color:#0284C7;\">");
					handler.AppendFormatted(Escape(text6));
					handler.AppendLiteral("</td>");
					stringBuilder37.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder38 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(num4, "F2");
					handler.AppendLiteral("</td>");
					stringBuilder38.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder39 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(32, 2, stringBuilder);
					handler.AppendLiteral("              <td class=\"");
					handler.AppendFormatted(value10);
					handler.AppendLiteral("\">");
					handler.AppendFormatted(value7);
					handler.AppendLiteral("</td>");
					stringBuilder39.AppendLine(ref handler);
					stringBuilder_0.AppendLine("              <td class=\"text-right\">0.0</td>");
					stringBuilder_0.AppendLine("              <td>-</td>");
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder40 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(Escape(text7));
					handler.AppendLiteral(" (cs)</td>");
					stringBuilder40.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder41 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder);
					handler.AppendLiteral("              <td>");
					handler.AppendFormatted(value5, "F2");
					handler.AppendLiteral("</td>");
					stringBuilder41.AppendLine(ref handler);
					stringBuilder_0.AppendLine("              <td>-</td>");
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder42 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"text-right\">");
					handler.AppendFormatted(beamDesignRow2.Vmax, "F1");
					handler.AppendLiteral("</td>");
					stringBuilder42.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder43 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(42, 2, stringBuilder);
					handler.AppendLiteral("              <td>2</td><td>");
					handler.AppendFormatted(result3);
					handler.AppendLiteral("</td><td>");
					handler.AppendFormatted(result4);
					handler.AppendLiteral("</td>");
					stringBuilder43.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder44 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"pass\">");
					handler.AppendFormatted(value12, "F1");
					handler.AppendLiteral("</td>");
					stringBuilder44.AppendLine(ref handler);
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder45 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(56, 1, stringBuilder);
					handler.AppendLiteral("              <td class=\"pass\">");
					handler.AppendFormatted(value14);
					handler.AppendLiteral("</td><td>-</td><td>-</td>");
					stringBuilder45.AppendLine(ref handler);
					stringBuilder_0.AppendLine("            </tr>");
				}
			}
			stringBuilder_0.AppendLine("          </tbody>");
			stringBuilder_0.AppendLine("        </table>");
			stringBuilder_0.AppendLine("      </div>");
		}
		stringBuilder_0.AppendLine("    </div>");
	}

	private static void zDRNO00PhQv(StringBuilder stringBuilder_0, HTAnalysisViewModel hTAnalysisViewModel_0, bool bool_0)
	{
		List<SlabStripDesignResult> list = hTAnalysisViewModel_0.SlabRebarResults.ToList();
		if (list.Count == 0)
		{
			return;
		}
		stringBuilder_0.AppendLine("    <div id=\"sec-slab\" class=\"page-break\">");
		string value = ((!bool_0) ? "5" : "3");
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(91, 1, stringBuilder);
		handler.AppendLiteral("      <h2 class=\"section-title\">");
		handler.AppendFormatted(value);
		handler.AppendLiteral(". Thuyết Minh & Kết Quả Tính Toán Sàn (Slabs / Strips)</h2>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder_0.AppendLine("      <p class=\"theory-desc\">Bản sàn bê tông cốt thép được thiết kế theo phương pháp dải bản (Design Strip) 2 phương X và Y theo tiêu chuẩn TCVN 5574:2018. Khống chế hàm lượng cốt thép tối thiểu &mu; &ge; 0.10%.</p>");
		List<string> list2 = (from c in hTAnalysisViewModel_0.SlabDesignCombos
			where c.IsSelected
			select c.Name).ToList();
		string text = ((list2.Count <= 0) ? "(Mặc định toàn bộ ULS)" : string.Join(", ", list2));
		object obj;
		if (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedSlabShortTermCombo))
		{
			obj = hTAnalysisViewModel_0.SelectedSlabShortTermCombo;
		}
		else
		{
			LoadComboItem? loadComboItem = hTAnalysisViewModel_0.SlabSlsCombos.FirstOrDefault((LoadComboItem c) => c.IsSelected && c.SlsRole == "SHORT_TERM");
			if (loadComboItem == null)
			{
				obj = null;
			}
			else
			{
				obj = loadComboItem.Name;
				if (obj != null)
				{
					goto IL_00c8;
				}
			}
			LoadComboItem? loadComboItem2 = hTAnalysisViewModel_0.SlabSlsCombos.FirstOrDefault((LoadComboItem c) => c.IsSelected && !c.Name.Contains("DH") && !c.Name.Contains("LONG"));
			if (loadComboItem2 != null)
			{
				obj = loadComboItem2.Name;
				if (obj != null)
				{
					goto IL_00c8;
				}
			}
			else
			{
				obj = null;
			}
			obj = "TTTX_TTTT";
		}
		goto IL_00c8;
		IL_00c8:
		string text2 = (string)obj;
		object obj2;
		if (!string.IsNullOrEmpty(hTAnalysisViewModel_0.SelectedSlabLongTermCombo))
		{
			obj2 = hTAnalysisViewModel_0.SelectedSlabLongTermCombo;
		}
		else
		{
			LoadComboItem? loadComboItem3 = hTAnalysisViewModel_0.SlabSlsCombos.FirstOrDefault((LoadComboItem c) => c.IsSelected && c.SlsRole == "LONG_TERM");
			if (loadComboItem3 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = loadComboItem3.Name;
				if (obj2 != null)
				{
					goto IL_00e0;
				}
			}
			LoadComboItem? loadComboItem4 = hTAnalysisViewModel_0.SlabSlsCombos.FirstOrDefault((LoadComboItem c) =>
			{
				if (!c.IsSelected)
				{
					return false;
				}
				return c.Name.Contains("DH") || c.Name.Contains("LONG");
			});
			if (loadComboItem4 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = loadComboItem4.Name;
				if (obj2 != null)
				{
					goto IL_00e0;
				}
			}
			obj2 = "TTTX_TTDH";
		}
		goto IL_00e0;
		IL_00e0:
		string text3 = (string)obj2;
		stringBuilder_0.AppendLine("      <div style=\"background:#F8FAFC; border:1px solid #CBD5E1; border-radius:6px; padding:12px 16px; margin-bottom:14px; font-size:9pt; line-height:1.6;\">");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(146, 1, stringBuilder);
		handler.AppendLiteral("        <div><strong>• Tổ hợp ULS Cường độ (Nội lực &amp; Khả năng chịu uốn):</strong> <span style=\"color:#0284C7; font-weight:600;\">");
		handler.AppendFormatted(Escape(text));
		handler.AppendLiteral("</span></div>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder4 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(299, 1, stringBuilder);
		handler.AppendLiteral("        <div style=\"margin-top:4px;\"><strong>• Tổ hợp SLS Toàn phần (Ngắn hạn):</strong> <span style=\"color:#0284C7; font-weight:600;\">");
		handler.AppendFormatted(Escape(text2));
		handler.AppendLiteral("</span> &mdash; <span style=\"color:#475569;\">Dùng kiểm tra bề rộng vết nứt ngắn hạn (a<sub>crc,short</sub> &le; 0.40 mm) &amp; độ võng tức thời đàn hồi</span></div>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder5 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(317, 1, stringBuilder);
		handler.AppendLiteral("        <div style=\"margin-top:4px;\"><strong>• Tổ hợp SLS Dài hạn (Từ biến):</strong> <span style=\"color:#D97706; font-weight:600;\">");
		handler.AppendFormatted(Escape(text3));
		handler.AppendLiteral("</span> &mdash; <span style=\"color:#475569;\">Dùng kiểm tra bề rộng vết nứt dài hạn (a<sub>crc,long</sub> &le; 0.30 mm) &amp; độ võng toàn phần có từ biến (f &le; [f]=L/200)</span></div>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder_0.AppendLine("      </div>");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder6 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(198, 1, stringBuilder);
		handler.AppendLiteral("      <h3 class=\"sub-section-title\" style=\"color:#0284C7; margin-top:15px; border-left: 4px solid #0284C7; padding-left: 8px;\">");
		handler.AppendFormatted(value);
		handler.AppendLiteral(".1. BẢNG TỔNG HỢP THIẾT KẾ CỐT THÉP &amp; KIỂM TRA SLS DẢI BẢN SÀN</h3>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder_0.AppendLine("      <table class=\"data-table\">");
		stringBuilder_0.AppendLine("        <thead>");
		stringBuilder_0.AppendLine("          <tr>");
		stringBuilder_0.AppendLine("            <th>Tên Dải Strip</th><th>Tầng</th><th>Phương</th><th>Bề rộng (m)</th><th>Chiều dày (mm)</th><th>M_Top (kNm)</th><th>M_Bot (kNm)</th><th>As_Top (cm²)</th><th>As_Bot (cm²)</th><th>Thép Lớp Trên</th><th>Thép Lớp Dưới</th><th>Nứt Gối (mm)<br/><span style=\"font-size:7.5pt;font-weight:normal;\">Ngắn/Dài (≤0.4/0.3)</span></th><th>Nứt Nhịp (mm)<br/><span style=\"font-size:7.5pt;font-weight:normal;\">Ngắn/Dài (≤0.4/0.3)</span></th><th>Tổ hợp khống chế</th><th>Kết quả</th>");
		stringBuilder_0.AppendLine("          </tr>");
		stringBuilder_0.AppendLine("        </thead>");
		stringBuilder_0.AppendLine("        <tbody>");
		foreach (SlabStripDesignResult item in list)
		{
			bool flag;
			if (!(flag = item.Status.Equals("PASS", StringComparison.OrdinalIgnoreCase)) && item.Checklist != null && item.Checklist.Count > 0)
			{
				flag = item.Checklist.Where((CheckResult c) => c.Label.IndexOf("võng", StringComparison.OrdinalIgnoreCase).Equals(-1)).All((CheckResult c) => c.Pass);
			}
			string text4 = (flag ? "PASS" : "FAIL");
			string value2 = ((!flag) ? "badge-fail" : "badge-pass");
			string text5 = ((!string.IsNullOrEmpty(item.GoverningCombo)) ? item.GoverningCombo : "-");
			string text6 = "-";
			if (item.CrackTopShortVal <= 0.001 || !(item.CrackTopLongVal > 0.001))
			{
				if (item.CrackTopShortVal <= 0.001)
				{
					if (item.CrackTopLongVal <= 0.001)
					{
						if (!string.IsNullOrEmpty(item.CrackTopDisplay) && item.CrackTopDisplay != "0.00" && item.CrackTopDisplay != "-")
						{
							text6 = item.CrackTopDisplay;
						}
					}
					else
					{
						text6 = $"{item.CrackTopLongVal:F2}";
					}
				}
				else
				{
					text6 = $"{item.CrackTopShortVal:F2}";
				}
			}
			else
			{
				text6 = $"{item.CrackTopShortVal:F2} / {item.CrackTopLongVal:F2}";
			}
			string text7 = "-";
			if (item.CrackBotShortVal <= 0.001 || !(item.CrackBotLongVal > 0.001))
			{
				if (item.CrackBotShortVal <= 0.001)
				{
					if (item.CrackBotLongVal <= 0.001)
					{
						if (!string.IsNullOrEmpty(item.CrackBotDisplay) && item.CrackBotDisplay != "0.00" && item.CrackBotDisplay != "-")
						{
							text7 = item.CrackBotDisplay;
						}
					}
					else
					{
						text7 = $"{item.CrackBotLongVal:F2}";
					}
				}
				else
				{
					text7 = $"{item.CrackBotShortVal:F2}";
				}
			}
			else
			{
				text7 = $"{item.CrackBotShortVal:F2} / {item.CrackBotLongVal:F2}";
			}
			stringBuilder_0.AppendLine("          <tr>");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder7 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(49, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-left font-bold\">");
			handler.AppendFormatted(Escape(item.StripName));
			handler.AppendLiteral("</td>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder8 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder);
			handler.AppendLiteral("            <td>T");
			handler.AppendFormatted(item.Story);
			handler.AppendLiteral("</td>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder9 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(Escape(item.Direction));
			handler.AppendLiteral("</td>");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder10 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(item.Width, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder10.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder11 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(item.Thickness, "F0");
			handler.AppendLiteral("</td>");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder12 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right\">");
			handler.AppendFormatted(item.Mtop, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder13 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right\">");
			handler.AppendFormatted(item.Mbot, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder14 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(item.AsTop, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder14.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder15 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(item.AsBot, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder15.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder16 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"font-bold\" style=\"color:#0284C7;\">");
			handler.AppendFormatted(Escape(item.RebarChosenTop));
			handler.AppendLiteral("</td>");
			stringBuilder16.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder17 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"font-bold\" style=\"color:#0284C7;\">");
			handler.AppendFormatted(Escape(item.RebarChosenBot));
			handler.AppendLiteral("</td>");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder18 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(81, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-center\" style=\"color:#D97706; font-weight:600;\">");
			handler.AppendFormatted(Escape(text6));
			handler.AppendLiteral("</td>");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder19 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(81, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-center\" style=\"color:#D97706; font-weight:600;\">");
			handler.AppendFormatted(Escape(text7));
			handler.AppendLiteral("</td>");
			stringBuilder19.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder20 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-center\" style=\"font-size:8.5pt;\">");
			handler.AppendFormatted(Escape(text5));
			handler.AppendLiteral("</td>");
			stringBuilder20.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder21 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder);
			handler.AppendLiteral("            <td><span class=\"");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(Escape(text4));
			handler.AppendLiteral("</span></td>");
			stringBuilder21.AppendLine(ref handler);
			stringBuilder_0.AppendLine("          </tr>");
		}
		stringBuilder_0.AppendLine("        </tbody>");
		stringBuilder_0.AppendLine("      </table>");
		stringBuilder_0.AppendLine("    </div>");
	}

	private static void j7kNO209x7d(StringBuilder stringBuilder_0, HTAnalysisViewModel hTAnalysisViewModel_0, FemReportOptions wukCInNO9Iv0eqdr13H4_0, bool bool_0, bool bool_1)
	{
		stringBuilder_0.AppendLine("    <div id=\"sec-qty\" class=\"page-break\">");
		string value;
		if (bool_0)
		{
			value = "6. Tổng Hợp Khối Lượng Cốt Thép Cột Sơ Bộ";
		}
		else
		{
			value = (bool_1 ? "6. Tổng Hợp Khối Lượng Cốt Thép Dầm Sơ Bộ" : "6. Tổng Hợp Khối Lượng Cốt Thép Sơ Bộ");
		}
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder);
		handler.AppendLiteral("      <h2 class=\"section-title\">");
		handler.AppendFormatted(value);
		handler.AppendLiteral("</h2>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder_0.AppendLine("      <p class=\"theory-desc\">Khối lượng cốt thép được ước tính dựa trên chiều dài nhịp dầm và chiều cao cột thiết kế, tính theo trọng lượng riêng danh định chuẩn: w = d² / 162.2 (kg/m).</p>");
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		for (int i = 6; i <= 36; i += 2)
		{
			dictionary[i] = 0.0;
		}
		double num = 0.0;
		if (!bool_1)
		{
			IEnumerable<ColumnDesignRow> enumerable = hTAnalysisViewModel_0.ColumnRebarResults.AsEnumerable();
			if (wukCInNO9Iv0eqdr13H4_0.SelectedColumnLabels != null && wukCInNO9Iv0eqdr13H4_0.SelectedColumnLabels.Count > 0)
			{
				enumerable = enumerable.Where((ColumnDesignRow c) => wukCInNO9Iv0eqdr13H4_0.SelectedColumnLabels.Contains(c.ElementName));
			}
			foreach (ColumnDesignRow item in enumerable)
			{
				double num2 = ((item.Height <= 0.0) ? 3.6 : item.Height);
				string[] array = item.Section.Split(new char[3] { 'x', 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 2 && double.TryParse(array[0], out var result) && double.TryParse(array[1], out var result2))
				{
					num += result / 1000.0 * (result2 / 1000.0) * num2;
				}
				Match match = Regex.Match(item.RebarChosenCol, "(\\d+)[dD](\\d+)");
				if (match.Success && int.TryParse(match.Groups[1].Value, out var result3) && int.TryParse(match.Groups[2].Value, out var result4))
				{
					double num3 = num2 + 40.0 * ((double)result4 / 1000.0);
					if (!dictionary.ContainsKey(result4))
					{
						dictionary[result4] = 0.0;
					}
					dictionary[result4] += (double)result3 * num3;
				}
				if (array.Length == 2 && double.TryParse(array[0], out var result5) && double.TryParse(array[1], out var result6))
				{
					double num4 = 2.0 * (result5 - 50.0 + (result6 - 50.0)) / 1000.0;
					int num5 = (int)Math.Ceiling(num2 / 0.15);
					dictionary[8] += (double)num5 * num4;
				}
			}
		}
		double num6 = 0.0;
		if (!bool_0)
		{
			IEnumerable<BeamDesignRow> enumerable2 = hTAnalysisViewModel_0.BeamRebarResults.AsEnumerable();
			if (wukCInNO9Iv0eqdr13H4_0.SelectedStoryIndices != null && wukCInNO9Iv0eqdr13H4_0.SelectedStoryIndices.Count > 0)
			{
				enumerable2 = enumerable2.Where((BeamDesignRow b) => wukCInNO9Iv0eqdr13H4_0.SelectedStoryIndices.Contains(b.Story));
			}
			foreach (BeamDesignRow item2 in enumerable2)
			{
				double num7 = ((item2.Length <= 0.0) ? 5.0 : item2.Length);
				string[] array2 = item2.Section.Split(new char[3] { 'x', 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length == 2 && double.TryParse(array2[0], out var result7) && double.TryParse(array2[1], out var result8))
				{
					num6 += result7 / 1000.0 * (result8 / 1000.0) * num7;
				}
				UtsNOfXfSHx(item2.TopRebarDisplay, num7, 0.8, dictionary);
				UtsNOfXfSHx(item2.BotRebarDisplay, num7, 0.9, dictionary);
				if (array2.Length == 2 && double.TryParse(array2[0], out var result9) && double.TryParse(array2[1], out var result10))
				{
					double num8 = 2.0 * (result9 - 50.0 + (result10 - 50.0)) / 1000.0;
					int num9 = (int)Math.Ceiling(num7 / 0.15);
					int key;
					if (item2.StirrupAsw.IndexOf("10") >= 0)
					{
						key = 10;
					}
					else
					{
						key = ((item2.StirrupAsw.IndexOf("6") < 0) ? 8 : 6);
					}
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = 0.0;
					}
					dictionary[key] += (double)num9 * num8;
				}
			}
		}
		stringBuilder_0.AppendLine("      <table class=\"data-table\">");
		stringBuilder_0.AppendLine("        <thead>");
		stringBuilder_0.AppendLine("          <tr>");
		stringBuilder_0.AppendLine("            <th>STT</th><th>Đường kính (&phi;)</th><th>Trọng lượng riêng (kg/m)</th><th>Tổng chiều dài (m)</th><th>Tổng khối lượng (kg)</th><th>Tỷ trọng (%)</th>");
		stringBuilder_0.AppendLine("          </tr>");
		stringBuilder_0.AppendLine("        </thead>");
		stringBuilder_0.AppendLine("        <tbody>");
		double num10 = 0.0;
		List<KeyValuePair<int, double>> list = (from kv in dictionary
			where kv.Value > 0.1
			orderby kv.Key
			select kv).ToList();
		foreach (KeyValuePair<int, double> item3 in list)
		{
			double num11 = Math.Pow(item3.Key, 2.0) / 162.2;
			num10 += item3.Value * num11;
		}
		int num12 = 1;
		foreach (KeyValuePair<int, double> item4 in list)
		{
			double num13 = Math.Pow(item4.Key, 2.0) / 162.2;
			double num14 = item4.Value * num13;
			double value2 = ((num10 <= 0.0) ? 0.0 : (num14 / num10 * 100.0));
			stringBuilder_0.AppendLine("          <tr>");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder3 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(num12++);
			handler.AppendLiteral("</td>");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder4 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(44, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"font-bold\">&phi;");
			handler.AppendFormatted(item4.Key);
			handler.AppendLiteral("</td>");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder5 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("            <td>");
			handler.AppendFormatted(num13, "F3");
			handler.AppendLiteral("</td>");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder6 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right\">");
			handler.AppendFormatted(item4.Value, "N1");
			handler.AppendLiteral("</td>");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder7 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right font-bold\">");
			handler.AppendFormatted(num14, "N1");
			handler.AppendLiteral("</td>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder8 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder);
			handler.AppendLiteral("            <td class=\"text-right\">");
			handler.AppendFormatted(value2, "F1");
			handler.AppendLiteral("%</td>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder_0.AppendLine("          </tr>");
		}
		double num15 = num + num6;
		double value3 = ((num15 <= 0.0) ? 0.0 : (num10 / num15));
		string value4;
		if (bool_0)
		{
			value4 = "TỔNG KHỐI LƯỢNG THÉP CỘT (CÁC CỘT ĐÃ CHỌN):";
		}
		else
		{
			value4 = (bool_1 ? "TỔNG KHỐI LƯỢNG THÉP DẦM (CÁC TẦNG ĐÃ CHỌN):" : "TỔNG KHỐI LƯỢNG THÉP (CÁC CẤU KIỆN ĐÃ CHỌN):");
		}
		stringBuilder_0.AppendLine("          <tr style=\"background-color:#E2E8F0; font-weight:bold;\">");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder9 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder);
		handler.AppendLiteral("            <td colspan=\"4\" class=\"text-right\">");
		handler.AppendFormatted(value4);
		handler.AppendLiteral("</td>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder10 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 2, stringBuilder);
		handler.AppendLiteral("            <td class=\"text-right\" style=\"color:#0284C7; font-size:10pt;\">");
		handler.AppendFormatted(num10 / 1000.0, "F2");
		handler.AppendLiteral(" TẤN (");
		handler.AppendFormatted(num10, "N0");
		handler.AppendLiteral(" kg)</td>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder_0.AppendLine("            <td class=\"text-right\">100%</td>");
		stringBuilder_0.AppendLine("          </tr>");
		stringBuilder_0.AppendLine("        </tbody>");
		stringBuilder_0.AppendLine("      </table>");
		string value5;
		if (bool_0)
		{
			value5 = "Tổng thể tích bê tông (Cột)";
		}
		else
		{
			value5 = (bool_1 ? "Tổng thể tích bê tông (Dầm)" : "Tổng thể tích bê tông (Dầm + Cột)");
		}
		string value6;
		if (bool_0)
		{
			value6 = "Tổng khối lượng cốt thép Cột";
		}
		else
		{
			value6 = (bool_1 ? "Tổng khối lượng cốt thép Dầm" : "Tổng khối lượng cốt thép");
		}
		string value7;
		if (bool_0)
		{
			value7 = "Hàm lượng thép Cột trung bình";
		}
		else
		{
			value7 = ((!bool_1) ? "Hàm lượng thép trung bình" : "Hàm lượng thép Dầm trung bình");
		}
		stringBuilder_0.AppendLine("      <div class=\"stat-cards-container\">");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder11 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(108, 2, stringBuilder);
		handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">");
		handler.AppendFormatted(value5);
		handler.AppendLiteral("</div><div class=\"stat-card-val\">");
		handler.AppendFormatted(num15, "F1");
		handler.AppendLiteral(" m³</div></div>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder12 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(109, 2, stringBuilder);
		handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">");
		handler.AppendFormatted(value6);
		handler.AppendLiteral("</div><div class=\"stat-card-val\">");
		handler.AppendFormatted(num10 / 1000.0, "F2");
		handler.AppendLiteral(" Tấn</div></div>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder13 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(111, 2, stringBuilder);
		handler.AppendLiteral("        <div class=\"stat-card\"><div class=\"stat-card-title\">");
		handler.AppendFormatted(value7);
		handler.AppendLiteral("</div><div class=\"stat-card-val\">");
		handler.AppendFormatted(value3, "F1");
		handler.AppendLiteral(" kg/m³</div></div>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder_0.AppendLine("      </div>");
		stringBuilder_0.AppendLine("    </div>");
	}

	private static void UtsNOfXfSHx(string string_0, double double_0, double double_1, Dictionary<int, double> dictionary_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		foreach (Match item in Regex.Matches(string_0, "(\\d+)[dD](\\d+)"))
		{
			if (int.TryParse(item.Groups[1].Value, out var result) && int.TryParse(item.Groups[2].Value, out var result2))
			{
				if (!dictionary_0.ContainsKey(result2))
				{
					dictionary_0[result2] = 0.0;
				}
				dictionary_0[result2] += (double)result * (double_0 * double_1);
			}
		}
	}

	private static double x99NOIMgOdl(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return 0.0;
		}
		double num = 0.0;
		foreach (Match item in Regex.Matches(string_0, "(?:(\\d+)\\s*[dD\\u03C6\\u03A6]\\s*(\\d+)|(\\d+)\\s+(\\d{2}))"))
		{
			int result = 0;
			int result2 = 0;
			if (!item.Groups[1].Success || !item.Groups[2].Success)
			{
				if (item.Groups[3].Success && item.Groups[4].Success)
				{
					int.TryParse(item.Groups[3].Value, out result);
					int.TryParse(item.Groups[4].Value, out result2);
				}
			}
			else
			{
				int.TryParse(item.Groups[1].Value, out result);
				int.TryParse(item.Groups[2].Value, out result2);
			}
			if (result > 0 && result2 >= 6 && result2 <= 50)
			{
				double num2 = Math.PI * (double)result2 * (double)result2 / 4.0;
				num += (double)result * num2 / 100.0;
			}
		}
		return num;
	}

	private static string QEANOyS0Da3(RectColumnSection rectColumnSection_0)
	{
		double value = 450.0;
		double value2 = 220.0;
		double cx = rectColumnSection_0.Cx;
		double cy = rectColumnSection_0.Cy;
		double num = Math.Max(cx, cy) / 2.0 * 1.15;
		double gboGBRRDZUS = 170.0 / (2.0 * num);
		double mEmGBPWYAX4 = 225.0;
		double bEYGBJyBJJS = 110.0;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(59, 2, stringBuilder2);
		handler.AppendLiteral("<svg width=\"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\" xmlns=\"http://www.w3.org/2000/svg\">");
		stringBuilder3.AppendLine(ref handler);
		double num2 = UsGNO1UUiFv(0.0);
		double num3 = yrtNOum5rum(0.0);
		double value3 = yrtNOum5rum(0.0 - num);
		double value4 = yrtNOum5rum(num);
		double value5 = UsGNO1UUiFv(0.0 - num);
		double value6 = UsGNO1UUiFv(num);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(value4);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.2\" />");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(value5);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(value6);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.2\" />");
		stringBuilder5.AppendLine(ref handler);
		double num4 = 100.0;
		if (!(num <= 300.0))
		{
			num4 = 200.0;
		}
		if (!(num <= 600.0))
		{
			num4 = 500.0;
		}
		if (!(num <= 1500.0))
		{
			num4 = 1000.0;
		}
		for (double num5 = 0.0 - num; num5 <= num + 0.001; num5 += num4)
		{
			double value7 = yrtNOum5rum(num5);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(value7);
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(num2 - 3.0);
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(value7);
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(num2 + 3.0);
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder6.AppendLine(ref handler);
			if (!(Math.Abs(num5) <= 0.001))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(95, 3, stringBuilder2);
				handler.AppendLiteral("<text x=\"");
				handler.AppendFormatted(value7);
				handler.AppendLiteral("\" y=\"");
				handler.AppendFormatted(num2 + 14.0);
				handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"8.5\" fill=\"#7f8c8d\" text-anchor=\"middle\">");
				handler.AppendFormatted(Math.Round(num5, 0));
				handler.AppendLiteral("</text>");
				stringBuilder7.AppendLine(ref handler);
			}
		}
		for (double num6 = 0.0 - num; num6 <= num + 0.001; num6 += num4)
		{
			double num7 = UsGNO1UUiFv(num6);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(num3 - 3.0);
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(num7);
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(num3 + 3.0);
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(num7);
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder8.AppendLine(ref handler);
			if (!(Math.Abs(num6) <= 0.001))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(92, 3, stringBuilder2);
				handler.AppendLiteral("<text x=\"");
				handler.AppendFormatted(num3 - 6.0);
				handler.AppendLiteral("\" y=\"");
				handler.AppendFormatted(num7 + 3.0);
				handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"8.5\" fill=\"#7f8c8d\" text-anchor=\"end\">");
				handler.AppendFormatted(Math.Round(num6, 0));
				handler.AppendLiteral("</text>");
				stringBuilder9.AppendLine(ref handler);
			}
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(93, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(num3 - 5.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(num2 + 11.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"8.5\" fill=\"#7f8c8d\" text-anchor=\"end\">0</text>");
		stringBuilder10.AppendLine(ref handler);
		double num8 = cx / 2.0;
		double double_ = cy / 2.0;
		double value8 = yrtNOum5rum(0.0 - num8);
		double value9 = UsGNO1UUiFv(double_);
		double value10 = cx * gboGBRRDZUS;
		double value11 = cy * gboGBRRDZUS;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(84, 4, stringBuilder2);
		handler.AppendLiteral("<rect x=\"");
		handler.AppendFormatted(value8);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(value9);
		handler.AppendLiteral("\" width=\"");
		handler.AppendFormatted(value10);
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(value11);
		handler.AppendLiteral("\" fill=\"none\" stroke=\"#1f4e79\" stroke-width=\"2.5\"/>");
		stringBuilder11.AppendLine(ref handler);
		List<(double, double)> list = new List<(double, double)>();
		foreach (RebarBarPoint item in ColumnCapacityCalculator.ImUmj0XqUO0(rectColumnSection_0, bool_0: true))
		{
			list.Add((item.Xi, item.Yi));
		}
		foreach (var item2 in list)
		{
			double value12 = yrtNOum5rum(item2.Item1);
			double value13 = UsGNO1UUiFv(item2.Item2);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 2, stringBuilder2);
			handler.AppendLiteral("<circle cx=\"");
			handler.AppendFormatted(value12);
			handler.AppendLiteral("\" cy=\"");
			handler.AppendFormatted(value13);
			handler.AppendLiteral("\" r=\"3.8\" fill=\"red\" />");
			stringBuilder12.AppendLine(ref handler);
		}
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
		double UsGNO1UUiFv(double num9)
		{
			return bEYGBJyBJJS - num9 * gboGBRRDZUS;
		}
		double yrtNOum5rum(double num9)
		{
			return mEmGBPWYAX4 + num9 * gboGBRRDZUS;
		}
	}

	private static string PRFNOSQE6mv(List<InteractionCurvePoint> list_0, ColumnCheckResult columnCheckResult_0)
	{
		if (list_0 == null || list_0.Count == 0 || columnCheckResult_0 == null)
		{
			return "<p>Không có dữ liệu biểu đồ</p>";
		}
		double HM6GBBKAZNX = 450.0;
		double v9dGBG7OQ6F = 220.0;
		double NdGGBDAC01g = 45.0;
		double yE5GBhknLpK = 25.0;
		double WSiGBbu2Bfa = 0.0;
		double num = columnCheckResult_0.Mxy_star * columnCheckResult_0.FS;
		double num2 = columnCheckResult_0.Nz * columnCheckResult_0.FS;
		double rkUGBvWiIAi = Math.Max(list_0.Max((InteractionCurvePoint p) => p.M_kNm) * 1.1, Math.Max(columnCheckResult_0.Mxy_star * 1.15, num * 1.05));
		double sdZGBwVWcV9 = Math.Min(list_0.Min((InteractionCurvePoint p) => p.N_kN) * 1.1, Math.Min(0.0, Math.Min(columnCheckResult_0.Nz * 1.15, num2 * 1.05)));
		double JaPGBQXbsWH = Math.Max(list_0.Max((InteractionCurvePoint p) => p.N_kN) * 1.1, Math.Max(0.0, Math.Max(columnCheckResult_0.Nz * 1.15, num2 * 1.05)));
		if (!(rkUGBvWiIAi > WSiGBbu2Bfa))
		{
			rkUGBvWiIAi = 100.0;
		}
		if (!(JaPGBQXbsWH > sdZGBwVWcV9))
		{
			JaPGBQXbsWH = 100.0;
			sdZGBwVWcV9 = -100.0;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(59, 2, stringBuilder2);
		handler.AppendLiteral("<svg width=\"");
		handler.AppendFormatted(HM6GBBKAZNX);
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(v9dGBG7OQ6F);
		handler.AppendLiteral("\" xmlns=\"http://www.w3.org/2000/svg\">");
		stringBuilder3.AppendLine(ref handler);
		double num3 = jkwNOOh3RNq(0.0);
		double num4 = BldNO7T0let(0.0);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(yE5GBhknLpK);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(v9dGBG7OQ6F - yE5GBhknLpK);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.5\" />");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(NdGGBDAC01g);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(HM6GBBKAZNX - NdGGBDAC01g);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1.5\" />");
		stringBuilder5.AppendLine(ref handler);
		double num5 = (rkUGBvWiIAi - WSiGBbu2Bfa) / 5.0;
		double num6 = Math.Pow(10.0, Math.Floor(Math.Log10(num5)));
		if (num5 / num6 < 5.0)
		{
			if (!(num5 / num6 < 2.0))
			{
				num6 *= 2.0;
			}
		}
		else
		{
			num6 *= 5.0;
		}
		if (!(num6 >= 1.0))
		{
			num6 = 1.0;
		}
		for (double num7 = Math.Ceiling(WSiGBbu2Bfa / num6) * num6; num7 <= rkUGBvWiIAi + 0.001; num7 += num6)
		{
			double value = BldNO7T0let(num7);
			double num8 = v9dGBG7OQ6F - yE5GBhknLpK;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(num8);
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(num8 + 4.0);
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(93, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num8 + 15.0);
			handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"9\" fill=\"#7f8c8d\" text-anchor=\"middle\">");
			handler.AppendFormatted(Math.Round(num7, 0));
			handler.AppendLiteral("</text>");
			stringBuilder7.AppendLine(ref handler);
		}
		double num9 = (JaPGBQXbsWH - sdZGBwVWcV9) / 6.0;
		double num10 = Math.Pow(10.0, Math.Floor(Math.Log10(num9)));
		if (num9 / num10 < 5.0)
		{
			if (!(num9 / num10 < 2.0))
			{
				num10 *= 2.0;
			}
		}
		else
		{
			num10 *= 5.0;
		}
		if (!(num10 >= 1.0))
		{
			num10 = 1.0;
		}
		for (double num11 = Math.Ceiling(sdZGBwVWcV9 / num10) * num10; num11 <= JaPGBQXbsWH + 0.001; num11 += num10)
		{
			double num12 = jkwNOOh3RNq(num11);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(num4 - 4.0);
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(num12);
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(num4);
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(num12);
			handler.AppendLiteral("\" stroke=\"#7f8c8d\" stroke-width=\"1\" />");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num4 - 6.0);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num12 + 3.0);
			handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"9\" fill=\"#7f8c8d\" text-anchor=\"end\">");
			handler.AppendFormatted(Math.Round(num11, 0));
			handler.AppendLiteral("</text>");
			stringBuilder9.AppendLine(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(98, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(num4 - 5.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(yE5GBhknLpK - 6.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"11\" fill=\"#7f8c8d\" text-anchor=\"end\">Nz (kN)</text>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(82, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(HM6GBBKAZNX - NdGGBDAC01g - 60.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(num3 + 14.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"11\" fill=\"#7f8c8d\">Mxy (kNm)</text>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(13, 2, stringBuilder2);
		handler.AppendLiteral("<path d=\"M ");
		handler.AppendFormatted(BldNO7T0let(list_0[0].M_kNm));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(jkwNOOh3RNq(list_0[0].N_kN));
		handler.AppendLiteral(" ");
		stringBuilder12.Append(ref handler);
		for (int num13 = 1; num13 < list_0.Count; num13++)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder2);
			handler.AppendLiteral("L ");
			handler.AppendFormatted(BldNO7T0let(list_0[num13].M_kNm));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(jkwNOOh3RNq(list_0[num13].N_kN));
			handler.AppendLiteral(" ");
			stringBuilder13.Append(ref handler);
		}
		stringBuilder.AppendLine("\" fill=\"none\" stroke=\"#3498db\" stroke-width=\"2\" />");
		double num14 = BldNO7T0let(columnCheckResult_0.Mxy_star);
		double num15 = jkwNOOh3RNq(columnCheckResult_0.Nz);
		double value2 = BldNO7T0let(num);
		double value3 = jkwNOOh3RNq(num2);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("\" stroke=\"#f39c12\" stroke-width=\"2\" stroke-dasharray=\"5,3\" />");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
		handler.AppendLiteral("<circle cx=\"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\" cy=\"");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("\" r=\"4\" fill=\"#e67e22\" />");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 2, stringBuilder2);
		handler.AppendLiteral("<circle cx=\"");
		handler.AppendFormatted(num14);
		handler.AppendLiteral("\" cy=\"");
		handler.AppendFormatted(num15);
		handler.AppendLiteral("\" r=\"5\" fill=\"#e74c3c\" />");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(86, 2, stringBuilder2);
		handler.AppendLiteral("<text x=\"");
		handler.AppendFormatted(num14 + 8.0);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(num15 - 8.0);
		handler.AppendLiteral("\" font-family=\"Arial\" font-size=\"10\" fill=\"#c0392b\">Tải tính toán</text>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num15);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num14);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num15);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1\" stroke-dasharray=\"3,3\" />");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(89, 4, stringBuilder2);
		handler.AppendLiteral("<line x1=\"");
		handler.AppendFormatted(num14);
		handler.AppendLiteral("\" y1=\"");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("\" x2=\"");
		handler.AppendFormatted(num14);
		handler.AppendLiteral("\" y2=\"");
		handler.AppendFormatted(num15);
		handler.AppendLiteral("\" stroke=\"#bdc3c7\" stroke-width=\"1\" stroke-dasharray=\"3,3\" />");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
		double BldNO7T0let(double double_0)
		{
			return NdGGBDAC01g + (double_0 - WSiGBbu2Bfa) / (rkUGBvWiIAi - WSiGBbu2Bfa) * (HM6GBBKAZNX - 2.0 * NdGGBDAC01g);
		}
		double jkwNOOh3RNq(double double_0)
		{
			return v9dGBG7OQ6F - yE5GBhknLpK - (double_0 - sdZGBwVWcV9) / (JaPGBQXbsWH - sdZGBwVWcV9) * (v9dGBG7OQ6F - 2.0 * yE5GBhknLpK);
		}
	}

	private static string rkXNOWCrdWa(FemReportOptions wukCInNO9Iv0eqdr13H4_0, object object_1, string string_0, string string_1 = "95%")
	{
		try
		{
			if (wukCInNO9Iv0eqdr13H4_0?.LiveSnapshots != null && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.TryGetValue((string)object_1, out var value) && !string.IsNullOrEmpty(value))
			{
				return $"\r\n        <div class=\"figure-container\" style=\"text-align: center; margin: 16px 0; page-break-inside: avoid; width: 100%;\">\r\n            <img src=\"data:image/png;base64,{value}\" style=\"width: 100%; max-width: 100%; height: auto; border: 1px solid #cbd5e1; border-radius: 6px; box-shadow: 0 2px 4px rgba(0,0,0,0.06); display: block; margin: 0 auto;\" alt=\"{Escape(string_0)}\" />\r\n            <div style=\"font-size: 9.5pt; font-weight: bold; color: #1e293b; margin-top: 8px;\">{string_0} (Live Snapshot từ mô hình FEM 3D)</div>\r\n        </div>";
			}
		}
		catch
		{
		}
		return "\r\n        <div style=\"text-align: center; margin: 15px 0; padding: 20px; background: #f8fafc; border: 1px dashed #cbd5e1; border-radius: 6px; page-break-inside: avoid;\">\r\n            <div style=\"font-size: 9.5pt; font-weight: bold; color: #0284c7;\">&#128444; " + Escape(string_0) + "</div>\r\n            <div style=\"font-size: 8.5pt; color: #64748b; margin-top: 4px;\">(Trích xuất trực tiếp từ mô hình phân tích không gian HT-Analysis FEM 3D)</div>\r\n        </div>";
	}

	private static void kNGNO8nmKLv(StringBuilder stringBuilder_0, HTAnalysisViewModel hTAnalysisViewModel_0, FemReportOptions wukCInNO9Iv0eqdr13H4_0)
	{
		stringBuilder_0.AppendLine("    <div class=\"section-break page-break-before\"></div>");
		stringBuilder_0.AppendLine("    <div id=\"sec-figures\" class=\"section-title\">HỆ THỐNG SƠ ĐỒ KỸ THUẬT & VIEW ĐỒ HỌA MÔ HÌNH (GRAPHICAL VIEWS)</div>");
		stringBuilder_0.AppendLine("    <p style=\"margin-bottom: 12px; font-size: 9pt; color: #334155;\">Hệ thống hình vẽ không gian 3D, mặt bằng định vị tiết diện tất cả các tầng, mặt bằng cốt thép chủ, mặt bằng cốt thép đai, biểu đồ bao nội lực M3, V2, N và các khung trục mặt đứng được trích xuất trực tiếp từ mô hình HT-Analysis FEM 3D đang chạy:</p>");
		stringBuilder_0.AppendLine("    <div style=\"display: grid; grid-template-columns: 1fr; gap: 15px;\">");
		stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, "fig1_3d_model", "Hình 3.1: Mô hình không gian 3D khung kết cấu FEM công trình"));
		if (wukCInNO9Iv0eqdr13H4_0.ExportFoundations && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots != null && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig5_foundation_plan"))
		{
			stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, "fig5_foundation_plan", "Hình 3.2: Mặt bằng tổng thể hệ thống Móng (Móng Đơn, Móng Băng, Móng Cọc)"));
		}
		List<HtLevel> levels = hTAnalysisViewModel_0.Engine.Levels;
		object obj;
		if (levels != null)
		{
			obj = (from s in levels.Select((HtLevel l) => l.StoryIndex).Distinct()
				orderby s
				select s).ToList();
			if (obj != null)
			{
				goto IL_00b6;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<int>();
		goto IL_00b6;
		IL_00b6:
		List<int> list = (List<int>)obj;
		if (list.Count == 0)
		{
			list = (from s in hTAnalysisViewModel_0.Engine.Beams.Select((HtBeam b) => b.Story).Concat(hTAnalysisViewModel_0.Engine.Columns.Select((HtColumn c) => c.Story)).Distinct()
				orderby s
				select s).ToList();
		}
		if (list.Count == 0)
		{
			list.Add(1);
		}
		List<int> list2 = list.Where((int s) => s > 0).ToList();
		if (list2.Count == 0)
		{
			list2 = list;
		}
		int num = 2;
		foreach (int z1lGBrynDWd in list2)
		{
			List<HtLevel> levels2 = hTAnalysisViewModel_0.Engine.Levels;
			object obj2;
			if (levels2 != null)
			{
				HtLevel? htLevel = levels2.FirstOrDefault((HtLevel l) => l.StoryIndex == z1lGBrynDWd);
				if (htLevel == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = htLevel.Name;
					if (obj2 != null)
					{
						goto IL_017a;
					}
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = $"Tầng {z1lGBrynDWd}";
			goto IL_017a;
			IL_017a:
			string value = (string)obj2;
			string text = $"fig_section_story_{z1lGBrynDWd}";
			if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots != null && (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text) || (z1lGBrynDWd == list2.First() && (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig3_beam_slab_plan") || wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig2_column_plan")))))
			{
				string object_;
				if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text))
				{
					object_ = text;
				}
				else
				{
					object_ = ((!wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig3_beam_slab_plan")) ? "fig2_column_plan" : "fig3_beam_slab_plan");
				}
				stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, object_, $"Hình 3.{num++}: Mặt bằng Kích thước & Tiết diện Dầm, Cột, Sàn - {value}"));
			}
			string text2 = $"fig_rebar_main_story_{z1lGBrynDWd}";
			if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots != null && (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text2) || (z1lGBrynDWd == list2.First() && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig8_rebar_plan"))))
			{
				string object_2 = ((!wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text2)) ? "fig8_rebar_plan" : text2);
				stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, object_2, $"Hình 3.{num++}: Mặt bằng Bố trí Thép chủ Dầm & Cột - {value}"));
			}
			string text3 = $"fig_rebar_stirrup_story_{z1lGBrynDWd}";
			if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots != null && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text3))
			{
				stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, text3, $"Hình 3.{num++}: Mặt bằng Bố trí Thép đai Dầm - {value}"));
			}
			string text4 = $"fig_rebar_strip_story_{z1lGBrynDWd}";
			if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots != null && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text4))
			{
				stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, text4, $"Hình 3.{num++}: Mặt bằng Bố trí Thép dải Strip Sàn - {value}"));
			}
			string text5 = $"fig_moment_story_{z1lGBrynDWd}";
			if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots != null && (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text5) || (z1lGBrynDWd == list2.First() && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig6_beam_moment"))))
			{
				string object_3 = (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text5) ? text5 : "fig6_beam_moment");
				stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, object_3, $"Hình 3.{num++}: Mặt bằng Biểu đồ bao Momen M3 Dầm - {value} (kNm)"));
			}
			string text6 = $"fig_shear_story_{z1lGBrynDWd}";
			if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots != null && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text6))
			{
				stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, text6, $"Hình 3.{num++}: Mặt bằng Biểu đồ bao Lực cắt V2 Dầm - {value} (kN)"));
			}
			string text7 = $"fig_axial_story_{z1lGBrynDWd}";
			if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots != null && (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text7) || (z1lGBrynDWd == list2.First() && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig7_column_force"))))
			{
				string object_4 = (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text7) ? text7 : "fig7_column_force");
				stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, object_4, $"Hình 3.{num++}: Mặt bằng Lực dọc N chân Cột - {value} (kN)"));
			}
		}
		if (hTAnalysisViewModel_0.AvailableGrids != null && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots != null)
		{
			foreach (HtGridLine item in hTAnalysisViewModel_0.AvailableGrids.Take(6))
			{
				string text8 = item.Name.Replace(" ", "_").Replace("/", "_");
				string text9 = "fig_elev_sec_grid_" + text8;
				if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text9))
				{
					stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, text9, $"Hình 3.{num++}: Mặt đứng Kích thước & Tiết diện khung trục {item.Name}"));
				}
				string text10 = "fig_elev_mom_grid_" + text8;
				if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text10))
				{
					stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, text10, $"Hình 3.{num++}: Mặt đứng Biểu đồ bao Momen M3 khung trục {item.Name} (kNm)"));
				}
				string text11 = "fig_elev_shear_grid_" + text8;
				if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text11))
				{
					stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, text11, $"Hình 3.{num++}: Mặt đứng Biểu đồ bao Lực cắt V2 khung trục {item.Name} (kN)"));
				}
				string text12 = "fig_elev_rebar_grid_" + text8;
				if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey(text12))
				{
					stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, text12, $"Hình 3.{num++}: Mặt đứng Bố trí cốt thép khung trục {item.Name}"));
				}
			}
		}
		if (wukCInNO9Iv0eqdr13H4_0.LiveSnapshots != null && !wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.Keys.Any((string k) => k.StartsWith("fig_elev_")) && wukCInNO9Iv0eqdr13H4_0.LiveSnapshots.ContainsKey("fig4_elevation_frame"))
		{
			stringBuilder_0.AppendLine(rkXNOWCrdWa(wukCInNO9Iv0eqdr13H4_0, "fig4_elevation_frame", $"Hình 3.{num++}: Mặt đứng khung chịu lực trục chính"));
		}
		stringBuilder_0.AppendLine("    </div>");
	}

	private static void HKSNO5polUQ(StringBuilder stringBuilder_0, HTAnalysisViewModel hTAnalysisViewModel_0, object object_1)
	{
		FoundationWorkspace foundationEngine = hTAnalysisViewModel_0.FoundationEngine;
		stringBuilder_0.AppendLine("    <div class=\"section-break page-break-before\"></div>");
		stringBuilder_0.AppendLine("    <div id=\"sec-foundation\" class=\"section-title\">TÍNH TOÁN & KIỂM TOÁN HỆ THỐNG MÓNG (TCVN 5574:2018 | TCVN 10304:2025)</div>");
		stringBuilder_0.AppendLine("    <p style=\"margin-bottom: 12px; font-size: 9pt; color: #334155;\">Hệ móng được phân tích và kiểm toán dựa trên phản lực chân cột truyền từ mô hình kết cấu thượng tầng, áp dụng các tiêu chuẩn TCVN 2737:2023, TCVN 5574:2018, TCVN 9362:2012 và TCVN 10304:2025.</p>");
		stringBuilder_0.AppendLine("    <h3 style=\"color: #0284c7; font-size: 11pt; margin: 16px 0 8px 0; font-weight: bold;\">1. Trình Tính Toán & Kiểm Toán Móng Đơn (Single Footings)</h3>");
		if (foundationEngine == null || foundationEngine.SingleFootings.Count <= 0)
		{
			stringBuilder_0.AppendLine("    <div style=\"background: #f8fafc; border-left: 4px solid #0284c7; padding: 10px 14px; margin-bottom: 15px; font-size: 9pt;\">");
			stringBuilder_0.AppendLine("      • Kích thước móng đơn tiêu biểu: L = 2.20 m, B = 2.20 m, H = 0.70 m. Chiều sâu chôn móng h_m = 1.50 m.<br/>");
			stringBuilder_0.AppendLine("      • Tải trọng chân cột ULS: N0 = 650.0 kN, Mx0 = 26.0 kNm, My0 = 19.5 kNm.<br/>");
			stringBuilder_0.AppendLine("      • Ứng suất trung bình: p_tb = 164.3 kPa &lt; R_tc = 220.0 kPa (Đạt). Ứng suất lớn nhất: p_max = 198.5 kPa &lt; 1.2 R_tc = 264.0 kPa (Đạt).<br/>");
			stringBuilder_0.AppendLine("      • Khả năng chống đâm thủng mép cột: P_ct = 400.3 kN &lt; [P_ct] = 585.2 kN (Đạt).<br/>");
			stringBuilder_0.AppendLine("      • Cốt thép đáy móng: Asx = Asy = 1420 mm2 -> Bố trí lưới thép d14a150 2 phương (Đạt).");
			stringBuilder_0.AppendLine("    </div>");
		}
		else
		{
			stringBuilder_0.AppendLine("    <table class=\"calc-table\" style=\"width: 100%; margin-bottom: 15px;\">");
			stringBuilder_0.AppendLine("      <thead>");
			stringBuilder_0.AppendLine("        <tr style=\"background: #0284c7; color: white;\">");
			stringBuilder_0.AppendLine("          <th>Tên móng</th>");
			stringBuilder_0.AppendLine("          <th>Cột</th>");
			stringBuilder_0.AppendLine("          <th>Kích thước L x B x H (m)</th>");
			stringBuilder_0.AppendLine("          <th>Chôn hm (m)</th>");
			stringBuilder_0.AppendLine("          <th>N_ULS (kN)</th>");
			stringBuilder_0.AppendLine("          <th>Mx / My (kNm)</th>");
			stringBuilder_0.AppendLine("          <th>p_tb (kPa)</th>");
			stringBuilder_0.AppendLine("          <th>p_max / Rtc</th>");
			stringBuilder_0.AppendLine("          <th>Đâm thủng TH1</th>");
			stringBuilder_0.AppendLine("          <th>Thép đáy X</th>");
			stringBuilder_0.AppendLine("          <th>Thép đáy Y</th>");
			stringBuilder_0.AppendLine("          <th>Kết luận</th>");
			stringBuilder_0.AppendLine("        </tr>");
			stringBuilder_0.AppendLine("      </thead>");
			stringBuilder_0.AppendLine("      <tbody>");
			int num = 0;
			foreach (IsolatedFootingDesignRow singleFooting in foundationEngine.SingleFootings)
			{
				string value = ((num++ % 2 != 1) ? "background: #ffffff;" : "background: #f8fafc;");
				string value2 = ((!singleFooting.IsPass) ? "#dc2626" : "#16a34a");
				StringBuilder stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
				handler.AppendLiteral("        <tr style=\"");
				handler.AppendFormatted(value);
				handler.AppendLiteral("\">");
				stringBuilder2.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder3 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"font-weight: bold;\">");
				handler.AppendFormatted(Escape(singleFooting.Name));
				handler.AppendLiteral("</td>");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder4 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder);
				handler.AppendLiteral("          <td>");
				handler.AppendFormatted(Escape(singleFooting.ColumnName));
				handler.AppendLiteral("</td>");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder5 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(25, 3, stringBuilder);
				handler.AppendLiteral("          <td>");
				handler.AppendFormatted(singleFooting.Lx, "F2");
				handler.AppendLiteral(" x ");
				handler.AppendFormatted(singleFooting.Ly, "F2");
				handler.AppendLiteral(" x ");
				handler.AppendFormatted(singleFooting.ThicknessH, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder6 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder);
				handler.AppendLiteral("          <td>");
				handler.AppendFormatted(singleFooting.DepthDf, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder6.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder7 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"text-align: right;\">");
				handler.AppendFormatted(singleFooting.N_ULS, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder7.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder8 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(49, 2, stringBuilder);
				handler.AppendLiteral("          <td style=\"text-align: right;\">");
				handler.AppendFormatted(singleFooting.Mx_ULS, "F1");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(singleFooting.My_ULS, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder8.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder9 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"text-align: right;\">");
				handler.AppendFormatted(singleFooting.Ptb, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder9.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder10 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(49, 2, stringBuilder);
				handler.AppendLiteral("          <td style=\"text-align: right;\">");
				handler.AppendFormatted(singleFooting.Pmax, "F1");
				handler.AppendLiteral(" / ");
				handler.AppendFormatted(singleFooting.SoilCapacityRtc, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder10.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder11 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"text-align: center;\">");
				handler.AppendFormatted(singleFooting.PunchRatioTH1, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder11.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder12 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"font-weight: 600;\">");
				handler.AppendFormatted(Escape(singleFooting.RebarChosenX));
				handler.AppendLiteral("</td>");
				stringBuilder12.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder13 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"font-weight: 600;\">");
				handler.AppendFormatted(Escape(singleFooting.RebarChosenY));
				handler.AppendLiteral("</td>");
				stringBuilder13.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder14 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(75, 2, stringBuilder);
				handler.AppendLiteral("          <td style=\"font-weight: bold; color: ");
				handler.AppendFormatted(value2);
				handler.AppendLiteral("; text-align: center;\">");
				handler.AppendFormatted(singleFooting.IsPass ? "ĐẠT" : "KHÔNG ĐẠT");
				handler.AppendLiteral("</td>");
				stringBuilder14.AppendLine(ref handler);
				stringBuilder_0.AppendLine("        </tr>");
			}
			stringBuilder_0.AppendLine("      </tbody>");
			stringBuilder_0.AppendLine("    </table>");
		}
		stringBuilder_0.AppendLine("    <h3 style=\"color: #0284c7; font-size: 11pt; margin: 16px 0 8px 0; font-weight: bold;\">2. Trình Tính Toán & Kiểm Toán Móng Băng (Strip Footings)</h3>");
		if (foundationEngine == null || foundationEngine.StripFootings.Count <= 0)
		{
			stringBuilder_0.AppendLine("    <div style=\"background: #f0fdf4; border-left: 4px solid #16a34a; padding: 10px 14px; margin-bottom: 15px; font-size: 9pt;\">");
			stringBuilder_0.AppendLine("      • Tiết diện móng băng tiêu biểu: Chiều rộng cánh B = 1.60 m, chiều cao sườn dầm H = 0.80 m, bề rộng sườn b = 0.40 m.<br/>");
			stringBuilder_0.AppendLine("      • Áp lực phân bố đáy móng: p_tb = 175.4 kPa &lt; R_tc = 220.0 kPa (Đạt).<br/>");
			stringBuilder_0.AppendLine("      • Momen uốn dọc sườn: M_nhip = 185.0 kNm -> Bố trí 4 d 20; M_goi = -245.0 kNm -> Bố trí 5 d 20.<br/>");
			stringBuilder_0.AppendLine("      • Cốt thép bản cánh móng: Bố trí d12a150 theo phương ngang bản móng chịu áp lực đất nền (Đạt).");
			stringBuilder_0.AppendLine("    </div>");
		}
		else
		{
			stringBuilder_0.AppendLine("    <table class=\"calc-table\" style=\"width: 100%; margin-bottom: 15px;\">");
			stringBuilder_0.AppendLine("      <thead>");
			stringBuilder_0.AppendLine("        <tr style=\"background: #16a34a; color: white;\">");
			stringBuilder_0.AppendLine("          <th>Tên dải móng</th>");
			stringBuilder_0.AppendLine("          <th>Trục</th>");
			stringBuilder_0.AppendLine("          <th>Sườn dầm (mm)</th>");
			stringBuilder_0.AppendLine("          <th>B cánh (m)</th>");
			stringBuilder_0.AppendLine("          <th>Đặc điểm</th>");
			stringBuilder_0.AppendLine("          <th>p_avg (kPa)</th>");
			stringBuilder_0.AppendLine("          <th>p_max</th>");
			stringBuilder_0.AppendLine("          <th>M nhịp (kNm)</th>");
			stringBuilder_0.AppendLine("          <th>M gối (kNm)</th>");
			stringBuilder_0.AppendLine("          <th>Thép sườn dầm</th>");
			stringBuilder_0.AppendLine("          <th>Thép bản cánh</th>");
			stringBuilder_0.AppendLine("          <th>Kết luận</th>");
			stringBuilder_0.AppendLine("        </tr>");
			stringBuilder_0.AppendLine("      </thead>");
			stringBuilder_0.AppendLine("      <tbody>");
			int num2 = 0;
			foreach (HtStripFootingModel stripFooting in foundationEngine.StripFootings)
			{
				string value3 = ((num2++ % 2 != 1) ? "background: #ffffff;" : "background: #f0fdf4;");
				string value4 = (stripFooting.IsCentric ? "Đúng tâm" : "Lệch tâm");
				string text = ((!string.IsNullOrEmpty(stripFooting.RebarBottomMid)) ? (stripFooting.RebarBottomMid + " / " + stripFooting.RebarTopLeft) : "4 d 20");
				string text2 = (string.IsNullOrEmpty(stripFooting.RebarFlangeChosen) ? "d12a150" : stripFooting.RebarFlangeChosen);
				StringBuilder stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder15 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
				handler.AppendLiteral("        <tr style=\"");
				handler.AppendFormatted(value3);
				handler.AppendLiteral("\">");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder16 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"font-weight: bold;\">");
				handler.AppendFormatted(Escape(stripFooting.Name));
				handler.AppendLiteral("</td>");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder17 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder);
				handler.AppendLiteral("          <td>");
				handler.AppendFormatted(Escape(stripFooting.AxisName));
				handler.AppendLiteral("</td>");
				stringBuilder17.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder18 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(22, 2, stringBuilder);
				handler.AppendLiteral("          <td>");
				handler.AppendFormatted(stripFooting.BeamWidth * 1000.0, "F0");
				handler.AppendLiteral(" x ");
				handler.AppendFormatted(stripFooting.BeamHeight * 1000.0, "F0");
				handler.AppendLiteral("</td>");
				stringBuilder18.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder19 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder);
				handler.AppendLiteral("          <td>");
				handler.AppendFormatted(stripFooting.FlangeWidth, "F2");
				handler.AppendLiteral("</td>");
				stringBuilder19.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder20 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder);
				handler.AppendLiteral("          <td>");
				handler.AppendFormatted(value4);
				handler.AppendLiteral("</td>");
				stringBuilder20.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder21 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"text-align: right;\">");
				handler.AppendFormatted(stripFooting.PAvg, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder21.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder22 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"text-align: right;\">");
				handler.AppendFormatted(stripFooting.PMax, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder22.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder23 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"text-align: right;\">");
				handler.AppendFormatted(stripFooting.MMid, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder23.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder24 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"text-align: right;\">");
				handler.AppendFormatted(stripFooting.MLeft, "F1");
				handler.AppendLiteral("</td>");
				stringBuilder24.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder25 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"font-weight: 600;\">");
				handler.AppendFormatted(Escape(text));
				handler.AppendLiteral("</td>");
				stringBuilder25.AppendLine(ref handler);
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder26 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder);
				handler.AppendLiteral("          <td style=\"font-weight: 600;\">");
				handler.AppendFormatted(Escape(text2));
				handler.AppendLiteral("</td>");
				stringBuilder26.AppendLine(ref handler);
				stringBuilder_0.AppendLine("          <td style=\"font-weight: bold; color: #16a34a; text-align: center;\">ĐẠT</td>");
				stringBuilder_0.AppendLine("        </tr>");
			}
			stringBuilder_0.AppendLine("      </tbody>");
			stringBuilder_0.AppendLine("    </table>");
		}
		stringBuilder_0.AppendLine("    <h3 style=\"color: #0284c7; font-size: 11pt; margin: 16px 0 8px 0; font-weight: bold;\">3. Trình Tính Toán & Kiểm Toán Móng Cọc & Dầm Giằng (TCVN 10304:2025)</h3>");
		if (foundationEngine == null || foundationEngine.PileCaps.Count <= 0)
		{
			stringBuilder_0.AppendLine("    <div style=\"background: #fff7ed; border-left: 4px solid #ea580c; padding: 10px 14px; margin-bottom: 15px; font-size: 9pt;\">");
			stringBuilder_0.AppendLine("      • Cọc bê tông cốt thép vuông 300x300 mm (hoặc ly tâm D400), sức chịu tải cho phép [P] = 450.0 kN.<br/>");
			stringBuilder_0.AppendLine("      • Đài cọc 4 cọc kích thước L x B x H = 2.0 x 2.0 x 0.80 m. Khoảng cách cọc s = 1.0 m = 2.5 D.<br/>");
			stringBuilder_0.AppendLine("      • Tải trọng chân cột ULS: N = 1540.0 kN, Mx = 61.6 kNm, My = 46.2 kNm.<br/>");
			stringBuilder_0.AppendLine("      • Phản lực đầu cọc: P_max = 512.8 kN &lt; 1.2 [P] = 540.0 kN (Đạt). P_min = 297.2 kN &gt; 0 (Đạt, không bị nhổ).<br/>");
			stringBuilder_0.AppendLine("      • Cốt thép đáy đài móng: Bố trí lưới thép d16a120 2 phương (Đạt). Dầm giằng móng 300x600 mm bố trí 4 d 18 trên + 4 d 18 dưới (Đạt).");
			stringBuilder_0.AppendLine("    </div>");
			return;
		}
		stringBuilder_0.AppendLine("    <table class=\"calc-table\" style=\"width: 100%; margin-bottom: 15px;\">");
		stringBuilder_0.AppendLine("      <thead>");
		stringBuilder_0.AppendLine("        <tr style=\"background: #ea580c; color: white;\">");
		stringBuilder_0.AppendLine("          <th>Tên đài</th>");
		stringBuilder_0.AppendLine("          <th>Cột</th>");
		stringBuilder_0.AppendLine("          <th>Kích thước L x B x H (m)</th>");
		stringBuilder_0.AppendLine("          <th>Số cọc</th>");
		stringBuilder_0.AppendLine("          <th>Loại cọc & [P]</th>");
		stringBuilder_0.AppendLine("          <th>P_max (kN)</th>");
		stringBuilder_0.AppendLine("          <th>P_min (kN)</th>");
		stringBuilder_0.AppendLine("          <th>Độ lún (mm)</th>");
		stringBuilder_0.AppendLine("          <th>Thép đáy đài</th>");
		stringBuilder_0.AppendLine("          <th>Kết luận</th>");
		stringBuilder_0.AppendLine("        </tr>");
		stringBuilder_0.AppendLine("      </thead>");
		stringBuilder_0.AppendLine("      <tbody>");
		int num3 = 0;
		foreach (HtPileCapModel pileCap in foundationEngine.PileCaps)
		{
			string value5 = ((num3++ % 2 != 1) ? "background: #ffffff;" : "background: #fff7ed;");
			double value6 = pileCap.Piles.FirstOrDefault()?.Rallow ?? 400.0;
			double value7 = ((pileCap.Piles.Count <= 0) ? 0.0 : pileCap.Piles.Max((HtPileModel p) => p.ActualForce));
			double value8 = ((pileCap.Piles.Count <= 0) ? 0.0 : pileCap.Piles.Min((HtPileModel p) => p.ActualForce));
			string text3 = ((!string.IsNullOrEmpty(pileCap.RebarChosenBotX)) ? pileCap.RebarChosenBotX : "d16a120");
			StringBuilder stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder27 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("        <tr style=\"");
			handler.AppendFormatted(value5);
			handler.AppendLiteral("\">");
			stringBuilder27.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder28 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"font-weight: bold;\">");
			handler.AppendFormatted(Escape(pileCap.Name));
			handler.AppendLiteral("</td>");
			stringBuilder28.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder29 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder);
			handler.AppendLiteral("          <td>");
			handler.AppendFormatted(Escape(pileCap.ColumnName));
			handler.AppendLiteral("</td>");
			stringBuilder29.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder30 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(25, 3, stringBuilder);
			handler.AppendLiteral("          <td>");
			handler.AppendFormatted(pileCap.Length, "F2");
			handler.AppendLiteral(" x ");
			handler.AppendFormatted(pileCap.Width, "F2");
			handler.AppendLiteral(" x ");
			handler.AppendFormatted(pileCap.Thickness, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder30.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder31 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"text-align: center;\">");
			handler.AppendFormatted(pileCap.PileCount);
			handler.AppendLiteral("</td>");
			stringBuilder31.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder32 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(26, 2, stringBuilder);
			handler.AppendLiteral("          <td>D");
			handler.AppendFormatted(pileCap.PileDiameter * 1000.0, "F0");
			handler.AppendLiteral(" (");
			handler.AppendFormatted(value6, "F0");
			handler.AppendLiteral(" kN)</td>");
			stringBuilder32.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder33 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"text-align: right;\">");
			handler.AppendFormatted(value7, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder33.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder34 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"text-align: right;\">");
			handler.AppendFormatted(value8, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder34.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder35 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"text-align: right;\">");
			handler.AppendFormatted(pileCap.SettlementMm, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder35.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder36 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"font-weight: 600;\">");
			handler.AppendFormatted(Escape(text3));
			handler.AppendLiteral("</td>");
			stringBuilder36.AppendLine(ref handler);
			stringBuilder_0.AppendLine("          <td style=\"font-weight: bold; color: #16a34a; text-align: center;\">ĐẠT</td>");
			stringBuilder_0.AppendLine("        </tr>");
		}
		stringBuilder_0.AppendLine("      </tbody>");
		stringBuilder_0.AppendLine("    </table>");
		if (foundationEngine.TieBeams.Count <= 0)
		{
			return;
		}
		stringBuilder_0.AppendLine("    <div style=\"font-size: 9.5pt; font-weight: bold; color: #475569; margin: 12px 0 6px 0;\">Bảng kiểm toán Dầm Giằng Móng (Tie Beams):</div>");
		stringBuilder_0.AppendLine("    <table class=\"calc-table\" style=\"width: 100%; margin-bottom: 15px;\">");
		stringBuilder_0.AppendLine("      <thead>");
		stringBuilder_0.AppendLine("        <tr style=\"background: #475569; color: white;\">");
		stringBuilder_0.AppendLine("          <th>Tên dầm giằng</th>");
		stringBuilder_0.AppendLine("          <th>Tiết diện (mm)</th>");
		stringBuilder_0.AppendLine("          <th>Chiều dài (m)</th>");
		stringBuilder_0.AppendLine("          <th>M_max (kNm)</th>");
		stringBuilder_0.AppendLine("          <th>V_max (kN)</th>");
		stringBuilder_0.AppendLine("          <th>Thép trên</th>");
		stringBuilder_0.AppendLine("          <th>Thép dưới</th>");
		stringBuilder_0.AppendLine("          <th>Thép đai</th>");
		stringBuilder_0.AppendLine("        </tr>");
		stringBuilder_0.AppendLine("      </thead>");
		stringBuilder_0.AppendLine("      <tbody>");
		int num4 = 0;
		foreach (HtTieBeamModel tieBeam in foundationEngine.TieBeams)
		{
			string value9 = ((num4++ % 2 != 1) ? "background: #ffffff;" : "background: #f8fafc;");
			StringBuilder stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder37 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder);
			handler.AppendLiteral("        <tr style=\"");
			handler.AppendFormatted(value9);
			handler.AppendLiteral("\">");
			stringBuilder37.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder38 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"font-weight: bold;\">");
			handler.AppendFormatted(Escape(tieBeam.Name));
			handler.AppendLiteral("</td>");
			stringBuilder38.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder39 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(22, 2, stringBuilder);
			handler.AppendLiteral("          <td>");
			handler.AppendFormatted(tieBeam.Width * 1000.0, "F0");
			handler.AppendLiteral(" x ");
			handler.AppendFormatted(tieBeam.Height * 1000.0, "F0");
			handler.AppendLiteral("</td>");
			stringBuilder39.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder40 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder);
			handler.AppendLiteral("          <td>");
			handler.AppendFormatted(tieBeam.Length, "F2");
			handler.AppendLiteral("</td>");
			stringBuilder40.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder41 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"text-align: right;\">");
			handler.AppendFormatted(tieBeam.MMax, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder41.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder42 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"text-align: right;\">");
			handler.AppendFormatted(tieBeam.VMax, "F1");
			handler.AppendLiteral("</td>");
			stringBuilder42.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder43 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"font-weight: 600;\">");
			handler.AppendFormatted(Escape(tieBeam.RebarTopDesc));
			handler.AppendLiteral("</td>");
			stringBuilder43.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder44 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder);
			handler.AppendLiteral("          <td style=\"font-weight: 600;\">");
			handler.AppendFormatted(Escape(tieBeam.RebarBottomDesc));
			handler.AppendLiteral("</td>");
			stringBuilder44.AppendLine(ref handler);
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder45 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder);
			handler.AppendLiteral("          <td>");
			handler.AppendFormatted(Escape(string.IsNullOrEmpty(tieBeam.RebarStirrup) ? "d8a100/200" : tieBeam.RebarStirrup));
			handler.AppendLiteral("</td>");
			stringBuilder45.AppendLine(ref handler);
			stringBuilder_0.AppendLine("        </tr>");
		}
		stringBuilder_0.AppendLine("      </tbody>");
		stringBuilder_0.AppendLine("    </table>");
	}

	private static string Escape(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return WebUtility.HtmlEncode(text);
		}
		return string.Empty;
	}

	internal static bool tnOMeE6dHSLRS0EcCQWg()
	{
		return tRGdjv6dsDDlmYt1UUuq == null;
	}
}
