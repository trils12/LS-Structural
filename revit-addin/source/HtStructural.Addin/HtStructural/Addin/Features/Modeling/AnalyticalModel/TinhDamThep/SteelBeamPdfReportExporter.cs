using System;
using System.Globalization;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public static class SteelBeamPdfReportExporter
{
	private sealed class mxKCXBbBr7rDtifEXKgV
	{
		private const double Margin = 38.0;

		private readonly PdfDocument CQ8bBW64P3T;

		private readonly XFont MQRbB8snEvw = new XFont("Arial", 9.0, XFontStyleEx.Regular);

		private readonly XFont KBhbB5QWAhO = new XFont("Arial", 9.0, XFontStyleEx.Bold);

		private readonly XFont MjXbBudDofY = new XFont("Arial", 11.0, XFontStyleEx.Bold);

		private readonly XFont UnqbB1xfueB = new XFont("Arial", 14.0, XFontStyleEx.Bold);

		private PdfPage tw3bB7YN78O;

		private XGraphics D9ibBOmZslM;

		private double fKybBq9oVqH;

		internal static object ghYAxXfFuUTGUyVsgf51;

		private double ContentWidth => tw3bB7YN78O.Width.Point - 76.0;

		public mxKCXBbBr7rDtifEXKgV(PdfDocument pdfDocument_1)
		{
			CQ8bBW64P3T = pdfDocument_1;
			IEObBSEcu7D();
		}

		public void Title(string value)
		{
			Do3bBy5Nw3P(28.0);
			D9ibBOmZslM.DrawString(value, UnqbB1xfueB, XBrushes.DarkSlateGray, new XRect(38.0, fKybBq9oVqH, ContentWidth, 22.0), XStringFormats.TopCenter);
			fKybBq9oVqH += 28.0;
		}

		public void F9IbBXeqpct(string string_0)
		{
			XIabB0jvC9J(7.0);
			Do3bBy5Nw3P(22.0);
			D9ibBOmZslM.DrawRectangle(new XSolidBrush(XColor.FromArgb(231, 239, 248)), 38.0, fKybBq9oVqH, ContentWidth, 20.0);
			D9ibBOmZslM.DrawString(string_0, MjXbBudDofY, XBrushes.DarkSlateGray, new XRect(44.0, fKybBq9oVqH + 3.0, ContentWidth - 12.0, 15.0), XStringFormats.TopLeft);
			fKybBq9oVqH += 24.0;
		}

		public void Text(string value, bool bold = false)
		{
			oYtbBfCH96C(value ?? string.Empty, bold ? KBhbB5QWAhO : MQRbB8snEvw, XBrushes.Black, 13.0, 0.0);
		}

		public void Check(string title, string values, string note)
		{
			Do3bBy5Nw3P(54.0);
			double num = fKybBq9oVqH;
			oYtbBfCH96C(title, KBhbB5QWAhO, XBrushes.DarkSlateGray, 13.0, 5.0);
			oYtbBfCH96C(values, MQRbB8snEvw, XBrushes.Black, 12.0, 5.0);
			if (!string.IsNullOrWhiteSpace(note))
			{
				oYtbBfCH96C(note, MQRbB8snEvw, XBrushes.DimGray, 12.0, 5.0);
			}
			D9ibBOmZslM.DrawLine(new XPen(XColors.LightGray, 0.6), 38.0, fKybBq9oVqH + 2.0, 38.0 + ContentWidth, fKybBq9oVqH + 2.0);
			fKybBq9oVqH += 7.0;
			if (fKybBq9oVqH - num < 54.0)
			{
				fKybBq9oVqH = num + 54.0;
			}
		}

		public void XIabB0jvC9J(double double_1)
		{
			Do3bBy5Nw3P(double_1);
			fKybBq9oVqH += double_1;
		}

		public void eTHbB2iCv4u()
		{
			D9ibBOmZslM?.Dispose();
			D9ibBOmZslM = null;
			for (int i = 0; i < CQ8bBW64P3T.PageCount; i++)
			{
				PdfPage pdfPage = CQ8bBW64P3T.Pages[i];
				using XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage, XGraphicsPdfPageOptions.Append);
				xGraphics.DrawString($"Trang {i + 1}/{CQ8bBW64P3T.PageCount}", MQRbB8snEvw, XBrushes.DimGray, new XRect(38.0, pdfPage.Height.Point - 27.0, pdfPage.Width.Point - 76.0, 12.0), XStringFormats.TopRight);
			}
		}

		private void oYtbBfCH96C(string string_0, XFont xfont_3, XBrush xbrush_0, double double_1, double double_2)
		{
			string[] array = string_0.Replace("\r", string.Empty).Split('\n');
			foreach (string obj in array)
			{
				string text = string.Empty;
				string[] array2 = obj.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text2 in array2)
				{
					string text3 = ((text.Length != 0) ? (text + " " + text2) : text2);
					if (!(D9ibBOmZslM.MeasureString(text3, xfont_3).Width > ContentWidth - double_2) || text.Length == 0)
					{
						text = text3;
						continue;
					}
					ibnbBImEae6(text, xfont_3, xbrush_0, double_1, double_2);
					text = text2;
				}
				ibnbBImEae6(text, xfont_3, xbrush_0, double_1, double_2);
			}
		}

		private void ibnbBImEae6(string string_0, XFont xfont_3, XBrush xbrush_0, double double_1, double double_2)
		{
			Do3bBy5Nw3P(double_1);
			D9ibBOmZslM.DrawString(string_0, xfont_3, xbrush_0, new XRect(38.0 + double_2, fKybBq9oVqH, ContentWidth - double_2, double_1), XStringFormats.TopLeft);
			fKybBq9oVqH += double_1;
		}

		private void Do3bBy5Nw3P(double double_1)
		{
			if (tw3bB7YN78O == null || fKybBq9oVqH + double_1 > tw3bB7YN78O.Height.Point - 38.0)
			{
				IEObBSEcu7D();
			}
		}

		private void IEObBSEcu7D()
		{
			D9ibBOmZslM?.Dispose();
			tw3bB7YN78O = CQ8bBW64P3T.AddPage();
			tw3bB7YN78O.Size = PageSize.A4;
			D9ibBOmZslM = XGraphics.FromPdfPage(tw3bB7YN78O);
			fKybBq9oVqH = 38.0;
		}

		internal static bool w9oDMsfF1mtNHNEACPXx()
		{
			return ghYAxXfFuUTGUyVsgf51 == null;
		}
	}

	internal static object HNBotg6PHTGOY25CSfOH;

	public static void Save(string filePath, SteelBeamItem item)
	{
		if (item?.Result == null)
		{
			throw new ArgumentException("Chưa có kết quả kiểm toán.", "item");
		}
		using PdfDocument pdfDocument = new PdfDocument();
		pdfDocument.Info.Title = "Kiểm toán dầm thép theo TCVN 5575:2024";
		pdfDocument.Info.Subject = item.Input.BeamName;
		mxKCXBbBr7rDtifEXKgV mxKCXBbBr7rDtifEXKgV2 = new mxKCXBbBr7rDtifEXKgV(pdfDocument);
		mxKCXBbBr7rDtifEXKgV2.Title("KIỂM TOÁN DẦM THÉP THEO TCVN 5575:2024");
		mxKCXBbBr7rDtifEXKgV2.Text("Cấu kiện: " + item.Input.BeamName, bold: true);
		mxKCXBbBr7rDtifEXKgV2.Text("Kết luận: " + item.Result.OverallText, bold: true);
		mxKCXBbBr7rDtifEXKgV2.XIabB0jvC9J(5.0);
		SteelBeamInput input = item.Input;
		SteelBeamSectionProperties section = item.Result.Section;
		mxKCXBbBr7rDtifEXKgV2.F9IbBXeqpct("Dữ liệu đầu vào");
		mxKCXBbBr7rDtifEXKgV2.Text($"Tiết diện {((input.SectionKind == SteelBeamSectionKind.Welded) ? "tổ hợp hàn" : "cán nóng")}: h={input.HeightMm:F1} mm; bf={input.FlangeWidthMm:F1} mm; tw={input.WebThicknessMm:F1} mm; tf={input.FlangeThicknessMm:F1} mm");
		mxKCXBbBr7rDtifEXKgV2.Text($"L={input.SpanM:F3} m; Lef={input.EffectiveLengthM:F3} m; fy={input.FyMpa:F1} MPa; E={input.ElasticModulusMpa:F0} MPa; γm={input.GammaM:F3}; γc={input.GammaC:F3}");
		mxKCXBbBr7rDtifEXKgV2.Text($"N={input.AxialForceKn:F2} kN; V={input.ShearForceKn:F2} kN; Mx={input.MajorMomentKnm:F2} kNm; My={input.MinorMomentKnm:F2} kNm; B={input.BimomentKnm2:F3} kNm²");
		mxKCXBbBr7rDtifEXKgV2.F9IbBXeqpct("Đặc trưng tiết diện");
		mxKCXBbBr7rDtifEXKgV2.Text($"A={section.AreaMm2:F1} mm²; Ix={section.IxMm4:F1} mm⁴; Iy={section.IyMm4:F1} mm⁴");
		mxKCXBbBr7rDtifEXKgV2.Text($"Wx={section.WxMm3:F1} mm³; Wy={section.WyMm3:F1} mm³; It={section.TorsionConstantMm4:F1} mm⁴; Iw={section.WarpingConstantMm6:F1} mm⁶");
		mxKCXBbBr7rDtifEXKgV2.F9IbBXeqpct("Kết quả kiểm tra");
		foreach (SteelBeamCheckItem check in item.Result.Checks)
		{
			string value = (check.Ratio.HasValue ? check.Ratio.Value.ToString("F3", CultureInfo.InvariantCulture) : "-");
			mxKCXBbBr7rDtifEXKgV2.Check(check.Name + " - " + check.StatusText, $"{check.Clause}; tỷ số={value}; {check.Demand}; {check.Capacity}", check.Note);
		}
		if (item.Result.Warnings.Count > 0)
		{
			mxKCXBbBr7rDtifEXKgV2.F9IbBXeqpct("Cảnh báo");
			foreach (string warning in item.Result.Warnings)
			{
				mxKCXBbBr7rDtifEXKgV2.Text("• " + warning);
			}
		}
		mxKCXBbBr7rDtifEXKgV2.XIabB0jvC9J(8.0);
		mxKCXBbBr7rDtifEXKgV2.Text("Báo cáo hỗ trợ kiểm tra kỹ thuật. Kỹ sư chịu trách nhiệm xác nhận mô hình, nội lực, điều kiện liên kết và phạm vi áp dụng tiêu chuẩn.");
		mxKCXBbBr7rDtifEXKgV2.eTHbB2iCv4u();
		pdfDocument.Save(filePath);
	}

	internal static bool kRMcN56PUvpQQqpq9re7()
	{
		return HNBotg6PHTGOY25CSfOH == null;
	}
}
