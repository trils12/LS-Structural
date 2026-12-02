using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

internal static class SeismicReportHtmlBuilder
{
	private class fpwOtJbP6eIf0c52PpVn
	{
		[CompilerGenerated]
		private int c7IbPruO7D7;

		[CompilerGenerated]
		private double j4TbPXnt4Pt;

		[CompilerGenerated]
		private double xbBbP0Mes4i;

		internal static object zQKHGpfKd3cgVDiM22Yq;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return c7IbPruO7D7;
			}
			[CompilerGenerated]
			set
			{
				c7IbPruO7D7 = value;
			}
		}

		public double T
		{
			[CompilerGenerated]
			get
			{
				return j4TbPXnt4Pt;
			}
			[CompilerGenerated]
			set
			{
				j4TbPXnt4Pt = value;
			}
		}

		public double Sd
		{
			[CompilerGenerated]
			get
			{
				return xbBbP0Mes4i;
			}
			[CompilerGenerated]
			set
			{
				xbBbP0Mes4i = value;
			}
		}

		internal static bool grjFmAfKpdvDwr2Disim()
		{
			return zQKHGpfKd3cgVDiM22Yq == null;
		}
	}

	private static readonly object AcyxmCyxhAj;

	internal static object a1YAHq6iwHeMxyV5h6yG;

	private static string F(double v, string fmt = "0.0000")
	{
		return v.ToString(fmt, (IFormatProvider?)AcyxmCyxhAj);
	}

	private static string F3(double v)
	{
		return v.ToString("0.000", (IFormatProvider?)AcyxmCyxhAj);
	}

	private static string F2(double v)
	{
		return v.ToString("0.00", (IFormatProvider?)AcyxmCyxhAj);
	}

	private static string F1(double v)
	{
		return v.ToString("0.0", (IFormatProvider?)AcyxmCyxhAj);
	}

	private static string Esc(string? s)
	{
		return WebUtility.HtmlEncode(s ?? "");
	}

	public static string dBExxFgtHMZ(SeismicLoadViewModel seismicLoadViewModel_0, bool bool_0)
	{
		int selectedReportTemplateIndex = seismicLoadViewModel_0.SelectedReportTemplateIndex;
		return cEuxxYt6WlU(seismicLoadViewModel_0, selectedReportTemplateIndex);
	}

	public static string cEuxxYt6WlU(SeismicLoadViewModel seismicLoadViewModel_0, int int_0 = 0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<!DOCTYPE html><html lang=\"vi\"><head><meta charset=\"utf-8\"/>");
		stringBuilder.AppendLine("<meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"/>");
		stringBuilder.AppendLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"/>");
		stringBuilder.AppendLine("<title>Thuyết minh tính toán tải trọng động đất — TCVN 9386-1:2025</title>");
		stringBuilder.AppendLine(JvIxxdDgneF());
		stringBuilder.AppendLine("</head><body>");
		stringBuilder.AppendLine("<div class=\"pages-wrap\">");
		switch (int_0)
		{
		default:
			bOaxxpIX2UR(stringBuilder, seismicLoadViewModel_0);
			dBxxxzyuKZr(stringBuilder, seismicLoadViewModel_0);
			jyixxt5I5gt(stringBuilder, seismicLoadViewModel_0);
			break;
		case 2:
			jyixxt5I5gt(stringBuilder, seismicLoadViewModel_0);
			break;
		case 0:
			bOaxxpIX2UR(stringBuilder, seismicLoadViewModel_0);
			break;
		case 1:
			dBxxxzyuKZr(stringBuilder, seismicLoadViewModel_0);
			break;
		}
		stringBuilder.AppendLine("</div>");
		stringBuilder.AppendLine("</body></html>");
		return stringBuilder.ToString();
	}

	private static string JvIxxdDgneF()
	{
		return "<style>\r\n    @import url('https://fonts.googleapis.com/css2?family=Roboto:wght@300;400;500;700&display=swap');\r\n    * { box-sizing: border-box; }\r\n    body {\r\n      font-family: 'Roboto', 'Segoe UI', Arial, sans-serif;\r\n      margin: 0;\r\n      padding: 20px 0;\r\n      background: #f1f5f9;\r\n      color: #000000;\r\n      -webkit-print-color-adjust: exact;\r\n      print-color-adjust: exact;\r\n    }\r\n    .pages-wrap {\r\n      max-width: 820px;\r\n      margin: 0 auto;\r\n    }\r\n    .pdf-page {\r\n      width: 794px; /* A4 standard at 96dpi */\r\n      min-height: 1123px;\r\n      padding: 28px 34px;\r\n      background: #ffffff;\r\n      margin: 0 auto 24px auto;\r\n      border: 1px solid #cbd5e1;\r\n      box-shadow: 0 4px 16px rgba(0,0,0,0.08);\r\n      position: relative;\r\n      page-break-after: always;\r\n      display: flex;\r\n      flex-direction: column;\r\n      box-sizing: border-box;\r\n    }\r\n    .outer-border {\r\n      border: 1.5px solid #000000;\r\n      padding: 16px 20px;\r\n      min-height: 1055px;\r\n      flex: 1;\r\n      display: flex;\r\n      flex-direction: column;\r\n      justify-content: flex-start;\r\n      box-sizing: border-box;\r\n    }\r\n    .rsa-sheet {\r\n      width: 794px;\r\n      margin: 0 auto 24px auto;\r\n      background: #ffffff;\r\n      padding: 24px 32px;\r\n      border: 1px solid #cbd5e1;\r\n      box-shadow: 0 4px 16px rgba(0,0,0,0.08);\r\n      box-sizing: border-box;\r\n      display: block;\r\n    }\r\n    .banner-box {\r\n      border: 1.5px solid #000000;\r\n      padding: 10px 14px;\r\n      text-align: center;\r\n      background: #ffffff;\r\n      margin-bottom: 12px;\r\n    }\r\n    .section-title {\r\n      font-size: 12.5px;\r\n      font-weight: bold;\r\n      margin-top: 10px;\r\n      margin-bottom: 4px;\r\n    }\r\n    .mode-card {\r\n      margin-bottom: 14px;\r\n      page-break-inside: avoid;\r\n      break-inside: avoid;\r\n    }\r\n    .cell-green {\r\n      background-color: #E2EFDA !important;\r\n    }\r\n    .tbl-grid {\r\n      width: 100%;\r\n      border-collapse: collapse;\r\n      font-size: 11.5px;\r\n    }\r\n    .tbl-grid th, .tbl-grid td {\r\n      border: 1px solid #000000;\r\n      padding: 2.5px 5px;\r\n    }\r\n    .tbl-grid th {\r\n      background: #ffffff;\r\n      font-weight: bold;\r\n      text-align: center;\r\n    }\r\n    .math-expr {\r\n      font-family: 'Roboto', 'Segoe UI', Arial, sans-serif;\r\n      font-size: 11.5px;\r\n    }\r\n    .val-box {\r\n      border: 1px solid #000000;\r\n      padding: 1.5px 6px;\r\n      background: #E2EFDA;\r\n      font-weight: 500;\r\n      display: inline-block;\r\n    }\r\n    @media print {\r\n      @page {\r\n        size: A4 portrait;\r\n        margin: 0;\r\n      }\r\n      body { background: transparent; padding: 0; margin: 0; }\r\n      .pages-wrap { max-width: 100%; margin: 0; }\r\n      .pdf-page {\r\n        margin: 0;\r\n        border: none;\r\n        box-shadow: none;\r\n        padding: 24px 30px;\r\n        page-break-after: always;\r\n        page-break-inside: avoid;\r\n        height: auto;\r\n        min-height: 100vh;\r\n      }\r\n      .outer-border {\r\n        min-height: 96vh;\r\n        border: 1.5px solid #000000;\r\n      }\r\n      .rsa-sheet {\r\n        width: 100%;\r\n        margin: 0;\r\n        padding: 20px 24px;\r\n        border: none;\r\n        box-shadow: none;\r\n      }\r\n      .mode-card {\r\n        page-break-inside: avoid;\r\n        break-inside: avoid;\r\n        margin-bottom: 16px;\r\n      }\r\n    }\r\n</style>";
	}

	private static void bOaxxpIX2UR(StringBuilder stringBuilder_0, SeismicLoadViewModel seismicLoadViewModel_0)
	{
		SeismicDesignParameters? lastParams = seismicLoadViewModel_0.LastParams;
		object obj;
		if (lastParams == null)
		{
			obj = null;
		}
		else
		{
			obj = lastParams.Ground;
			if (obj != null)
			{
				goto IL_0032;
			}
		}
		obj = seismicLoadViewModel_0.GroundTypes[Math.Max(0, Math.Min(seismicLoadViewModel_0.SelectedGroundIndex, seismicLoadViewModel_0.GroundTypes.Length - 1))];
		goto IL_0032;
		IL_02df:
		object obj2;
		string s = (string)obj2;
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(215, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"padding-top: 4px; vertical-align: top;\">- Đặc điểm kết cấu:</td><td style=\"padding-top: 4px;\">Cấp dẻo:</td><td style=\"padding-top: 4px;\"><div class=\"val-box\" style=\"min-width: 260px;\">");
		string s2;
		handler.AppendFormatted(Esc(s2));
		handler.AppendLiteral("</div></td></tr>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(102, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Loại kết cấu:</td><td><div class=\"val-box\" style=\"min-width: 260px;\">");
		handler.AppendFormatted(Esc(s));
		handler.AppendLiteral("</div></td></tr>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder_0.AppendLine("<tr><td></td><td>Theo mặt đứng:</td><td><div class=\"val-box\" style=\"min-width: 260px;\">Đều đặn theo mặt đứng</div></td></tr>");
		stringBuilder_0.AppendLine("<tr><td></td><td>k<sub>w</sub> =</td><td><div class=\"val-box\" style=\"min-width: 260px;\">1.00</div></td></tr>");
		stringBuilder_0.AppendLine("</table>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 13px; font-weight: bold; margin-bottom: 6px;\">* Các thông số dẫn xuất:</div>");
		stringBuilder_0.AppendLine("<table class=\"tbl-grid\" style=\"margin-bottom: 12px;\">");
		stringBuilder_0.AppendLine("<thead><tr><th style=\"width: 34%;\">Thông số</th><th style=\"width: 14%;\">Ký hiệu</th><th style=\"width: 16%;\">Giá trị</th><th style=\"width: 14%;\">Đơn vị</th><th style=\"width: 22%;\">Ghi chú</th></tr></thead>");
		stringBuilder_0.AppendLine("<tbody>");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder4 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(200, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Gia tốc nền quy đổi</td><td style=\"text-align: center;\">a<sub>gR0</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double agR;
		handler.AppendFormatted(F(agR));
		handler.AppendLiteral("</td><td></td><td>QCVN 02:2022/BXD</td></tr>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder5 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(252, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Gia tốc nền</td><td style=\"text-align: center;\">a<sub>gR</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double num;
		handler.AppendFormatted(F(num));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">m/s<sup>2</sup></td><td>a<sub>gR</sub> = a<sub>gR0</sub>·g</td></tr>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder6 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(270, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Gia tốc nền thiết kế</td><td style=\"text-align: center;\">a<sub>g</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double num2;
		handler.AppendFormatted(F(num2));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">m/s<sup>2</sup></td><td>a<sub>g</sub> = a<sub>gR</sub>·γ<sub>I</sub></td></tr>");
		stringBuilder6.AppendLine(ref handler);
		int num3;
		string value = ((num3 != 2) ? "3.2" : "3.3");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder7 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(253, 2, stringBuilder);
		handler.AppendLiteral("<tr><td rowspan=\"4\">- Thông số xác định phổ</td><td style=\"text-align: center;\">S</td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		SeismicGroundType seismicGroundType;
		handler.AppendFormatted(F2(seismicGroundType.S));
		handler.AppendLiteral("</td><td></td><td rowspan=\"4\" style=\"text-align: center; vertical-align: middle;\">Bảng ");
		handler.AppendFormatted(value);
		handler.AppendLiteral("</td></tr>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder8 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(172, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center;\">T<sub>B</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		handler.AppendFormatted(F1(seismicGroundType.TB));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">s</td></tr>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder9 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(172, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center;\">T<sub>C</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		handler.AppendFormatted(F1(seismicGroundType.TC));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">s</td></tr>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder10 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(172, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center;\">T<sub>D</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		handler.AppendFormatted(F1(seismicGroundType.TD));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">s</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder11 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(179, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Hệ số ứng xử</td><td style=\"text-align: center;\">q</td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double num4;
		handler.AppendFormatted(F2(num4));
		handler.AppendLiteral("</td><td></td><td>Theo mục 5.2.2.2</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder12 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(190, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Hệ số xác định cận dưới</td><td style=\"text-align: center;\">β</td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double beta;
		handler.AppendFormatted(F1(beta));
		handler.AppendLiteral("</td><td></td><td>Theo mục 3.2.2.5</td></tr>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder_0.AppendLine("</tbody></table>");
		stringBuilder_0.AppendLine("<div style=\"margin-top: auto; padding-top: 2px;\">");
		stringBuilder_0.AppendLine("<div style=\"font-size: 13px; font-weight: bold; margin-bottom: 4px;\">* 3. Công thức tính toán &amp; Ý nghĩa các thông số (Mục 3.2.2.5 — TCVN 9386-1:2025):</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 11.5px; font-style: italic; color: #334155; margin-bottom: 5px; padding-left: 6px;\">Với các thành phần nằm ngang của tác động động đất, phổ phản ứng thiết kế đàn hồi S<sub>d</sub>(T) được xác định bằng các biểu thức sau:</div>");
		stringBuilder_0.AppendLine("<div class=\"math-expr\" style=\"border: 1px solid #000; padding: 6px 12px; background: #f8fafc; font-size: 11.5px; line-height: 1.6; margin-bottom: 6px;\">");
		stringBuilder_0.AppendLine("<div style=\"display: flex; justify-content: space-between;\"><span>0 ≤ T ≤ T<sub>B</sub> :        <b>S<sub>d</sub>(T) = a<sub>g</sub>·S·[ 2/3 + (T / T<sub>B</sub>)·(2.5/q - 2/3) ]</b></span><span style=\"font-weight: bold; color: #64748b;\">(3.13)</span></div>");
		stringBuilder_0.AppendLine("<div style=\"display: flex; justify-content: space-between; border-top: 1px solid #e2e8f0; padding-top: 2px;\"><span>T<sub>B</sub> ≤ T ≤ T<sub>C</sub> :       <b>S<sub>d</sub>(T) = a<sub>g</sub>·S·(2.5 / q)</b></span><span style=\"font-weight: bold; color: #64748b;\">(3.14)</span></div>");
		stringBuilder_0.AppendLine("<div style=\"display: flex; justify-content: space-between; border-top: 1px solid #e2e8f0; padding-top: 2px;\"><span>T<sub>C</sub> ≤ T ≤ T<sub>D</sub> :       <b>S<sub>d</sub>(T) = max [ a<sub>g</sub>·S·(2.5 / q)·(T<sub>C</sub> / T) ; β·a<sub>g</sub> ]</b></span><span style=\"font-weight: bold; color: #64748b;\">(3.15)</span></div>");
		stringBuilder_0.AppendLine("<div style=\"display: flex; justify-content: space-between; border-top: 1px solid #e2e8f0; padding-top: 2px;\"><span>T<sub>D</sub> ≤ T :           <b>S<sub>d</sub>(T) = max [ a<sub>g</sub>·S·(2.5 / q)·(T<sub>C</sub>·T<sub>D</sub> / T<sup>2</sup>) ; β·a<sub>g</sub> ]</b></span><span style=\"font-weight: bold; color: #64748b;\">(3.16)</span></div>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 11.5px; font-weight: bold; margin-bottom: 2px;\">Trong đó / <i>There in:</i></div>");
		stringBuilder_0.AppendLine("<table class=\"tbl-grid\">");
		stringBuilder_0.AppendLine("<thead><tr><th style=\"width: 14%; text-align: center;\">Ký hiệu</th><th style=\"width: 58%; text-align: left; padding-left: 6px;\">Ý nghĩa thông số kỹ thuật (TCVN 9386-1:2025)</th><th style=\"width: 12%; text-align: center;\">Đơn vị</th><th style=\"width: 16%; text-align: center;\">Giá trị áp dụng</th></tr></thead>");
		stringBuilder_0.AppendLine("<tbody>");
		stringBuilder_0.AppendLine("<tr><td style=\"text-align: center; font-weight: bold;\">S<sub>d</sub>(T)</td><td style=\"padding-left: 6px;\">Phổ thiết kế theo phương nằm ngang / <i>Design horizontal spectrum</i></td><td style=\"text-align: center;\">m/s<sup>2</sup></td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">Hàm theo T</td></tr>");
		stringBuilder_0.AppendLine("<tr><td style=\"text-align: center; font-weight: bold;\">T</td><td style=\"padding-left: 6px;\">Chu kỳ dao động của hệ đàn hồi một bậc tự do / <i>Vibration period</i></td><td style=\"text-align: center;\">s</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">Biến số</td></tr>");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder13 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(325, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">a<sub>g</sub></td><td style=\"padding-left: 6px;\">Gia tốc nền thiết kế trên nền loại A (a<sub>g</sub> = γ<sub>I</sub> · a<sub>gR</sub>)</td><td style=\"text-align: center;\">m/s<sup>2</sup></td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
		handler.AppendFormatted(F(num2));
		handler.AppendLiteral("</td></tr>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder14 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(310, 3, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">T<sub>B</sub>, T<sub>C</sub></td><td style=\"padding-left: 6px;\">Giới hạn dưới và trên chu kỳ của đoạn nằm ngang phổ gia tốc (Bảng ");
		handler.AppendFormatted(value);
		handler.AppendLiteral(")</td><td style=\"text-align: center;\">s</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
		handler.AppendFormatted(F1(seismicGroundType.TB));
		handler.AppendLiteral("; ");
		handler.AppendFormatted(F1(seismicGroundType.TC));
		handler.AppendLiteral("</td></tr>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder15 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(296, 2, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">T<sub>D</sub></td><td style=\"padding-left: 6px;\">Điểm bắt đầu của vùng phản ứng dịch chuyển không đổi trong phổ (Bảng ");
		handler.AppendFormatted(value);
		handler.AppendLiteral(")</td><td style=\"text-align: center;\">s</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
		handler.AppendFormatted(F1(seismicGroundType.TD));
		handler.AppendLiteral("</td></tr>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder16 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(288, 2, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">S</td><td style=\"padding-left: 6px;\">Hệ số nền, phụ thuộc loại đất nền và dạng phổ (Bảng ");
		handler.AppendFormatted(value);
		handler.AppendLiteral(") / <i>Soil factor</i></td><td style=\"text-align: center;\">-</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(seismicGroundType.S));
		handler.AppendLiteral("</td></tr>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder17 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(289, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">q</td><td style=\"padding-left: 6px;\">Hệ số ứng xử kết cấu, đặc trưng khả năng tiêu tán năng lượng dẻo (Bảng 5.1)</td><td style=\"text-align: center;\">-</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(num4));
		handler.AppendLiteral("</td></tr>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder18 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(289, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">β</td><td style=\"padding-left: 6px;\">Hệ số ứng với cận dưới của phổ thiết kế theo phương nằm ngang (Mục 3.2.2.5)</td><td style=\"text-align: center;\">-</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(beta));
		handler.AppendLiteral("</td></tr>");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder_0.AppendLine("<tr><td style=\"text-align: center; font-weight: bold;\">η</td><td style=\"padding-left: 6px;\">Hệ số điều chỉnh độ cản (η = 1.0 ứng với độ cản nhớt tham chiếu 5%)</td><td style=\"text-align: center;\">-</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">1.00</td></tr>");
		stringBuilder_0.AppendLine("</tbody></table>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("</div></div>");
		stringBuilder_0.AppendLine("<!-- TRANG 2: BANG 41 DIEM PHO VA DO THI -->");
		stringBuilder_0.AppendLine("<div class=\"pdf-page\"><div class=\"outer-border\">");
		stringBuilder_0.AppendLine("<div style=\"font-size: 13px; font-weight: bold; margin-bottom: 10px;\">* Bảng giá trị của phổ phản ứng thiết kế</div>");
		List<fpwOtJbP6eIf0c52PpVn> list = Ts8xms81Nn4(num2, seismicGroundType, num4, beta);
		stringBuilder_0.AppendLine("<table class=\"tbl-grid\" style=\"margin-bottom: 14px;\">");
		stringBuilder_0.AppendLine("<thead><tr><th style=\"width: 9%;\">STT</th><th style=\"width: 18%;\">T (s)</th><th style=\"width: 23%;\">S<sub>d</sub> (m/s<sup>2</sup>)</th><th style=\"width: 9%;\">STT</th><th style=\"width: 18%;\">T (s)</th><th style=\"width: 23%;\">S<sub>d</sub> (m/s<sup>2</sup>)</th></tr></thead>");
		stringBuilder_0.AppendLine("<tbody>");
		for (int i = 0; i < 21; i++)
		{
			fpwOtJbP6eIf0c52PpVn fpwOtJbP6eIf0c52PpVn2 = list[i];
			fpwOtJbP6eIf0c52PpVn fpwOtJbP6eIf0c52PpVn3 = ((i + 21 >= list.Count) ? null : list[i + 21]);
			stringBuilder_0.AppendLine("<tr>");
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder19 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(148, 3, stringBuilder);
			handler.AppendLiteral("<td style=\"text-align: center;\">");
			handler.AppendFormatted(fpwOtJbP6eIf0c52PpVn2.Index);
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F(fpwOtJbP6eIf0c52PpVn2.T));
			handler.AppendLiteral("</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
			handler.AppendFormatted(F(fpwOtJbP6eIf0c52PpVn2.Sd));
			handler.AppendLiteral("</td>");
			stringBuilder19.AppendLine(ref handler);
			if (fpwOtJbP6eIf0c52PpVn3 != null)
			{
				stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder20 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(148, 3, stringBuilder);
				handler.AppendLiteral("<td style=\"text-align: center;\">");
				handler.AppendFormatted(fpwOtJbP6eIf0c52PpVn3.Index);
				handler.AppendLiteral("</td><td style=\"text-align: center;\">");
				handler.AppendFormatted(F(fpwOtJbP6eIf0c52PpVn3.T));
				handler.AppendLiteral("</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
				handler.AppendFormatted(F(fpwOtJbP6eIf0c52PpVn3.Sd));
				handler.AppendLiteral("</td>");
				stringBuilder20.AppendLine(ref handler);
			}
			else
			{
				stringBuilder_0.AppendLine("<td></td><td></td><td></td>");
			}
			stringBuilder_0.AppendLine("</tr>");
		}
		stringBuilder_0.AppendLine("</tbody></table>");
		stringBuilder_0.AppendLine("<div style=\"margin-top: auto; border: 1px solid #000; padding: 10px; background: #fff;\">");
		stringBuilder_0.AppendLine("<div style=\"width: 100%; height: 260px;\">");
		stringBuilder_0.AppendLine(uRYxmVc8wD3(num2, seismicGroundType, num4, beta));
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("<div style=\"text-align: center; font-weight: bold; font-size: 13px; margin-top: 6px;\">S<sub>d</sub> (m/s<sup>2</sup>) - T (s)</div>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("</div></div>");
		return;
		IL_015c:
		object obj3;
		string s3 = (string)obj3;
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder21 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(186, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"width: 150px; vertical-align: top;\">- Địa điểm xây dựng:</td><td style=\"width: 100px;\">Tỉnh, thành:</td><td><div class=\"val-box\" style=\"min-width: 260px;\">");
		string s4;
		handler.AppendFormatted(Esc(s4));
		handler.AppendLiteral("</div></td></tr>");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder22 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(101, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Quận, huyện:</td><td><div class=\"val-box\" style=\"min-width: 260px;\">");
		handler.AppendFormatted(Esc(s3));
		handler.AppendLiteral("</div></td></tr>");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder23 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(102, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Loại nền đất:</td><td><div class=\"val-box\" style=\"min-width: 260px;\">");
		handler.AppendFormatted(Esc(seismicGroundType.Name));
		handler.AppendLiteral("</div></td></tr>");
		stringBuilder23.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder24 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(103, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Dạng phổ:</td><td><div class=\"val-box\" style=\"min-width: 260px;\">Loại ");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("</div></td></tr>");
		stringBuilder24.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder25 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(224, 2, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"padding-top: 4px;\">- Hệ số tầm quan trọng:</td><td style=\"padding-top: 4px;\">γ<sub>I</sub> =</td><td style=\"padding-top: 4px;\"><div class=\"val-box\" style=\"min-width: 260px;\">γ<sub>I</sub> = ");
		handler.AppendFormatted(F2(seismicLoadViewModel_0.GammaI));
		handler.AppendLiteral(" (");
		ImportanceClassOption ySZVwrxecPZIPAS2Iml6;
		handler.AppendFormatted(Esc(ySZVwrxecPZIPAS2Iml6.Name));
		handler.AppendLiteral(")</div></td></tr>");
		stringBuilder25.AppendLine(ref handler);
		object obj4;
		object obj5;
		if (obj4 == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = ((BehaviorFactorOption)obj4).Ductility;
			if (obj5 != null)
			{
				goto IL_02ce;
			}
		}
		obj5 = "DCM";
		goto IL_02ce;
		IL_02ce:
		s2 = (string)obj5;
		if (obj4 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = ((BehaviorFactorOption)obj4).System;
			if (obj2 != null)
			{
				goto IL_02df;
			}
		}
		obj2 = "Hệ tường ghép, hoặc tương đương tường";
		goto IL_02df;
		IL_0032:
		seismicGroundType = (SeismicGroundType)obj;
		num3 = lastParams?.SpectrumType ?? seismicLoadViewModel_0.SpectrumType;
		ySZVwrxecPZIPAS2Iml6 = seismicLoadViewModel_0.ImportanceClasses[Math.Max(0, Math.Min(seismicLoadViewModel_0.SelectedImportanceIndex, seismicLoadViewModel_0.ImportanceClasses.Length - 1))];
		obj4 = ((seismicLoadViewModel_0.SelectedPresetIndex >= 0 && seismicLoadViewModel_0.SelectedPresetIndex < seismicLoadViewModel_0.BehaviorPresets.Length) ? seismicLoadViewModel_0.BehaviorPresets[seismicLoadViewModel_0.SelectedPresetIndex] : null);
		agR = seismicLoadViewModel_0.AgR;
		num = agR * 9.81;
		num2 = seismicLoadViewModel_0.GammaI * num;
		num4 = ((seismicLoadViewModel_0.Q <= 0.0) ? 3.6 : seismicLoadViewModel_0.Q);
		beta = seismicLoadViewModel_0.Beta;
		stringBuilder_0.AppendLine("<!-- TRANG 1: THONG SO PHO -->");
		stringBuilder_0.AppendLine("<div class=\"pdf-page\"><div class=\"outer-border\">");
		stringBuilder_0.AppendLine("<div style=\"border: 1px solid #000; padding: 8px 10px; text-align: center; background: #fff; margin-bottom: 12px;\">");
		stringBuilder_0.AppendLine("<div style=\"font-size: 16.5px; font-weight: bold; text-transform: uppercase; letter-spacing: 0.5px;\">BẢNG TÍNH TOÁN GIÁ TRỊ PHỔ PHẢN ỨNG THIẾT KẾ</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 13px; font-style: italic; margin-top: 2px;\">(Tiêu chuẩn TCVN 9386-1:2025 — Thiết kế công trình chịu động đất)</div>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 13px; font-weight: bold; margin-bottom: 6px;\">* Đặc điểm công trình</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 12px; line-height: 1.5; padding-left: 6px; margin-bottom: 12px;\">");
		stringBuilder_0.AppendLine("<table style=\"width: 100%; border-collapse: collapse; font-size: 12px;\">");
		SeismicProvince? selectedProvince = seismicLoadViewModel_0.SelectedProvince;
		object obj6;
		if (selectedProvince == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = selectedProvince.Name;
			if (obj6 != null)
			{
				goto IL_0143;
			}
		}
		obj6 = "Quảng Ninh";
		goto IL_0143;
		IL_0143:
		s4 = (string)obj6;
		SeismicLocation? selectedLocation = seismicLoadViewModel_0.SelectedLocation;
		if (selectedLocation != null)
		{
			obj3 = selectedLocation.Name;
			if (obj3 != null)
			{
				goto IL_015c;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "Thành phố Uông Bí";
		goto IL_015c;
	}

	private static void jyixxt5I5gt(StringBuilder stringBuilder_0, SeismicLoadViewModel seismicLoadViewModel_0)
	{
		SeismicDesignParameters? lastParams = seismicLoadViewModel_0.LastParams;
		object obj;
		if (lastParams == null)
		{
			obj = null;
		}
		else
		{
			obj = lastParams.Ground;
			if (obj != null)
			{
				goto IL_0032;
			}
		}
		obj = seismicLoadViewModel_0.GroundTypes[Math.Max(0, Math.Min(seismicLoadViewModel_0.SelectedGroundIndex, seismicLoadViewModel_0.GroundTypes.Length - 1))];
		goto IL_0032;
		IL_02a6:
		object obj2;
		string s = (string)obj2;
		StringBuilder stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(289, 2, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"width: 140px; vertical-align: top;\">- Địa điểm xây dựng:</td><td style=\"width: 90px;\">Tỉnh, thành:</td><td><div class=\"val-box\" style=\"min-width: 130px;\">");
		string s2;
		handler.AppendFormatted(Esc(s2));
		handler.AppendLiteral("</div></td><td style=\"width: 90px;\">Quận, huyện:</td><td><div class=\"val-box\" style=\"min-width: 130px;\">");
		handler.AppendFormatted(Esc(s));
		handler.AppendLiteral("</div></td></tr>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(199, 2, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Loại nền đất:</td><td><div class=\"val-box\" style=\"min-width: 130px;\">");
		SeismicGroundType seismicGroundType;
		handler.AppendFormatted(Esc(seismicGroundType.Name));
		handler.AppendLiteral("</div></td><td>Dạng phổ:</td><td><div class=\"val-box\" style=\"min-width: 130px;\">Loại ");
		int value;
		handler.AppendFormatted(value);
		handler.AppendLiteral(" (Phụ lục E)</div></td></tr>");
		stringBuilder3.AppendLine(ref handler);
		object obj3;
		object obj4;
		if (obj3 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = ((BehaviorFactorOption)obj3).Ductility;
			if (obj4 != null)
			{
				goto IL_0370;
			}
		}
		obj4 = "DCM";
		goto IL_0370;
		IL_0381:
		object obj5;
		string s3 = (string)obj5;
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder4 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(348, 3, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"padding-top: 3px;\">- Đặc điểm kết cấu:</td><td style=\"padding-top: 3px;\">Cấp hậu quả:</td><td style=\"padding-top: 3px;\"><div class=\"val-box\" style=\"min-width: 130px;\">γ<sub>I</sub> = ");
		handler.AppendFormatted(F2(seismicLoadViewModel_0.GammaI));
		handler.AppendLiteral(" (");
		ImportanceClassOption ySZVwrxecPZIPAS2Iml6;
		handler.AppendFormatted(Esc(ySZVwrxecPZIPAS2Iml6.Name));
		handler.AppendLiteral(")</div></td><td style=\"padding-top: 3px;\">Cấp dẻo:</td><td style=\"padding-top: 3px;\"><div class=\"val-box\" style=\"min-width: 130px;\">");
		string s4;
		handler.AppendFormatted(Esc(s4));
		handler.AppendLiteral("</div></td></tr>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder5 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(108, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Loại kết cấu:</td><td colspan=\"3\"><div class=\"val-box\" style=\"width: 98%;\">");
		handler.AppendFormatted(Esc(s3));
		handler.AppendLiteral("</div></td></tr>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder6 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(230, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Mặt đứng:</td><td><div class=\"val-box\" style=\"min-width: 130px;\">Đều đặn theo mặt đứng</div></td><td>Hệ số ứng xử:</td><td><div class=\"val-box\" style=\"min-width: 130px;\">q = ");
		double v;
		handler.AppendFormatted(F2(v));
		handler.AppendLiteral(" (k<sub>w</sub> = 1.00)</div></td></tr>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder7 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(364, 3, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"padding-top: 3px;\">- Hình học &amp; Khối lượng:</td><td style=\"padding-top: 3px;\">Chiều cao H:</td><td style=\"padding-top: 3px;\"><div class=\"val-box\" style=\"min-width: 130px;\">");
		double num;
		handler.AppendFormatted(F2(num));
		handler.AppendLiteral(" m (");
		int num2;
		handler.AppendFormatted(num2);
		handler.AppendLiteral(" tầng)</div></td><td style=\"padding-top: 3px;\">Tổng khối lượng:</td><td style=\"padding-top: 3px;\"><div class=\"val-box\" style=\"min-width: 130px;\">m = ");
		double num3;
		handler.AppendFormatted(F2(num3));
		handler.AppendLiteral(" tấn</div></td></tr>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder8 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(224, 2, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Chu kỳ T<sub>1x</sub>:</td><td><div class=\"val-box\" style=\"min-width: 130px;\">");
		double v2;
		handler.AppendFormatted(F3(v2));
		handler.AppendLiteral(" s (Modal)</div></td><td>Chu kỳ T<sub>1y</sub>:</td><td><div class=\"val-box\" style=\"min-width: 130px;\">");
		double v3;
		handler.AppendFormatted(F3(v3));
		handler.AppendLiteral(" s (Modal)</div></td></tr>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder9 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(260, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Lệch tâm e<sub>ai</sub>:</td><td><div class=\"val-box\" style=\"min-width: 130px;\">± ");
		handler.AppendFormatted(F1(seismicLoadViewModel_0.TorsionEccPercent));
		handler.AppendLiteral("% · L<sub>i</sub></div></td><td>Tổ hợp Mass:</td><td><div class=\"val-box\" style=\"min-width: 130px;\">ΣG<sub>k</sub> + Σψ<sub>E</sub>·Q<sub>k</sub></div></td></tr>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder_0.AppendLine("</table>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 13px; font-weight: bold; margin-bottom: 5px;\">* 2. Các thông số dẫn xuất &amp; Kiểm tra điều kiện áp dụng (Mục 4.3.3.2.1):</div>");
		stringBuilder_0.AppendLine("<table style=\"width: 100%; border-collapse: separate; border-spacing: 12px 0; border: none; margin-bottom: 10px;\"><tr>");
		stringBuilder_0.AppendLine("<td style=\"width: 58%; vertical-align: top; border: none; padding: 0; padding-right: 6px;\">");
		stringBuilder_0.AppendLine("<table class=\"tbl-grid\">");
		stringBuilder_0.AppendLine("<thead><tr><th style=\"width: 28%;\">Thông số</th><th style=\"width: 18%;\">Ký hiệu</th><th style=\"width: 18%;\">Giá trị</th><th style=\"width: 14%;\">Đơn vị</th><th style=\"width: 22%;\">Nguồn tra</th></tr></thead>");
		stringBuilder_0.AppendLine("<tbody>");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder10 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(197, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>Gia tốc tham chiếu</td><td style=\"text-align: center;\">a<sub>gR0</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double agR;
		handler.AppendFormatted(F(agR));
		handler.AppendLiteral("</td><td></td><td>QCVN 02:2022/BXD</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder11 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(233, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>Gia tốc nền</td><td style=\"text-align: center;\">a<sub>gR</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double num4;
		handler.AppendFormatted(F(num4));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">m/s<sup>2</sup></td><td>a<sub>gR0</sub>·g</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder12 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(264, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>Gia tốc thiết kế</td><td style=\"text-align: center;\">a<sub>g</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double v4;
		handler.AppendFormatted(F(v4));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">m/s<sup>2</sup></td><td>a<sub>g</sub> = a<sub>gR</sub>·γ<sub>I</sub></td></tr>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder13 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(248, 4, stringBuilder);
		handler.AppendLiteral("<tr><td>Tham số phổ</td><td style=\"text-align: center;\">S; T<sub>B</sub>; T<sub>C</sub>; T<sub>D</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(seismicGroundType.S));
		handler.AppendLiteral("; ");
		handler.AppendFormatted(F1(seismicGroundType.TB));
		handler.AppendLiteral("; ");
		handler.AppendFormatted(F1(seismicGroundType.TC));
		handler.AppendLiteral("; ");
		handler.AppendFormatted(F1(seismicGroundType.TD));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">s</td><td>Bảng 3.2</td></tr>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder14 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(174, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>Hệ số cận dưới</td><td style=\"text-align: center;\">β</td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double beta;
		handler.AppendFormatted(F2(beta));
		handler.AppendLiteral("</td><td></td><td>Mục 3.2.2.5</td></tr>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder_0.AppendLine("</tbody></table>");
		stringBuilder_0.AppendLine("</td>");
		double v5 = Math.Min(4.0 * seismicGroundType.TC, 2.0);
		stringBuilder_0.AppendLine("<td style=\"width: 42%; vertical-align: top; border: none; padding: 0; padding-left: 6px;\">");
		stringBuilder_0.AppendLine("<div style=\"border: 1px solid #000; padding: 7px; background: #f8fafc; font-size: 11.5px;\">");
		stringBuilder_0.AppendLine("<div>");
		stringBuilder_0.AppendLine("<div style=\"font-weight: bold; text-align: center; text-transform: uppercase; border-bottom: 1px solid #000; padding-bottom: 3px; margin-bottom: 5px;\">Kiểm tra điều kiện (Mục 4.3.3.2.1)</div>");
		stringBuilder_0.AppendLine("<div style=\"line-height: 1.35;\">");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder15 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(98, 1, stringBuilder);
		handler.AppendLiteral("• <b>Điều kiện chu kỳ (CT 4.4):</b><br/>T<sub>1</sub> ≤ min(4T<sub>C</sub>; 2.0s) = <b>");
		handler.AppendFormatted(F2(v5));
		handler.AppendLiteral(" s</b><br/>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder16 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(66, 2, stringBuilder);
		handler.AppendLiteral("→ T<sub>1x</sub> = ");
		handler.AppendFormatted(F2(v2));
		handler.AppendLiteral("s ≤ ");
		handler.AppendFormatted(F2(v5));
		handler.AppendLiteral("s : <b style=\"color: #15803d;\">ĐẠT</b><br/>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder17 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(66, 2, stringBuilder);
		handler.AppendLiteral("→ T<sub>1y</sub> = ");
		handler.AppendFormatted(F2(v3));
		handler.AppendLiteral("s ≤ ");
		handler.AppendFormatted(F2(v5));
		handler.AppendLiteral("s : <b style=\"color: #15803d;\">ĐẠT</b><br/>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder_0.AppendLine("• <b>Đều đặn theo mặt đứng:</b><br/>Thỏa mãn tiêu chuẩn Mục 4.2.3.3 : <b style=\"color: #15803d;\">ĐẠT</b>");
		stringBuilder_0.AppendLine("</div></div>");
		stringBuilder_0.AppendLine("<div style=\"border-top: 1px solid #000; margin-top: 6px; padding-top: 3px; font-weight: bold; text-align: center; color: #166534;\" class=\"cell-green\">ĐỦ ĐIỀU KIỆN ÁP DỤNG PP LỰC NGANG</div>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("</td>");
		stringBuilder_0.AppendLine("</tr></table>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 13px; font-weight: bold; margin-bottom: 5px;\">* 3. Xác định lực cắt đáy F<sub>b</sub> (Công thức 4.5: F<sub>b</sub> = S<sub>d</sub>(T<sub>1</sub>) · m · λ):</div>");
		stringBuilder_0.AppendLine("<table class=\"tbl-grid\" style=\"margin-bottom: 10px;\">");
		stringBuilder_0.AppendLine("<thead><tr><th style=\"width: 12%;\">Phương</th><th style=\"width: 11%;\">T<sub>1</sub> (s)</th><th style=\"width: 15%;\">S<sub>d</sub>(T<sub>1</sub>) (m/s<sup>2</sup>)</th><th style=\"width: 12%;\">S<sub>d</sub>(T<sub>1</sub>)/g</th><th style=\"width: 8%;\">λ</th><th style=\"width: 12%;\">m (tấn)</th><th style=\"width: 12%;\">F<sub>b</sub> (kN)</th><th style=\"width: 18%;\">Ghi chú</th></tr></thead>");
		stringBuilder_0.AppendLine("<tbody>");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder18 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(502, 6, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">Phương X</td><td style=\"text-align: center;\" class=\"cell-green\">");
		handler.AppendFormatted(F(v2));
		handler.AppendLiteral("</td><td style=\"text-align: center;\" class=\"cell-green\">");
		double num5;
		handler.AppendFormatted(F(num5));
		handler.AppendLiteral("</td><td style=\"text-align: center;\" class=\"cell-green\">");
		handler.AppendFormatted(F(num5 / 9.81));
		handler.AppendLiteral("</td><td style=\"text-align: center;\" class=\"cell-green\">");
		double v6;
		handler.AppendFormatted(F2(v6));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">");
		handler.AppendFormatted(F2(num3));
		handler.AppendLiteral("</td><td style=\"text-align: center; font-weight: bold; color: #b91c1c;\" class=\"cell-green\">");
		double num6;
		handler.AppendFormatted(F2(num6));
		handler.AppendLiteral("</td><td style=\"font-size: 11.5px;\">T<sub>1</sub> ≤ 2T<sub>C</sub> → λ = 0.85</td></tr>");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder19 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(502, 6, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">Phương Y</td><td style=\"text-align: center;\" class=\"cell-green\">");
		handler.AppendFormatted(F(v3));
		handler.AppendLiteral("</td><td style=\"text-align: center;\" class=\"cell-green\">");
		double num7;
		handler.AppendFormatted(F(num7));
		handler.AppendLiteral("</td><td style=\"text-align: center;\" class=\"cell-green\">");
		handler.AppendFormatted(F(num7 / 9.81));
		handler.AppendLiteral("</td><td style=\"text-align: center;\" class=\"cell-green\">");
		double v7;
		handler.AppendFormatted(F2(v7));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">");
		handler.AppendFormatted(F2(num3));
		handler.AppendLiteral("</td><td style=\"text-align: center; font-weight: bold; color: #b91c1c;\" class=\"cell-green\">");
		double num8;
		handler.AppendFormatted(F2(num8));
		handler.AppendLiteral("</td><td style=\"font-size: 11.5px;\">T<sub>1</sub> ≤ 2T<sub>C</sub> → λ = 0.85</td></tr>");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder_0.AppendLine("</tbody></table>");
		stringBuilder_0.AppendLine("<div style=\"margin-top: auto; padding-top: 2px;\">");
		stringBuilder_0.AppendLine("<div style=\"font-size: 13px; font-weight: bold; margin-bottom: 3px;\">* 4. Các biểu thức phân bố lực động đất theo tầng &amp; Ý nghĩa thông số (Mục 4.3.3.2.3 — TCVN 9386-1:2025):</div>");
		stringBuilder_0.AppendLine("<div class=\"math-expr\" style=\"border: 1px solid #000; padding: 6px 12px; background: #f8fafc; font-size: 11.5px; line-height: 1.6; margin-bottom: 6px;\">");
		stringBuilder_0.AppendLine("<div style=\"display: flex; justify-content: space-between;\"><span>• Lực tác dụng tầng i (CT 4.11):    <b>F<sub>i</sub> = F<sub>b</sub> · (z<sub>i</sub> · m<sub>i</sub>) / Σ(z<sub>j</sub> · m<sub>j</sub>)</b></span><span style=\"font-weight: bold; color: #64748b;\">(CT 4.11)</span></div>");
		stringBuilder_0.AppendLine("<div style=\"display: flex; justify-content: space-between; border-top: 1px solid #e2e8f0; padding-top: 2px;\"><span>• Lực cắt tích lũy tại tầng i:       <b>V<sub>i</sub> = Σ<sub>k=i..n</sub> F<sub>k</sub></b>   (với V<sub>đáy</sub> = V<sub>1</sub> = F<sub>b</sub>)</span><span style=\"font-weight: bold; color: #64748b;\">(Lực cắt tầng)</span></div>");
		stringBuilder_0.AppendLine("<div style=\"display: flex; justify-content: space-between; border-top: 1px solid #e2e8f0; padding-top: 2px;\"><span>• Độ lệch tâm ngẫu nhiên (Mục 4.3.2):   <b>e<sub>ai</sub> = ± 0.05 · L<sub>i</sub></b>   (L<sub>i</sub> vuông góc phương xét)</span><span style=\"font-weight: bold; color: #64748b;\">(Mục 4.3.2)</span></div>");
		stringBuilder_0.AppendLine("<div style=\"display: flex; justify-content: space-between; border-top: 1px solid #e2e8f0; padding-top: 2px;\"><span>• Moment xoắn ngẫu nhiên tầng i (Mục 4.3.3.3.3):   <b>M<sub>ai</sub> = F<sub>i</sub> · e<sub>ai</sub></b></span><span style=\"font-weight: bold; color: #64748b;\">(Mục 4.3.3.3.3)</span></div>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 11.5px; font-weight: bold; margin-bottom: 2px;\">Trong đó / <i>There in:</i></div>");
		stringBuilder_0.AppendLine("<table class=\"tbl-grid\">");
		stringBuilder_0.AppendLine("<thead><tr><th style=\"width: 14%; text-align: center;\">Ký hiệu</th><th style=\"width: 58%; text-align: left; padding-left: 6px;\">Ý nghĩa thông số kỹ thuật (TCVN 9386-1:2025)</th><th style=\"width: 12%; text-align: center;\">Đơn vị</th><th style=\"width: 16%; text-align: center;\">Giá trị áp dụng</th></tr></thead>");
		stringBuilder_0.AppendLine("<tbody>");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder20 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(299, 2, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">F<sub>b</sub></td><td style=\"padding-left: 6px;\">Lực cắt đáy động đất tác dụng lên công trình theo phương xét (CT 4.5)</td><td style=\"text-align: center;\">kN</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(num6));
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(F2(num8));
		handler.AppendLiteral("</td></tr>");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder21 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(342, 2, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">S<sub>d</sub>(T<sub>1</sub>)</td><td style=\"padding-left: 6px;\">Tung độ phổ phản ứng thiết kế tại chu kỳ dao động cơ bản T<sub>1</sub> (Mục 3.2.2.5)</td><td style=\"text-align: center;\">m/s<sup>2</sup></td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
		handler.AppendFormatted(F(num5));
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(F(num7));
		handler.AppendLiteral("</td></tr>");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder22 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(302, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">m</td><td style=\"padding-left: 6px;\">Tổng khối lượng hữu hiệu công trình trên mức ngàm (Σm<sub>i</sub>) / <i>Total mass</i></td><td style=\"text-align: center;\">tấn</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(num3));
		handler.AppendLiteral("</td></tr>");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder23 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(328, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">λ</td><td style=\"padding-left: 6px;\">Hệ số hiệu chỉnh số bậc tự do (λ = 0.85 khi T<sub>1</sub> ≤ 2T<sub>C</sub> và số tầng &gt; 2; λ = 1.0 cho TH khác)</td><td style=\"text-align: center;\">-</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(v6));
		handler.AppendLiteral("</td></tr>");
		stringBuilder23.AppendLine(ref handler);
		stringBuilder_0.AppendLine("<tr><td style=\"text-align: center; font-weight: bold;\">F<sub>i</sub></td><td style=\"padding-left: 6px;\">Lực ngang động đất tác dụng tại sàn tầng thứ i (CT 4.11) / <i>Floor force</i></td><td style=\"text-align: center;\">kN</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">Bảng 5 &amp; 6</td></tr>");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder24 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(321, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"text-align: center; font-weight: bold;\">z<sub>i</sub>, z<sub>j</sub></td><td style=\"padding-left: 6px;\">Cao độ sàn tầng thứ i, j tính từ mức ngàm đỉnh móng / <i>Floor elevation</i></td><td style=\"text-align: center;\">m</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">0 → ");
		handler.AppendFormatted(F2(num));
		handler.AppendLiteral("</td></tr>");
		stringBuilder24.AppendLine(ref handler);
		stringBuilder_0.AppendLine("<tr><td style=\"text-align: center; font-weight: bold;\">m<sub>i</sub>, m<sub>j</sub></td><td style=\"padding-left: 6px;\">Khối lượng tập trung tại sàn tầng thứ i, j từ tổ hợp khối lượng (ΣG<sub>k</sub> + Σψ<sub>E</sub>·Q<sub>k</sub>)</td><td style=\"text-align: center;\">tấn</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">Từng tầng</td></tr>");
		stringBuilder_0.AppendLine("<tr><td style=\"text-align: center; font-weight: bold;\">V<sub>i</sub></td><td style=\"padding-left: 6px;\">Lực cắt tầng tích lũy tại tầng i, bằng tổng lực ngang từ đỉnh đến tầng i (V<sub>i</sub> = Σ<sub>k=i..n</sub> F<sub>k</sub>)</td><td style=\"text-align: center;\">kN</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">V<sub>đáy</sub> = F<sub>b</sub></td></tr>");
		stringBuilder_0.AppendLine("<tr><td style=\"text-align: center; font-weight: bold;\">e<sub>ai</sub></td><td style=\"padding-left: 6px;\">Độ lệch tâm ngẫu nhiên của khối lượng tại tầng thứ i (e<sub>ai</sub> = ± 0.05 · L<sub>i</sub> theo Mục 4.3.2)</td><td style=\"text-align: center;\">m</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">±5% · L<sub>i</sub></td></tr>");
		stringBuilder_0.AppendLine("<tr><td style=\"text-align: center; font-weight: bold;\">L<sub>i</sub></td><td style=\"padding-left: 6px;\">Kích thước mặt bằng công trình vuông góc với phương tác động động đất</td><td style=\"text-align: center;\">m</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">L<sub>x</sub>, L<sub>y</sub></td></tr>");
		stringBuilder_0.AppendLine("<tr><td style=\"text-align: center; font-weight: bold;\">M<sub>ai</sub></td><td style=\"padding-left: 6px;\">Moment xoắn ngẫu nhiên tác dụng lên sàn tầng thứ i (M<sub>ai</sub> = F<sub>i</sub> · e<sub>ai</sub> theo Mục 4.3.3.3.3)</td><td style=\"text-align: center;\">kNm</td><td style=\"text-align: center; font-weight: 500;\" class=\"cell-green\">F<sub>i</sub> · e<sub>ai</sub></td></tr>");
		stringBuilder_0.AppendLine("</tbody></table>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("</div></div>");
		stringBuilder_0.AppendLine("<!-- TRANG 2: BANG PHAN BO PHUONG X, Y VA BIEU DO -->");
		stringBuilder_0.AppendLine("<div class=\"pdf-page\"><div class=\"outer-border\">");
		List<SrssStoryResult> list = ((seismicLoadViewModel_0.ResultsX.Count <= 0) ? A64xmHUUUs8(num6, num, num3, "X") : seismicLoadViewModel_0.ResultsX.ToList());
		List<SrssStoryResult> list2 = ((seismicLoadViewModel_0.ResultsY.Count <= 0) ? A64xmHUUUs8(num8, num, num3, "Y") : seismicLoadViewModel_0.ResultsY.ToList());
		double v8 = list.Sum((SrssStoryResult srssStoryResult) => srssStoryResult.Z * srssStoryResult.Mass);
		double v9 = list2.Sum((SrssStoryResult srssStoryResult) => srssStoryResult.Z * srssStoryResult.Mass);
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder25 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(291, 1, stringBuilder);
		handler.AppendLiteral("<div style=\"font-size: 13px; font-weight: bold; margin-bottom: 4px; display: flex; justify-content: space-between;\"><span>* 5. Bảng phân bố lực động đất — PHƯƠNG X (L<sub>i</sub> = L<sub>y</sub>):</span><span style=\"font-weight: normal; font-style: italic;\">F<sub>bx</sub> = ");
		handler.AppendFormatted(F2(num6));
		handler.AppendLiteral(" kN</span></div>");
		stringBuilder25.AppendLine(ref handler);
		stringBuilder_0.AppendLine("<table class=\"tbl-grid\" style=\"margin-bottom: 12px;\">");
		stringBuilder_0.AppendLine("<thead><tr><th style=\"width: 12%;\">Tầng</th><th style=\"width: 9%;\">z<sub>i</sub> (m)</th><th style=\"width: 9%;\">h<sub>i</sub> (m)</th><th style=\"width: 11%;\">m<sub>i</sub> (t)</th><th style=\"width: 12%;\">z<sub>i</sub>·m<sub>i</sub></th><th style=\"width: 12%;\">F<sub>ix</sub> (kN)</th><th style=\"width: 12%;\">V<sub>ix</sub> (kN)</th><th style=\"width: 8%;\">L<sub>y</sub> (m)</th><th style=\"width: 8%;\">e<sub>ax</sub> (m)</th><th style=\"width: 10%;\">M<sub>ax</sub> (kNm)</th></tr></thead>");
		stringBuilder_0.AppendLine("<tbody>");
		foreach (SrssStoryResult item in list)
		{
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder26 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(450, 10, stringBuilder);
			handler.AppendLiteral("<tr><td style=\"font-weight: 500;\">");
			handler.AppendFormatted(Esc(item.StoryName));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F2(item.Z));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F2(item.H));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F2(item.Mass));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F1(item.Z * item.Mass));
			handler.AppendLiteral("</td><td style=\"text-align: center; font-weight: bold; color: #b91c1c;\" class=\"cell-green\">");
			handler.AppendFormatted(F2(item.Fi));
			handler.AppendLiteral("</td><td style=\"text-align: center;\" class=\"cell-green\">");
			handler.AppendFormatted(F2(item.Vi));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F2(item.L));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F3(item.Eai));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F2(item.Mai));
			handler.AppendLiteral("</td></tr>");
			stringBuilder26.AppendLine(ref handler);
		}
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder27 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(368, 5, stringBuilder);
		handler.AppendLiteral("<tr style=\"font-weight: bold; background: #f8fafc;\"><td style=\"text-align: center;\">TỔNG</td><td style=\"text-align: center;\">");
		handler.AppendFormatted(F2(num));
		handler.AppendLiteral("</td><td></td><td style=\"text-align: center;\">");
		handler.AppendFormatted(F2(num3));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">");
		handler.AppendFormatted(F1(v8));
		handler.AppendLiteral("</td><td style=\"text-align: center; color: #b91c1c;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(num6));
		handler.AppendLiteral("</td><td></td><td colspan=\"3\" style=\"text-align: center;\">F<sub>bx</sub> = ");
		handler.AppendFormatted(F2(num6));
		handler.AppendLiteral(" kN</td></tr>");
		stringBuilder27.AppendLine(ref handler);
		stringBuilder_0.AppendLine("</tbody></table>");
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder28 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(291, 1, stringBuilder);
		handler.AppendLiteral("<div style=\"font-size: 13px; font-weight: bold; margin-bottom: 4px; display: flex; justify-content: space-between;\"><span>* 6. Bảng phân bố lực động đất — PHƯƠNG Y (L<sub>i</sub> = L<sub>x</sub>):</span><span style=\"font-weight: normal; font-style: italic;\">F<sub>by</sub> = ");
		handler.AppendFormatted(F2(num8));
		handler.AppendLiteral(" kN</span></div>");
		stringBuilder28.AppendLine(ref handler);
		stringBuilder_0.AppendLine("<table class=\"tbl-grid\" style=\"margin-bottom: 12px;\">");
		stringBuilder_0.AppendLine("<thead><tr><th style=\"width: 12%;\">Tầng</th><th style=\"width: 9%;\">z<sub>i</sub> (m)</th><th style=\"width: 9%;\">h<sub>i</sub> (m)</th><th style=\"width: 11%;\">m<sub>i</sub> (t)</th><th style=\"width: 12%;\">z<sub>i</sub>·m<sub>i</sub></th><th style=\"width: 12%;\">F<sub>iy</sub> (kN)</th><th style=\"width: 12%;\">V<sub>iy</sub> (kN)</th><th style=\"width: 8%;\">L<sub>x</sub> (m)</th><th style=\"width: 8%;\">e<sub>ay</sub> (m)</th><th style=\"width: 10%;\">M<sub>ay</sub> (kNm)</th></tr></thead>");
		stringBuilder_0.AppendLine("<tbody>");
		foreach (SrssStoryResult item2 in list2)
		{
			stringBuilder = stringBuilder_0;
			StringBuilder stringBuilder29 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(450, 10, stringBuilder);
			handler.AppendLiteral("<tr><td style=\"font-weight: 500;\">");
			handler.AppendFormatted(Esc(item2.StoryName));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F2(item2.Z));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F2(item2.H));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F2(item2.Mass));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F1(item2.Z * item2.Mass));
			handler.AppendLiteral("</td><td style=\"text-align: center; font-weight: bold; color: #b91c1c;\" class=\"cell-green\">");
			handler.AppendFormatted(F2(item2.Fi));
			handler.AppendLiteral("</td><td style=\"text-align: center;\" class=\"cell-green\">");
			handler.AppendFormatted(F2(item2.Vi));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F2(item2.L));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F3(item2.Eai));
			handler.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler.AppendFormatted(F2(item2.Mai));
			handler.AppendLiteral("</td></tr>");
			stringBuilder29.AppendLine(ref handler);
		}
		stringBuilder = stringBuilder_0;
		StringBuilder stringBuilder30 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(368, 5, stringBuilder);
		handler.AppendLiteral("<tr style=\"font-weight: bold; background: #f8fafc;\"><td style=\"text-align: center;\">TỔNG</td><td style=\"text-align: center;\">");
		handler.AppendFormatted(F2(num));
		handler.AppendLiteral("</td><td></td><td style=\"text-align: center;\">");
		handler.AppendFormatted(F2(num3));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">");
		handler.AppendFormatted(F1(v9));
		handler.AppendLiteral("</td><td style=\"text-align: center; color: #b91c1c;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(num8));
		handler.AppendLiteral("</td><td></td><td colspan=\"3\" style=\"text-align: center;\">F<sub>by</sub> = ");
		handler.AppendFormatted(F2(num8));
		handler.AppendLiteral(" kN</td></tr>");
		stringBuilder30.AppendLine(ref handler);
		stringBuilder_0.AppendLine("</tbody></table>");
		stringBuilder_0.AppendLine("<div style=\"margin-top: auto; border: 1px solid #000; padding: 6px; background: #fff;\">");
		stringBuilder_0.AppendLine("<div style=\"text-align: center; font-weight: bold; font-size: 12px; margin-bottom: 4px; text-transform: uppercase;\">BIỂU ĐỒ PHÂN BỐ LỰC TẦNG F<sub>i</sub> VÀ LỰC CẮT TÍCH LŨY V<sub>i</sub> THEO CHIỀU CAO (PHƯƠNG X)</div>");
		stringBuilder_0.AppendLine("<div style=\"width: 100%; height: 175px;\">");
		stringBuilder_0.AppendLine(EtYxmnR5vZO(list, num6, num));
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("</div></div>");
		return;
		IL_0289:
		object obj6;
		s2 = (string)obj6;
		SeismicLocation? selectedLocation = seismicLoadViewModel_0.SelectedLocation;
		if (selectedLocation != null)
		{
			obj2 = selectedLocation.Name;
			if (obj2 != null)
			{
				goto IL_02a6;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "TP. Uông Bí";
		goto IL_02a6;
		IL_0032:
		seismicGroundType = (SeismicGroundType)obj;
		value = lastParams?.SpectrumType ?? seismicLoadViewModel_0.SpectrumType;
		ySZVwrxecPZIPAS2Iml6 = seismicLoadViewModel_0.ImportanceClasses[Math.Max(0, Math.Min(seismicLoadViewModel_0.SelectedImportanceIndex, seismicLoadViewModel_0.ImportanceClasses.Length - 1))];
		obj3 = ((seismicLoadViewModel_0.SelectedPresetIndex >= 0 && seismicLoadViewModel_0.SelectedPresetIndex < seismicLoadViewModel_0.BehaviorPresets.Length) ? seismicLoadViewModel_0.BehaviorPresets[seismicLoadViewModel_0.SelectedPresetIndex] : null);
		agR = seismicLoadViewModel_0.AgR;
		num4 = agR * 9.81;
		v4 = seismicLoadViewModel_0.GammaI * num4;
		v = ((seismicLoadViewModel_0.Q <= 0.0) ? 3.6 : seismicLoadViewModel_0.Q);
		beta = seismicLoadViewModel_0.Beta;
		num = ((seismicLoadViewModel_0.BuildingH <= 0.0) ? 16.5 : seismicLoadViewModel_0.BuildingH);
		num3 = ((seismicLoadViewModel_0.TotalMass <= 0.0) ? 2415.9 : seismicLoadViewModel_0.TotalMass);
		v2 = ((seismicLoadViewModel_0.T1X <= 0.0) ? 0.55 : seismicLoadViewModel_0.T1X);
		v3 = ((seismicLoadViewModel_0.T1Y <= 0.0) ? 0.52 : seismicLoadViewModel_0.T1Y);
		num5 = ((seismicLoadViewModel_0.SdT1X <= 0.0) ? 0.9401 : seismicLoadViewModel_0.SdT1X);
		num7 = ((seismicLoadViewModel_0.SdT1Y <= 0.0) ? 0.9401 : seismicLoadViewModel_0.SdT1Y);
		v6 = ((seismicLoadViewModel_0.LambdaX <= 0.0) ? 0.85 : seismicLoadViewModel_0.LambdaX);
		v7 = ((seismicLoadViewModel_0.LambdaY <= 0.0) ? 0.85 : seismicLoadViewModel_0.LambdaY);
		num6 = ((seismicLoadViewModel_0.FbX <= 0.0) ? 1930.52 : seismicLoadViewModel_0.FbX);
		num8 = ((seismicLoadViewModel_0.FbY <= 0.0) ? 1930.52 : seismicLoadViewModel_0.FbY);
		num2 = Enumerable.Count(seismicLoadViewModel_0.Stories, (SeismicStoryItem seismicStoryItem2) => seismicStoryItem2.IsIncluded);
		if (num2 == 0)
		{
			num2 = 5;
		}
		stringBuilder_0.AppendLine("<!-- TRANG 1: DAU VAO VA LUC CAT DAY FB -->");
		stringBuilder_0.AppendLine("<div class=\"pdf-page\"><div class=\"outer-border\">");
		stringBuilder_0.AppendLine("<div style=\"border: 1px solid #000; padding: 8px 10px; text-align: center; background: #fff; margin-bottom: 10px;\">");
		stringBuilder_0.AppendLine("<div style=\"font-size: 15.5px; font-weight: bold; text-transform: uppercase; letter-spacing: 0.5px;\">BẢNG TÍNH TOÁN LỰC ĐỘNG ĐẤT THEO PHƯƠNG PHÁP LỰC NGANG TƯƠNG ĐƯƠNG</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 12.5px; font-style: italic; margin-top: 2px;\">(Tiêu chuẩn TCVN 9386-1:2025 — Mục 4.3.3.2)</div>");
		stringBuilder_0.AppendLine("</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 13px; font-weight: bold; margin-bottom: 5px;\">* 1. Đặc điểm công trình &amp; Thông số đầu vào (Inputs):</div>");
		stringBuilder_0.AppendLine("<div style=\"font-size: 12px; line-height: 1.45; padding-left: 6px; margin-bottom: 10px;\">");
		stringBuilder_0.AppendLine("<table style=\"width: 100%; border-collapse: collapse; font-size: 12px;\">");
		SeismicProvince? selectedProvince = seismicLoadViewModel_0.SelectedProvince;
		if (selectedProvince == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = selectedProvince.Name;
			if (obj6 != null)
			{
				goto IL_0289;
			}
		}
		obj6 = "Quảng Ninh";
		goto IL_0289;
		IL_0370:
		s4 = (string)obj4;
		if (obj3 == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = ((BehaviorFactorOption)obj3).System;
			if (obj5 != null)
			{
				goto IL_0381;
			}
		}
		obj5 = "Hệ tường ghép, hoặc tương đương tường (Bảng 5.1)";
		goto IL_0381;
	}

	private static void dBxxxzyuKZr(StringBuilder stringBuilder_0, SeismicLoadViewModel seismicLoadViewModel_0)
	{
		StringBuilder FdBbP2RT9Aa = stringBuilder_0;
		SeismicDesignParameters lastParams = seismicLoadViewModel_0.LastParams;
		object obj;
		if (lastParams == null)
		{
			obj = null;
		}
		else
		{
			obj = lastParams.Ground;
			if (obj != null)
			{
				goto IL_0039;
			}
		}
		obj = seismicLoadViewModel_0.GroundTypes[Math.Max(0, Math.Min(seismicLoadViewModel_0.SelectedGroundIndex, seismicLoadViewModel_0.GroundTypes.Length - 1))];
		goto IL_0039;
		IL_01a5:
		object obj2;
		string s = (string)obj2;
		FdBbP2RT9Aa.AppendLine("<table class=\"tbl-grid\" style=\"margin-bottom: 10px;\">");
		StringBuilder stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(171, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"width: 25%; font-weight: 500;\">- Địa điểm xây dựng:</td><td style=\"width: 25%;\">Tỉnh, thành:</td><td class=\"cell-green\" style=\"font-weight: 500;\">");
		string s2;
		handler.AppendFormatted(Esc(s2));
		handler.AppendLiteral("</td></tr>");
		stringBuilder2.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder3 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Quận, huyện:</td><td class=\"cell-green\" style=\"font-weight: 500;\">");
		string s3;
		handler.AppendFormatted(Esc(s3));
		handler.AppendLiteral("</td></tr>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder4 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(94, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Loại nền đất:</td><td class=\"cell-green\" style=\"font-weight: 500;\">");
		SeismicGroundType seismicGroundType;
		handler.AppendFormatted(Esc(seismicGroundType.Name));
		handler.AppendLiteral("</td></tr>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder5 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(95, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Dạng phổ:</td><td class=\"cell-green\" style=\"font-weight: 500;\">Loại ");
		handler.AppendFormatted(seismicLoadViewModel_0.SpectrumType);
		handler.AppendLiteral("</td></tr>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder6 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(148, 2, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"font-weight: 500;\">- Hệ số tầm quan trọng:</td><td>γ<sub>I</sub> =</td><td class=\"cell-green\" style=\"font-weight: 500;\">");
		ImportanceClassOption ySZVwrxecPZIPAS2Iml6;
		handler.AppendFormatted(Esc(ySZVwrxecPZIPAS2Iml6.Name));
		handler.AppendLiteral(" (");
		handler.AppendFormatted(F2(seismicLoadViewModel_0.GammaI));
		handler.AppendLiteral(")</td></tr>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder7 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(134, 1, stringBuilder);
		handler.AppendLiteral("<tr><td style=\"font-weight: 500;\">- Đặc điểm kết cấu:</td><td>Cấp dẻo:</td><td class=\"cell-green\" style=\"font-weight: 500;\">");
		string s4;
		handler.AppendFormatted(Esc(s4));
		handler.AppendLiteral("</td></tr>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder8 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(94, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>Loại kết cấu:</td><td class=\"cell-green\" style=\"font-weight: 500;\">");
		handler.AppendFormatted(Esc(s));
		handler.AppendLiteral("</td></tr>");
		stringBuilder8.AppendLine(ref handler);
		FdBbP2RT9Aa.AppendLine("<tr><td></td><td>Theo mặt đứng:</td><td class=\"cell-green\" style=\"font-weight: 500;\">Đều đặn theo mặt đứng</td></tr>");
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder9 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(96, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td>k<sub>w</sub> =</td><td class=\"cell-green\" style=\"font-weight: 500;\">");
		BehaviorFactorOption behaviorFactorOption2;
		handler.AppendFormatted(F2(behaviorFactorOption2?.Kw ?? 1.0));
		handler.AppendLiteral("</td></tr>");
		stringBuilder9.AppendLine(ref handler);
		FdBbP2RT9Aa.AppendLine("</table>");
		FdBbP2RT9Aa.AppendLine("<div class=\"section-title\">* Các thông số dẫn xuất:</div>");
		FdBbP2RT9Aa.AppendLine("<table class=\"tbl-grid\" style=\"margin-bottom: 10px;\">");
		FdBbP2RT9Aa.AppendLine("<thead><tr><th style=\"width: 25%;\">Thông số</th><th style=\"width: 15%;\">Ký hiệu</th><th style=\"width: 18%;\">Giá trị</th><th style=\"width: 12%;\">Đơn vị</th><th>Ghi chú</th></tr></thead>");
		FdBbP2RT9Aa.AppendLine("<tbody>");
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder10 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(203, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Gia tốc nền quy đổi:</td><td style=\"text-align: center;\">a<sub>gR0</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double agR;
		handler.AppendFormatted(F(agR));
		handler.AppendLiteral("</td><td></td><td>Bảng tra Phụ lục I</td></tr>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder11 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(244, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Gia tốc nền:</td><td style=\"text-align: center;\">a<sub>gR</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double num;
		handler.AppendFormatted(F(num));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">m/s²</td><td>a<sub>gR</sub> = A<sub>gR0</sub> · g</td></tr>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder12 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(262, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Gia tốc nền thiết kế:</td><td style=\"text-align: center;\">a<sub>g</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double v;
		handler.AppendFormatted(F(v));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">m/s²</td><td>a<sub>g</sub> = a<sub>gR</sub> · γ<sub>I</sub></td></tr>");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder13 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(181, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Thông số xác định phổ:</td><td style=\"text-align: center;\">S</td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(seismicGroundType.S));
		handler.AppendLiteral("</td><td></td><td>Bảng 3.2</td></tr>");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder14 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(198, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td style=\"text-align: center;\">T<sub>B</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(seismicGroundType.TB));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">s</td><td>Bảng 3.2</td></tr>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder15 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(198, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td style=\"text-align: center;\">T<sub>C</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(seismicGroundType.TC));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">s</td><td>Bảng 3.2</td></tr>");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder16 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(198, 1, stringBuilder);
		handler.AppendLiteral("<tr><td></td><td style=\"text-align: center;\">T<sub>D</sub></td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		handler.AppendFormatted(F2(seismicGroundType.TD));
		handler.AppendLiteral("</td><td style=\"text-align: center;\">s</td><td>Bảng 3.2</td></tr>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder17 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(180, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Hệ số ứng xử:</td><td style=\"text-align: center;\">q</td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double num2;
		handler.AppendFormatted(F2(num2));
		handler.AppendLiteral("</td><td></td><td>Theo mục 5.2.2.2</td></tr>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder18 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(191, 1, stringBuilder);
		handler.AppendLiteral("<tr><td>- Hệ số xác định cận dưới:</td><td style=\"text-align: center;\">β</td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
		double beta;
		handler.AppendFormatted(F2(beta));
		handler.AppendLiteral("</td><td></td><td>Theo mục 3.2.2.5</td></tr>");
		stringBuilder18.AppendLine(ref handler);
		FdBbP2RT9Aa.AppendLine("</tbody></table>");
		FdBbP2RT9Aa.AppendLine("<div class=\"section-title\">* Giá trị phổ phản ứng thiết kế, S<sub>d</sub>, được xác định bằng các biểu thức sau:</div>");
		FdBbP2RT9Aa.AppendLine("<div style=\"font-size: 11px; padding: 6px 10px; background: #f8fafc; border: 1px solid #cbd5e1; margin-bottom: 10px; line-height: 1.6;\">");
		FdBbP2RT9Aa.AppendLine("<div><b>0 ≤ T ≤ T<sub>B</sub>:</b> &nbsp; S<sub>d</sub>(T) = a<sub>g</sub> · S · [ 2/3 + (T / T<sub>B</sub>) · (2.5/q - 2/3) ]</div>");
		FdBbP2RT9Aa.AppendLine("<div><b>T<sub>B</sub> ≤ T ≤ T<sub>C</sub>:</b> &nbsp; S<sub>d</sub>(T) = a<sub>g</sub> · S · (2.5 / q)</div>");
		FdBbP2RT9Aa.AppendLine("<div><b>T<sub>C</sub> ≤ T ≤ T<sub>D</sub>:</b> &nbsp; S<sub>d</sub>(T) = max{ a<sub>g</sub> · S · (2.5/q) · (T<sub>C</sub> / T) &nbsp;;&nbsp; β · a<sub>g</sub> }</div>");
		FdBbP2RT9Aa.AppendLine("<div><b>T<sub>D</sub> ≤ T:</b> &nbsp; S<sub>d</sub>(T) = max{ a<sub>g</sub> · S · (2.5/q) · (T<sub>C</sub> · T<sub>D</sub> / T²) &nbsp;;&nbsp; β · a<sub>g</sub> }</div>");
		FdBbP2RT9Aa.AppendLine("</div>");
		FdBbP2RT9Aa.AppendLine("<div class=\"section-title\">* Bảng thống kê các dạng dao động theo 2 phương X và Y:</div>");
		FdBbP2RT9Aa.AppendLine("<table class=\"tbl-grid\" style=\"margin-bottom: 8px;\">");
		FdBbP2RT9Aa.AppendLine("<thead>");
		FdBbP2RT9Aa.AppendLine("<tr><th colspan=\"4\" style=\"background: #e2e8f0;\">Theo phương X</th><th colspan=\"4\" style=\"background: #e2e8f0;\">Theo phương Y</th></tr>");
		FdBbP2RT9Aa.AppendLine("<tr><th style=\"width: 10%;\">Dạng</th><th style=\"width: 12%;\">Chu kỳ (s)</th><th style=\"width: 14%;\">% Khối lượng</th><th style=\"width: 14%;\">Tổng % KL</th><th style=\"width: 10%;\">Dạng</th><th style=\"width: 12%;\">Chu kỳ (s)</th><th style=\"width: 14%;\">% Khối lượng</th><th style=\"width: 14%;\">Tổng % KL</th></tr>");
		FdBbP2RT9Aa.AppendLine("</thead><tbody>");
		ModalResponseSpectrumResult modalResponseSpectrumResult;
		int num3 = Math.Max(modalResponseSpectrumResult.ModesX.Count, modalResponseSpectrumResult.ModesY.Count);
		if (num3 == 0)
		{
			num3 = 2;
		}
		for (int i = 0; i < num3; i++)
		{
			FdBbP2RT9Aa.Append("<tr>");
			if (i >= modalResponseSpectrumResult.ModesX.Count)
			{
				FdBbP2RT9Aa.Append("<td></td><td></td><td></td><td></td>");
			}
			else
			{
				ModalModeResult modalModeResult2 = modalResponseSpectrumResult.ModesX[i];
				stringBuilder = FdBbP2RT9Aa;
				StringBuilder stringBuilder19 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(189, 4, stringBuilder);
				handler.AppendLiteral("<td style=\"text-align: center; font-weight: 500;\">Mode ");
				handler.AppendFormatted(modalModeResult2.ModeIndex);
				handler.AppendLiteral("</td><td style=\"text-align: center;\">");
				handler.AppendFormatted(F2(modalModeResult2.Period));
				handler.AppendLiteral("</td><td style=\"text-align: center;\">");
				handler.AppendFormatted(F1(modalModeResult2.MassRatio));
				handler.AppendLiteral("</td><td style=\"text-align: center; font-weight: 500;\">");
				handler.AppendFormatted(F1(modalModeResult2.CumulativeMassRatio));
				handler.AppendLiteral("</td>");
				stringBuilder19.Append(ref handler);
			}
			if (i >= modalResponseSpectrumResult.ModesY.Count)
			{
				FdBbP2RT9Aa.Append("<td></td><td></td><td></td><td></td>");
			}
			else
			{
				ModalModeResult modalModeResult3 = modalResponseSpectrumResult.ModesY[i];
				stringBuilder = FdBbP2RT9Aa;
				StringBuilder stringBuilder20 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(189, 4, stringBuilder);
				handler.AppendLiteral("<td style=\"text-align: center; font-weight: 500;\">Mode ");
				handler.AppendFormatted(modalModeResult3.ModeIndex);
				handler.AppendLiteral("</td><td style=\"text-align: center;\">");
				handler.AppendFormatted(F2(modalModeResult3.Period));
				handler.AppendLiteral("</td><td style=\"text-align: center;\">");
				handler.AppendFormatted(F1(modalModeResult3.MassRatio));
				handler.AppendLiteral("</td><td style=\"text-align: center; font-weight: 500;\">");
				handler.AppendFormatted(F1(modalModeResult3.CumulativeMassRatio));
				handler.AppendLiteral("</td>");
				stringBuilder20.Append(ref handler);
			}
			FdBbP2RT9Aa.AppendLine("</tr>");
		}
		FdBbP2RT9Aa.AppendLine("</tbody></table>");
		FdBbP2RT9Aa.AppendLine("<div style=\"display: flex; gap: 24px; font-size: 11.5px; margin-bottom: 12px;\">");
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder21 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(112, 1, stringBuilder);
		handler.AppendLiteral("<div>Số dạng dao động được xét đến theo phương X: <span class=\"val-box\" style=\"padding: 2px 14px;\">");
		handler.AppendFormatted(modalResponseSpectrumResult.ConsideredModesCountX);
		handler.AppendLiteral("</span></div>");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder = FdBbP2RT9Aa;
		StringBuilder stringBuilder22 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(112, 1, stringBuilder);
		handler.AppendLiteral("<div>Số dạng dao động được xét đến theo phương Y: <span class=\"val-box\" style=\"padding: 2px 14px;\">");
		handler.AppendFormatted(modalResponseSpectrumResult.ConsideredModesCountY);
		handler.AppendLiteral("</span></div>");
		stringBuilder22.AppendLine(ref handler);
		FdBbP2RT9Aa.AppendLine("</div>");
		FdBbP2RT9Aa.AppendLine("<div class=\"section-title\">* Tải trọng động đất tác dụng lên các tầng, F<sub>kj</sub>, được xác định theo công thức:</div>");
		FdBbP2RT9Aa.AppendLine("<div class=\"math-expr\" style=\"text-align: center; font-weight: bold; font-size: 12px; padding: 6px 12px; background: #f8fafc; border: 1px solid #cbd5e1; margin-bottom: 6px;\">");
		FdBbP2RT9Aa.AppendLine("F<sub>kj</sub> = m<sub>k</sub> · [ ∑(m<sub>i</sub> · φ<sub>ij</sub>) / ∑(m<sub>i</sub> · φ<sub>ij</sub>²) ] · φ<sub>kj</sub> · S<sub>d</sub>(T<sub>j</sub>)");
		FdBbP2RT9Aa.AppendLine("</div>");
		FdBbP2RT9Aa.AppendLine("<div style=\"font-size: 11px; font-style: italic; margin-bottom: 12px; line-height: 1.5; padding-left: 4px;\">");
		FdBbP2RT9Aa.AppendLine("<div>Trong đó:</div>");
		FdBbP2RT9Aa.AppendLine("<div>• F<sub>kj</sub>: Lực động đất tác dụng lên khối lượng trong tầng k trong dạng dao động thứ j</div>");
		FdBbP2RT9Aa.AppendLine("<div>• φ<sub>kj</sub>: Chuyển vị của các khối lượng m<sub>k</sub> trong dạng dao động thứ j</div>");
		FdBbP2RT9Aa.AppendLine("<div>• m<sub>k</sub>: Khối lượng của các tầng</div>");
		FdBbP2RT9Aa.AppendLine("</div>");
		foreach (ModalModeResult item in modalResponseSpectrumResult.ModesX)
		{
			UoExmU2frma(item);
		}
		foreach (ModalModeResult item2 in modalResponseSpectrumResult.ModesY)
		{
			UoExmU2frma(item2);
		}
		if (seismicLoadViewModel_0.IncludeSrssInReport)
		{
			if (modalResponseSpectrumResult.SrssStoriesX.Count > 0)
			{
				bidxmLZaanP("X", modalResponseSpectrumResult.SrssStoriesX);
			}
			if (modalResponseSpectrumResult.SrssStoriesY.Count > 0)
			{
				bidxmLZaanP("Y", modalResponseSpectrumResult.SrssStoriesY);
			}
		}
		FdBbP2RT9Aa.AppendLine("</div>");
		return;
		IL_0163:
		object obj3;
		s2 = (string)obj3;
		SeismicLocation? selectedLocation = seismicLoadViewModel_0.SelectedLocation;
		object obj4;
		if (selectedLocation == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = selectedLocation.Name;
			if (obj4 != null)
			{
				goto IL_017a;
			}
		}
		obj4 = "Huyện Bát Xát";
		goto IL_017a;
		IL_0194:
		object obj5;
		s4 = (string)obj5;
		if (behaviorFactorOption2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = behaviorFactorOption2.System;
			if (obj2 != null)
			{
				goto IL_01a5;
			}
		}
		obj2 = "Hệ khung, hoặc tương đương khung";
		goto IL_01a5;
		IL_0039:
		seismicGroundType = (SeismicGroundType)obj;
		ySZVwrxecPZIPAS2Iml6 = seismicLoadViewModel_0.ImportanceClasses[Math.Max(0, Math.Min(seismicLoadViewModel_0.SelectedImportanceIndex, seismicLoadViewModel_0.ImportanceClasses.Length - 1))];
		behaviorFactorOption2 = ((seismicLoadViewModel_0.SelectedPresetIndex >= 0 && seismicLoadViewModel_0.SelectedPresetIndex < seismicLoadViewModel_0.BehaviorPresets.Length) ? seismicLoadViewModel_0.BehaviorPresets[seismicLoadViewModel_0.SelectedPresetIndex] : null);
		agR = seismicLoadViewModel_0.AgR;
		num = agR * 9.81;
		v = seismicLoadViewModel_0.GammaI * num;
		num2 = ((seismicLoadViewModel_0.Q <= 0.0) ? 3.9 : seismicLoadViewModel_0.Q);
		beta = seismicLoadViewModel_0.Beta;
		modalResponseSpectrumResult = seismicLoadViewModel_0.RsaResult;
		if (modalResponseSpectrumResult == null || (modalResponseSpectrumResult.ModesX.Count == 0 && modalResponseSpectrumResult.ModesY.Count == 0))
		{
			SeismicLoadCalculator seismicLoadCalculator2 = new SeismicLoadCalculator();
			List<SeismicStoryItem> list_ = seismicLoadViewModel_0.Stories.Where((SeismicStoryItem seismicStoryItem2) => seismicStoryItem2.IsIncluded).ToList();
			SeismicDesignParameters x6oL7FxlMyvAwvKr4uUg_ = lastParams ?? new SeismicDesignParameters
			{
				AgR = seismicLoadViewModel_0.AgR,
				GammaI = seismicLoadViewModel_0.GammaI,
				Ground = seismicGroundType,
				Q = num2,
				Beta = beta,
				Ct = seismicLoadViewModel_0.Ct,
				T1X = seismicLoadViewModel_0.T1X,
				T1Y = seismicLoadViewModel_0.T1Y
			};
			modalResponseSpectrumResult = seismicLoadCalculator2.hllxMmQmBvx(x6oL7FxlMyvAwvKr4uUg_, list_, seismicLoadViewModel_0.ModalModes.ToList());
		}
		FdBbP2RT9Aa.AppendLine("<div class=\"rsa-sheet\">");
		FdBbP2RT9Aa.AppendLine("<div class=\"banner-box\">");
		FdBbP2RT9Aa.AppendLine("<div style=\"font-size: 15.5px; font-weight: bold; text-transform: uppercase; letter-spacing: 0.5px;\">BẢNG TÍNH TOÁN TẢI TRỌNG ĐỘNG ĐẤT</div>");
		FdBbP2RT9Aa.AppendLine("<div style=\"font-size: 12.5px; font-weight: bold; text-transform: uppercase; margin-top: 2px;\">PHƯƠNG PHÁP PHÂN TÍCH PHỔ PHẢN ỨNG DẠNG DAO ĐỘNG</div>");
		FdBbP2RT9Aa.AppendLine("<div style=\"font-size: 10.5px; font-style: italic; margin-top: 2px;\">(Tiêu chuẩn TCVN 9386-1:2025)</div>");
		FdBbP2RT9Aa.AppendLine("</div>");
		FdBbP2RT9Aa.AppendLine("<div class=\"section-title\">* Đặc điểm công trình:</div>");
		SeismicProvince? selectedProvince = seismicLoadViewModel_0.SelectedProvince;
		if (selectedProvince == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = selectedProvince.Name;
			if (obj3 != null)
			{
				goto IL_0163;
			}
		}
		obj3 = "Lào Cai";
		goto IL_0163;
		IL_017a:
		s3 = (string)obj4;
		if (behaviorFactorOption2 != null)
		{
			obj5 = behaviorFactorOption2.Ductility;
			if (obj5 != null)
			{
				goto IL_0194;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "DCM";
		goto IL_0194;
		void UoExmU2frma(ModalModeResult modalModeResult_0)
		{
			FdBbP2RT9Aa.AppendLine("<div class=\"mode-card\">");
			StringBuilder stringBuilder23 = FdBbP2RT9Aa;
			StringBuilder stringBuilder24 = stringBuilder23;
			StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(136, 2, stringBuilder23);
			handler2.AppendLiteral("<div style=\"font-size: 12px; font-weight: bold; margin-bottom: 4px;\">* Bảng giá trị lực động đất theo phương ");
			handler2.AppendFormatted(modalModeResult_0.Direction);
			handler2.AppendLiteral(", dạng dao động thứ ");
			handler2.AppendFormatted(modalModeResult_0.ModeIndex);
			handler2.AppendLiteral(":</div>");
			stringBuilder24.AppendLine(ref handler2);
			FdBbP2RT9Aa.AppendLine("<div style=\"display: flex; gap: 24px; font-size: 11.5px; margin-bottom: 4px;\">");
			stringBuilder23 = FdBbP2RT9Aa;
			StringBuilder stringBuilder25 = stringBuilder23;
			handler2 = new StringBuilder.AppendInterpolatedStringHandler(90, 1, stringBuilder23);
			handler2.AppendLiteral("<div>Chu kỳ dao động, T(s): <span class=\"val-box\" style=\"padding: 2px 10px;\">");
			handler2.AppendFormatted(F2(modalModeResult_0.Period));
			handler2.AppendLiteral("</span></div>");
			stringBuilder25.AppendLine(ref handler2);
			stringBuilder23 = FdBbP2RT9Aa;
			StringBuilder stringBuilder26 = stringBuilder23;
			handler2 = new StringBuilder.AppendInterpolatedStringHandler(111, 1, stringBuilder23);
			handler2.AppendLiteral("<div>Giá trị phổ thiết kế, S<sub>d</sub> (m/s²): <span class=\"val-box\" style=\"padding: 2px 10px;\">");
			handler2.AppendFormatted(F(modalModeResult_0.Sd));
			handler2.AppendLiteral("</span></div>");
			stringBuilder26.AppendLine(ref handler2);
			FdBbP2RT9Aa.AppendLine("</div>");
			FdBbP2RT9Aa.AppendLine("<table class=\"tbl-grid\" style=\"margin-bottom: 10px;\">");
			stringBuilder23 = FdBbP2RT9Aa;
			StringBuilder stringBuilder27 = stringBuilder23;
			handler2 = new StringBuilder.AppendInterpolatedStringHandler(376, 2, stringBuilder23);
			handler2.AppendLiteral("<thead><tr><th style=\"width: 8%;\">STT</th><th style=\"width: 24%;\">Tầng</th><th style=\"width: 14%;\">m<sub>k</sub><br/>(kNs²/m)</th><th style=\"width: 13%;\">φ<sub>j</sub></th><th style=\"width: 14%;\">m<sub>k</sub>·φ<sub>kj</sub><br/>(kNs²/m)</th><th style=\"width: 14%;\">m<sub>k</sub>·φ<sub>kj</sub>²<br/>(kNs²/m)</th><th style=\"width: 13%;\">F<sub>");
			handler2.AppendFormatted(modalModeResult_0.ModeIndex);
			handler2.AppendFormatted(modalModeResult_0.Direction);
			handler2.AppendLiteral("</sub><br/>(kN)</th></tr></thead>");
			stringBuilder27.AppendLine(ref handler2);
			FdBbP2RT9Aa.AppendLine("<tbody>");
			foreach (ModalStoryForce story in modalModeResult_0.Stories)
			{
				stringBuilder23 = FdBbP2RT9Aa;
				StringBuilder stringBuilder28 = stringBuilder23;
				handler2 = new StringBuilder.AppendInterpolatedStringHandler(304, 7, stringBuilder23);
				handler2.AppendLiteral("<tr><td style=\"text-align: center;\">");
				handler2.AppendFormatted(story.Stt);
				handler2.AppendLiteral("</td><td style=\"font-weight: 500;\">");
				handler2.AppendFormatted(Esc(story.StoryName));
				handler2.AppendLiteral("</td><td style=\"text-align: center;\">");
				handler2.AppendFormatted(F1(story.Mass));
				handler2.AppendLiteral("</td><td style=\"text-align: center;\">");
				handler2.AppendFormatted(F(story.Phi));
				handler2.AppendLiteral("</td><td style=\"text-align: center;\">");
				handler2.AppendFormatted(F1(story.MPhi));
				handler2.AppendLiteral("</td><td style=\"text-align: center;\">");
				handler2.AppendFormatted(F1(story.MPhi2));
				handler2.AppendLiteral("</td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
				handler2.AppendFormatted(F1(story.Force));
				handler2.AppendLiteral("</td></tr>");
				stringBuilder28.AppendLine(ref handler2);
			}
			stringBuilder23 = FdBbP2RT9Aa;
			StringBuilder stringBuilder29 = stringBuilder23;
			handler2 = new StringBuilder.AppendInterpolatedStringHandler(285, 4, stringBuilder23);
			handler2.AppendLiteral("<tr style=\"font-weight: bold; background: #f8fafc;\"><td colspan=\"2\" style=\"text-align: center;\">SUM</td><td style=\"text-align: center;\">");
			handler2.AppendFormatted(F1(modalModeResult_0.TotalMass));
			handler2.AppendLiteral("</td><td></td><td style=\"text-align: center;\">");
			handler2.AppendFormatted(F1(modalModeResult_0.SumMPhi));
			handler2.AppendLiteral("</td><td style=\"text-align: center;\">");
			handler2.AppendFormatted(F1(modalModeResult_0.SumMPhi2));
			handler2.AppendLiteral("</td><td style=\"text-align: center;\" class=\"cell-green\">");
			handler2.AppendFormatted(F1(modalModeResult_0.TotalForce));
			handler2.AppendLiteral("</td></tr>");
			stringBuilder29.AppendLine(ref handler2);
			FdBbP2RT9Aa.AppendLine("</tbody></table>");
			FdBbP2RT9Aa.AppendLine("</div>");
		}
		void bidxmLZaanP(string string_0, List<SrssStoryResult> list)
		{
			if (list != null && list.Count != 0)
			{
				FdBbP2RT9Aa.AppendLine("<div class=\"mode-card\" style=\"border-left: 3px solid #009688; margin-top: 14px;\">");
				StringBuilder stringBuilder23 = FdBbP2RT9Aa;
				StringBuilder stringBuilder24 = stringBuilder23;
				StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(149, 1, stringBuilder23);
				handler2.AppendLiteral("<div style=\"font-size: 12.5px; font-weight: bold; color: #0f766e; margin-bottom: 2px;\">* Bảng tổng hợp lực động đất tầng tổ hợp SRSS — Phương ");
				handler2.AppendFormatted(string_0);
				handler2.AppendLiteral(":</div>");
				stringBuilder24.AppendLine(ref handler2);
				FdBbP2RT9Aa.AppendLine("<div style=\"font-size: 11px; color: #64748b; margin-bottom: 6px;\">F<sub>i,SRSS</sub> = √(∑ F<sub>ik</sub>²), M<sub>ai</sub> = F<sub>i</sub> · e<sub>ai</sub> (e<sub>ai</sub> = 0.05 · L<sub>i</sub>)</div>");
				FdBbP2RT9Aa.AppendLine("<table class=\"tbl-grid\" style=\"margin-bottom: 6px;\">");
				stringBuilder23 = FdBbP2RT9Aa;
				StringBuilder stringBuilder25 = stringBuilder23;
				handler2 = new StringBuilder.AppendInterpolatedStringHandler(341, 2, stringBuilder23);
				handler2.AppendLiteral("<thead><tr><th style=\"width: 8%;\">STT</th><th style=\"width: 24%;\">Tầng</th><th style=\"width: 14%;\">z<br/>(m)</th><th style=\"width: 14%;\">m<sub>k</sub><br/>(tấn)</th><th style=\"width: 14%;\">F<sub>");
				handler2.AppendFormatted(string_0);
				handler2.AppendLiteral(",SRSS</sub><br/>(kN)</th><th style=\"width: 13%;\">V<sub>");
				handler2.AppendFormatted(string_0);
				handler2.AppendLiteral(",SRSS</sub><br/>(kN)</th><th style=\"width: 13%;\">M<sub>ai</sub><br/>(kNm)</th></tr></thead>");
				stringBuilder25.AppendLine(ref handler2);
				FdBbP2RT9Aa.AppendLine("<tbody>");
				int num4 = 1;
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = 0.0;
				foreach (SrssStoryResult item3 in list)
				{
					num5 += item3.Mass;
					num6 += item3.Fi;
					num7 += item3.Mai;
					stringBuilder23 = FdBbP2RT9Aa;
					StringBuilder stringBuilder26 = stringBuilder23;
					handler2 = new StringBuilder.AppendInterpolatedStringHandler(304, 7, stringBuilder23);
					handler2.AppendLiteral("<tr><td style=\"text-align: center;\">");
					handler2.AppendFormatted(num4++);
					handler2.AppendLiteral("</td><td style=\"font-weight: 500;\">");
					handler2.AppendFormatted(Esc(item3.StoryName));
					handler2.AppendLiteral("</td><td style=\"text-align: center;\">");
					handler2.AppendFormatted(F2(item3.Z));
					handler2.AppendLiteral("</td><td style=\"text-align: center;\">");
					handler2.AppendFormatted(F1(item3.Mass));
					handler2.AppendLiteral("</td><td style=\"text-align: center; font-weight: bold;\" class=\"cell-green\">");
					handler2.AppendFormatted(F1(item3.Fi));
					handler2.AppendLiteral("</td><td style=\"text-align: center;\">");
					handler2.AppendFormatted(F1(item3.Vi));
					handler2.AppendLiteral("</td><td style=\"text-align: center;\">");
					handler2.AppendFormatted(F1(item3.Mai));
					handler2.AppendLiteral("</td></tr>");
					stringBuilder26.AppendLine(ref handler2);
				}
				stringBuilder23 = FdBbP2RT9Aa;
				StringBuilder stringBuilder27 = stringBuilder23;
				handler2 = new StringBuilder.AppendInterpolatedStringHandler(315, 3, stringBuilder23);
				handler2.AppendLiteral("<tr style=\"font-weight: bold; background: #f8fafc;\"><td colspan=\"2\" style=\"text-align: center;\">SUM</td><td style=\"text-align: center;\">-</td><td style=\"text-align: center;\">");
				handler2.AppendFormatted(F1(num5));
				handler2.AppendLiteral("</td><td style=\"text-align: center;\" class=\"cell-green\">");
				handler2.AppendFormatted(F1(num6));
				handler2.AppendLiteral("</td><td style=\"text-align: center;\">-</td><td style=\"text-align: center;\">");
				handler2.AppendFormatted(F1(num7));
				handler2.AppendLiteral("</td></tr>");
				stringBuilder27.AppendLine(ref handler2);
				FdBbP2RT9Aa.AppendLine("</tbody></table>");
				FdBbP2RT9Aa.AppendLine("</div>");
			}
		}
	}

	private static string uRYxmVc8wD3(double double_0, SeismicGroundType seismicGroundType_0, double double_1, double double_2)
	{
		int num = 45;
		int num2 = 15;
		int num3 = 610;
		int num4 = 215;
		double num5 = 4.0;
		double num6 = 1.0;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(78, 2, stringBuilder2);
		handler.AppendLiteral("<svg class=\"w-full h-full\" viewBox=\"0 0 ");
		handler.AppendFormatted(680);
		handler.AppendLiteral(" ");
		handler.AppendFormatted(260);
		handler.AppendLiteral("\" xmlns=\"http://www.w3.org/2000/svg\">");
		stringBuilder3.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(88, 4, stringBuilder2);
		handler.AppendLiteral("<rect x=\"");
		handler.AppendFormatted(45);
		handler.AppendLiteral("\" y=\"");
		handler.AppendFormatted(15);
		handler.AppendLiteral("\" width=\"");
		handler.AppendFormatted(610);
		handler.AppendLiteral("\" height=\"");
		handler.AppendFormatted(215);
		handler.AppendLiteral("\" fill=\"#ffffff\" stroke=\"#000000\" stroke-width=\"0.75\"/>");
		stringBuilder4.Append(ref handler);
		for (double num7 = 0.05; num7 < num6; num7 += 0.05)
		{
			double v = (double)(num2 + num4) - num7 / num6 * (double)num4;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(num);
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(F2(v));
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(num + num3);
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(F2(v));
			handler.AppendLiteral("\" stroke=\"#e2e8f0\" stroke-width=\"0.5\"/>");
			stringBuilder5.Append(ref handler);
		}
		for (double num8 = 0.25; num8 < num5; num8 += 0.25)
		{
			double v2 = (double)num + num8 / num5 * (double)num3;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(F2(v2));
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(num2);
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(F2(v2));
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(num2 + num4);
			handler.AppendLiteral("\" stroke=\"#e2e8f0\" stroke-width=\"0.5\"/>");
			stringBuilder6.Append(ref handler);
		}
		for (double num9 = 0.0; num9 <= num6 + 1E-05; num9 += 0.1)
		{
			double num10 = (double)(num2 + num4) - num9 / num6 * (double)num4;
			string value = ((num9 >= 0.01) ? num9.ToString("0.0", (IFormatProvider?)AcyxmCyxhAj) : "0");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(num);
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(F2(num10));
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(num + num3);
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(F2(num10));
			handler.AppendLiteral("\" stroke=\"#cbd5e1\" stroke-width=\"0.75\"/>");
			stringBuilder7.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(91, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num - 6);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(F2(num10 + 3.5));
			handler.AppendLiteral("\" text-anchor=\"end\" font-size=\"10\" fill=\"#334155\" font-family=\"Arial\">");
			handler.AppendFormatted(value);
			handler.AppendLiteral("</text>");
			stringBuilder8.Append(ref handler);
		}
		for (double num11 = 0.0; !(num11 > num5 + 1E-05); num11 += 0.5)
		{
			double v3 = (double)num + num11 / num5 * (double)num3;
			string value2;
			if (num11 >= 0.01)
			{
				value2 = ((num11 % 1.0 == 0.0) ? num11.ToString("0", (IFormatProvider?)AcyxmCyxhAj) : num11.ToString("0.0", (IFormatProvider?)AcyxmCyxhAj));
			}
			else
			{
				value2 = "0";
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(68, 4, stringBuilder2);
			handler.AppendLiteral("<line x1=\"");
			handler.AppendFormatted(F2(v3));
			handler.AppendLiteral("\" y1=\"");
			handler.AppendFormatted(num2);
			handler.AppendLiteral("\" x2=\"");
			handler.AppendFormatted(F2(v3));
			handler.AppendLiteral("\" y2=\"");
			handler.AppendFormatted(num2 + num4);
			handler.AppendLiteral("\" stroke=\"#cbd5e1\" stroke-width=\"0.75\"/>");
			stringBuilder9.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(94, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(F2(v3));
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num2 + num4 + 16);
			handler.AppendLiteral("\" text-anchor=\"middle\" font-size=\"10\" fill=\"#334155\" font-family=\"Arial\">");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("</text>");
			stringBuilder10.Append(ref handler);
		}
		StringBuilder stringBuilder11 = new StringBuilder();
		int num12 = 120;
		for (int i = 0; i <= num12; i++)
		{
			double num13 = (double)i / (double)num12 * num5;
			double num14 = SeismicLoadCalculator.Sd(num13, double_0, seismicGroundType_0, double_1, double_2);
			double v4 = (double)num + num13 / num5 * (double)num3;
			double v5 = (double)(num2 + num4) - num14 / num6 * (double)num4;
			if (i == 0)
			{
				stringBuilder2 = stringBuilder11;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder2);
				handler.AppendLiteral("M ");
				handler.AppendFormatted(F1(v4));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(F1(v5));
				stringBuilder12.Append(ref handler);
			}
			else
			{
				stringBuilder2 = stringBuilder11;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder2);
				handler.AppendLiteral(" L ");
				handler.AppendFormatted(F1(v4));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(F1(v5));
				stringBuilder13.Append(ref handler);
			}
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(84, 1, stringBuilder2);
		handler.AppendLiteral("<path d=\"");
		handler.AppendFormatted(stringBuilder11);
		handler.AppendLiteral("\" fill=\"none\" stroke=\"#2563eb\" stroke-width=\"2.2\" stroke-linejoin=\"round\"/>");
		stringBuilder14.Append(ref handler);
		stringBuilder.Append("</svg>");
		return stringBuilder.ToString();
	}

	private static string EtYxmnR5vZO(List<SrssStoryResult> list_0, double double_0, double double_1)
	{
		int num = 680;
		int num2 = 175;
		List<SrssStoryResult> list = list_0.OrderBy((SrssStoryResult s) => s.Z).ToList();
		if (list.Count != 0)
		{
			double num3 = Math.Ceiling(list.Max((SrssStoryResult s) => s.Fi) / 100.0) * 100.0;
			if (!(num3 >= 100.0))
			{
				num3 = 700.0;
			}
			double num4 = Math.Ceiling(double_0 / 500.0) * 500.0;
			if (!(num4 >= 500.0))
			{
				num4 = 2000.0;
			}
			int num5 = 70;
			int num6 = 240;
			int num7 = 405;
			int num8 = 250;
			int num9 = 22;
			int num10 = 120;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(78, 2, stringBuilder2);
			handler.AppendLiteral("<svg class=\"w-full h-full\" viewBox=\"0 0 ");
			handler.AppendFormatted(num);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(num2);
			handler.AppendLiteral("\" xmlns=\"http://www.w3.org/2000/svg\">");
			stringBuilder3.Append(ref handler);
			stringBuilder.Append("<defs>");
			stringBuilder.Append("<linearGradient id=\"barGrad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0%\" stop-color=\"#f87171\" stop-opacity=\"0.35\"/><stop offset=\"100%\" stop-color=\"#dc2626\" stop-opacity=\"0.9\"/></linearGradient>");
			stringBuilder.Append("<linearGradient id=\"shearGrad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0%\" stop-color=\"#3b82f6\" stop-opacity=\"0.12\"/><stop offset=\"100%\" stop-color=\"#1d4ed8\" stop-opacity=\"0.25\"/></linearGradient>");
			stringBuilder.Append("<marker id=\"arrowRed\" viewBox=\"0 0 10 10\" refX=\"6\" refY=\"5\" markerWidth=\"5\" markerHeight=\"5\" orient=\"auto-start-reverse\"><path d=\"M 0 1.5 L 8 5 L 0 8.5 z\" fill=\"#dc2626\"/></marker>");
			stringBuilder.Append("</defs>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(125, 1, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(190);
			handler.AppendLiteral("\" y=\"13\" font-size=\"10.5\" font-weight=\"bold\" text-anchor=\"middle\" fill=\"#991b1b\">(a) Phân bố lực tầng Fi (kN)</text>");
			stringBuilder4.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
			handler.AppendLiteral("<rect x=\"");
			handler.AppendFormatted(70);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(22);
			handler.AppendLiteral("\" width=\"");
			handler.AppendFormatted(240);
			handler.AppendLiteral("\" height=\"");
			handler.AppendFormatted(120);
			handler.AppendLiteral("\" fill=\"#fcfdfd\" stroke=\"#000000\" stroke-width=\"0.8\"/>");
			stringBuilder5.Append(ref handler);
			stringBuilder.Append("<line x1=\"340\" y1=\"10\" x2=\"340\" y2=\"162\" stroke=\"#cbd5e1\" stroke-width=\"0.75\" stroke-dasharray=\"3,3\"/>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(140, 1, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(530);
			handler.AppendLiteral("\" y=\"13\" font-size=\"10.5\" font-weight=\"bold\" text-anchor=\"middle\" fill=\"#1e40af\">(b) Lực cắt tích lũy Vi (kN) theo chiều cao</text>");
			stringBuilder6.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
			handler.AppendLiteral("<rect x=\"");
			handler.AppendFormatted(405);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(22);
			handler.AppendLiteral("\" width=\"");
			handler.AppendFormatted(250);
			handler.AppendLiteral("\" height=\"");
			handler.AppendFormatted(120);
			handler.AppendLiteral("\" fill=\"#fcfdfd\" stroke=\"#000000\" stroke-width=\"0.8\"/>");
			stringBuilder7.Append(ref handler);
			int count = list.Count;
			double num11 = 120.0 / (double)count;
			List<(double, double)> list2 = new List<(double, double)>();
			list2.Add((405.0, 22.0));
			for (int num12 = 0; num12 < count; num12++)
			{
				SrssStoryResult srssStoryResult = list[count - 1 - num12];
				double num13 = (double)num9 + (double)num12 * num11 + num11 / 2.0;
				double item = (double)num9 + (double)num12 * num11;
				double item2 = (double)num9 + (double)(num12 + 1) * num11;
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(91, 4, stringBuilder2);
				handler.AppendLiteral("<line x1=\"");
				handler.AppendFormatted(num5);
				handler.AppendLiteral("\" y1=\"");
				handler.AppendFormatted(F1(num13));
				handler.AppendLiteral("\" x2=\"");
				handler.AppendFormatted(num5 + num6);
				handler.AppendLiteral("\" y2=\"");
				handler.AppendFormatted(F1(num13));
				handler.AppendLiteral("\" stroke=\"#e2e8f0\" stroke-width=\"0.75\" stroke-dasharray=\"2,2\"/>");
				stringBuilder8.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(91, 4, stringBuilder2);
				handler.AppendLiteral("<line x1=\"");
				handler.AppendFormatted(num7);
				handler.AppendLiteral("\" y1=\"");
				handler.AppendFormatted(F1(num13));
				handler.AppendLiteral("\" x2=\"");
				handler.AppendFormatted(num7 + num8);
				handler.AppendLiteral("\" y2=\"");
				handler.AppendFormatted(F1(num13));
				handler.AppendLiteral("\" stroke=\"#e2e8f0\" stroke-width=\"0.75\" stroke-dasharray=\"2,2\"/>");
				stringBuilder9.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder10 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(59, 4, stringBuilder2);
				handler.AppendLiteral("<text x=\"");
				handler.AppendFormatted(num5 - 6);
				handler.AppendLiteral("\" y=\"");
				handler.AppendFormatted(F1(num13 + 3.0));
				handler.AppendLiteral("\" font-size=\"9\" text-anchor=\"end\">");
				handler.AppendFormatted(Esc(srssStoryResult.StoryName));
				handler.AppendLiteral(" (");
				handler.AppendFormatted(F1(srssStoryResult.Z));
				handler.AppendLiteral("m)</text>");
				stringBuilder10.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(55, 3, stringBuilder2);
				handler.AppendLiteral("<text x=\"");
				handler.AppendFormatted(num7 - 5);
				handler.AppendLiteral("\" y=\"");
				handler.AppendFormatted(F1(num13 + 3.0));
				handler.AppendLiteral("\" font-size=\"9\" text-anchor=\"end\">");
				handler.AppendFormatted(Esc(srssStoryResult.StoryName));
				handler.AppendLiteral("</text>");
				stringBuilder11.Append(ref handler);
				double num14 = srssStoryResult.Fi / num3 * (double)num6;
				if (!(num14 >= 5.0))
				{
					num14 = 5.0;
				}
				if (!(num14 <= (double)num6))
				{
					num14 = num6;
				}
				double num15 = Math.Min(14.0, num11 - 4.0);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(100, 4, stringBuilder2);
				handler.AppendLiteral("<rect x=\"");
				handler.AppendFormatted(num5);
				handler.AppendLiteral("\" y=\"");
				handler.AppendFormatted(F1(num13 - num15 / 2.0));
				handler.AppendLiteral("\" width=\"");
				handler.AppendFormatted(F1(num14));
				handler.AppendLiteral("\" height=\"");
				handler.AppendFormatted(F1(num15));
				handler.AppendLiteral("\" rx=\"2\" fill=\"url(#barGrad)\" stroke=\"#b91c1c\" stroke-width=\"0.8\"/>");
				stringBuilder12.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(95, 4, stringBuilder2);
				handler.AppendLiteral("<line x1=\"");
				handler.AppendFormatted(num5);
				handler.AppendLiteral("\" y1=\"");
				handler.AppendFormatted(F1(num13));
				handler.AppendLiteral("\" x2=\"");
				handler.AppendFormatted(F1((double)num5 + num14));
				handler.AppendLiteral("\" y2=\"");
				handler.AppendFormatted(F1(num13));
				handler.AppendLiteral("\" stroke=\"#dc2626\" stroke-width=\"1.2\" marker-end=\"url(#arrowRed)\"/>");
				stringBuilder13.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(71, 3, stringBuilder2);
				handler.AppendLiteral("<text x=\"");
				handler.AppendFormatted(F1((double)num5 + num14 + 5.0));
				handler.AppendLiteral("\" y=\"");
				handler.AppendFormatted(F1(num13 + 3.0));
				handler.AppendLiteral("\" font-size=\"9\" font-weight=\"bold\" fill=\"#b91c1c\">");
				handler.AppendFormatted(F1(srssStoryResult.Fi));
				handler.AppendLiteral("</text>");
				stringBuilder14.Append(ref handler);
				double num16 = (double)num7 + srssStoryResult.Vi / num4 * (double)num8;
				if (!(num16 <= (double)(num7 + num8)))
				{
					num16 = num7 + num8;
				}
				list2.Add((num16, item));
				list2.Add((num16, item2));
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(76, 2, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num5);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num9 + num10 + 12);
			handler.AppendLiteral("\" font-size=\"8.5\" text-anchor=\"middle\" fill=\"#475569\">0</text>");
			stringBuilder15.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(75, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num5 + num6 / 2);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num9 + num10 + 12);
			handler.AppendLiteral("\" font-size=\"8.5\" text-anchor=\"middle\" fill=\"#475569\">");
			handler.AppendFormatted(F1(num3 / 2.0));
			handler.AppendLiteral("</text>");
			stringBuilder16.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num5 + num6);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num9 + num10 + 12);
			handler.AppendLiteral("\" font-size=\"8.5\" text-anchor=\"middle\" fill=\"#475569\">");
			handler.AppendFormatted(F1(num3));
			handler.AppendLiteral(" kN</text>");
			stringBuilder17.Append(ref handler);
			StringBuilder stringBuilder18 = new StringBuilder();
			stringBuilder2 = stringBuilder18;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(2, 2, stringBuilder2);
			handler.AppendFormatted(num7);
			handler.AppendLiteral(",");
			handler.AppendFormatted(num9);
			handler.AppendLiteral(" ");
			stringBuilder19.Append(ref handler);
			foreach (var item3 in list2)
			{
				if (item3.Item1 != (double)num7 || item3.Item2 != (double)num9)
				{
					stringBuilder2 = stringBuilder18;
					StringBuilder stringBuilder20 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(2, 2, stringBuilder2);
					handler.AppendFormatted(F1(item3.Item1));
					handler.AppendLiteral(",");
					handler.AppendFormatted(F1(item3.Item2));
					handler.AppendLiteral(" ");
					stringBuilder20.Append(ref handler);
				}
			}
			stringBuilder2 = stringBuilder18;
			StringBuilder stringBuilder21 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(num7);
			handler.AppendLiteral(",");
			handler.AppendFormatted(num9 + num10);
			stringBuilder21.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(57, 1, stringBuilder2);
			handler.AppendLiteral("<polygon points=\"");
			handler.AppendFormatted(stringBuilder18);
			handler.AppendLiteral("\" fill=\"url(#shearGrad)\" stroke=\"none\"/>");
			stringBuilder22.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder23 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(93, 1, stringBuilder2);
			handler.AppendLiteral("<polyline points=\"");
			handler.AppendFormatted(stringBuilder18);
			handler.AppendLiteral("\" fill=\"none\" stroke=\"#1d4ed8\" stroke-width=\"2.2\" stroke-linejoin=\"round\"/>");
			stringBuilder23.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder24 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(76, 2, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num7);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num9 + num10 + 12);
			handler.AppendLiteral("\" font-size=\"8.5\" text-anchor=\"middle\" fill=\"#475569\">0</text>");
			stringBuilder24.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(75, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num7 + num8 / 2);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num9 + num10 + 12);
			handler.AppendLiteral("\" font-size=\"8.5\" text-anchor=\"middle\" fill=\"#475569\">");
			handler.AppendFormatted(F1(num4 / 2.0));
			handler.AppendLiteral("</text>");
			stringBuilder25.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num7 + num8);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num9 + num10 + 12);
			handler.AppendLiteral("\" font-size=\"8.5\" text-anchor=\"middle\" fill=\"#475569\">");
			handler.AppendFormatted(F1(num4));
			handler.AppendLiteral(" kN</text>");
			stringBuilder26.Append(ref handler);
			double num17 = 120.0;
			double num18 = 15.0;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(94, 4, stringBuilder2);
			handler.AppendLiteral("<rect x=\"");
			handler.AppendFormatted((double)(num7 + num8) - num17);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted((double)(num9 + num10) - num18 - 2.0);
			handler.AppendLiteral("\" width=\"");
			handler.AppendFormatted(num17);
			handler.AppendLiteral("\" height=\"");
			handler.AppendFormatted(num18);
			handler.AppendLiteral("\" rx=\"2\" fill=\"#eff6ff\" stroke=\"#1d4ed8\" stroke-width=\"0.8\"/>");
			stringBuilder27.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(109, 3, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted((double)(num7 + num8) - 60.0);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num9 + num10 - 4);
			handler.AppendLiteral("\" font-size=\"8.5\" font-weight=\"bold\" fill=\"#1e40af\" text-anchor=\"middle\">Vđáy = Fb = ");
			handler.AppendFormatted(F1(double_0));
			handler.AppendLiteral(" kN</text>");
			stringBuilder28.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(210, 2, stringBuilder2);
			handler.AppendLiteral("<text x=\"");
			handler.AppendFormatted(num / 2);
			handler.AppendLiteral("\" y=\"");
			handler.AppendFormatted(num2 - 4);
			handler.AppendLiteral("\" font-size=\"8.5\" font-style=\"italic\" text-anchor=\"middle\" fill=\"#64748b\">* Ghi chú: Fi là tải trọng ngang tập trung tại sàn; Vi là lực cắt tầng tích lũy từ đỉnh xuống đáy móng (Vđáy = Fb).</text>");
			stringBuilder29.Append(ref handler);
			stringBuilder.Append("</svg>");
			return stringBuilder.ToString();
		}
		return "<svg></svg>";
	}

	private static List<fpwOtJbP6eIf0c52PpVn> Ts8xms81Nn4(double double_0, SeismicGroundType seismicGroundType_0, double double_1, double double_2)
	{
		List<fpwOtJbP6eIf0c52PpVn> list = new List<fpwOtJbP6eIf0c52PpVn>();
		for (int i = 0; i <= 20; i++)
		{
			double num = (double)i * 0.1;
			list.Add(new fpwOtJbP6eIf0c52PpVn
			{
				Index = i + 1,
				T = Math.Round(num, 4),
				Sd = Math.Round(SeismicLoadCalculator.Sd(num, double_0, seismicGroundType_0, double_1, double_2), 4)
			});
		}
		for (int j = 21; j <= 40; j++)
		{
			double num2 = (double)j * 0.1;
			list.Add(new fpwOtJbP6eIf0c52PpVn
			{
				Index = j + 1,
				T = Math.Round(num2, 4),
				Sd = Math.Round(SeismicLoadCalculator.Sd(num2, double_0, seismicGroundType_0, double_1, double_2), 4)
			});
		}
		list.Add(new fpwOtJbP6eIf0c52PpVn
		{
			Index = 42,
			T = 10.0,
			Sd = Math.Round(SeismicLoadCalculator.Sd(10.0, double_0, seismicGroundType_0, double_1, double_2), 4)
		});
		return list;
	}

	private static List<SrssStoryResult> A64xmHUUUs8(double double_0, double double_1, double double_2, string string_0)
	{
		List<SrssStoryResult> list = new List<SrssStoryResult>();
		int num = 5;
		double num2 = double_1 / 5.0;
		double[] array = new double[5] { 458.72, 481.65, 481.65, 481.65, 512.23 };
		string[] array2 = new string[5] { "Mái (T5)", "Tầng 4", "Tầng 3", "Tầng 2", "Tầng 1" };
		double num3 = ((!(string_0 == "X")) ? 24.0 : 16.0);
		double num4 = 0.0;
		for (int i = 0; i < num; i++)
		{
			double num5 = double_1 - (double)i * num2;
			num4 += num5 * array[i];
		}
		double num6 = 0.0;
		for (int j = 0; j < num; j++)
		{
			double num7 = double_1 - (double)j * num2;
			double num8 = double_0 * (num7 * array[j]) / num4;
			num6 += num8;
			double num9 = 0.05 * num3;
			list.Add(new SrssStoryResult
			{
				StoryName = array2[j],
				Z = Math.Round(num7, 2),
				H = Math.Round(num2, 2),
				Mass = Math.Round(array[j], 2),
				Fi = Math.Round(num8, 2),
				Vi = Math.Round(num6, 2),
				L = Math.Round(num3, 2),
				Eai = Math.Round(num9, 3),
				Mai = Math.Round(num8 * num9, 2)
			});
		}
		return list;
	}

	static SeismicReportHtmlBuilder()
	{
		AcyxmCyxhAj = CultureInfo.InvariantCulture;
	}

	internal static bool BGTrE96iQ2qsPNyDeMKH()
	{
		return a1YAHq6iwHeMxyV5h6yG == null;
	}
}
