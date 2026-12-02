using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public static class BeamSpliceReportBuilder
{
	internal static object swZRnw6MsMDA0fJI9CDc;

	public static string NYCxJD0Echf(BeamSpliceConnectionItem b7fnLXxRwItbmSgFj687_0, FrameworkElement frameworkElement_0 = null)
	{
		if (b7fnLXxRwItbmSgFj687_0?.Input != null)
		{
			if (b7fnLXxRwItbmSgFj687_0.Result == null)
			{
				b7fnLXxRwItbmSgFj687_0.Result = BeamSpliceCalculator.Calculate(b7fnLXxRwItbmSgFj687_0.Input);
			}
			string string_ = null;
			if (frameworkElement_0 != null && !(frameworkElement_0.ActualWidth <= 10.0) && frameworkElement_0.ActualHeight > 10.0)
			{
				try
				{
					string_ = H09xJvBooqd(frameworkElement_0);
				}
				catch
				{
					string_ = null;
				}
			}
			string contents = vQoxJBbQMmO(b7fnLXxRwItbmSgFj687_0, string_);
			string tempPath = Path.GetTempPath();
			string path = $"ThuyetMinh_BanBich_{b7fnLXxRwItbmSgFj687_0.ConnectionId}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
			string text = Path.Combine(tempPath, path);
			File.WriteAllText(text, contents, Encoding.UTF8);
			try
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = text,
					UseShellExecute = true
				});
			}
			catch
			{
			}
			return text;
		}
		return null;
	}

	public static string SgexJbSRXhS(IEnumerable<BeamSpliceConnectionItem> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("STT,MaLienKet,TenDam,Tang,ViTri,TietDien,DoDoc,MatBich,BuLong,SoBuLong,MaxRatio,TrangThai,ToHopNguyHiem");
			int num = 1;
			foreach (BeamSpliceConnectionItem item in ienumerable_0)
			{
				BeamSplicePlateDesignInput input = item.Input;
				BeamSpliceDesignResult result = item.Result;
				if (input == null)
				{
					continue;
				}
				string value;
				if (result == null)
				{
					value = "CHUA TINH";
				}
				else
				{
					value = ((result.OverallState != BeamSpliceCheckState.Pass) ? "KHONG DAT" : "DAT");
				}
				string value2 = ((result == null) ? "-" : $"{result.MaxRatio * 100.0:F1}%");
				object obj;
				if (result != null)
				{
					obj = result.GovCombo;
					if (obj != null)
					{
						goto IL_00be;
					}
				}
				else
				{
					obj = null;
				}
				obj = "-";
				goto IL_00be;
				IL_00be:
				string value3 = (string)obj;
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(28, 19, stringBuilder2);
				handler.AppendFormatted(num++);
				handler.AppendLiteral(",");
				handler.AppendFormatted(item.ConnectionId);
				handler.AppendLiteral(",");
				handler.AppendFormatted(input.BeamName);
				handler.AppendLiteral(",");
				handler.AppendFormatted(input.Story);
				handler.AppendLiteral(",");
				handler.AppendFormatted(input.Location);
				handler.AppendLiteral(",\"");
				handler.AppendFormatted(input.BeamHeightMm, "F0");
				handler.AppendLiteral("x");
				handler.AppendFormatted(input.BeamFlangeWidthMm, "F0");
				handler.AppendLiteral("x");
				handler.AppendFormatted(input.BeamWebThicknessMm, "F0");
				handler.AppendLiteral("x");
				handler.AppendFormatted(input.BeamFlangeThicknessMm, "F0");
				handler.AppendLiteral("\",");
				handler.AppendFormatted(input.BeamSlopePercent, "F1");
				handler.AppendLiteral("%,\"");
				handler.AppendFormatted(input.PlateHeightMm, "F0");
				handler.AppendLiteral("x");
				handler.AppendFormatted(input.PlateWidthMm, "F0");
				handler.AppendLiteral("x");
				handler.AppendFormatted(input.PlateThicknessMm, "F0");
				handler.AppendLiteral("\",\"M");
				handler.AppendFormatted(input.BoltDiameterMm, "F0");
				handler.AppendLiteral(" (");
				handler.AppendFormatted(input.BoltGrade);
				handler.AppendLiteral(")\",");
				handler.AppendFormatted(input.BoltRowCount * 2);
				handler.AppendLiteral(",");
				handler.AppendFormatted(value2);
				handler.AppendLiteral(",");
				handler.AppendFormatted(value);
				handler.AppendLiteral(",");
				handler.AppendFormatted(value3);
				stringBuilder2.AppendLine(ref handler);
			}
			string tempPath = Path.GetTempPath();
			string path = $"BangTongHop_LienKetBanBich_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
			string text = Path.Combine(tempPath, path);
			File.WriteAllText(text, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			try
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = text,
					UseShellExecute = true
				});
			}
			catch
			{
			}
			return text;
		}
		return null;
	}

	private static string H09xJvBooqd(object object_1)
	{
		int num = (int)((FrameworkElement)object_1).ActualWidth;
		int num2 = (int)((FrameworkElement)object_1).ActualHeight;
		if (num <= 0 || num2 <= 0)
		{
			return null;
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(num, num2, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render((Visual)object_1);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using MemoryStream memoryStream = new MemoryStream();
		pngBitmapEncoder.Save(memoryStream);
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	private static string vQoxJBbQMmO(BeamSpliceConnectionItem b7fnLXxRwItbmSgFj687_0, string string_0)
	{
		BeamSplicePlateDesignInput input = b7fnLXxRwItbmSgFj687_0.Input;
		BeamSpliceDesignResult result = b7fnLXxRwItbmSgFj687_0.Result;
		string value = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
		string value2 = ((result.OverallState != BeamSpliceCheckState.Pass) ? "#F85149" : "#2EA043");
		string value3 = ((result.OverallState == BeamSpliceCheckState.Pass) ? "ĐẠT YÊU CẦU CHỊU LỰC" : "KHÔNG ĐẠT (VƯỢT ỨNG SUẤT)");
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3518, 30, stringBuilder2);
		handler.AppendLiteral("<!DOCTYPE html>\n<html lang=\"vi\">\n<head>\n<meta charset=\"utf-8\"/>\n<title>Thuyết Minh Liên Kết Bản Bích Dầm - Dầm — ");
		handler.AppendFormatted(b7fnLXxRwItbmSgFj687_0.ConnectionId);
		handler.AppendLiteral("</title>\n<style>\n@page { size: A4 portrait; margin: 15mm 12mm 15mm 12mm; }\nbody { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; font-size: 13px; line-height: 1.45; color: #24292F; background: #FFF; margin: 0; padding: 20px; }\n.header { border-bottom: 2px solid #0969DA; padding-bottom: 8px; margin-bottom: 16px; }\n.header h1 { font-size: 18px; margin: 0 0 4px 0; color: #0969DA; text-transform: uppercase; }\n.header .sub { font-size: 12px; color: #57609A; }\n.badge { display: inline-block; padding: 4px 12px; font-weight: bold; border-radius: 4px; color: #FFF; font-size: 13px; }\n.grid-info { width: 100%; border-collapse: collapse; margin-bottom: 14px; }\n.grid-info td { padding: 4px 8px; vertical-align: top; font-size: 12px; border-bottom: 1px solid #E1E4E8; }\n.grid-info td.lbl { font-weight: 600; color: #57606A; width: 22%; }\n.sec-title { font-size: 14px; font-weight: 700; color: #0969DA; border-left: 4px solid #0969DA; padding-left: 8px; margin: 16px 0 8px 0; }\n.table-audit { width: 100%; border-collapse: collapse; margin-bottom: 16px; font-size: 12px; }\n.table-audit th { background: #0D1117; color: #FFCA28; padding: 6px 8px; border: 1px solid #30363D; text-align: center; }\n.table-audit td { padding: 5px 8px; border: 1px solid #D0D7DE; vertical-align: middle; }\n.table-audit tr:nth-child(even) { background: #F6F8FA; }\n.text-center { text-align: center; }\n.text-right { text-align: right; }\n.font-bold { font-weight: bold; }\n.status-pass { color: #2EA043; font-weight: bold; }\n.status-fail { color: #CF222E; font-weight: bold; }\n.img-3d { max-width: 100%; height: auto; border: 1px solid #D0D7DE; border-radius: 6px; margin: 8px 0; }\n.step-card { border: 1px solid #E1E4E8; border-radius: 6px; padding: 10px 14px; margin-bottom: 10px; background: #F6F8FA; }\n.step-title { font-weight: 600; font-size: 13px; color: #1F2328; margin-bottom: 4px; }\n.step-formula { font-family: 'Consolas', monospace; font-size: 12px; color: #0969DA; margin-bottom: 4px; }\n.step-sub { font-size: 12px; color: #24292F; }\n.footer { margin-top: 24px; border-top: 1px solid #D0D7DE; padding-top: 8px; font-size: 11px; color: #57606A; text-align: right; }\n</style>\n</head>\n<body>\n<div class=\"header\">\n    <div style=\"display: flex; justify-content: space-between; align-items: center;\">\n        <div>\n            <h1>Thuyết Minh Tính Toán Liên Kết Bản Bích Dầm - Dầm (Nối Kèo Thép)</h1>\n            <div class=\"sub\">Tiêu chuẩn thiết kế: <b>TCVN 5575:2024</b> — Kết cấu thép | Ngày lập: ");
		handler.AppendFormatted(value);
		handler.AppendLiteral("</div>\n        </div>\n        <div>\n            <span class=\"badge\" style=\"background: ");
		handler.AppendFormatted(value2);
		handler.AppendLiteral(";\">");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("</span>\n        </div>\n    </div>\n</div>\n\n<div class=\"sec-title\">1. THÔNG TIN CẤU KIỆN & THIẾT LẬP LIÊN KẾT</div>\n<table class=\"grid-info\">\n<tr>\n    <td class=\"lbl\">Mã liên kết:</td><td><b>");
		handler.AppendFormatted(b7fnLXxRwItbmSgFj687_0.ConnectionId);
		handler.AppendLiteral("</b> (");
		handler.AppendFormatted(input.Story);
		handler.AppendLiteral(")</td>\n    <td class=\"lbl\">Tiết diện Dầm/Kèo:</td><td><b>");
		handler.AppendFormatted(input.BeamName);
		handler.AppendLiteral("</b> (");
		handler.AppendFormatted(input.BeamHeightMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(input.BeamFlangeWidthMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(input.BeamWebThicknessMm, "F0");
		handler.AppendLiteral("x");
		handler.AppendFormatted(input.BeamFlangeThicknessMm, "F0");
		handler.AppendLiteral(" mm)</td>\n</tr>\n<tr>\n    <td class=\"lbl\">Độ dốc kèo:</td><td><b>");
		handler.AppendFormatted(input.BeamSlopePercent, "F1");
		handler.AppendLiteral("%</b> (Góc nghiêng α = ");
		handler.AppendFormatted(Math.Atan(input.BeamSlopePercent / 100.0) * 180.0 / Math.PI, "F2");
		handler.AppendLiteral("°)</td>\n    <td class=\"lbl\">Bản mặt bích:</td><td><b>");
		handler.AppendFormatted(input.PlateHeightMm, "F0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(input.PlateWidthMm, "F0");
		handler.AppendLiteral(" x ");
		handler.AppendFormatted(input.PlateThicknessMm, "F0");
		handler.AppendLiteral(" mm</b> (Thép ");
		handler.AppendFormatted(input.SteelGrade);
		handler.AppendLiteral(")</td>\n</tr>\n<tr>\n    <td class=\"lbl\">Bu lông liên kết:</td><td><b>");
		handler.AppendFormatted(input.BoltRowCount * 2);
		handler.AppendLiteral(" x M");
		handler.AppendFormatted(input.BoltDiameterMm, "F0");
		handler.AppendLiteral(" (Cấp ");
		handler.AppendFormatted(input.BoltGrade);
		handler.AppendLiteral(")</b> | Bước G=");
		handler.AppendFormatted(input.BoltGaugeGMm, "F0");
		handler.AppendLiteral("mm, P=");
		handler.AppendFormatted(input.DistPMm, "F0");
		handler.AppendLiteral("mm</td>\n    <td class=\"lbl\">Đường hàn bản mã:</td><td>Cánh <b>hwf = ");
		handler.AppendFormatted(input.WeldFlangeLegHwfMm, "F0");
		handler.AppendLiteral(" mm</b>, Bụng <b>hww = ");
		handler.AppendFormatted(input.WeldWebLegHwwMm, "F0");
		handler.AppendLiteral(" mm</b> (Que ");
		handler.AppendFormatted(input.WeldRodGrade);
		handler.AppendLiteral(")</td>\n</tr>\n<tr>\n    <td class=\"lbl\">Hệ số điều kiện làm việc:</td><td>γc = ");
		handler.AppendFormatted(input.GammaC, "F2");
		handler.AppendLiteral(", γb = ");
		handler.AppendFormatted(input.GammaB, "F2");
		handler.AppendLiteral(", γm = ");
		handler.AppendFormatted(input.GammaM, "F2");
		handler.AppendLiteral("</td>\n    <td class=\"lbl\">Tổ hợp chi phối:</td><td><b>");
		handler.AppendFormatted(result.GovCombo);
		handler.AppendLiteral("</b> (Tỷ số khống chế max: <b>");
		handler.AppendFormatted(result.MaxRatio * 100.0, "F1");
		handler.AppendLiteral("%</b>)</td>\n</tr>\n</table>");
		stringBuilder3.Append(ref handler);
		if (!string.IsNullOrEmpty(string_0))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(186, 1, stringBuilder2);
			handler.AppendLiteral("<div class=\"sec-title\">2. HÌNH HỌC KHÔNG GIAN 3D LIÊN KẾT</div>\n<div style=\"text-align: center;\">\n    <img src=\"data:image/png;base64,");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("\" class=\"img-3d\" style=\"max-height: 280px;\"/>\n</div>");
			stringBuilder4.Append(ref handler);
		}
		stringBuilder.Append("<div class=\"sec-title\">3. BẢNG TỔNG HỢP KIỂM TOÁN KHỐNG CHẾ (TCVN 5575:2024)</div>\n<table class=\"table-audit\">\n<thead>\n<tr>\n    <th style=\"width: 35px;\">STT</th>\n    <th style=\"width: 220px;\">Hạng mục kiểm tra</th>\n    <th>Công thức tiêu chuẩn</th>\n    <th>Diễn giải thế số</th>\n    <th style=\"width: 110px;\">Kết quả</th>\n    <th style=\"width: 65px;\">Tỷ số</th>\n    <th style=\"width: 75px;\">Đánh giá</th>\n    <th style=\"width: 80px;\">Tổ hợp</th>\n</tr>\n</thead>\n<tbody>");
		foreach (BeamSpliceCheckItem checkItem in result.CheckItems)
		{
			string value4 = ((checkItem.State != BeamSpliceCheckState.Pass) ? "status-fail" : "status-pass");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(361, 11, stringBuilder2);
			handler.AppendLiteral("<tr>\n    <td class=\"text-center font-bold\">");
			handler.AppendFormatted(checkItem.Stt);
			handler.AppendLiteral("</td>\n    <td><b>");
			handler.AppendFormatted(checkItem.Title);
			handler.AppendLiteral("</b><br/><small style=\"color:#57606A;\">");
			handler.AppendFormatted(checkItem.StandardClause);
			handler.AppendLiteral("</small></td>\n    <td style=\"font-family: monospace;\">");
			handler.AppendFormatted(checkItem.Formula);
			handler.AppendLiteral("</td>\n    <td style=\"font-size: 11px;\">");
			handler.AppendFormatted(checkItem.Substitution);
			handler.AppendLiteral("</td>\n    <td class=\"text-center font-bold\">");
			handler.AppendFormatted(checkItem.ResultComparison);
			handler.AppendLiteral("</td>\n    <td class=\"text-center font-bold ");
			handler.AppendFormatted(value4);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(checkItem.RatioText);
			handler.AppendLiteral("</td>\n    <td class=\"text-center ");
			handler.AppendFormatted(value4);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(checkItem.StateText);
			handler.AppendLiteral("</td>\n    <td class=\"text-center\">");
			handler.AppendFormatted(checkItem.GovCombo);
			handler.AppendLiteral("</td>\n</tr>");
			stringBuilder5.Append(ref handler);
		}
		stringBuilder.Append("</tbody></table>");
		stringBuilder.Append("<div class=\"sec-title\">4. MA TRẬN KẾT QUẢ THEO TỪNG TỔ HỢP TẢI TRỌNG</div>\n<table class=\"table-audit\">\n<thead>\n<tr>\n    <th>Tổ hợp</th>\n    <th>M (kNm)</th>\n    <th>N (kN)</th>\n    <th>V (kN)</th>\n    <th>Cắt bu lông</th>\n    <th>Kéo bu lông</th>\n    <th>T.Tác bu lông</th>\n    <th>Uốn bích</th>\n    <th>Cắt bích</th>\n    <th>von Mises</th>\n    <th>Đường hàn</th>\n    <th>Max Ratio</th>\n    <th>Kết luận</th>\n</tr>\n</thead>\n<tbody>");
		foreach (BeamSpliceComboResult comboResult in result.ComboResults)
		{
			string value5 = ((comboResult.State != BeamSpliceCheckState.Pass) ? "status-fail" : "status-pass");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(479, 15, stringBuilder2);
			handler.AppendLiteral("<tr>\n    <td class=\"font-bold\">");
			handler.AppendFormatted(comboResult.ComboName);
			handler.AppendLiteral("</td>\n    <td class=\"text-right\">");
			handler.AppendFormatted(comboResult.MomentKnm, "F1");
			handler.AppendLiteral("</td>\n    <td class=\"text-right\">");
			handler.AppendFormatted(comboResult.AxialKn, "F1");
			handler.AppendLiteral("</td>\n    <td class=\"text-right\">");
			handler.AppendFormatted(comboResult.ShearKn, "F1");
			handler.AppendLiteral("</td>\n    <td class=\"text-center\">");
			handler.AppendFormatted(comboResult.BoltShearRatio * 100.0, "F1");
			handler.AppendLiteral("%</td>\n    <td class=\"text-center\">");
			handler.AppendFormatted(comboResult.BoltTensionRatio * 100.0, "F1");
			handler.AppendLiteral("%</td>\n    <td class=\"text-center\">");
			handler.AppendFormatted(comboResult.BoltCombinedRatio * 100.0, "F1");
			handler.AppendLiteral("%</td>\n    <td class=\"text-center\">");
			handler.AppendFormatted(comboResult.PlateSigmaMpa, "F1");
			handler.AppendLiteral(" MPa</td>\n    <td class=\"text-center\">");
			handler.AppendFormatted(comboResult.PlateTauMpa, "F1");
			handler.AppendLiteral(" MPa</td>\n    <td class=\"text-center\">");
			handler.AppendFormatted(comboResult.PlateSigmaTdMpa, "F1");
			handler.AppendLiteral(" MPa</td>\n    <td class=\"text-center\">");
			handler.AppendFormatted(comboResult.WeldSigmaTdMpa, "F1");
			handler.AppendLiteral(" MPa</td>\n    <td class=\"text-center font-bold ");
			handler.AppendFormatted(value5);
			handler.AppendLiteral("\">");
			handler.AppendFormatted(comboResult.MaxRatio * 100.0, "F1");
			handler.AppendLiteral("%</td>\n    <td class=\"text-center ");
			handler.AppendFormatted(value5);
			handler.AppendLiteral("\">");
			handler.AppendFormatted((comboResult.State != BeamSpliceCheckState.Pass) ? "K.DAT" : "DAT");
			handler.AppendLiteral("</td>\n</tr>");
			stringBuilder6.Append(ref handler);
		}
		stringBuilder.Append("</tbody></table>\n<div class=\"footer\">\n    Phần mềm HT-Structural Add-in | Mô-đun Kiểm toán Liên kết Bản Bích Dầm - Dầm theo TCVN 5575:2024\n</div>\n</body>\n</html>");
		return stringBuilder.ToString();
	}

	internal static bool woDq6f6MHcyMWmt3QT2X()
	{
		return swZRnw6MsMDA0fJI9CDc == null;
	}
}
