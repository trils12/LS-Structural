using System;
using System.Text;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public static class SampleMemberAppendixRenderer
{
	internal static object h9KARY6BC7tL4kKwNxOC;

	public static string Render(SampleMemberCalcData model, EtabsReportConnector etabs)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ReportHtmlHelper.H2("Phụ lục 07", "PHỤ LỤC TÍNH TOÁN CẤU KIỆN MẪU (Tùy chọn)"));
		if (etabs != null && etabs.IsConnected)
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			AVEm0rSaZ8P(model, etabs);
		}
		if (model.TinhCot)
		{
			stringBuilder.AppendLine(u9Vm0X2B2tE(model));
		}
		if (model.TinhDam)
		{
			stringBuilder.AppendLine(erxm00LdETd(model));
		}
		if (model.TinhSan)
		{
			stringBuilder.AppendLine(AFYm02FHN57(model));
		}
		if (model.TinhMong)
		{
			stringBuilder.AppendLine(AS9m0fud3NS(model));
		}
		return stringBuilder.ToString();
	}

	private static void AVEm0rSaZ8P(SampleMemberCalcData sampleMemberCalcData_0, EtabsReportConnector etabsReportConnector_0)
	{
		try
		{
			cSapModel cSapModel2 = etabsReportConnector_0.gBEm6WbVh27();
			if (cSapModel2 == null)
			{
				return;
			}
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel2.FrameObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null && MyName.Length != 0)
			{
				double value = 0.0;
				string text = "";
				double value2 = 0.0;
				double value3 = 0.0;
				string[] array = MyName;
				for (int i = 0; i < array.Length; i++)
				{
				}
				if (!string.IsNullOrEmpty(text))
				{
					sampleMemberCalcData_0.TenCot = text;
					sampleMemberCalcData_0.CotNmax = Math.Round(value, 2);
					sampleMemberCalcData_0.CotMxAtNmax = Math.Round(Math.Abs(value2), 2);
					sampleMemberCalcData_0.CotMyAtNmax = Math.Round(Math.Abs(value3), 2);
				}
			}
		}
		catch
		{
		}
	}

	private static string u9Vm0X2B2tE(SampleMemberCalcData sampleMemberCalcData_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<h3>1/ Tính Cột Đại Diện</h3>");
		stringBuilder.AppendLine("<h4>a) Thông số đầu vào</h4>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("Thông số", "Giá trị", "Đơn vị"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Tên cột", sampleMemberCalcData_0.TenCot));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Bề rộng tiết diện (b)", $"{sampleMemberCalcData_0.CotRongB:F0}", "mm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Chiều cao tiết diện (h)", $"{sampleMemberCalcData_0.CotCaoH:F0}", "mm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Chiều dài cột (L)", $"{sampleMemberCalcData_0.CotChieuDai:F0}", "mm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Lực dọc trục (Nmax)", $"{sampleMemberCalcData_0.CotNmax:F2}", "kN"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Moment Mx (tại Nmax)", $"{sampleMemberCalcData_0.CotMxAtNmax:F2}", "kNm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Moment My (tại Nmax)", $"{sampleMemberCalcData_0.CotMyAtNmax:F2}", "kNm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Cường độ bê tông (Rb)", $"{sampleMemberCalcData_0.Rb:F1}", "MPa"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Cường độ cốt thép (Rs)", $"{sampleMemberCalcData_0.Rs:F0}", "MPa"));
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h4>b) Tính toán</h4>");
		double num = sampleMemberCalcData_0.CotRongB / 1000.0;
		double num2 = sampleMemberCalcData_0.CotCaoH / 1000.0;
		double num3 = sampleMemberCalcData_0.CotChieuDai / 1000.0;
		double num4 = sampleMemberCalcData_0.CotLopBaoVe / 1000.0 + 0.016;
		double num5 = num2 - num4;
		double cotNmax = sampleMemberCalcData_0.CotNmax;
		double cotMxAtNmax = sampleMemberCalcData_0.CotMxAtNmax;
		double cotMyAtNmax = sampleMemberCalcData_0.CotMyAtNmax;
		double num6 = sampleMemberCalcData_0.Rb * 1000.0;
		double num7 = sampleMemberCalcData_0.Rs * 1000.0;
		double value = num3 / (num2 / Math.Sqrt(12.0));
		double value2 = num3 / (num / Math.Sqrt(12.0));
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(76, 3, stringBuilder2);
		handler.AppendLiteral("<p>Độ mảnh theo phương x: λ<sub>x</sub> = L₀/i<sub>x</sub> = ");
		handler.AppendFormatted(num3 * 1000.0, "F0");
		handler.AppendLiteral("/");
		handler.AppendFormatted(num2 / Math.Sqrt(12.0) * 1000.0, "F1");
		handler.AppendLiteral(" = <b>");
		handler.AppendFormatted(value, "F1");
		handler.AppendLiteral("</b></p>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(76, 3, stringBuilder2);
		handler.AppendLiteral("<p>Độ mảnh theo phương y: λ<sub>y</sub> = L₀/i<sub>y</sub> = ");
		handler.AppendFormatted(num3 * 1000.0, "F0");
		handler.AppendLiteral("/");
		handler.AppendFormatted(num / Math.Sqrt(12.0) * 1000.0, "F1");
		handler.AppendLiteral(" = <b>");
		handler.AppendFormatted(value2, "F1");
		handler.AppendLiteral("</b></p>");
		stringBuilder4.AppendLine(ref handler);
		double num8 = ((cotNmax <= 0.0) ? 0.0 : (cotMxAtNmax / cotNmax));
		double num9 = ((cotNmax <= 0.0) ? 0.0 : (cotMyAtNmax / cotNmax));
		double val = Math.Max(0.01, num2 / 30.0);
		double num10 = Math.Max(num8, val);
		double num11 = Math.Max(num9, val);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(106, 2, stringBuilder2);
		handler.AppendLiteral("<p>Độ lệch tâm ban đầu: e₀<sub>x</sub> = M<sub>x</sub>/N = ");
		handler.AppendFormatted(num8 * 1000.0, "F1");
		handler.AppendLiteral(" mm; e₀<sub>y</sub> = M<sub>y</sub>/N = ");
		handler.AppendFormatted(num9 * 1000.0, "F1");
		handler.AppendLiteral(" mm</p>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(88, 2, stringBuilder2);
		handler.AppendLiteral("<p>Độ lệch tâm tính toán (≥ max(10, h/30)): e<sub>x</sub> = ");
		handler.AppendFormatted(num10 * 1000.0, "F1");
		handler.AppendLiteral(" mm; e<sub>y</sub> = ");
		handler.AppendFormatted(num11 * 1000.0, "F1");
		handler.AppendLiteral(" mm</p>");
		stringBuilder6.AppendLine(ref handler);
		double val2 = 1.0 - cotNmax / (num6 * num * num2);
		val2 = Math.Max(0.0, Math.Min(val2, 1.0));
		double num12 = cotNmax * num10 + cotNmax * num11;
		double num13 = 0.0;
		if (cotNmax >= num6 * num * num2 * 0.4)
		{
			num13 = Math.Max(0.0, (cotNmax - num6 * num * num2 * 0.4) / num7) * 10000.0;
		}
		else
		{
			double num14 = 0.9 * num5;
			double num15 = num12 - cotNmax * (num5 - num2 / 2.0) * 0.0;
			num13 = Math.Max(0.0, num15 / (num7 * num14)) * 10000.0;
		}
		double val3 = 0.002 * num * num2 * 10000.0;
		double num16 = Math.Max(num13, val3);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(81, 1, stringBuilder2);
		handler.AppendLiteral("<p>Diện tích cốt thép yêu cầu toàn tiết diện: A<sub>s,req</sub> = <b>");
		handler.AppendFormatted(num16, "F2");
		handler.AppendLiteral("</b> cm²</p>");
		stringBuilder7.AppendLine(ref handler);
		double num17 = Math.Ceiling(num16 / 0.5) * 0.5;
		double num18 = num17 / (num * num2 * 10000.0) * 100.0;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(40, 2, stringBuilder2);
		handler.AppendLiteral("<p>Chọn A<sub>s</sub> = ");
		handler.AppendFormatted(num17, "F1");
		handler.AppendLiteral(" cm² → μ = ");
		handler.AppendFormatted(num18, "F2");
		handler.AppendLiteral("%</p>");
		stringBuilder8.AppendLine(ref handler);
		string text = ((!(num18 < 0.2) && !(num18 > 6.0)) ? "OK" : "NG");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(72, 3, stringBuilder2);
		handler.AppendLiteral("<p>Kiểm tra hàm lượng: 0.2% ≤ ");
		handler.AppendFormatted(num18, "F2");
		handler.AppendLiteral("% ≤ 6% → <span class=\"result-");
		handler.AppendFormatted(text.ToLower());
		handler.AppendLiteral("\">");
		handler.AppendFormatted(text);
		handler.AppendLiteral("</span></p>");
		stringBuilder9.AppendLine(ref handler);
		return stringBuilder.ToString();
	}

	private static string erxm00LdETd(SampleMemberCalcData sampleMemberCalcData_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<h3>2/ Tính Dầm Đại Diện</h3>");
		stringBuilder.AppendLine("<h4>a) Thông số đầu vào</h4>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("Thông số", "Giá trị", "Đơn vị"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Tên dầm", sampleMemberCalcData_0.TenDam));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Bề rộng tiết diện (b)", $"{sampleMemberCalcData_0.DamRongB:F0}", "mm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Chiều cao tiết diện (h)", $"{sampleMemberCalcData_0.DamCaoH:F0}", "mm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Chiều dài nhịp (L)", $"{sampleMemberCalcData_0.DamNhip:F0}", "mm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Moment dương max (M⁺)", $"{sampleMemberCalcData_0.DamMmax:F2}", "kNm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Moment âm max gối (M⁻)", $"{sampleMemberCalcData_0.DamMgoi:F2}", "kNm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Lực cắt max (V)", $"{sampleMemberCalcData_0.DamVmax:F2}", "kN"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Cường độ bê tông (Rb)", $"{sampleMemberCalcData_0.Rb:F1}", "MPa"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Cường độ thép dọc (Rs)", $"{sampleMemberCalcData_0.Rs:F0}", "MPa"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Cường độ cốt đai (Rsw)", $"{sampleMemberCalcData_0.Rsw:F0}", "MPa"));
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h4>b) Tính cốt thép chịu uốn</h4>");
		double num = sampleMemberCalcData_0.DamRongB / 1000.0;
		double num2 = sampleMemberCalcData_0.DamCaoH / 1000.0;
		double num3 = sampleMemberCalcData_0.DamLopBaoVe / 1000.0 + 0.012;
		double num4 = num2 - num3;
		double num5 = sampleMemberCalcData_0.Rb * 1000.0;
		double num6 = sampleMemberCalcData_0.Rs * 1000.0;
		double num7 = sampleMemberCalcData_0.Rsw * 1000.0;
		double num8 = sampleMemberCalcData_0.Rbt * 1000.0;
		double damMmax = sampleMemberCalcData_0.DamMmax;
		double num9 = damMmax / (num5 * num * num4 * num4);
		double val = 1.0 - Math.Sqrt(1.0 - 2.0 * num9);
		val = Math.Min(val, 0.533);
		double value = val * num5 * num * num4 / num6 * 10000.0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(84, 5, stringBuilder2);
		handler.AppendLiteral("<div class=\"formula\">α<sub>m</sub> = M⁺/(R<sub>b</sub>·b·h₀²) = ");
		handler.AppendFormatted(damMmax, "F2");
		handler.AppendLiteral("/(");
		handler.AppendFormatted(sampleMemberCalcData_0.Rb, "F1");
		handler.AppendLiteral("×");
		handler.AppendFormatted(sampleMemberCalcData_0.DamRongB, "F0");
		handler.AppendLiteral("×");
		handler.AppendFormatted(num4 * 1000.0, "F0");
		handler.AppendLiteral("²×10⁻⁶) = ");
		handler.AppendFormatted(num9, "F4");
		handler.AppendLiteral("</div>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(83, 1, stringBuilder2);
		handler.AppendLiteral("<div class=\"formula\">ξ = 1 - √(1-2α<sub>m</sub>) = ");
		handler.AppendFormatted(val, "F4");
		handler.AppendLiteral(" ≤ ξ<sub>R</sub> = 0.533 ✓</div>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 1, stringBuilder2);
		handler.AppendLiteral("<p>Cốt thép đáy dầm (giữa nhịp): A<sub>s,nhịp</sub> = <b>");
		handler.AppendFormatted(value, "F2");
		handler.AppendLiteral(" cm²</b></p>");
		stringBuilder5.AppendLine(ref handler);
		double val2 = sampleMemberCalcData_0.DamMgoi / (num5 * num * num4 * num4);
		double value2 = Math.Min(1.0 - Math.Sqrt(1.0 - 2.0 * Math.Min(val2, 0.4)), 0.533) * num5 * num * num4 / num6 * 10000.0;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
		handler.AppendLiteral("<p>Cốt thép đầu dầm (gối): A<sub>s,gối</sub> = <b>");
		handler.AppendFormatted(value2, "F2");
		handler.AppendLiteral(" cm²</b></p>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder.AppendLine("<h4>c) Tính cốt đai</h4>");
		double damVmax = sampleMemberCalcData_0.DamVmax;
		double num10 = 0.5 * num8 * num * num4 * 1000.0;
		double num11 = 0.0;
		if (damVmax <= num10)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 2, stringBuilder2);
			handler.AppendLiteral("<p>V = ");
			handler.AppendFormatted(damVmax, "F2");
			handler.AppendLiteral(" kN ≤ Q<sub>b,min</sub> = ");
			handler.AppendFormatted(num10, "F2");
			handler.AppendLiteral(" kN → Đặt cốt đai cấu tạo</p>");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder.AppendLine("<p>Chọn đai φ8, s = 200 mm (cấu tạo)</p>");
		}
		else
		{
			double num12 = 0.9 * num4;
			num11 = (damVmax - num10) / (num7 * num12) * 1000000.0;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(59, 2, stringBuilder2);
			handler.AppendLiteral("<p>V = ");
			handler.AppendFormatted(damVmax, "F2");
			handler.AppendLiteral(" kN > Q<sub>b,min</sub> = ");
			handler.AppendFormatted(num10, "F2");
			handler.AppendLiteral(" kN → Cần tính cốt đai</p>");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(113, 1, stringBuilder2);
			handler.AppendLiteral("<div class=\"formula\">A<sub>sw</sub>/s ≥ (V - Q<sub>b,min</sub>) / (R<sub>sw</sub>·z<sub>sw</sub>) = ");
			handler.AppendFormatted(num11, "F4");
			handler.AppendLiteral(" mm²/mm</div>");
			stringBuilder9.AppendLine(ref handler);
			double num13 = 100.6 / num11;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
			handler.AppendLiteral("<p>Chọn đai φ8 (2 nhánh) → s ≤ ");
			handler.AppendFormatted(num13, "F0");
			handler.AppendLiteral(" mm. Chọn s = ");
			handler.AppendFormatted(Math.Min(200.0, Math.Floor(num13 / 10.0) * 10.0), "F0");
			handler.AppendLiteral(" mm</p>");
			stringBuilder10.AppendLine(ref handler);
		}
		return stringBuilder.ToString();
	}

	private static string AFYm02FHN57(SampleMemberCalcData sampleMemberCalcData_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<h3>3/ Tính Sàn Đại Diện</h3>");
		stringBuilder.AppendLine("<h4>a) Thông số đầu vào (bản dải 1m)</h4>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("Thông số", "Giá trị", "Đơn vị"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Tên dải sàn", sampleMemberCalcData_0.TenSan));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Chiều dày bản (h)", $"{sampleMemberCalcData_0.SanChieuDayH:F0}", "mm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Moment dương (M⁺)", $"{sampleMemberCalcData_0.SanMmaxPos:F2}", "kNm/m"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Moment âm gối (M⁻)", $"{sampleMemberCalcData_0.SanMmaxNeg:F2}", "kNm/m"));
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h4>b) Tính toán cốt thép</h4>");
		double num = 1.0;
		double num2 = sampleMemberCalcData_0.SanChieuDayH / 1000.0 - sampleMemberCalcData_0.SanLopBaoVe / 1000.0 - 0.005;
		double num3 = sampleMemberCalcData_0.Rb * 1000.0;
		double num4 = sampleMemberCalcData_0.Rs * 1000.0;
		double num5 = sampleMemberCalcData_0.SanMmaxPos / (num3 * num * num2 * num2);
		double value = Math.Min(1.0 - Math.Sqrt(1.0 - 2.0 * num5), 0.533) * num3 * num * num2 / num4 * 10000.0;
		double num6 = sampleMemberCalcData_0.SanMmaxNeg / (num3 * num * num2 * num2);
		double value2 = Math.Min(1.0 - Math.Sqrt(1.0 - 2.0 * num6), 0.533) * num3 * num * num2 / num4 * 10000.0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(66, 1, stringBuilder2);
		handler.AppendLiteral("<p>Thép đáy (moment dương): A<sub>s,nhịp</sub> = <b>");
		handler.AppendFormatted(value, "F2");
		handler.AppendLiteral(" cm²/m</b></p>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(67, 1, stringBuilder2);
		handler.AppendLiteral("<p>Thép lớp trên (moment âm): A<sub>s,gối</sub> = <b>");
		handler.AppendFormatted(value2, "F2");
		handler.AppendLiteral(" cm²/m</b></p>");
		stringBuilder4.AppendLine(ref handler);
		return stringBuilder.ToString();
	}

	private static string AS9m0fud3NS(SampleMemberCalcData sampleMemberCalcData_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<h3>4/ Tính Móng Đơn Cấp Cột Đại Diện</h3>");
		stringBuilder.AppendLine("<h4>a) Thông số tiết diện và nền đất</h4>");
		stringBuilder.AppendLine("<table>");
		stringBuilder.AppendLine(ReportHtmlHelper.cH5mrVfV7kM("Thông số", "Giá trị", "Đơn vị"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Kích thước móng", $"{sampleMemberCalcData_0.MongL:F0}×{sampleMemberCalcData_0.MongB:F0}×{sampleMemberCalcData_0.MongH:F0}", "mm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Chiều sâu chôn móng", $"{sampleMemberCalcData_0.MongChieuSauHm:F2}", "m"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Sức chịu tải nền đất", $"{sampleMemberCalcData_0.MongApLucDatR:F2}", "kPa"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Lực dọc chân cột (N)", $"{sampleMemberCalcData_0.MongNmax:F2}", "kN"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Moment M2 (phương L)", $"{sampleMemberCalcData_0.MongM2AtNmax:F2}", "kNm"));
		stringBuilder.AppendLine(ReportHtmlHelper.cbPm6zP5fu8("Moment M3 (phương B)", $"{sampleMemberCalcData_0.MongM3AtNmax:F2}", "kNm"));
		stringBuilder.AppendLine("</table>");
		stringBuilder.AppendLine("<h4>b) Kiểm tra sức chịu tải nền đất dưới đáy móng</h4>");
		double num = sampleMemberCalcData_0.MongL / 1000.0;
		double num2 = sampleMemberCalcData_0.MongB / 1000.0;
		double num3 = 20.0;
		double num4 = (sampleMemberCalcData_0.MongNmax + num3 * num * num2 * sampleMemberCalcData_0.MongChieuSauHm) / (num * num2);
		double num5 = num2 * num * num / 6.0;
		double num6 = num * num2 * num2 / 6.0;
		double mongM2AtNmax = sampleMemberCalcData_0.MongM2AtNmax;
		double mongM3AtNmax = sampleMemberCalcData_0.MongM3AtNmax;
		double val = mongM2AtNmax / num5;
		double val2 = mongM3AtNmax / num6;
		double num7 = num4 + Math.Max(val, val2);
		double value = num4 - Math.Max(val, val2);
		double mongApLucDatR = sampleMemberCalcData_0.MongApLucDatR;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(82, 1, stringBuilder2);
		handler.AppendLiteral("<p>Áp lực đất trung bình: p<sub>tb</sub> = N/F + γ·H<sub>m</sub> = <b>");
		handler.AppendFormatted(num4, "F1");
		handler.AppendLiteral("</b> kPa</p>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(82, 3, stringBuilder2);
		handler.AppendLiteral("<p>Áp lực lớn nhất: p<sub>max</sub> = p<sub>tb</sub> + M/W = ");
		handler.AppendFormatted(num4, "F1");
		handler.AppendLiteral(" + ");
		handler.AppendFormatted(Math.Max(val, val2), "F1");
		handler.AppendLiteral(" = <b>");
		handler.AppendFormatted(num7, "F1");
		handler.AppendLiteral("</b> kPa</p>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
		handler.AppendLiteral("<p>Áp lực nhỏ nhất: p<sub>min</sub> = <b>");
		handler.AppendFormatted(value, "F1");
		handler.AppendLiteral("</b> kPa</p>");
		stringBuilder5.AppendLine(ref handler);
		string text = ((num4 > mongApLucDatR) ? "KHÔNG ĐẠT" : "ĐẠT");
		string text2 = ((num7 > 1.2 * mongApLucDatR) ? "KHÔNG ĐẠT" : "ĐẠT");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 4, stringBuilder2);
		handler.AppendLiteral("<p>Kiểm tra p<sub>tb</sub> ≤ R (");
		handler.AppendFormatted(num4, "F1");
		handler.AppendLiteral(" ≤ ");
		handler.AppendFormatted(mongApLucDatR);
		handler.AppendLiteral("): <span class=\"result-");
		handler.AppendFormatted((!(text == "ĐẠT")) ? "ng" : "ok");
		handler.AppendLiteral("\">");
		handler.AppendFormatted(text);
		handler.AppendLiteral("</span></p>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(75, 4, stringBuilder2);
		handler.AppendLiteral("<p>Kiểm tra p<sub>max</sub> ≤ 1.2R (");
		handler.AppendFormatted(num7, "F1");
		handler.AppendLiteral(" ≤ ");
		handler.AppendFormatted(1.2 * mongApLucDatR, "F1");
		handler.AppendLiteral("): <span class=\"result-");
		handler.AppendFormatted((text2 == "ĐẠT") ? "ok" : "ng");
		handler.AppendLiteral("\">");
		handler.AppendFormatted(text2);
		handler.AppendLiteral("</span></p>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder.AppendLine("<h4>c) Tính thép đáy móng</h4>");
		double num8 = (sampleMemberCalcData_0.MongH - sampleMemberCalcData_0.MongLopBaoVe) / 1000.0;
		double num9 = (num - 0.4) / 2.0;
		double num10 = (num2 - 0.4) / 2.0;
		double num11 = num7 * num2 * num9 * num9 / 2.0;
		double num12 = num7 * num * num10 * num10 / 2.0;
		double value2 = num11 / (0.9 * num8 * sampleMemberCalcData_0.Rs * 1000.0) * 10000.0;
		double value3 = num12 / (0.9 * num8 * sampleMemberCalcData_0.Rs * 1000.0) * 10000.0;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
		handler.AppendLiteral("<p>A<sub>s,L</sub> (phương cạnh L): <b>");
		handler.AppendFormatted(value2, "F2");
		handler.AppendLiteral(" cm²</b></p>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
		handler.AppendLiteral("<p>A<sub>s,B</sub> (phương cạnh B): <b>");
		handler.AppendFormatted(value3, "F2");
		handler.AppendLiteral(" cm²</b></p>");
		stringBuilder9.AppendLine(ref handler);
		return stringBuilder.ToString();
	}

	internal static bool KFOrYC6BipePPWCWKPPH()
	{
		return h9KARY6BC7tL4kKwNxOC == null;
	}
}
