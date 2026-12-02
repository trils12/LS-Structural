using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public static class FinPlateReportBuilder
{
	private static object kJxVYN69bJL1Cc6YXKhk;

	private static string E(object s)
	{
		return WebUtility.HtmlEncode((string?)(s ?? ""));
	}

	private static string F(double v)
	{
		return v.ToString("0.###", CultureInfo.InvariantCulture);
	}

	public static string hyJxB4nFcQ3(FinPlateDesignResult finPlateDesignResult_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("LIÊN KẾT FIN PLATE — " + finPlateDesignResult_0.Input.ConnectionId);
		stringBuilder.AppendLine("Kết luận: " + finPlateDesignResult_0.State);
		foreach (FinPlateCheckItem check in finPlateDesignResult_0.Checks)
		{
			stringBuilder.AppendLine(check.Combo + " | " + check.Name + "\n" + check.Formula + "\n" + check.Substitution + " | " + check.State + "\n" + check.Reference);
		}
		return stringBuilder.ToString();
	}

	private static string T8YxBosg5BE(double double_0, double double_1, double double_2, string string_0, string string_1, double double_3 = 1.2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<polygon points='");
		StringBuilder stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler;
		for (int i = 0; i < 6; i++)
		{
			double num = Math.PI / 6.0 + (double)i * Math.PI / 3.0;
			double v = double_0 + double_2 * Math.Cos(num);
			double v2 = double_1 + double_2 * Math.Sin(num);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(2, 2, stringBuilder2);
			handler.AppendFormatted(F(v));
			handler.AppendLiteral(",");
			handler.AppendFormatted(F(v2));
			handler.AppendLiteral(" ");
			stringBuilder3.Append(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 3, stringBuilder2);
		handler.AppendLiteral("' fill='");
		handler.AppendFormatted(string_1);
		handler.AppendLiteral("' stroke='");
		handler.AppendFormatted(string_0);
		handler.AppendLiteral("' stroke-width='");
		handler.AppendFormatted(F(double_3));
		handler.AppendLiteral("'/>");
		stringBuilder4.Append(ref handler);
		double num2 = Math.Max(2.5, double_2 * 0.55);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(70, 4, stringBuilder2);
		handler.AppendLiteral("<circle cx='");
		handler.AppendFormatted(F(double_0));
		handler.AppendLiteral("' cy='");
		handler.AppendFormatted(F(double_1));
		handler.AppendLiteral("' r='");
		handler.AppendFormatted(F(num2));
		handler.AppendLiteral("' fill='#ffffff' stroke='");
		handler.AppendFormatted(string_0);
		handler.AppendLiteral("' stroke-width='0.8'/>");
		stringBuilder5.Append(ref handler);
		double num3 = num2 * 0.7;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 5, stringBuilder2);
		handler.AppendLiteral("<line x1='");
		handler.AppendFormatted(F(double_0 - num3));
		handler.AppendLiteral("' y1='");
		handler.AppendFormatted(F(double_1));
		handler.AppendLiteral("' x2='");
		handler.AppendFormatted(F(double_0 + num3));
		handler.AppendLiteral("' y2='");
		handler.AppendFormatted(F(double_1));
		handler.AppendLiteral("' stroke='");
		handler.AppendFormatted(string_0);
		handler.AppendLiteral("' stroke-width='0.8'/>");
		stringBuilder6.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 5, stringBuilder2);
		handler.AppendLiteral("<line x1='");
		handler.AppendFormatted(F(double_0));
		handler.AppendLiteral("' y1='");
		handler.AppendFormatted(F(double_1 - num3));
		handler.AppendLiteral("' x2='");
		handler.AppendFormatted(F(double_0));
		handler.AppendLiteral("' y2='");
		handler.AppendFormatted(F(double_1 + num3));
		handler.AppendLiteral("' stroke='");
		handler.AppendFormatted(string_0);
		handler.AppendLiteral("' stroke-width='0.8'/>");
		stringBuilder7.Append(ref handler);
		return stringBuilder.ToString();
	}

	private static string AG0xBkna3R8(double double_0, double double_1, double double_2, object object_1, string string_0 = "#475569", double double_3 = 0.0, double double_4 = 0.0, bool bool_0 = true)
	{
		if (Math.Abs(double_2 - double_1) >= 0.0001)
		{
			double num = Math.Min(double_1, double_2);
			double num2 = Math.Max(double_1, double_2);
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(60, 5, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(num));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(double_0));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(num2));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(double_0));
			handler.AppendLiteral("' stroke='");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("' stroke-width='0.8'/>");
			stringBuilder3.Append(ref handler);
			double num3 = 3.5;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(60, 5, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(num - num3));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(double_0 + num3));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(num + num3));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(double_0 - num3));
			handler.AppendLiteral("' stroke='");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("' stroke-width='1.2'/>");
			stringBuilder4.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(60, 5, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(num2 - num3));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(double_0 + num3));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(num2 + num3));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(double_0 - num3));
			handler.AppendLiteral("' stroke='");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("' stroke-width='1.2'/>");
			stringBuilder5.Append(ref handler);
			if (bool_0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(83, 5, stringBuilder2);
				handler.AppendLiteral("<line x1='");
				handler.AppendFormatted(F(num));
				handler.AppendLiteral("' y1='");
				handler.AppendFormatted(F(double_3));
				handler.AppendLiteral("' x2='");
				handler.AppendFormatted(F(num));
				handler.AppendLiteral("' y2='");
				handler.AppendFormatted(F(double_0 + (double)((double_0 <= double_3) ? (-3) : 3)));
				handler.AppendLiteral("' stroke='");
				handler.AppendFormatted(string_0);
				handler.AppendLiteral("' stroke-width='0.6' stroke-dasharray='2,2'/>");
				stringBuilder6.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(83, 5, stringBuilder2);
				handler.AppendLiteral("<line x1='");
				handler.AppendFormatted(F(num2));
				handler.AppendLiteral("' y1='");
				handler.AppendFormatted(F(double_4));
				handler.AppendLiteral("' x2='");
				handler.AppendFormatted(F(num2));
				handler.AppendLiteral("' y2='");
				handler.AppendFormatted(F(double_0 + (double)((double_0 <= double_4) ? (-3) : 3)));
				handler.AppendLiteral("' stroke='");
				handler.AppendFormatted(string_0);
				handler.AppendLiteral("' stroke-width='0.6' stroke-dasharray='2,2'/>");
				stringBuilder7.Append(ref handler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(84, 4, stringBuilder2);
			handler.AppendLiteral("<text x='");
			handler.AppendFormatted(F((num + num2) / 2.0));
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(F(double_0 - 3.0));
			handler.AppendLiteral("' font-size='9' text-anchor='middle' fill='");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("' font-weight='600'>");
			handler.AppendFormatted(E(object_1));
			handler.AppendLiteral("</text>");
			stringBuilder8.Append(ref handler);
			return stringBuilder.ToString();
		}
		return "";
	}

	private static string tSNxBAjD5Dx(double double_0, double double_1, double double_2, object object_1, string string_0 = "#475569", double double_3 = 0.0, double double_4 = 0.0, bool bool_0 = true)
	{
		if (Math.Abs(double_2 - double_1) >= 0.0001)
		{
			double num = Math.Min(double_1, double_2);
			double num2 = Math.Max(double_1, double_2);
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(60, 5, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(double_0));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(num));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(double_0));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(num2));
			handler.AppendLiteral("' stroke='");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("' stroke-width='0.8'/>");
			stringBuilder3.Append(ref handler);
			double num3 = 3.5;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(60, 5, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(double_0 - num3));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(num + num3));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(double_0 + num3));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(num - num3));
			handler.AppendLiteral("' stroke='");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("' stroke-width='1.2'/>");
			stringBuilder4.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(60, 5, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(double_0 - num3));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(num2 + num3));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(double_0 + num3));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(num2 - num3));
			handler.AppendLiteral("' stroke='");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("' stroke-width='1.2'/>");
			stringBuilder5.Append(ref handler);
			if (bool_0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(83, 5, stringBuilder2);
				handler.AppendLiteral("<line x1='");
				handler.AppendFormatted(F(double_3));
				handler.AppendLiteral("' y1='");
				handler.AppendFormatted(F(num));
				handler.AppendLiteral("' x2='");
				handler.AppendFormatted(F(double_0 + (double)((double_0 <= double_3) ? (-3) : 3)));
				handler.AppendLiteral("' y2='");
				handler.AppendFormatted(F(num));
				handler.AppendLiteral("' stroke='");
				handler.AppendFormatted(string_0);
				handler.AppendLiteral("' stroke-width='0.6' stroke-dasharray='2,2'/>");
				stringBuilder6.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(83, 5, stringBuilder2);
				handler.AppendLiteral("<line x1='");
				handler.AppendFormatted(F(double_4));
				handler.AppendLiteral("' y1='");
				handler.AppendFormatted(F(num2));
				handler.AppendLiteral("' x2='");
				handler.AppendFormatted(F(double_0 + (double)((double_0 <= double_4) ? (-3) : 3)));
				handler.AppendLiteral("' y2='");
				handler.AppendFormatted(F(num2));
				handler.AppendLiteral("' stroke='");
				handler.AppendFormatted(string_0);
				handler.AppendLiteral("' stroke-width='0.6' stroke-dasharray='2,2'/>");
				stringBuilder7.Append(ref handler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(63, 4, stringBuilder2);
			handler.AppendLiteral("<text x='");
			handler.AppendFormatted(F(double_0 + 4.0));
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(F((num + num2) / 2.0 + 3.0));
			handler.AppendLiteral("' font-size='9' fill='");
			handler.AppendFormatted(string_0);
			handler.AppendLiteral("' font-weight='600'>");
			handler.AppendFormatted(E(object_1));
			handler.AppendLiteral("</text>");
			stringBuilder8.Append(ref handler);
			return stringBuilder.ToString();
		}
		return "";
	}

	public static string P4GxBFY4KwB(FinPlateInput finPlateInput_0, FinPlateComboResult finPlateComboResult_0 = null)
	{
		if (!FinPlate3DPreviewBuilder.RpExB1gLJhw(finPlateInput_0))
		{
			return "";
		}
		List<FinPlateBoltResult> list = FinPlateBoltCalculator.At4xvy5EJj0(finPlateInput_0);
		StringBuilder stringBuilder = new StringBuilder();
		double num = finPlateInput_0.SecondaryZ - finPlateInput_0.SecondaryH / 2.0;
		double num2 = finPlateInput_0.SecondaryZ + finPlateInput_0.SecondaryH / 2.0;
		double num3 = 220.0;
		double num4 = finPlateInput_0.BeamStart + num3;
		double num5 = (0.0 - finPlateInput_0.PrimaryTw) / 2.0 - finPlateInput_0.PrimaryB / 2.0 - 25.0;
		double num6 = Math.Max(num4 + 45.0, finPlateInput_0.PlateB + 110.0);
		double num7 = Math.Min((0.0 - finPlateInput_0.PrimaryH) / 2.0, num) - 45.0;
		double num8 = Math.Max(finPlateInput_0.PrimaryH / 2.0, num2) + 75.0;
		double v = num6 - num5;
		double v2 = num8 - num7;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(123, 4, stringBuilder2);
		handler.AppendLiteral("<svg xmlns='http://www.w3.org/2000/svg' viewBox='");
		handler.AppendFormatted(F(num5));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(F(0.0 - num8));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(F(v));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(F(v2));
		handler.AppendLiteral("' style='width:100%;max-height:300px;font-family:Segoe UI,sans-serif;'>");
		stringBuilder3.Append(ref handler);
		double v3 = (0.0 - finPlateInput_0.PrimaryTw) / 2.0 - finPlateInput_0.PrimaryB / 2.0;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
		handler.AppendLiteral("<rect x='");
		handler.AppendFormatted(F(0.0 - finPlateInput_0.PrimaryTw));
		handler.AppendLiteral("' y='");
		handler.AppendFormatted(F(ieUxBzI7kRu(finPlateInput_0.PrimaryH / 2.0 - finPlateInput_0.PrimaryTf)));
		handler.AppendLiteral("' width='");
		handler.AppendFormatted(F(finPlateInput_0.PrimaryTw));
		handler.AppendLiteral("' height='");
		handler.AppendFormatted(F(finPlateInput_0.PrimaryH - 2.0 * finPlateInput_0.PrimaryTf));
		handler.AppendLiteral("' fill='#e0e7ff' stroke='#3730a3' stroke-width='1.2'/>");
		stringBuilder4.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
		handler.AppendLiteral("<rect x='");
		handler.AppendFormatted(F(v3));
		handler.AppendLiteral("' y='");
		handler.AppendFormatted(F(ieUxBzI7kRu(finPlateInput_0.PrimaryH / 2.0)));
		handler.AppendLiteral("' width='");
		handler.AppendFormatted(F(finPlateInput_0.PrimaryB));
		handler.AppendLiteral("' height='");
		handler.AppendFormatted(F(finPlateInput_0.PrimaryTf));
		handler.AppendLiteral("' fill='#c7d2fe' stroke='#3730a3' stroke-width='1.2'/>");
		stringBuilder5.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
		handler.AppendLiteral("<rect x='");
		handler.AppendFormatted(F(v3));
		handler.AppendLiteral("' y='");
		handler.AppendFormatted(F(ieUxBzI7kRu((0.0 - finPlateInput_0.PrimaryH) / 2.0 + finPlateInput_0.PrimaryTf)));
		handler.AppendLiteral("' width='");
		handler.AppendFormatted(F(finPlateInput_0.PrimaryB));
		handler.AppendLiteral("' height='");
		handler.AppendFormatted(F(finPlateInput_0.PrimaryTf));
		handler.AppendLiteral("' fill='#c7d2fe' stroke='#3730a3' stroke-width='1.2'/>");
		stringBuilder6.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(94, 4, stringBuilder2);
		handler.AppendLiteral("<line x1='");
		handler.AppendFormatted(F((0.0 - finPlateInput_0.PrimaryTw) / 2.0));
		handler.AppendLiteral("' y1='");
		handler.AppendFormatted(F(ieUxBzI7kRu(finPlateInput_0.PrimaryH / 2.0 + 12.0)));
		handler.AppendLiteral("' x2='");
		handler.AppendFormatted(F((0.0 - finPlateInput_0.PrimaryTw) / 2.0));
		handler.AppendLiteral("' y2='");
		handler.AppendFormatted(F(ieUxBzI7kRu((0.0 - finPlateInput_0.PrimaryH) / 2.0 - 12.0)));
		handler.AppendLiteral("' stroke='#818cf8' stroke-width='0.8' stroke-dasharray='6,3,2,3'/>");
		stringBuilder7.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(104, 3, stringBuilder2);
		handler.AppendLiteral("<text x='");
		handler.AppendFormatted(F((0.0 - finPlateInput_0.PrimaryTw) / 2.0));
		handler.AppendLiteral("' y='");
		handler.AppendFormatted(F(ieUxBzI7kRu(finPlateInput_0.PrimaryH / 2.0) - 8.0));
		handler.AppendLiteral("' font-size='10' text-anchor='middle' fill='#3730a3' font-weight='bold'>Dầm chính: ");
		handler.AppendFormatted(E(finPlateInput_0.PrimaryName));
		handler.AppendLiteral("</text>");
		stringBuilder8.Append(ref handler);
		double num9 = (0.0 - finPlateInput_0.PrimaryTw) / 2.0 + finPlateInput_0.PrimaryB / 2.0;
		bool flag;
		double num10 = ((flag = num2 >= finPlateInput_0.PrimaryH / 2.0 - finPlateInput_0.PrimaryTf - 5.0) ? Math.Max(num9 + 12.0, finPlateInput_0.BeamStart + 35.0) : finPlateInput_0.BeamStart);
		double num11 = (flag ? Math.Max(finPlateInput_0.PrimaryTf + 12.0, 30.0) : 0.0);
		if (flag)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
			handler.AppendLiteral("<rect x='");
			handler.AppendFormatted(F(num10));
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num2)));
			handler.AppendLiteral("' width='");
			handler.AppendFormatted(F(num4 - num10));
			handler.AppendLiteral("' height='");
			handler.AppendFormatted(F(finPlateInput_0.SecondaryTf));
			handler.AppendLiteral("' fill='#bbf7d0' stroke='#15803d' stroke-width='1.2'/>");
			stringBuilder9.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
			handler.AppendLiteral("<rect x='");
			handler.AppendFormatted(F(finPlateInput_0.BeamStart));
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num2 - num11)));
			handler.AppendLiteral("' width='");
			handler.AppendFormatted(F(num10 - finPlateInput_0.BeamStart));
			handler.AppendLiteral("' height='");
			handler.AppendFormatted(F(finPlateInput_0.SecondaryH - 2.0 * finPlateInput_0.SecondaryTf - num11));
			handler.AppendLiteral("' fill='#dcfce7' stroke='#15803d' stroke-width='1.2'/>");
			stringBuilder10.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
			handler.AppendLiteral("<rect x='");
			handler.AppendFormatted(F(num10));
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num2 - finPlateInput_0.SecondaryTf)));
			handler.AppendLiteral("' width='");
			handler.AppendFormatted(F(num4 - num10));
			handler.AppendLiteral("' height='");
			handler.AppendFormatted(F(finPlateInput_0.SecondaryH - 2.0 * finPlateInput_0.SecondaryTf));
			handler.AppendLiteral("' fill='#dcfce7' stroke='#15803d' stroke-width='1.2'/>");
			stringBuilder11.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 4, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(finPlateInput_0.BeamStart));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num2 - num11)));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(num10));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num2 - num11)));
			handler.AppendLiteral("' stroke='#15803d' stroke-width='1.2'/>");
			stringBuilder12.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 4, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(num10));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num2 - num11)));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(num10));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num2)));
			handler.AppendLiteral("' stroke='#15803d' stroke-width='1.2'/>");
			stringBuilder13.Append(ref handler);
		}
		else
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder14 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
			handler.AppendLiteral("<rect x='");
			handler.AppendFormatted(F(finPlateInput_0.BeamStart));
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num2)));
			handler.AppendLiteral("' width='");
			handler.AppendFormatted(F(num3));
			handler.AppendLiteral("' height='");
			handler.AppendFormatted(F(finPlateInput_0.SecondaryTf));
			handler.AppendLiteral("' fill='#bbf7d0' stroke='#15803d' stroke-width='1.2'/>");
			stringBuilder14.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
			handler.AppendLiteral("<rect x='");
			handler.AppendFormatted(F(finPlateInput_0.BeamStart));
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num2 - finPlateInput_0.SecondaryTf)));
			handler.AppendLiteral("' width='");
			handler.AppendFormatted(F(num3));
			handler.AppendLiteral("' height='");
			handler.AppendFormatted(F(finPlateInput_0.SecondaryH - 2.0 * finPlateInput_0.SecondaryTf));
			handler.AppendLiteral("' fill='#dcfce7' stroke='#15803d' stroke-width='1.2'/>");
			stringBuilder15.Append(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 4, stringBuilder2);
		handler.AppendLiteral("<rect x='");
		handler.AppendFormatted(F(finPlateInput_0.BeamStart));
		handler.AppendLiteral("' y='");
		handler.AppendFormatted(F(ieUxBzI7kRu(num + finPlateInput_0.SecondaryTf)));
		handler.AppendLiteral("' width='");
		handler.AppendFormatted(F(num3));
		handler.AppendLiteral("' height='");
		handler.AppendFormatted(F(finPlateInput_0.SecondaryTf));
		handler.AppendLiteral("' fill='#bbf7d0' stroke='#15803d' stroke-width='1.2'/>");
		stringBuilder16.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(75, 8, stringBuilder2);
		handler.AppendLiteral("<path d='M ");
		handler.AppendFormatted(F(num4));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(F(ieUxBzI7kRu(num - 8.0)));
		handler.AppendLiteral(" L ");
		handler.AppendFormatted(F(num4 - 6.0));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(F(ieUxBzI7kRu((num + num2) / 2.0 - 10.0)));
		handler.AppendLiteral(" L ");
		handler.AppendFormatted(F(num4 + 6.0));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(F(ieUxBzI7kRu((num + num2) / 2.0 + 10.0)));
		handler.AppendLiteral(" L ");
		handler.AppendFormatted(F(num4));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(F(ieUxBzI7kRu(num2 + 8.0)));
		handler.AppendLiteral("' stroke='#15803d' stroke-width='1.2' fill='none'/>");
		stringBuilder17.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(102, 3, stringBuilder2);
		handler.AppendLiteral("<text x='");
		handler.AppendFormatted(F(finPlateInput_0.BeamStart + num3 / 2.0));
		handler.AppendLiteral("' y='");
		handler.AppendFormatted(F(ieUxBzI7kRu(flag ? (num2 - num11) : num2) - 8.0));
		handler.AppendLiteral("' font-size='10' text-anchor='middle' fill='#15803d' font-weight='bold'>Dầm phụ: ");
		handler.AppendFormatted(E(finPlateInput_0.SecondaryName));
		handler.AppendLiteral("</text>");
		stringBuilder18.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(103, 3, stringBuilder2);
		handler.AppendLiteral("<rect x='0' y='");
		handler.AppendFormatted(F(ieUxBzI7kRu(finPlateInput_0.PlateH / 2.0)));
		handler.AppendLiteral("' width='");
		handler.AppendFormatted(F(finPlateInput_0.PlateB));
		handler.AppendLiteral("' height='");
		handler.AppendFormatted(F(finPlateInput_0.PlateH));
		handler.AppendLiteral("' fill='#fed7aa' stroke='#ea580c' stroke-width='1.5' opacity='0.88'/>");
		stringBuilder19.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(67, 2, stringBuilder2);
		handler.AppendLiteral("<line x1='0' y1='");
		handler.AppendFormatted(F(ieUxBzI7kRu((0.0 - finPlateInput_0.WeldL) / 2.0)));
		handler.AppendLiteral("' x2='0' y2='");
		handler.AppendFormatted(F(ieUxBzI7kRu(finPlateInput_0.WeldL / 2.0)));
		handler.AppendLiteral("' stroke='#c2410c' stroke-width='4'/>");
		stringBuilder20.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(94, 2, stringBuilder2);
		handler.AppendLiteral("<text x='-8' y='");
		handler.AppendFormatted(F(ieUxBzI7kRu(0.0) + 4.0));
		handler.AppendLiteral("' font-size='9' text-anchor='end' fill='#c2410c' font-weight='bold'>2▲ ");
		handler.AppendFormatted(F(finPlateInput_0.WeldK));
		handler.AppendLiteral("</text>");
		stringBuilder21.Append(ref handler);
		foreach (FinPlateBoltResult item in list)
		{
			stringBuilder.Append(T8YxBosg5BE(item.X, ieUxBzI7kRu(item.Y), Math.Max(12.0, finPlateInput_0.HoleD * 0.8), "#b45309", "#fef08a"));
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(72, 3, stringBuilder2);
			handler.AppendLiteral("<text x='");
			handler.AppendFormatted(F(item.X + 14.0));
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(F(ieUxBzI7kRu(item.Y) + 4.0));
			handler.AppendLiteral("' font-size='9' fill='#78350f' font-weight='bold'>#");
			handler.AppendFormatted(item.Id);
			handler.AppendLiteral("</text>");
			stringBuilder22.Append(ref handler);
		}
		if (list.Count > 0)
		{
			double num12 = list.Average((FinPlateBoltResult b) => b.X);
			double num13 = list.Average((FinPlateBoltResult b) => b.Y);
			double num14 = 8.0;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder23 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 4, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(num12 - num14));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num13)));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(num12 + num14));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num13)));
			handler.AppendLiteral("' stroke='#b45309' stroke-width='1.2'/>");
			stringBuilder23.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder24 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 4, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(num12));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num13 - num14)));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(num12));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num13 + num14)));
			handler.AppendLiteral("' stroke='#b45309' stroke-width='1.2'/>");
			stringBuilder24.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(95, 2, stringBuilder2);
			handler.AppendLiteral("<text x='");
			handler.AppendFormatted(F(num12));
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num13) + 16.0));
			handler.AppendLiteral("' font-size='9.5' text-anchor='middle' fill='#b45309' font-weight='bold'>G</text>");
			stringBuilder25.Append(ref handler);
			double num15;
			if (finPlateInput_0.HostType != FinPlateHostType.BeamWeb)
			{
				num15 = ((Math.Abs(finPlateInput_0.LoadX) <= 0.0001) ? 0.0 : finPlateInput_0.LoadX);
			}
			else
			{
				num15 = (0.0 - finPlateInput_0.PrimaryTw) / 2.0;
			}
			double num16 = Math.Max(finPlateInput_0.PrimaryH / 2.0, finPlateInput_0.PlateH / 2.0) + 26.0;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 4, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(num15));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num16 + 40.0)));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(num15));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num16 + 4.0)));
			handler.AppendLiteral("' stroke='#dc2626' stroke-width='2.5'/>");
			stringBuilder26.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 6, stringBuilder2);
			handler.AppendLiteral("<polygon points='");
			handler.AppendFormatted(F(num15));
			handler.AppendLiteral(",");
			handler.AppendFormatted(F(ieUxBzI7kRu(num16)));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(F(num15 - 4.5));
			handler.AppendLiteral(",");
			handler.AppendFormatted(F(ieUxBzI7kRu(num16 + 10.0)));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(F(num15 + 4.5));
			handler.AppendLiteral(",");
			handler.AppendFormatted(F(ieUxBzI7kRu(num16 + 10.0)));
			handler.AppendLiteral("' fill='#dc2626'/>");
			stringBuilder27.Append(ref handler);
			string s = ((finPlateComboResult_0 != null && !(Math.Abs(finPlateComboResult_0.V) <= 0.0001)) ? ("V = " + F(finPlateComboResult_0.V) + " kN") : "V");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(95, 3, stringBuilder2);
			handler.AppendLiteral("<text x='");
			handler.AppendFormatted(F(num15));
			handler.AppendLiteral("' y='");
			handler.AppendFormatted(F(ieUxBzI7kRu(num16 + 46.0)));
			handler.AppendLiteral("' font-size='10.5' text-anchor='middle' fill='#dc2626' font-weight='bold'>");
			handler.AppendFormatted(E(s));
			handler.AppendLiteral("</text>");
			stringBuilder28.Append(ref handler);
			double num17 = Math.Abs(num12 - num15);
			if (num17 > 5.0)
			{
				stringBuilder.Append(AG0xBkna3R8(ieUxBzI7kRu(num16 + 20.0), num15, num12, "e = " + F(num17) + " mm", "#dc2626", ieUxBzI7kRu(num16 + 40.0), ieUxBzI7kRu(num13)));
			}
		}
		stringBuilder.Append(tSNxBAjD5Dx(finPlateInput_0.PlateB + 16.0, ieUxBzI7kRu(finPlateInput_0.PlateH / 2.0), ieUxBzI7kRu((0.0 - finPlateInput_0.PlateH) / 2.0), "h=" + F(finPlateInput_0.PlateH), "#475569", finPlateInput_0.PlateB, finPlateInput_0.PlateB));
		stringBuilder.Append(AG0xBkna3R8(ieUxBzI7kRu((0.0 - finPlateInput_0.PlateH) / 2.0 - 18.0), 0.0, finPlateInput_0.PlateB, $"b={F(finPlateInput_0.PlateB)} (t={F(finPlateInput_0.PlateT)})", "#475569", ieUxBzI7kRu((0.0 - finPlateInput_0.PlateH) / 2.0), ieUxBzI7kRu((0.0 - finPlateInput_0.PlateH) / 2.0)));
		stringBuilder.Append("</svg>");
		return stringBuilder.ToString();
	}

	public static string ClhxBYILIc6(FinPlateInput finPlateInput_0)
	{
		if (!FinPlate3DPreviewBuilder.RpExB1gLJhw(finPlateInput_0))
		{
			return "";
		}
		List<FinPlateBoltResult> list = FinPlateBoltCalculator.At4xvy5EJj0(finPlateInput_0);
		StringBuilder stringBuilder = new StringBuilder();
		double v = finPlateInput_0.PlateB + 100.0;
		double v2 = finPlateInput_0.PlateH + 85.0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(126, 3, stringBuilder2);
		handler.AppendLiteral("<svg xmlns='http://www.w3.org/2000/svg' viewBox='-35 ");
		handler.AppendFormatted(F(EJ6xGVkGr8l(finPlateInput_0.PlateH / 2.0 + 20.0)));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(F(v));
		handler.AppendLiteral(" ");
		handler.AppendFormatted(F(v2));
		handler.AppendLiteral("' style='width:100%;max-height:220px;font-family:Segoe UI,sans-serif;'>");
		stringBuilder3.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(88, 3, stringBuilder2);
		handler.AppendLiteral("<rect x='0' y='");
		handler.AppendFormatted(F(EJ6xGVkGr8l(finPlateInput_0.PlateH / 2.0)));
		handler.AppendLiteral("' width='");
		handler.AppendFormatted(F(finPlateInput_0.PlateB));
		handler.AppendLiteral("' height='");
		handler.AppendFormatted(F(finPlateInput_0.PlateH));
		handler.AppendLiteral("' fill='#fed7aa' stroke='#ea580c' stroke-width='1.5'/>");
		stringBuilder4.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
		handler.AppendLiteral("<line x1='0' y1='");
		handler.AppendFormatted(F(EJ6xGVkGr8l((0.0 - finPlateInput_0.WeldL) / 2.0)));
		handler.AppendLiteral("' x2='0' y2='");
		handler.AppendFormatted(F(EJ6xGVkGr8l(finPlateInput_0.WeldL / 2.0)));
		handler.AppendLiteral("' stroke='#c2410c' stroke-width='3.5'/>");
		stringBuilder5.Append(ref handler);
		List<IGrouping<double, FinPlateBoltResult>> list2 = (from b in list
			group b by Math.Round(b.X, 2) into g
			orderby g.Key
			select g).ToList();
		foreach (IGrouping<double, FinPlateBoltResult> item in list2)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(90, 4, stringBuilder2);
			handler.AppendLiteral("<line x1='");
			handler.AppendFormatted(F(item.Key));
			handler.AppendLiteral("' y1='");
			handler.AppendFormatted(F(EJ6xGVkGr8l(finPlateInput_0.PlateH / 2.0 + 6.0)));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(item.Key));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0 - 6.0)));
			handler.AppendLiteral("' stroke='#94a3b8' stroke-width='0.8' stroke-dasharray='4,3'/>");
			stringBuilder6.Append(ref handler);
		}
		List<IGrouping<double, FinPlateBoltResult>> list3 = (from b in list
			group b by Math.Round(b.Y, 2) into g
			orderby g.Key descending
			select g).ToList();
		foreach (IGrouping<double, FinPlateBoltResult> item2 in list3)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(92, 3, stringBuilder2);
			handler.AppendLiteral("<line x1='-6' y1='");
			handler.AppendFormatted(F(EJ6xGVkGr8l(item2.Key)));
			handler.AppendLiteral("' x2='");
			handler.AppendFormatted(F(finPlateInput_0.PlateB + 6.0));
			handler.AppendLiteral("' y2='");
			handler.AppendFormatted(F(EJ6xGVkGr8l(item2.Key)));
			handler.AppendLiteral("' stroke='#94a3b8' stroke-width='0.8' stroke-dasharray='4,3'/>");
			stringBuilder7.Append(ref handler);
		}
		foreach (FinPlateBoltResult item3 in list)
		{
			stringBuilder.Append(T8YxBosg5BE(item3.X, EJ6xGVkGr8l(item3.Y), Math.Max(12.0, finPlateInput_0.HoleD * 0.8), "#b45309", "#fef08a"));
		}
		double num = finPlateInput_0.PlateB + 16.0;
		if (list3.Count > 0)
		{
			double key = list3.First().Key;
			stringBuilder.Append(tSNxBAjD5Dx(num, EJ6xGVkGr8l(finPlateInput_0.PlateH / 2.0), EJ6xGVkGr8l(key), F(finPlateInput_0.EdgeTop) ?? "", "#475569", finPlateInput_0.PlateB, finPlateInput_0.PlateB));
			for (int num2 = 0; num2 < list3.Count - 1; num2++)
			{
				stringBuilder.Append(tSNxBAjD5Dx(num, EJ6xGVkGr8l(list3[num2].Key), EJ6xGVkGr8l(list3[num2 + 1].Key), F(finPlateInput_0.Pitch) ?? "", "#475569", finPlateInput_0.PlateB, finPlateInput_0.PlateB));
			}
			double key2 = list3.Last().Key;
			stringBuilder.Append(tSNxBAjD5Dx(num, EJ6xGVkGr8l(key2), EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0), F(finPlateInput_0.EdgeBottom) ?? "", "#475569", finPlateInput_0.PlateB, finPlateInput_0.PlateB));
		}
		stringBuilder.Append(tSNxBAjD5Dx(num + 24.0, EJ6xGVkGr8l(finPlateInput_0.PlateH / 2.0), EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0), "h=" + F(finPlateInput_0.PlateH), "#006699", finPlateInput_0.PlateB, finPlateInput_0.PlateB));
		double num3 = (0.0 - finPlateInput_0.PlateH) / 2.0 - 18.0;
		if (list2.Count > 0)
		{
			stringBuilder.Append(AG0xBkna3R8(EJ6xGVkGr8l(num3), 0.0, list2.First().Key, F(list2.First().Key) ?? "", "#475569", EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0), EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0)));
			for (int num4 = 0; num4 < list2.Count - 1; num4++)
			{
				stringBuilder.Append(AG0xBkna3R8(EJ6xGVkGr8l(num3), list2[num4].Key, list2[num4 + 1].Key, F(finPlateInput_0.Gauge) ?? "", "#475569", EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0), EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0)));
			}
			stringBuilder.Append(AG0xBkna3R8(EJ6xGVkGr8l(num3), list2.Last().Key, finPlateInput_0.PlateB, F(finPlateInput_0.EdgeRight) ?? "", "#475569", EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0), EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0)));
		}
		stringBuilder.Append(AG0xBkna3R8(EJ6xGVkGr8l(num3 - 20.0), 0.0, finPlateInput_0.PlateB, $"b={F(finPlateInput_0.PlateB)} (t={F(finPlateInput_0.PlateT)})", "#006699", EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0), EJ6xGVkGr8l((0.0 - finPlateInput_0.PlateH) / 2.0)));
		stringBuilder.Append("</svg>");
		return stringBuilder.ToString();
	}

	public static string Diagram(FinPlateInput p)
	{
		return P4GxBFY4KwB(p);
	}

	public static void N5txBdSMhLV(FinPlateDesignResult finPlateDesignResult_0, string string_0)
	{
		if (finPlateDesignResult_0 == null || finPlateDesignResult_0.Input == null)
		{
			return;
		}
		FinPlateInput input = finPlateDesignResult_0.Input;
		FinPlateComboResult finPlateComboResult = finPlateDesignResult_0.Combos.OrderByDescending((FinPlateComboResult c) => c.MaxRatio).FirstOrDefault() ?? finPlateDesignResult_0.Combos.FirstOrDefault();
		string s = "DẦM PHỤ - DẦM CHÍNH";
		StringBuilder stringBuilder = new StringBuilder("<!doctype html><html lang='vi'><head><meta charset='utf-8'>");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder2);
		handler.AppendLiteral("<title>Thuyết minh liên kết Fin Plate — ");
		handler.AppendFormatted(E(input.ConnectionId));
		handler.AppendLiteral("</title>");
		stringBuilder3.Append(ref handler);
		stringBuilder.Append("<style>");
		stringBuilder.Append("@page{size:A4 portrait;margin:12mm 15mm}");
		stringBuilder.Append("body{font-family:'Segoe UI',Arial,sans-serif;font-size:10pt;line-height:1.45;color:#1e293b;max-width:900px;margin:20px auto;background:#fff}");
		stringBuilder.Append(".header-bar{background:#006699;color:#fff;padding:12px 16px;margin-bottom:15px;border-radius:4px}");
		stringBuilder.Append(".header-bar h1{font-size:15pt;margin:0;text-transform:uppercase;letter-spacing:0.5px}");
		stringBuilder.Append(".header-bar p{margin:4px 0 0;font-size:9.5pt;opacity:0.9}");
		stringBuilder.Append("h2{font-size:12pt;color:#006699;border-bottom:2px solid #006699;padding-bottom:3px;margin:16px 0 8px;text-transform:uppercase}");
		stringBuilder.Append("h3{font-size:10.5pt;color:#0f172a;margin:10px 0 4px}");
		stringBuilder.Append("table{border-collapse:collapse;width:100%;margin:8px 0 12px;font-size:9.5pt}");
		stringBuilder.Append("th,td{border:1px solid #cbd5e1;padding:5px 8px;text-align:left}");
		stringBuilder.Append("th{background:#f1f5f9;color:#334155;font-weight:600}");
		stringBuilder.Append(".r{text-align:right}.c{text-align:center}");
		stringBuilder.Append(".badge-ok{display:inline-block;padding:2px 8px;border-radius:3px;font-weight:bold;background:#dcfce7;color:#15803d;border:1px solid #86efac}");
		stringBuilder.Append(".badge-ng{display:inline-block;padding:2px 8px;border-radius:3px;font-weight:bold;background:#fee2e2;color:#b91c1c;border:1px solid #fca5a5}");
		stringBuilder.Append(".badge-na{display:inline-block;padding:2px 8px;border-radius:3px;font-weight:bold;background:#f1f5f9;color:#64748b}");
		stringBuilder.Append(".step-box{background:#f8fafc;border-left:3px solid #006699;padding:8px 12px;margin-bottom:8px;border-radius:0 4px 4px 0}");
		stringBuilder.Append(".diagram-box{background:#f8fafc;border:1px solid #cbd5e1;border-radius:4px;padding:10px;margin:10px 0 16px;text-align:center}");
		stringBuilder.Append(".formula{font-family:Consolas,monospace;font-size:9.5pt;color:#0369a1;background:#f0f9ff;padding:4px 8px;border-radius:3px;margin:4px 0}");
		stringBuilder.Append(".subst{font-family:Consolas,monospace;font-size:9pt;color:#475569;margin:2px 0}");
		stringBuilder.Append(".btn-print{position:fixed;top:15px;right:20px;padding:8px 16px;background:#006699;color:#fff;border:none;border-radius:4px;cursor:pointer;font-weight:bold;box-shadow:0 2px 5px rgba(0,0,0,0.2)}");
		stringBuilder.Append("@media print{.btn-print{display:none}body{margin:0;max-width:none}thead{display:table-header-group}.step-box,.diagram-box{break-inside:avoid}}");
		stringBuilder.Append("</style></head><body>");
		stringBuilder.Append("<button class='btn-print' onclick='window.print()'>In / Lưu PDF A4</button>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(71, 1, stringBuilder2);
		handler.AppendLiteral("<div class='header-bar'><h1>THIẾT KẾ LIÊN KẾT ");
		handler.AppendFormatted(E(s));
		handler.AppendLiteral(" THEO TCVN 5575:2024</h1>");
		stringBuilder4.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(73, 3, stringBuilder2);
		handler.AppendLiteral("<p>Mã liên kết: <b>");
		handler.AppendFormatted(E(input.ConnectionId));
		handler.AppendLiteral("</b> · Dầm phụ: <b>");
		handler.AppendFormatted(E(input.SecondaryName));
		handler.AppendLiteral("</b> · Dầm chính: <b>");
		handler.AppendFormatted(E(input.PrimaryName));
		handler.AppendLiteral("</b></p></div>");
		stringBuilder5.Append(ref handler);
		stringBuilder.Append("<h2>A. THÔNG TIN THIẾT KẾ</h2>");
		stringBuilder.Append("<div class='diagram-box'>");
		stringBuilder.Append("<div style='font-size:10pt;font-weight:bold;color:#006699;margin-bottom:8px;'>SƠ ĐỒ LIÊN KẾT TỔNG THỂ &amp; ĐỘ LỆCH TÂM TẢI TRỌNG (e)</div>");
		stringBuilder.Append(P4GxBFY4KwB(input, finPlateComboResult));
		stringBuilder.Append("</div>");
		stringBuilder.Append("<h3>1. Vật liệu</h3><table>");
		stringBuilder.Append("<tr><th colspan='4'>1.1 Bu lông liên kết</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(115, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cấp độ bền bu lông</td><td><b>");
		handler.AppendFormatted(E(input.BoltPreset));
		handler.AppendLiteral("</b></td><td>Cường độ tính toán chịu cắt fvb</td><td class='r'>");
		handler.AppendFormatted(F(input.BoltFv));
		handler.AppendLiteral(" MPa</td></tr>");
		stringBuilder6.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(126, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Đường kính bu lông d</td><td class='r'>");
		handler.AppendFormatted(F(input.BoltD));
		handler.AppendLiteral(" mm</td><td>Cường độ tính toán chịu ép mặt fcb</td><td class='r'>");
		handler.AppendFormatted(F(input.PlateFcb));
		handler.AppendLiteral(" MPa</td></tr>");
		stringBuilder7.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(125, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Đường kính lỗ bu lông d0</td><td class='r'>");
		handler.AppendFormatted(F(input.HoleD));
		handler.AppendLiteral(" mm</td><td>Diện tích tiết diện nguyên Ab</td><td class='r'>");
		handler.AppendFormatted(F(input.BoltArea));
		handler.AppendLiteral(" mm²</td></tr>");
		stringBuilder8.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(132, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Hệ số điều kiện làm việc γb</td><td class='r'>");
		handler.AppendFormatted(F(input.GammaB));
		handler.AppendLiteral("</td><td>Số lượng mặt cắt tính toán nv</td><td class='r'>1 (bản đơn)</td></tr>");
		stringBuilder9.Append(ref handler);
		stringBuilder.Append("<tr><th colspan='4'>1.2 Bản mã liên kết (Fin Plate)</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(105, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mác thép bản mã</td><td><b>");
		handler.AppendFormatted(E(input.PlateSteelGrade));
		handler.AppendLiteral("</b></td><td>Hệ số độ tin cậy vật liệu γm</td><td class='r'>");
		handler.AppendFormatted(F(input.GammaM));
		handler.AppendLiteral("</td></tr>");
		stringBuilder10.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(130, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cường độ tiêu chuẩn chảy fy</td><td class='r'>");
		handler.AppendFormatted(F(input.PlateFy));
		handler.AppendLiteral(" MPa</td><td>Cường độ tiêu chuẩn kéo đứt fu</td><td class='r'>");
		handler.AppendFormatted(F(input.PlateFu));
		handler.AppendLiteral(" MPa</td></tr>");
		stringBuilder11.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(127, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cường độ tính toán của thép fyd</td><td class='r'>");
		handler.AppendFormatted(F(input.PlateFy / input.GammaM));
		handler.AppendLiteral(" MPa</td><td>Hệ số điều kiện làm việc γc</td><td class='r'>");
		handler.AppendFormatted(F(input.GammaC));
		handler.AppendLiteral("</td></tr>");
		stringBuilder12.Append(ref handler);
		double num = 1.15 * Math.Min(input.BetaF * input.WeldF, input.BetaZ * (input.SecondaryFu * 0.45)) * input.GammaC;
		stringBuilder.Append("<tr><th colspan='4'>1.3 Đường hàn góc 2 phía</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(108, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Mác que hàn</td><td><b>");
		handler.AppendFormatted(E(input.WeldRodGrade));
		handler.AppendLiteral("</b></td><td>Cường độ kim loại đường hàn fwf</td><td class='r'>");
		handler.AppendFormatted(F(input.WeldF));
		handler.AppendLiteral(" MPa</td></tr>");
		stringBuilder13.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(132, 3, stringBuilder2);
		handler.AppendLiteral("<tr><td>Hệ số đường hàn βf / βs</td><td class='r'>");
		handler.AppendFormatted(F(input.BetaF));
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(F(input.BetaZ));
		handler.AppendLiteral("</td><td>Cường độ tính toán đường hàn (βfw)min</td><td class='r'>");
		handler.AppendFormatted(F(num));
		handler.AppendLiteral(" MPa</td></tr>");
		stringBuilder14.Append(ref handler);
		stringBuilder.Append("</table>");
		stringBuilder.Append("<h3>2. Thông số hình học liên kết</h3>");
		stringBuilder.Append("<h3>2.1 Dầm</h3><table>");
		stringBuilder.Append("<tr><th>Cấu kiện</th><th>Chiều cao H (mm)</th><th>Bề rộng cánh B (mm)</th><th>Dày bụng tw (mm)</th><th>Dày cánh tf (mm)</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(108, 5, stringBuilder2);
		handler.AppendLiteral("<tr><td>Cấu kiện đỡ (");
		handler.AppendFormatted(E(input.HostType.ToString()));
		handler.AppendLiteral(")</td><td class='r'>");
		handler.AppendFormatted(F(input.PrimaryH));
		handler.AppendLiteral("</td><td class='r'>");
		handler.AppendFormatted(F(input.PrimaryB));
		handler.AppendLiteral("</td><td class='r'>");
		handler.AppendFormatted(F(input.PrimaryTw));
		handler.AppendLiteral("</td><td class='r'>");
		handler.AppendFormatted(F(input.PrimaryTf));
		handler.AppendLiteral("</td></tr>");
		stringBuilder15.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(104, 5, stringBuilder2);
		handler.AppendLiteral("<tr><td>Dầm phụ (");
		handler.AppendFormatted(E(input.SecondaryName));
		handler.AppendLiteral(")</td><td class='r'>");
		handler.AppendFormatted(F(input.SecondaryH));
		handler.AppendLiteral("</td><td class='r'>");
		handler.AppendFormatted(F(input.SecondaryB));
		handler.AppendLiteral("</td><td class='r'>");
		handler.AppendFormatted(F(input.SecondaryTw));
		handler.AppendLiteral("</td><td class='r'>");
		handler.AppendFormatted(F(input.SecondaryTf));
		handler.AppendLiteral("</td></tr>");
		stringBuilder16.Append(ref handler);
		stringBuilder.Append("</table>");
		List<FinPlateBoltResult> source = FinPlateBoltCalculator.At4xvy5EJj0(input);
		double num2 = (source.Any() ? source.Average((FinPlateBoltResult b) => b.X) : 0.0);
		double num3;
		if (input.HostType != FinPlateHostType.BeamWeb)
		{
			num3 = ((Math.Abs(input.LoadX) <= 0.0001) ? 0.0 : input.LoadX);
		}
		else
		{
			num3 = (0.0 - input.PrimaryTw) / 2.0;
		}
		double v = Math.Abs(num2 - num3);
		stringBuilder.Append("<h3>2.2 Bản mã & Bố trí bu lông</h3>");
		stringBuilder.Append("<div style='display:flex;gap:16px;align-items:flex-start;margin:8px 0 12px;'>");
		stringBuilder.Append("<div style='flex:0 0 280px;background:#f8fafc;border:1px solid #cbd5e1;border-radius:4px;padding:8px;text-align:center;'>");
		stringBuilder.Append("<div style='font-size:9pt;font-weight:bold;color:#006699;margin-bottom:4px;'>SƠ ĐỒ CHI TIẾT BẢN MÃ &amp; BU LÔNG</div>");
		stringBuilder.Append(ClhxBYILIc6(input));
		stringBuilder.Append("</div>");
		stringBuilder.Append("<div style='flex:1;'><table>");
		stringBuilder.Append("<tr><th colspan='2'>Thông số hình học & Bố trí bu lông</th></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(87, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Số cột bu lông (theo phương song song V), m</td><td class='r'><b>");
		handler.AppendFormatted(input.Columns);
		handler.AppendLiteral("</b></td></tr>");
		stringBuilder17.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(88, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Số hàng bu lông (theo phương vuông góc V), n</td><td class='r'><b>");
		handler.AppendFormatted(input.Rows);
		handler.AppendLiteral("</b></td></tr>");
		stringBuilder18.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Khoảng cách giữa 2 bu lông (s = p)</td><td class='r'>");
		handler.AppendFormatted(F(input.Pitch));
		handler.AppendLiteral(" mm</td></tr>");
		stringBuilder19.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(93, 3, stringBuilder2);
		handler.AppendLiteral("<tr><td>Khoảng cách bu lông đến mép trên / dưới / ngoài</td><td class='r'>");
		handler.AppendFormatted(F(input.EdgeTop));
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(F(input.EdgeBottom));
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(F(input.EdgeRight));
		handler.AppendLiteral(" mm</td></tr>");
		stringBuilder20.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều cao bản liên kết, hbm</td><td class='r'><b>");
		handler.AppendFormatted(F(input.PlateH));
		handler.AppendLiteral(" mm</b></td></tr>");
		stringBuilder21.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder22 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(68, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều dày bản mã, tbm</td><td class='r'><b>");
		handler.AppendFormatted(F(input.PlateT));
		handler.AppendLiteral(" mm</b></td></tr>");
		stringBuilder22.Append(ref handler);
		stringBuilder.Append("<tr><td>Số lượng mặt cắt tính toán, nv</td><td class='r'>1</td></tr>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder23 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(98, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Khoảng cách lực cắt V đến trọng tâm nhóm bu lông, e</td><td class='r'><b>");
		handler.AppendFormatted(F(v));
		handler.AppendLiteral(" mm</b></td></tr>");
		stringBuilder23.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder24 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(88, 1, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều cao đường hàn góc bản mã với dầm (hw = kf)</td><td class='r'>");
		handler.AppendFormatted(F(input.WeldK));
		handler.AppendLiteral(" mm</td></tr>");
		stringBuilder24.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder25 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(83, 2, stringBuilder2);
		handler.AppendLiteral("<tr><td>Chiều dài đường hàn thực / hữu hiệu (lw)</td><td class='r'>");
		handler.AppendFormatted(F(input.WeldL));
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(F(input.WeldL - input.WeldDeduction));
		handler.AppendLiteral(" mm</td></tr>");
		stringBuilder25.Append(ref handler);
		stringBuilder.Append("</table></div></div>");
		stringBuilder.Append("<h3>3. Nội lực tác dụng (Tổ hợp chi phối)</h3><table>");
		stringBuilder.Append("<tr><th>Tổ hợp tải trọng</th><th>Lực cắt V (kN)</th><th>Lực dọc N (kN)</th><th>Moment tâm bu lông Mb (kNm)</th><th>Moment tâm hàn Mw (kNm)</th></tr>");
		if (finPlateComboResult != null)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(101, 5, stringBuilder2);
			handler.AppendLiteral("<tr><td><b>");
			handler.AppendFormatted(E(finPlateComboResult.Name));
			handler.AppendLiteral("</b></td><td class='r'>");
			handler.AppendFormatted(F(finPlateComboResult.V));
			handler.AppendLiteral("</td><td class='r'>");
			handler.AppendFormatted(F(finPlateComboResult.N));
			handler.AppendLiteral("</td><td class='r'>");
			handler.AppendFormatted(F(finPlateComboResult.BoltMoment));
			handler.AppendLiteral("</td><td class='r'>");
			handler.AppendFormatted(F(finPlateComboResult.WeldMoment));
			handler.AppendLiteral("</td></tr>");
			stringBuilder26.Append(ref handler);
		}
		stringBuilder.Append("</table>");
		stringBuilder.Append("<h2>B. QUY TRÌNH TÍNH TOÁN (TCVN 5575:2024)</h2>");
		double num4 = Math.Min(finPlateDesignResult_0.SingleBoltNvbKn, Math.Min(finPlateDesignResult_0.SingleBoltNcbPlateKn, finPlateDesignResult_0.SingleBoltNcbWebKn));
		FinPlateBoltResult finPlateBoltResult2 = ((finPlateComboResult != null && finPlateComboResult.Bolts.Any()) ? finPlateComboResult.Bolts.OrderByDescending((FinPlateBoltResult b) => b.Force).First() : null);
		double num5 = ((finPlateBoltResult2 == null) ? 0.0 : (finPlateBoltResult2.Force / Math.Max(0.001, num4)));
		string value = ((num5 > 1.0) ? "<span class='badge-ng'>KHÔNG ĐẠT</span>" : "<span class='badge-ok'>ĐẠT</span>");
		stringBuilder.Append("<div class='step-box'><h3>1. Kiểm tra khả năng chịu lực của bu lông</h3>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder27 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(120, 1, stringBuilder2);
		handler.AppendLiteral("<p>• Khả năng chịu cắt của 1 bu lông: <b>Nvb = ");
		handler.AppendFormatted(F(finPlateDesignResult_0.SingleBoltNvbKn));
		handler.AppendLiteral(" kN</b> (theo TCVN 5575:2024 §14.2.14, giảm /1.1 cho bản ghép 1 phía)</p>");
		stringBuilder27.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder28 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(91, 3, stringBuilder2);
		handler.AppendLiteral("<p>• Khả năng chịu ép mặt của 1 bu lông: <b>Ncb = min(Ncb,p; Ncb,w) = min(");
		handler.AppendFormatted(F(finPlateDesignResult_0.SingleBoltNcbPlateKn));
		handler.AppendLiteral("; ");
		handler.AppendFormatted(F(finPlateDesignResult_0.SingleBoltNcbWebKn));
		handler.AppendLiteral(") = ");
		handler.AppendFormatted(F(Math.Min(finPlateDesignResult_0.SingleBoltNcbPlateKn, finPlateDesignResult_0.SingleBoltNcbWebKn)));
		handler.AppendLiteral(" kN</b></p>");
		stringBuilder28.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder29 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(80, 1, stringBuilder2);
		handler.AppendLiteral("<p>• Khả năng chịu lực giới hạn 1 bu lông: <b>Nmin = min(Nvb, Ncb) = ");
		handler.AppendFormatted(F(num4));
		handler.AppendLiteral(" kN</b></p>");
		stringBuilder29.Append(ref handler);
		if (finPlateBoltResult2 != null && finPlateComboResult != null)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder30 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(124, 4, stringBuilder2);
			handler.AppendLiteral("<div class='formula'>Hợp lực tác dụng lên bu lông nguy hiểm nhất (BL#");
			handler.AppendFormatted(finPlateBoltResult2.Id);
			handler.AppendLiteral("):<br>NM,V = √(Fx² + Fy²) = √(");
			handler.AppendFormatted(F(finPlateBoltResult2.Fx));
			handler.AppendLiteral("² + ");
			handler.AppendFormatted(F(finPlateBoltResult2.Fy));
			handler.AppendLiteral("²) = <b>");
			handler.AppendFormatted(F(finPlateBoltResult2.Force));
			handler.AppendLiteral(" kN</b></div>");
			stringBuilder30.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder31 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 4, stringBuilder2);
			handler.AppendLiteral("<p>Tỷ số huy động bu lông: <b>NM,V / Nmin = ");
			handler.AppendFormatted(F(finPlateBoltResult2.Force));
			handler.AppendLiteral(" / ");
			handler.AppendFormatted(F(num4));
			handler.AppendLiteral(" = ");
			handler.AppendFormatted(F(num5 * 100.0));
			handler.AppendLiteral("%</b> — ");
			handler.AppendFormatted(value);
			handler.AppendLiteral("</p>");
			stringBuilder31.Append(ref handler);
		}
		stringBuilder.Append("</div>");
		double num6 = Math.Max(0.0, input.WeldL - input.WeldDeduction);
		double num7 = 2.0 * input.BetaF * input.WeldK * num6;
		double num8 = 2.0 * input.BetaF * input.WeldK * num6 * num6 / 6.0;
		double num9 = ((finPlateComboResult == null) ? 0.0 : (Math.Abs(finPlateComboResult.WeldMoment) * 1000000.0 / Math.Max(1.0, num8)));
		double num10 = ((finPlateComboResult != null) ? (Math.Abs(finPlateComboResult.V) * 1000.0 / Math.Max(1.0, num7)) : 0.0);
		double num11 = Math.Sqrt(num9 * num9 + num10 * num10);
		double num12 = num11 / Math.Max(0.001, num);
		string value2 = ((num12 > 1.0) ? "<span class='badge-ng'>KHÔNG ĐẠT</span>" : "<span class='badge-ok'>ĐẠT</span>");
		stringBuilder.Append("<div class='step-box'><h3>2. Kiểm tra liên kết hàn bản mã với cấu kiện đỡ</h3>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder32 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(76, 2, stringBuilder2);
		handler.AppendLiteral("<p>• Hai đường hàn đứng chiều cao hw = ");
		handler.AppendFormatted(F(input.WeldK));
		handler.AppendLiteral(" mm, chiều dài hiệu dụng Le = ");
		handler.AppendFormatted(F(num6));
		handler.AppendLiteral(" mm</p>");
		stringBuilder32.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder33 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
		handler.AppendLiteral("<p>• Diện tích đường hàn: Aw = ");
		handler.AppendFormatted(F(num7));
		handler.AppendLiteral(" mm² · Mô-men kháng uốn: Ww = ");
		handler.AppendFormatted(F(num8));
		handler.AppendLiteral(" mm³</p>");
		stringBuilder33.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder34 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(119, 4, stringBuilder2);
		handler.AppendLiteral("<div class='formula'>Ứng suất tương đương: σtd = √(σw² + τw²) = √(");
		handler.AppendFormatted(F(num9));
		handler.AppendLiteral("² + ");
		handler.AppendFormatted(F(num10));
		handler.AppendLiteral("²) = <b>");
		handler.AppendFormatted(F(num11));
		handler.AppendLiteral(" MPa</b> ≤ [1.15(βfw)min·γc = ");
		handler.AppendFormatted(F(num));
		handler.AppendLiteral(" MPa]</div>");
		stringBuilder34.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder35 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(56, 2, stringBuilder2);
		handler.AppendLiteral("<p>Tỷ số huy động đường hàn: <b>σtd / σRd = ");
		handler.AppendFormatted(F(num12 * 100.0));
		handler.AppendLiteral("%</b> — ");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("</p>");
		stringBuilder35.Append(ref handler);
		stringBuilder.Append("</div>");
		double v2 = input.PlateH * input.PlateT;
		double v3 = input.PlateT * input.PlateH * input.PlateH / 6.0;
		double num13 = finPlateComboResult?.PlateRatio ?? 0.0;
		string value3 = ((num13 > 1.0) ? "<span class='badge-ng'>KHÔNG ĐẠT</span>" : "<span class='badge-ok'>ĐẠT</span>");
		stringBuilder.Append("<div class='step-box'><h3>3. Kiểm tra ứng suất bản thép liên kết (Fin Plate)</h3>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder36 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 2, stringBuilder2);
		handler.AppendLiteral("<p>• Diện tích tiết diện nguyên: A = ");
		handler.AppendFormatted(F(v2));
		handler.AppendLiteral(" mm² · Mô-men kháng uốn: W = ");
		handler.AppendFormatted(F(v3));
		handler.AppendLiteral(" mm³</p>");
		stringBuilder36.Append(ref handler);
		stringBuilder.Append("<p>• Kiểm toán kiểm tra ứng suất kết hợp kéo/uốn, ứng suất cắt và tương tác bền qua tiết diện thực theo TCVN 5575:2024 §7.1.1 & §8.2.1.</p>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder37 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 2, stringBuilder2);
		handler.AppendLiteral("<p>Tỷ số ứng suất khống chế bản mã: <b>");
		handler.AppendFormatted(F(num13 * 100.0));
		handler.AppendLiteral("%</b> — ");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("</p>");
		stringBuilder37.Append(ref handler);
		stringBuilder.Append("</div>");
		double num14 = finPlateComboResult?.PrimaryWebRatio ?? 0.0;
		string value4 = ((num14 > 1.0) ? "<span class='badge-ng'>KHÔNG ĐẠT</span>" : "<span class='badge-ok'>ĐẠT</span>");
		stringBuilder.Append("<div class='step-box'><h3>4. Kiểm tra khả năng tiếp nhận lực cục bộ của cấu kiện đỡ (§8.2.1)</h3>");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder38 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(82, 2, stringBuilder2);
		handler.AppendLiteral("<p>Tỷ số tương tác chịu lực cục bộ: <b>|N|/NRd + |V|/VRd + |Mw|/MRd = ");
		handler.AppendFormatted(F(num14 * 100.0));
		handler.AppendLiteral("%</b> — ");
		handler.AppendFormatted(value4);
		handler.AppendLiteral("</p>");
		stringBuilder38.Append(ref handler);
		stringBuilder.Append("</div>");
		if (input.CheckBlockShearAisc)
		{
			double num15 = ((finPlateComboResult != null && finPlateComboResult.BlockShearRatio.HasValue) ? finPlateComboResult.BlockShearRatio.Value : 0.0);
			string value5 = ((num15 > 1.0) ? "<span class='badge-ng'>KHÔNG ĐẠT</span>" : "<span class='badge-ok'>ĐẠT</span>");
			stringBuilder.Append("<div class='step-box'><h3>5. Kiểm tra an toàn bổ sung: Xé khối Block Shear (Tham khảo AISC 360-16 §J4.3)</h3>");
			stringBuilder.Append("<p class='formula'>Rn = 0.75 · [min(0.6·fu·Anv, 0.6·fy·Agv) + 0.5·fu·Ant]</p>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder39 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(84, 2, stringBuilder2);
			handler.AppendLiteral("<p>Tỷ số xé khối lớn nhất: <b>");
			handler.AppendFormatted(F(num15 * 100.0));
			handler.AppendLiteral("%</b> — ");
			handler.AppendFormatted(value5);
			handler.AppendLiteral(" <i>(Kiểm tra bổ sung an toàn mở rộng)</i></p>");
			stringBuilder39.Append(ref handler);
			stringBuilder.Append("</div>");
		}
		else
		{
			stringBuilder.Append("<div class='step-box' style='border-left-color:#64748b;'><h3>5. Kiểm tra phá hoại xé khối (Block Shear)</h3>");
			stringBuilder.Append("<p>Theo <b>TCVN 5575:2024</b>, nguy cơ xé rách mép và xé khối được khống chế nghiêm ngặt qua <b>Quy chuẩn cấu tạo khoảng cách tối thiểu từ tim lỗ bu lông đến mép bản (Bảng 44 / Điều 14.2.16: e ≥ 1.5d0 ÷ 2.0d0, s ≥ 2.5d0 ÷ 3.0d0)</b>. Tiêu chuẩn Việt Nam không yêu cầu kiểm tra xé khối dạng công thức riêng biệt như AISC.</p>");
			stringBuilder.Append("</div>");
		}
		stringBuilder.Append("<h2>BẢNG KIỂM TOÁN TỔNG HỢP THEO TỔ HỢP TẢI TRỌNG</h2>");
		stringBuilder.Append("<table><tr><th>Tổ hợp</th><th>Cắt bu lông</th><th>Ép mặt bu lông</th><th>Bản mã</th><th>Đường hàn</th><th>Xé khối AISC</th><th>Cấu kiện đỡ</th><th>Tỷ số max</th><th>Kết luận</th></tr>");
		foreach (FinPlateComboResult combo in finPlateDesignResult_0.Combos)
		{
			string value6;
			if (combo.BlockShearRatio.HasValue)
			{
				value6 = ((combo.BlockShearRatio.Value > 1.0) ? "<span class='badge-ng'>KHÔNG ĐẠT</span>" : "<span class='badge-ok'>ĐẠT</span>");
			}
			else
			{
				value6 = "<span class='badge-na'>—</span>";
			}
			string value7 = ((!(combo.State == "Đạt")) ? "<span class='badge-ng'>KHÔNG ĐẠT</span>" : "<span class='badge-ok'>ĐẠT</span>");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder40 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(121, 10, stringBuilder2);
			handler.AppendLiteral("<tr><td><b>");
			handler.AppendFormatted(E(combo.Name));
			handler.AppendLiteral("</b></td><td>");
			handler.AppendFormatted(F(combo.BoltShearRatio * 100.0));
			handler.AppendLiteral("%</td><td>");
			handler.AppendFormatted(F(combo.BoltBearingRatio * 100.0));
			handler.AppendLiteral("%</td><td>");
			handler.AppendFormatted(F(combo.PlateRatio * 100.0));
			handler.AppendLiteral("%</td><td>");
			handler.AppendFormatted(F(combo.WeldRatio * 100.0));
			handler.AppendLiteral("%</td><td>");
			handler.AppendFormatted(combo.BlockShearRatioText);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(value6);
			handler.AppendLiteral("</td><td>");
			handler.AppendFormatted(F(combo.PrimaryWebRatio * 100.0));
			handler.AppendLiteral("%</td><td><b>");
			handler.AppendFormatted(F(combo.MaxRatio * 100.0));
			handler.AppendLiteral("%</b></td><td class='c'>");
			handler.AppendFormatted(value7);
			handler.AppendLiteral("</td></tr>");
			stringBuilder40.Append(ref handler);
		}
		stringBuilder.Append("</table>");
		_ = finPlateDesignResult_0.State == "Đạt";
		string value8 = ((!(finPlateDesignResult_0.State == "Đạt")) ? "CẤU KIỆN KHÔNG ĐẢM BẢO KHẢ NĂNG CHỊU LỰC — CẦN ĐIỀU CHỈNH TIẾT DIỆN" : "CẤU KIỆN ĐẢM BẢO KHẢ NĂNG CHỊU LỰC THEO TCVN 5575:2024");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder41 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(116, 1, stringBuilder2);
		handler.AppendLiteral("<div style='margin-top:20px;padding:15px;background:#f8fafc;border:2px solid ");
		handler.AppendFormatted((finPlateDesignResult_0.State == "Đạt") ? "#15803d" : "#b91c1c");
		handler.AppendLiteral(";border-radius:4px;text-align:center;'>");
		stringBuilder41.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder42 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(55, 2, stringBuilder2);
		handler.AppendLiteral("<h2 style='margin:0;border:none;color:");
		handler.AppendFormatted((!(finPlateDesignResult_0.State == "Đạt")) ? "#b91c1c" : "#15803d");
		handler.AppendLiteral("'>KẾT LUẬN: ");
		handler.AppendFormatted(value8);
		handler.AppendLiteral("</h2>");
		stringBuilder42.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder43 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(113, 3, stringBuilder2);
		handler.AppendLiteral("<p style='margin:6px 0 0;font-size:10pt'>Tỷ số ứng suất lớn nhất: <b>");
		handler.AppendFormatted(finPlateDesignResult_0.MaxRatioPercent);
		handler.AppendLiteral("</b> (Tổ hợp chi phối: <b>");
		handler.AppendFormatted(E(finPlateDesignResult_0.GovCombo));
		handler.AppendLiteral("</b> — ");
		handler.AppendFormatted(E(finPlateDesignResult_0.GovCheckTitle));
		handler.AppendLiteral(")</p></div>");
		stringBuilder43.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder44 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(143, 1, stringBuilder2);
		handler.AppendLiteral("<p style='margin-top:25px;font-size:8.5pt;color:#64748b;text-align:right'>HT-Structural · Phần mềm Kết cấu Thép TCVN 5575:2024 · Xuất ngày ");
		handler.AppendFormatted(DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
		handler.AppendLiteral("</p>");
		stringBuilder44.Append(ref handler);
		stringBuilder.Append("</body></html>");
		File.WriteAllText(string_0, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	public static void A67xBpbHDUX(FinPlateDesignResult finPlateDesignResult_0, string string_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("STT,Hạng mục kiểm tra,Căn cứ tiêu chuẩn,Công thức,Thế số,Tác dụng / Sức chịu tải (Sd ≤ Rd),Tỷ số,Đánh giá,Tổ hợp,Ghi chú");
		if (finPlateDesignResult_0 != null)
		{
			foreach (FinPlateCheckItem check in finPlateDesignResult_0.Checks)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(27, 10, stringBuilder2);
				handler.AppendFormatted(check.Stt);
				handler.AppendLiteral(",\"");
				handler.AppendFormatted(check.Title);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.StandardClause);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.Formula);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.Substitution);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.Comparison);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.RatioText);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.State);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.Combo);
				handler.AppendLiteral("\",\"");
				handler.AppendFormatted(check.Note);
				handler.AppendLiteral("\"");
				stringBuilder2.AppendLine(ref handler);
			}
		}
		File.WriteAllText(string_0, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
	}

	public static void s4ixBtg9p04(FinPlateDesignResult finPlateDesignResult_0)
	{
		string text = Path.Combine(Path.GetTempPath(), "FinPlate_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".html");
		N5txBdSMhLV(finPlateDesignResult_0, text);
		Process.Start(new ProcessStartInfo(text)
		{
			UseShellExecute = true
		});
	}

	[CompilerGenerated]
	internal static double ieUxBzI7kRu(double double_0)
	{
		return 0.0 - double_0;
	}

	[CompilerGenerated]
	internal static double EJ6xGVkGr8l(double double_0)
	{
		return 0.0 - double_0;
	}

	internal static bool XMVniX69vQE5V4fb7MLf()
	{
		return kJxVYN69bJL1Cc6YXKhk == null;
	}
}
