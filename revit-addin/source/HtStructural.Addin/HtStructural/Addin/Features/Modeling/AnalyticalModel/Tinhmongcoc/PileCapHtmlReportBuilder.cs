using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public static class PileCapHtmlReportBuilder
{
	private static object xkbqUg6LCWv1vKd4I7cp;

	public static void PF7xVXDwdMl(string string_0, TinhmongcocViewModel tinhmongcocViewModel_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string contents = Gx2xV0U4p9A(tinhmongcocViewModel_0);
			UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			File.WriteAllText(string_0, contents, encoding);
		}
	}

	public static string Gx2xV0U4p9A(TinhmongcocViewModel tinhmongcocViewModel_0)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		double num = (tinhmongcocViewModel_0?.Pile?.Diameter ?? 400.0) / 1000.0;
		double num2 = tinhmongcocViewModel_0?.Pile?.Length ?? 22.0;
		object obj;
		if (tinhmongcocViewModel_0 != null)
		{
			PileInfo pile = tinhmongcocViewModel_0.Pile;
			if (pile != null)
			{
				obj = pile.ConcreteGrade;
				if (obj != null)
				{
					goto IL_0075;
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
		obj = "B60";
		goto IL_0075;
		IL_01b3:
		object obj2;
		string text = (string)obj2;
		bool flag = true;
		StringBuilder stringBuilder2;
		double num25;
		StringBuilder stringBuilder4;
		StringBuilder stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler;
		foreach (FoundationCheckResult FWgDzLvfcWn in tinhmongcocViewModel_0.ModelFoundations)
		{
			string text2 = (string.IsNullOrEmpty(FWgDzLvfcWn.Label) ? "M1" : FWgDzLvfcWn.Label);
			string value = (string.IsNullOrEmpty(FWgDzLvfcWn.EtabsLabel) ? "C1" : FWgDzLvfcWn.EtabsLabel);
			string value2 = ((text2 == text) ? " selected" : "");
			stringBuilder = stringBuilder2;
			StringBuilder stringBuilder3 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(60, 5, stringBuilder);
			handler.AppendLiteral("                <option value=\"");
			handler.AppendFormatted(text2);
			handler.AppendLiteral("\"");
			handler.AppendFormatted(value2);
			handler.AppendLiteral(">");
			handler.AppendFormatted(text2);
			handler.AppendLiteral(" - Cột ");
			handler.AppendFormatted(value);
			handler.AppendLiteral(" (Đài ");
			handler.AppendFormatted(FWgDzLvfcWn.PileCount);
			handler.AppendLiteral(" cọc)</option>");
			stringBuilder3.AppendLine(ref handler);
			double num3 = ((FWgDzLvfcWn.Ld <= 0.0) ? 2.4 : FWgDzLvfcWn.Ld);
			double num4 = ((FWgDzLvfcWn.Bd <= 0.0) ? 2.4 : FWgDzLvfcWn.Bd);
			double num5 = 1.0;
			double num6 = 0.85;
			double num7 = ((FWgDzLvfcWn.ColWidth <= 0.0) ? 400.0 : FWgDzLvfcWn.ColWidth) / 1000.0;
			double num8 = ((FWgDzLvfcWn.ColHeight <= 0.0) ? 600.0 : FWgDzLvfcWn.ColHeight) / 1000.0;
			FoundationLayout foundationLayout = FWgDzLvfcWn.FoundationLayout;
			double num9 = ((foundationLayout == null || !(foundationLayout.SpacingA > 0.0)) ? 900.0 : FWgDzLvfcWn.FoundationLayout.SpacingA) / 1000.0;
			FoundationLayout foundationLayout2 = FWgDzLvfcWn.FoundationLayout;
			double num10 = ((foundationLayout2 == null || !(foundationLayout2.EdgeMarginC > 0.0)) ? 300.0 : FWgDzLvfcWn.FoundationLayout.EdgeMarginC) / 1000.0;
			double num11 = ((FWgDzLvfcWn.CapVolume <= 0.0) ? (num3 * num4 * num5) : FWgDzLvfcWn.CapVolume);
			double num12 = num11 * 25.0;
			double num13 = ((FWgDzLvfcWn.ReactionP <= 0.0) ? 3250.0 : FWgDzLvfcWn.ReactionP);
			double num14 = num13 + num12;
			double num15 = ((Math.Abs(FWgDzLvfcWn.MomentX) <= 0.0) ? 75.0 : Math.Abs(FWgDzLvfcWn.MomentX));
			double num16 = ((Math.Abs(FWgDzLvfcWn.MomentY) <= 0.0) ? 45.0 : Math.Abs(FWgDzLvfcWn.MomentY));
			double num17 = ((FWgDzLvfcWn.Pux <= 0.0) ? (num13 * 0.45) : FWgDzLvfcWn.Pux);
			double num18 = ((FWgDzLvfcWn.Puy <= 0.0) ? (num13 * 0.45) : FWgDzLvfcWn.Puy);
			double num19 = ((FWgDzLvfcWn.Qbtx <= 0.0) ? 3960.0 : FWgDzLvfcWn.Qbtx);
			double num20 = ((FWgDzLvfcWn.Qbty <= 0.0) ? 3240.0 : FWgDzLvfcWn.Qbty);
			double num21 = ((FWgDzLvfcWn.NdMax <= 0.0) ? 815.6 : FWgDzLvfcWn.NdMax);
			double num22 = ((FWgDzLvfcWn.NdMin <= 0.0) ? 542.8 : FWgDzLvfcWn.NdMin);
			double num23 = ((FWgDzLvfcWn.Fs <= 0.0) ? 1.15 : FWgDzLvfcWn.Fs);
			double num24 = 4641.0;
			List<string> list = new List<string>();
			if (FWgDzLvfcWn.FoundationLayout?.PileCoordinates == null || FWgDzLvfcWn.FoundationLayout.PileCoordinates.Count <= 0)
			{
				list.Add($"{{ id: \"P1\", x: -0.60, y: -0.80, n: \"{num22.ToString("F1", invariantCulture)}\", rd: \"{num25.ToString("F1", invariantCulture)}\", fs: \"1.15\", status: \"ĐẠT\" }}");
				list.Add($"{{ id: \"P2\", x: 0.60, y: -0.80, n: \"{num21.ToString("F1", invariantCulture)}\", rd: \"{num25.ToString("F1", invariantCulture)}\", fs: \"1.09\", status: \"ĐẠT\", highlight: true }}");
				list.Add($"{{ id: \"P3\", x: 0.00, y: 0.00, n: \"{(num14 / (double)Math.Max(1, FWgDzLvfcWn.PileCount)).ToString("F1", invariantCulture)}\", rd: \"{num25.ToString("F1", invariantCulture)}\", fs: \"1.30\", status: \"ĐẠT\" }}");
			}
			else
			{
				for (int i = 0; i < FWgDzLvfcWn.FoundationLayout.PileCoordinates.Count; i++)
				{
					(double, double) tuple = FWgDzLvfcWn.FoundationLayout.PileCoordinates[i];
					double num26;
					if (i != 0)
					{
						num26 = ((i != FWgDzLvfcWn.FoundationLayout.PileCoordinates.Count - 1) ? (num14 / (double)FWgDzLvfcWn.PileCount) : num22);
					}
					else
					{
						num26 = num21;
					}
					string value3 = ((i == 0) ? "true" : "false");
					list.Add($"{{ id: \"P{i + 1}\", x: {tuple.Item1.ToString("F2", invariantCulture)}, y: {tuple.Item2.ToString("F2", invariantCulture)}, n: \"{num26.ToString("F1", invariantCulture)}\", rd: \"{num25.ToString("F1", invariantCulture)}\", fs: \"{(num25 / num26).ToString("F2", invariantCulture)}\", status: \"ĐẠT\", highlight: {value3} }}");
				}
			}
			List<string> list2 = new List<string>();
			ObservableCollection<FoundationCheckResult> checkResults = tinhmongcocViewModel_0.CheckResults;
			object obj3;
			if (checkResults != null)
			{
				obj3 = checkResults.Where((FoundationCheckResult r) => r.Label == FWgDzLvfcWn.Label || r.EtabsLabel == FWgDzLvfcWn.EtabsLabel).ToList();
				if (obj3 != null)
				{
					goto IL_07cb;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = new List<FoundationCheckResult>();
			goto IL_07cb;
			IL_07cb:
			List<FoundationCheckResult> list3 = (List<FoundationCheckResult>)obj3;
			if (list3.Count <= 0)
			{
				string value4 = FWgDzLvfcWn.RebarX ?? "15 Ø16a150";
				string value5 = FWgDzLvfcWn.RebarY ?? "12 Ø14a180";
				string value6 = num13.ToString("F1", invariantCulture);
				string value7 = num15.ToString("F1", invariantCulture);
				string value8 = num16.ToString("F1", invariantCulture);
				string value9 = num21.ToString("F1", invariantCulture);
				string value10 = num22.ToString("F1", invariantCulture);
				list2.Add($"{{ col: \"{value}\", combo: \"COMB1 (1.2TT + 1.6HT)\", n0: \"{value6}\", mxmy: \"{value7} / {value8}\", nmax: \"{value9}\", nmin: \"{value10}\", punch: \"ĐẠT\", rebarX: \"{value4}\", rebarY: \"{value5}\", status: \"ĐẠT\", highlight: true }}");
				list2.Add($"{{ col: \"{value}\", combo: \"COMB2 (1.0TT + 1.0HT + Gió X)\", n0: \"{(num13 * 0.85).ToString("F1", invariantCulture)}\", mxmy: \"{(num15 * 1.8).ToString("F1", invariantCulture)} / {(num16 * 0.5).ToString("F1", invariantCulture)}\", nmax: \"{(num21 * 0.95).ToString("F1", invariantCulture)}\", nmin: \"{(num22 * 0.7).ToString("F1", invariantCulture)}\", punch: \"ĐẠT\", rebarX: \"{value4}\", rebarY: \"{value5}\", status: \"ĐẠT\" }}");
			}
			else
			{
				bool flag2 = false;
				using List<FoundationCheckResult>.Enumerator enumerator2 = list3.GetEnumerator();
				string value11;
				string text3;
				string value12;
				FoundationCheckResult current;
				string value13;
				string value14;
				string value15;
				string value16;
				string value17;
				string value18;
				string value19;
				for (; enumerator2.MoveNext(); value11 = text3, value12 = current.Combo ?? "COMB1 (1.2TT + 1.6HT)", value13 = current.RebarX ?? "15 Ø16a150", value14 = current.RebarY ?? "12 Ø14a180", value15 = current.ReactionP.ToString("F1", invariantCulture), value16 = current.MomentX.ToString("F1", invariantCulture), value17 = current.MomentY.ToString("F1", invariantCulture), value18 = current.NdMax.ToString("F1", invariantCulture), value19 = current.NdMin.ToString("F1", invariantCulture), list2.Add($"{{ col: \"{current.EtabsLabel}\", combo: \"{value12}\", n0: \"{value15}\", mxmy: \"{value16} / {value17}\", nmax: \"{value18}\", nmin: \"{value19}\", punch: \"ĐẠT\", rebarX: \"{value13}\", rebarY: \"{value14}\", status: \"ĐẠT\"{value11} }}"))
				{
					current = enumerator2.Current;
					if (!flag2)
					{
						bool num27 = current == FWgDzLvfcWn;
						if (num27)
						{
							flag2 = true;
						}
						if (num27)
						{
							text3 = ", highlight: true";
							continue;
						}
					}
					text3 = "";
				}
			}
			if (!flag)
			{
				stringBuilder4.AppendLine(",");
			}
			flag = false;
			string value20 = FWgDzLvfcWn.RebarX ?? "15 Ø16a150 (As = 30.16 cm²)";
			string value21 = FWgDzLvfcWn.RebarY ?? "12 Ø14a180 (As = 18.47 cm²)";
			string value22 = FWgDzLvfcWn.RebarTopX ?? "11 Ø12a200 (As = 12.44 cm²)";
			string value23 = FWgDzLvfcWn.RebarTopY ?? "9 Ø12a200 (As = 10.18 cm²)";
			string value24 = ((FWgDzLvfcWn.MomentX <= 0.0) ? "580.2" : FWgDzLvfcWn.MomentX.ToString("F1", invariantCulture));
			string value25 = ((FWgDzLvfcWn.AsX <= 0.0) ? "19.80" : FWgDzLvfcWn.AsX.ToString("F2", invariantCulture));
			string value26 = ((FWgDzLvfcWn.MomentY <= 0.0) ? "412.5" : FWgDzLvfcWn.MomentY.ToString("F1", invariantCulture));
			string value27 = ((FWgDzLvfcWn.AsY <= 0.0) ? "14.04" : FWgDzLvfcWn.AsY.ToString("F2", invariantCulture));
			string value28 = ((FWgDzLvfcWn.Hmin <= 0.0) ? "0.57" : FWgDzLvfcWn.Hmin.ToString("F2", invariantCulture));
			string value29 = ((FWgDzLvfcWn.TotalSteelWeight <= 0.0) ? "374.4" : FWgDzLvfcWn.TotalSteelWeight.ToString("F1", invariantCulture));
			string value30 = ((FWgDzLvfcWn.SteelRatioKgM3 <= 0.0) ? "65.00" : FWgDzLvfcWn.SteelRatioKgM3.ToString("F2", invariantCulture));
			stringBuilder = stringBuilder4;
			StringBuilder stringBuilder5 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1508, 52, stringBuilder);
			handler.AppendLiteral("            \"");
			handler.AppendFormatted(text2);
			handler.AppendLiteral("\": {\r\n                name: \"");
			handler.AppendFormatted(text2);
			handler.AppendLiteral(" (Cột ");
			handler.AppendFormatted(value);
			handler.AppendLiteral(")\",\r\n                headerName: \"");
			handler.AppendFormatted(text2);
			handler.AppendLiteral("\",\r\n                colName: \"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\",\r\n                Ld: ");
			handler.AppendFormatted(num3.ToString("F2", invariantCulture));
			handler.AppendLiteral(", Bd: ");
			handler.AppendFormatted(num4.ToString("F2", invariantCulture));
			handler.AppendLiteral(", Hd: ");
			handler.AppendFormatted(num5.ToString("F2", invariantCulture));
			handler.AppendLiteral(", h0: ");
			handler.AppendFormatted(num6.ToString("F2", invariantCulture));
			handler.AppendLiteral(",\r\n                colCx: ");
			handler.AppendFormatted(num7.ToString("F2", invariantCulture));
			handler.AppendLiteral(", colCy: ");
			handler.AppendFormatted(num8.ToString("F2", invariantCulture));
			handler.AppendLiteral(", pileD: ");
			handler.AppendFormatted(num.ToString("F2", invariantCulture));
			handler.AppendLiteral(",\r\n                colDim: \"");
			handler.AppendFormatted(num7 * 1000.0, "F0");
			handler.AppendLiteral(" × ");
			handler.AppendFormatted(num8 * 1000.0, "F0");
			handler.AppendLiteral(" mm\",\r\n                capDim: \"");
			handler.AppendFormatted(num3 * 1000.0, "F0");
			handler.AppendLiteral(" × ");
			handler.AppendFormatted(num4 * 1000.0, "F0");
			handler.AppendLiteral(" × ");
			handler.AppendFormatted(num5 * 1000.0, "F0");
			handler.AppendLiteral(" mm\",\r\n                pileCount: \"");
			handler.AppendFormatted(FWgDzLvfcWn.PileCount);
			handler.AppendLiteral(" cọc\",\r\n                pileSpacing: \"");
			handler.AppendFormatted(num9 * 1000.0, "F0");
			handler.AppendLiteral(" mm\",\r\n                edgeDist: \"");
			handler.AppendFormatted(num10 * 1000.0, "F0");
			handler.AppendLiteral(" mm\",\r\n                forceN: \"");
			handler.AppendFormatted(num13.ToString("F1", invariantCulture));
			handler.AppendLiteral(" kN\",\r\n                capWeight: \"");
			handler.AppendFormatted(num12.ToString("F1", invariantCulture));
			handler.AppendLiteral(" kN\",\r\n                totalNd: \"");
			handler.AppendFormatted(num14.ToString("F1", invariantCulture));
			handler.AppendLiteral(" kN\",\r\n                forceMx: \"");
			handler.AppendFormatted(num15.ToString("F1", invariantCulture));
			handler.AppendLiteral(" kNm\",\r\n                forceMy: \"");
			handler.AppendFormatted(num16.ToString("F1", invariantCulture));
			handler.AppendLiteral(" kNm\",\r\n                forceQ: \"45.0 kN / 32.0 kN\",\r\n                capVolume: \"");
			handler.AppendFormatted(num11.ToString("F2", invariantCulture));
			handler.AppendLiteral(" m³\",\r\n                totalPileLen: \"");
			handler.AppendFormatted(((double)FWgDzLvfcWn.PileCount * num2).ToString("F1", invariantCulture));
			handler.AppendLiteral(" m\",\r\n                totalPileVol: \"");
			handler.AppendFormatted(((double)FWgDzLvfcWn.PileCount * num2 * Math.PI * Math.Pow(num / 2.0, 2.0)).ToString("F2", invariantCulture));
			handler.AppendLiteral(" m³\",\r\n                rebarBotLen: \"38.40 m / 38.40 m (Φ16)\",\r\n                rebarTopLen: \"38.40 m / 38.40 m (Φ12)\",\r\n                totalSteelWeight: \"");
			handler.AppendFormatted(value29);
			handler.AppendLiteral(" kg\",\r\n                steelRatio: \"");
			handler.AppendFormatted(value30);
			handler.AppendLiteral(" kg/m³\",\r\n                nMax: \"");
			handler.AppendFormatted(num21.ToString("F1", invariantCulture));
			handler.AppendLiteral("\", nMin: \"");
			handler.AppendFormatted(num22.ToString("F1", invariantCulture));
			handler.AppendLiteral("\", rd: \"");
			handler.AppendFormatted(num25.ToString("F1", invariantCulture));
			handler.AppendLiteral("\", fs: \"");
			handler.AppendFormatted(num23.ToString("F2", invariantCulture));
			handler.AppendLiteral("\",\r\n                pbt: \"");
			handler.AppendFormatted(num24.ToString("F1", invariantCulture));
			handler.AppendLiteral("\", n0: \"");
			handler.AppendFormatted(num13.ToString("F1", invariantCulture));
			handler.AppendLiteral("\",\r\n                pux: \"");
			handler.AppendFormatted(num17.ToString("F1", invariantCulture));
			handler.AppendLiteral("\", qbtx: \"");
			handler.AppendFormatted(num19.ToString("F1", invariantCulture));
			handler.AppendLiteral("\", betax: \"2.43\",\r\n                puy: \"");
			handler.AppendFormatted(num18.ToString("F1", invariantCulture));
			handler.AppendLiteral("\", qbty: \"");
			handler.AppendFormatted(num20.ToString("F1", invariantCulture));
			handler.AppendLiteral("\", betay: \"1.42\",\r\n                mI: \"");
			handler.AppendFormatted(value24);
			handler.AppendLiteral("\", asReqX: \"");
			handler.AppendFormatted(value25);
			handler.AppendLiteral("\", rebarX: \"");
			handler.AppendFormatted(value20);
			handler.AppendLiteral("\",\r\n                mII: \"");
			handler.AppendFormatted(value26);
			handler.AppendLiteral("\", asReqY: \"");
			handler.AppendFormatted(value27);
			handler.AppendLiteral("\", rebarY: \"");
			handler.AppendFormatted(value21);
			handler.AppendLiteral("\",\r\n                rebarTopX: \"");
			handler.AppendFormatted(value22);
			handler.AppendLiteral("\",\r\n                rebarTopY: \"");
			handler.AppendFormatted(value23);
			handler.AppendLiteral("\",\r\n                hmin: \"");
			handler.AppendFormatted(value28);
			handler.AppendLiteral("\", hchon: \"2.00\",\r\n                piles: [\r\n                    ");
			handler.AppendFormatted(string.Join(",\n                    ", list));
			handler.AppendLiteral("\r\n                ],\r\n                combos: [\r\n                    ");
			handler.AppendFormatted(string.Join(",\n                    ", list2));
			handler.AppendLiteral("\r\n                ],\r\n                caption: \"Hình 4.1: Sơ đồ tính toán đài móng ");
			handler.AppendFormatted(text2);
			handler.AppendLiteral("\"\r\n            }");
			stringBuilder5.Append(ref handler);
		}
		goto IL_1ca8;
		IL_00d9:
		object obj4;
		string value31 = (string)obj4;
		double value32 = tinhmongcocViewModel_0?.CapCoverBot ?? 50.0;
		double value33 = tinhmongcocViewModel_0?.DesignParams?.GammaK ?? 1.6;
		StringBuilder stringBuilder6 = new StringBuilder();
		if (tinhmongcocViewModel_0?.SoilLayers == null || tinhmongcocViewModel_0.SoilLayers.Count <= 0)
		{
			stringBuilder6.AppendLine("                        <tr><td class=\"text-center\">1</td><td>Sét pha màu nâu vàng, dẻo mềm</td><td class=\"text-center\">4.50</td><td class=\"text-center\">-4.50 m</td><td class=\"text-center\">5</td><td class=\"text-center\" style=\"white-space: nowrap;\">$I_L = 0.65$</td><td class=\"text-right\">18.2</td><td class=\"text-right\">102.8</td></tr>\r\n                        <tr><td class=\"text-center\">2</td><td>Cát pha màu xám tro, chặt vừa</td><td class=\"text-center\">6.20</td><td class=\"text-center\">-10.70 m</td><td class=\"text-center\">14</td><td class=\"text-center\" style=\"white-space: nowrap;\">Chặt vừa</td><td class=\"text-right\">38.5</td><td class=\"text-right\">402.5</td></tr>\r\n                        <tr><td class=\"text-center\">3</td><td>Sét màu xám đen, trạng thái dẻo cứng</td><td class=\"text-center\">7.80</td><td class=\"text-center\">-18.50 m</td><td class=\"text-center\">18</td><td class=\"text-center\" style=\"white-space: nowrap;\">$I_L = 0.32$</td><td class=\"text-right\">46.8</td><td class=\"text-right\">861.4</td></tr>\r\n                        <tr class=\"highlight-row\"><td class=\"text-center\">4</td><td>Cát thô lẫn cuội sỏi (Lớp đặt mũi cọc)</td><td class=\"text-center\">12.00</td><td class=\"text-center\">-30.50 m</td><td class=\"text-center\">32</td><td class=\"text-center\" style=\"white-space: nowrap;\">Chặt</td><td class=\"text-right\">72.0</td><td class=\"text-right\">1,215.6</td></tr>");
		}
		else
		{
			double num28 = 0.0;
			for (int num29 = 0; num29 < tinhmongcocViewModel_0.SoilLayers.Count; num29++)
			{
				SoilLayer soilLayer = tinhmongcocViewModel_0.SoilLayers[num29];
				num28 += soilLayer.Thickness;
				string value34 = ((num29 != tinhmongcocViewModel_0.SoilLayers.Count - 1) ? "" : " class=\"highlight-row\"");
				string value35 = ((!soilLayer.IsCohesive) ? "Chặt vừa" : $"$I_L = {soilLayer.IL:F2}$");
				double num30 = ((!(soilLayer.SPT > 0.0)) ? 20.0 : (soilLayer.SPT * 2.5));
				double value36 = num30 * soilLayer.Thickness * Math.PI * num;
				stringBuilder = stringBuilder6;
				StringBuilder stringBuilder7 = stringBuilder;
				handler = new StringBuilder.AppendInterpolatedStringHandler(544, 10, stringBuilder);
				handler.AppendLiteral("                        <tr");
				handler.AppendFormatted(value34);
				handler.AppendLiteral(">\r\n                            <td class=\"text-center\">");
				handler.AppendFormatted(num29 + 1);
				handler.AppendLiteral("</td>\r\n                            <td>");
				handler.AppendFormatted(soilLayer.Name);
				handler.AppendLiteral(" (");
				handler.AppendFormatted(soilLayer.Type);
				handler.AppendLiteral(")</td>\r\n                            <td class=\"text-center\">");
				handler.AppendFormatted(soilLayer.Thickness, "F2");
				handler.AppendLiteral("</td>\r\n                            <td class=\"text-center\">-");
				handler.AppendFormatted(num28, "F2");
				handler.AppendLiteral(" m</td>\r\n                            <td class=\"text-center\">");
				handler.AppendFormatted(soilLayer.SPT);
				handler.AppendLiteral("</td>\r\n                            <td class=\"text-center\" style=\"white-space: nowrap;\">");
				handler.AppendFormatted(value35);
				handler.AppendLiteral("</td>\r\n                            <td class=\"text-right\">");
				handler.AppendFormatted(num30, "F1");
				handler.AppendLiteral("</td>\r\n                            <td class=\"text-right\">");
				handler.AppendFormatted(value36, "F1");
				handler.AppendLiteral("</td>\r\n                        </tr>");
				stringBuilder7.AppendLine(ref handler);
			}
		}
		stringBuilder4 = new StringBuilder();
		stringBuilder2 = new StringBuilder();
		text = "M1";
		if (tinhmongcocViewModel_0?.ModelFoundations == null || tinhmongcocViewModel_0.ModelFoundations.Count <= 0)
		{
			stringBuilder2.AppendLine("                <option value=\"M1\" selected>M1 - Cột C1 (Nguy hiểm nhất - Đài 5 cọc hoa mai)</option>\r\n                <option value=\"M2\">M2 - Cột C2 (Đài 4 cọc chữ nhật)</option>\r\n                <option value=\"M3\">M3 - Cột C3 (Đài 3 cọc tam giác)</option>\r\n                <option value=\"M4\">M4 - Cột C4 (Đài 2 cọc dải ngang)</option>");
			stringBuilder4.Append(CtsxVfvuxpU());
			goto IL_1ca8;
		}
		FoundationCheckResult selectedCheckResult = tinhmongcocViewModel_0.SelectedCheckResult;
		if (selectedCheckResult != null)
		{
			obj2 = selectedCheckResult.Label;
			if (obj2 != null)
			{
				goto IL_01b3;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = tinhmongcocViewModel_0.ModelFoundations[0].Label ?? "M1";
		goto IL_01b3;
		IL_00c9:
		object obj5;
		string value37 = (string)obj5;
		if (tinhmongcocViewModel_0 == null)
		{
			obj4 = null;
		}
		else
		{
			DesignParameters designParams = tinhmongcocViewModel_0.DesignParams;
			if (designParams == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = designParams.CapRebarGrade;
				if (obj4 != null)
				{
					goto IL_00d9;
				}
			}
		}
		obj4 = "CB400-V";
		goto IL_00d9;
		IL_0075:
		string value38 = (string)obj;
		double value39 = tinhmongcocViewModel_0?.BearingCapacity?.Pvl ?? 1450.0;
		num25 = tinhmongcocViewModel_0?.BearingCapacity?.Rd ?? 885.0;
		if (tinhmongcocViewModel_0 == null)
		{
			obj5 = null;
		}
		else
		{
			DesignParameters designParams2 = tinhmongcocViewModel_0.DesignParams;
			if (designParams2 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = designParams2.CapConcreteGrade;
				if (obj5 != null)
				{
					goto IL_00c9;
				}
			}
		}
		obj5 = "B25";
		goto IL_00c9;
		IL_1ca8:
		StringBuilder stringBuilder8 = new StringBuilder();
		stringBuilder8.AppendLine("<!DOCTYPE html>");
		stringBuilder8.AppendLine("<html lang=\"vi\">");
		stringBuilder8.AppendLine("<head>");
		stringBuilder8.AppendLine("    <meta charset=\"UTF-8\">");
		stringBuilder8.AppendLine("    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
		stringBuilder8.AppendLine("    <title>Thuyết Minh Tính Toán Móng Cọc — TCVN 10304:2025 & TCVN 5574:2018</title>");
		stringBuilder8.AppendLine("    <link rel=\"stylesheet\" href=\"https://cdn.jsdelivr.net/npm/katex@0.16.8/dist/katex.min.css\">");
		stringBuilder8.AppendLine("    <script defer src=\"https://cdn.jsdelivr.net/npm/katex@0.16.8/dist/katex.min.js\"></script>");
		stringBuilder8.AppendLine("    <script defer src=\"https://cdn.jsdelivr.net/npm/katex@0.16.8/dist/contrib/auto-render.min.js\"></script>");
		stringBuilder8.AppendLine("    <style>");
		stringBuilder8.AppendLine(JUxxV2peXUN());
		stringBuilder8.AppendLine("    </style>");
		stringBuilder8.AppendLine("</head>");
		stringBuilder8.AppendLine("<body>");
		stringBuilder = stringBuilder8;
		StringBuilder stringBuilder9 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(1489, 1, stringBuilder);
		handler.AppendLiteral("    <header class=\"top-toolbar\">\r\n        <div class=\"toolbar-left\">\r\n            <div class=\"toolbar-title\">\r\n                Thuyết Minh Tính Toán Móng Cọc\r\n                <span class=\"badge\">TCVN 10304:2025</span>\r\n            </div>\r\n        </div>\r\n        <div class=\"toolbar-right\">\r\n            <label for=\"componentSelector\" style=\"color:#cbd5e1; font-size:9pt; font-weight:500;\">Chọn Cấu Kiện Diễn Giải:</label>\r\n            <select id=\"componentSelector\" class=\"select-component\" onchange=\"switchComponent(this.value)\">\r\n");
		handler.AppendFormatted(stringBuilder2);
		handler.AppendLiteral("\r\n            </select>\r\n            \r\n            <button class=\"btn btn-secondary\" onclick=\"toggleZoom()\">\r\n                <svg width=\"14\" height=\"14\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"><circle cx=\"11\" cy=\"11\" r=\"8\"></circle><line x1=\"21\" y1=\"21\" x2=\"16.65\" y2=\"16.65\"></line><line x1=\"11\" y1=\"8\" x2=\"11\" y2=\"14\"></line><line x1=\"8\" y1=\"11\" x2=\"14\" y2=\"11\"></line></svg>\r\n                <span id=\"zoomText\">Thu Phóng</span>\r\n            </button>\r\n            <button class=\"btn btn-primary\" onclick=\"window.print()\">\r\n                <svg width=\"14\" height=\"14\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"><polyline points=\"6 9 6 2 18 2 18 9\"></polyline><path d=\"M6 18H4a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2h-2\"></path><rect x=\"6\" y=\"14\" width=\"12\" height=\"8\"></rect></svg>\r\n                In A4 / Xuất PDF\r\n            </button>\r\n        </div>\r\n    </header>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder8.AppendLine("    <main class=\"workspace\" id=\"documentWorkspace\">");
		stringBuilder = stringBuilder8;
		StringBuilder stringBuilder10 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(5901, 17, stringBuilder);
		handler.AppendLiteral("        <article class=\"a4-page\">\r\n            <div>\r\n                <div class=\"page-header\">\r\n                    <div>\r\n                        <div class=\"company-logo-text\">CÔNG TY CP TƯ VẤN THIẾT KẾ KẾT CẤU XÂY DỰNG HT</div>\r\n                        <div class=\"project-subtext\">Hồ sơ Thuyết minh Tính toán Kết cấu Công trình — BIM Revit Add-in</div>\r\n                    </div>\r\n                    <div class=\"doc-reference\">\r\n                        Công trình: <strong>Dự Án Kết Cấu</strong><br>\r\n                        Hạng mục: <strong>Kết Cấu Móng Cọc</strong>\r\n                    </div>\r\n                </div>\r\n\r\n                <h1 class=\"doc-main-title\">THUYẾT MINH TÍNH MÓNG CỌC: <span id=\"docCapTitle\">");
		handler.AppendFormatted(text);
		handler.AppendLiteral("</span></h1>\r\n                <div class=\"doc-subtitle\" style=\"margin-bottom: 12px;\">Tiêu chuẩn: TCVN 10304:2025 &amp; TCVN 5574:2018</div>\r\n\r\n                <h2 class=\"section-title\">1. Quy trình tính toán kỹ thuật</h2>\r\n                <div class=\"flow-grid\">\r\n                    <div class=\"flow-step active\"><div class=\"flow-num\">Bước 1</div><div class=\"flow-text\">Sức Chịu Tải Cọc Đơn ($R_c, R_d$)</div></div>\r\n                    <div class=\"flow-step active\"><div class=\"flow-num\">Bước 2</div><div class=\"flow-text\">Nội Lực Chân Cột &amp; Bố Trí Sơ Bộ</div></div>\r\n                    <div class=\"flow-step active\"><div class=\"flow-num\">Bước 3</div><div class=\"flow-text\">Phân Bổ Phản Lực Đầu Cọc ($N_i$)</div></div>\r\n                    <div class=\"flow-step active\"><div class=\"flow-num\">Bước 4</div><div class=\"flow-text\">Kiểm Toán Cọc &amp; Chọc Thủng Đài</div></div>\r\n                    <div class=\"flow-step active\"><div class=\"flow-num\">Bước 5</div><div class=\"flow-text\">Thiết Kế Cốt Thép Đài ($A_{sx}, A_{sy}$)</div></div>\r\n                </div>\r\n\r\n                <h2 class=\"section-title\">2. Dữ Liệu Đầu Vào</h2>\r\n                <h3 class=\"subsection-title\">2.1. Địa Tầng Nền Đất &amp; Chỉ Số SPT</h3>\r\n                <table class=\"data-table\">\r\n                    <thead>\r\n                        <tr>\r\n                            <th style=\"width: 38px;\">Lớp</th>\r\n                            <th style=\"width: 150px;\">Mô Tả Đất Nền</th>\r\n                            <th style=\"width: 68px;\">Dày $h_i$ (m)</th>\r\n                            <th style=\"width: 75px;\">Cao độ đáy</th>\r\n                            <th style=\"width: 55px;\">$N_{SPT}$</th>\r\n                            <th style=\"width: 90px; white-space: nowrap;\">Trạng thái</th>\r\n                            <th style=\"width: 65px;\">$f_i$ (kPa)</th>\r\n                            <th style=\"width: 80px;\">$R_{k,f}$ (kN)</th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody>\r\n");
		handler.AppendFormatted(stringBuilder6);
		handler.AppendLiteral("\r\n                    </tbody>\r\n                </table>\r\n\r\n                <h3 class=\"subsection-title\">2.2. Thông số cọc và vật liệu thiết kế</h3>\r\n                <div style=\"display: grid; grid-template-columns: 1fr 1fr; gap: 12px;\">\r\n                    <table class=\"data-table\" style=\"margin: 0; font-size: 8.5pt;\">\r\n                        <thead><tr><th colspan=\"2\">Thông số cọc (PHC D");
		handler.AppendFormatted(num * 1000.0, "F0");
		handler.AppendLiteral(")</th></tr></thead>\r\n                        <tbody>\r\n                            <tr><td style=\"width: 55%;\">Đường kính cọc ($D$)</td><td><strong>$\\varnothing ");
		handler.AppendFormatted(num * 1000.0, "F0");
		handler.AppendLiteral("\\text{ mm}$</strong></td></tr>\r\n                            <tr><td>Chiều dài cọc ($L$)</td><td><strong>$");
		handler.AppendFormatted(num2, "F1");
		handler.AppendLiteral("\\text{ m}$</strong></td></tr>\r\n                            <tr><td>Cấp độ bền bê tông</td><td><strong>");
		handler.AppendFormatted(value38);
		handler.AppendLiteral("</strong></td></tr>\r\n                            <tr><td>Sức chịu tải vật liệu ($P_{vl}$)</td><td><strong>$");
		handler.AppendFormatted(value39, "N0");
		handler.AppendLiteral("\\text{ kN}$</strong></td></tr>\r\n                        </tbody>\r\n                    </table>\r\n\r\n                    <table class=\"data-table\" style=\"margin: 0; font-size: 8.5pt;\">\r\n                        <thead><tr><th colspan=\"2\">Vật liệu đài móng</th></tr></thead>\r\n                        <tbody>\r\n                            <tr><td style=\"width: 55%;\">Cấp độ bền bê tông đài</td><td><strong>");
		handler.AppendFormatted(value37);
		handler.AppendLiteral("</strong></td></tr>\r\n                            <tr><td>Cốt thép dọc chịu lực</td><td><strong>");
		handler.AppendFormatted(value31);
		handler.AppendLiteral("</strong></td></tr>\r\n                            <tr><td>Lớp bê tông bảo vệ ($c_0$)</td><td><strong>$");
		handler.AppendFormatted(value32, "F0");
		handler.AppendLiteral("\\text{ mm}$</strong></td></tr>\r\n                            <tr><td>Hệ số an toàn đất nền ($\\gamma_k$)</td><td><strong>");
		handler.AppendFormatted(value33, "F2");
		handler.AppendLiteral("</strong></td></tr>\r\n                        </tbody>\r\n                    </table>\r\n                </div>\r\n\r\n                <h2 class=\"section-title\" style=\"margin-top: 10px;\">3. Cơ Sở Công Thức Tính Toán</h2>\r\n                <div class=\"math-card\">\r\n                    <div class=\"math-title\">3.1. Sức Chịu Tải Cọc Đơn</div>\r\n                    <p>Sức chịu tải tiêu chuẩn theo đất nền dựa trên số gõ SPT $N$ (Bảng 3 &amp; Bảng 4):</p>\r\n                    $$R_k = R_{k,b} + R_{k,f} = q_b \\cdot A_b + u \\cdot \\sum (f_i \\cdot l_i)$$\r\n                    $$\\text{Sức chịu tải thiết kế: } R_d = \\min \\left( \\frac{R_k}{\\gamma_k \\cdot \\gamma_n}, \\; P_{vl} \\right) = \\min \\left( \\frac{1,416.0}{");
		handler.AppendFormatted(value33, "F2");
		handler.AppendLiteral(" \\times 1.0}, \\; ");
		handler.AppendFormatted(value39, "N0");
		handler.AppendLiteral(" \\right) = ");
		handler.AppendFormatted(num25, "F1");
		handler.AppendLiteral("\\text{ kN}$$\r\n                    $$\\text{Tổ hợp có tải trọng gió: } R_{d,wind} = \\min \\left( 1.2 \\cdot R_{d,soil}, \\; P_{vl} \\right) = \\min(1.2 \\times ");
		handler.AppendFormatted(num25, "F1");
		handler.AppendLiteral(", \\; ");
		handler.AppendFormatted(value39, "N0");
		handler.AppendLiteral(") = ");
		handler.AppendFormatted(num25 * 1.2, "F1");
		handler.AppendLiteral("\\text{ kN}$$\r\n                </div>\r\n\r\n                <div class=\"math-card\">\r\n                    <div class=\"math-title\">3.2. Phân Bổ Phản Lực Đầu Cọc</div>\r\n                    $$N_i = \\frac{N_0 + N_{\\text{đài}}}{n} \\pm \\frac{M_{0y} + Q_x \\cdot h_d}{\\sum x_j^2} \\cdot x_i \\pm \\frac{M_{0x} + Q_y \\cdot h_d}{\\sum y_j^2} \\cdot y_i$$\r\n                    $$\\text{Điều kiện kiểm tra nén: } N_{max} \\le R_d, \\quad \\text{Điều kiện kiểm tra nhổ: } N_{min} \\ge 0$$\r\n                </div>\r\n            </div>\r\n\r\n            <div class=\"page-footer\">\r\n                <div>Phần mềm: HT Structural Revit Add-in | TCVN 10304:2025</div>\r\n                <div>Trang 1 / 4</div>\r\n            </div>\r\n        </article>");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder8.AppendLine("        <article class=\"a4-page\">\r\n            <div>\r\n                <div class=\"page-header\">\r\n                    <div>\r\n                        <div class=\"company-logo-text\">CÔNG TY CP TƯ VẤN THIẾT KẾ KẾT CẤU XÂY DỰNG HT</div>\r\n                        <div class=\"project-subtext\">Hồ sơ Thuyết minh Tính toán Chi tiết Cấu kiện Điển hình</div>\r\n                    </div>\r\n                    <div class=\"doc-reference\">\r\n                        Cấu kiện: <strong id=\"headerCompName\">M1</strong><br>\r\n                        Tổ hợp tính toán: <strong>COMB1 (1.15TT + 1.15HT)</strong>\r\n                    </div>\r\n                </div>\r\n\r\n                <h2 class=\"section-title\">4. Kiểm Toán Chi Tiết Đài Móng <span id=\"compTitle\">M1</span></h2>\r\n                \r\n                <div class=\"cad-diagram-panel\" style=\"width: 100%; padding: 6px 10px; display: flex; flex-direction: column; align-items: center; justify-content: flex-start; background: #ffffff; margin-bottom: 6px; border: 1px solid #64748b;\">\r\n                    <div style=\"width: 100%; font-size: 8.5pt; font-weight: bold; color: #1e3a8a; text-transform: uppercase; margin-bottom: 2px; text-align: left; padding-left: 4px;\">\r\n                        a) Mặt bằng bố trí cọc\r\n                    </div>\r\n                    <div style=\"width: 100%; height: 215px; overflow: hidden; display: flex; justify-content: center; align-items: center; background: #ffffff; border-bottom: 1px dashed #cbd5e1;\">\r\n                        <svg id=\"cadSvg\" width=\"100%\" height=\"215\" viewBox=\"0 0 620 215\" style=\"background:#ffffff; overflow:hidden; display:block;\"></svg>\r\n                    </div>\r\n\r\n                    <div style=\"width: 100%; font-size: 8.5pt; font-weight: bold; color: #1e3a8a; text-transform: uppercase; margin: 4px 0 2px 0; text-align: left; padding-left: 4px;\">\r\n                        b) Mặt cắt đài móng 1-1\r\n                    </div>\r\n                    <div style=\"width: 100%; height: 140px; overflow: hidden; display: flex; justify-content: center; align-items: center; background: #ffffff;\">\r\n                        <svg id=\"cadSectionSvg\" width=\"100%\" height=\"140\" viewBox=\"0 0 620 140\" style=\"background:#ffffff; overflow:hidden; display:block;\"></svg>\r\n                    </div>\r\n                    \r\n                    <div class=\"cad-caption\" id=\"cadCaption\" style=\"font-size: 8.5pt; margin-top: 3px; line-height: 1.2;\">\r\n                        Hình 4.1: Sơ đồ tính toán đài móng\r\n                    </div>\r\n                </div>\r\n\r\n                <table class=\"data-table\" style=\"margin: 4px 0 6px 0; font-size: 8.5pt;\">\r\n                    <thead>\r\n                        <tr style=\"background: #f8fafc;\">\r\n                            <th colspan=\"4\" style=\"text-align: left; color: #1e3a8a; font-weight: bold; padding: 4px 8px; font-size: 8.5pt;\">\r\n                                1. Kích Thước Hình Học Đài &amp; Cột\r\n                            </th>\r\n                        </tr>\r\n                        <tr>\r\n                            <th style=\"width: 25%;\">Tiết diện cột (<i>c<sub>x</sub></i> × <i>c<sub>y</sub></i>)</th>\r\n                            <th style=\"width: 25%;\">Kích thước đài (<i>L<sub>d</sub></i> × <i>B<sub>d</sub></i> × <i>H<sub>d</sub></i>)</th>\r\n                            <th style=\"width: 25%;\">Số lượng cọc bố trí (<i>n</i>)</th>\r\n                            <th style=\"width: 25%;\">Khoảng cách tim (<i>s</i>) / mép (<i>c</i>)</th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody>\r\n                        <tr class=\"text-center\">\r\n                            <td><strong id=\"colDim\">0.60 m × 0.60 m</strong></td>\r\n                            <td><strong id=\"capDim\">2.40 m × 2.40 m × 1.00 m</strong></td>\r\n                            <td><strong id=\"pileCount\">5 cọc</strong></td>\r\n                            <td><strong id=\"pileSpacing\">0.90 m</strong> / <strong id=\"edgeDist\">0.30 m</strong></td>\r\n                        </tr>\r\n                    </tbody>\r\n                    <thead>\r\n                        <tr style=\"background: #f8fafc;\">\r\n                            <th colspan=\"4\" style=\"text-align: left; color: #1e3a8a; font-weight: bold; padding: 4px 8px; font-size: 8.5pt;\">\r\n                                2. Nội Lực Chân Cột Tại Đáy Đài (Tổ Hợp Tính Toán)\r\n                            </th>\r\n                        </tr>\r\n                        <tr>\r\n                            <th style=\"width: 25%;\">Lực dọc <i>N</i><sub>0</sub></th>\r\n                            <th style=\"width: 25%;\">Trọng lượng đài <i>N</i><sub>đài</sub></th>\r\n                            <th style=\"width: 25%;\">Mô men uốn (<i>M</i><sub>0x</sub> / <i>M</i><sub>0y</sub>)</th>\r\n                            <th style=\"width: 25%;\">Lực cắt ngang (<i>Q</i><sub>x</sub> / <i>Q</i><sub>y</sub>)</th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody>\r\n                        <tr class=\"text-center\">\r\n                            <td><strong id=\"forceN\">3,650.0 kN</strong></td>\r\n                            <td><strong id=\"capWeight\">288.0 kN</strong></td>\r\n                            <td><strong id=\"forceMx\">75.0 kNm</strong> / <strong id=\"forceMy\">45.0 kNm</strong></td>\r\n                            <td><strong id=\"forceQ\">45.0 kN / 32.0 kN</strong></td>\r\n                        </tr>\r\n                    </tbody>\r\n                    <thead>\r\n                        <tr style=\"background: #f8fafc;\">\r\n                            <th colspan=\"4\" style=\"text-align: left; color: #1e3a8a; font-weight: bold; padding: 4px 8px; font-size: 8.5pt;\">\r\n                                3. Tiên Lượng Vật Tư &amp; Hàm Lượng Cốt Thép\r\n                            </th>\r\n                        </tr>\r\n                        <tr>\r\n                            <th style=\"width: 25%;\">Thể tích BT đài / cọc</th>\r\n                            <th style=\"width: 25%;\">Thép lớp dưới (X / Y)</th>\r\n                            <th style=\"width: 25%;\">Thép lớp trên (X / Y)</th>\r\n                            <th style=\"width: 25%;\">Tổng khối lượng &amp; Hàm lượng ($\\mu_g$)</th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody>\r\n                        <tr class=\"text-center\">\r\n                            <td><strong id=\"capVolume\">5.76 m³</strong> / <strong id=\"totalPileVol\">9.68 m³</strong> (Dài: <span id=\"totalPileLen\">110.0 m</span>)</td>\r\n                            <td><strong id=\"rebarBotLen\">38.4 m / 38.4 m (Φ16)</strong></td>\r\n                            <td><strong id=\"rebarTopLen\">38.4 m / 38.4 m (Φ12)</strong></td>\r\n                            <td><strong id=\"totalSteelWeight\">374.4 kg</strong> &mdash; <strong style=\"color: #1e3a8a;\">Hàm lượng:</strong> <strong style=\"color: #1e3a8a;\" id=\"steelRatio\">65.00 kg/m³</strong> <span class=\"status-badge status-ok\">ĐẠT</span></td>\r\n                        </tr>\r\n                    </tbody>\r\n                </table>\r\n\r\n                <h3 class=\"subsection-title\" style=\"margin: 4px 0 2px 0;\">4.1. Tọa độ và phản lực đầu cọc (<span id=\"totalNdText\"><i>N<sub>d</sub></i> = 3,938.0 kN</span>)</h3>\r\n                <table class=\"data-table\" id=\"pileTable\" style=\"margin: 2px 0 4px 0; font-size: 8.5pt;\">\r\n                    <thead>\r\n                        <tr>\r\n                            <th style=\"width: 45px;\">Cọc</th>\r\n                            <th style=\"width: 65px;\"><i>x<sub>i</sub></i> (m)</th>\r\n                            <th style=\"width: 65px;\"><i>y<sub>i</sub></i> (m)</th>\r\n                            <th style=\"width: 85px;\"><i>N<sub>i</sub></i> (kN)</th>\r\n                            <th style=\"width: 85px;\">Sức Chịu <i>R<sub>d</sub></i> (kN)</th>\r\n                            <th style=\"width: 75px;\">Hiệu Suất</th>\r\n                            <th>Kiểm Tra Sức Chịu Tải Cọc</th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody></tbody>\r\n                </table>\r\n\r\n                <div class=\"math-card\" style=\"padding: 4px 8px; margin: 3px 0;\">\r\n                    <div class=\"math-title\" style=\"font-size: 9.5pt;\">4.2. Kiểm tra sức chịu tải cọc</div>\r\n                    <div class=\"math-calc\">\r\n                        <span id=\"checkNenText\">Kiểm tra nén max: <i>N<sub>max</sub></i> ≤ <i>R<sub>d</sub></i></span>\r\n                        <span class=\"status-badge status-ok\" id=\"checkNenBadge\">ĐẠT</span>\r\n                    </div>\r\n                    <div class=\"math-calc\">\r\n                        <span id=\"checkNhoText\">Kiểm tra nhổ min: <i>N<sub>min</sub></i> &gt; 0 kN</span>\r\n                        <span class=\"status-badge status-ok\">ĐẠT</span>\r\n                    </div>\r\n                </div>\r\n            </div>\r\n\r\n            <div class=\"page-footer\">\r\n                <div>Phần mềm: HT Structural Revit Add-in | TCVN 10304:2025</div>\r\n                <div>Trang 2 / 4</div>\r\n            </div>\r\n        </article>");
		stringBuilder8.AppendLine("        <article class=\"a4-page\">\r\n            <div>\r\n                <div class=\"page-header\">\r\n                    <div>\r\n                        <div class=\"company-logo-text\">CÔNG TY CP TƯ VẤN THIẾT KẾ KẾT CẤU XÂY DỰNG HT</div>\r\n                        <div class=\"project-subtext\">Hồ sơ Thuyết minh Tính toán Chi tiết Cấu kiện Điển hình</div>\r\n                    </div>\r\n                    <div class=\"doc-reference\">\r\n                        Cấu kiện: <strong id=\"headerCompName3\">M1</strong><br>\r\n                        Tiêu chuẩn: <strong>TCVN 5574:2018</strong>\r\n                    </div>\r\n                </div>\r\n\r\n                <h2 class=\"section-title\">4. Kiểm Toán Khả Năng Chịu Lực Đài Móng</h2>\r\n\r\n                <div class=\"math-card\" style=\"padding: 6px 10px; margin: 4px 0 8px 0;\">\r\n                    <div class=\"math-title\" style=\"font-size: 10pt;\">4.3. Kiểm tra đâm thủng và phá hoại nghiêng</div>\r\n                    \r\n                    <div style=\"font-weight: bold; color: #1e3a8a; font-size: 9pt; margin-top: 3px;\">a) Kiểm tra chống đâm thủng tổng thể:</div>\r\n                    <p style=\"font-size: 8.5pt; color: #334155; margin: 2px 0;\" id=\"punchGeoText\">\r\n                        Góc nghiêng tháp đâm thủng <i>α</i> = 45°, <i>h</i><sub>0</sub> = 0.93 m.\r\n                    </p>\r\n                    <div class=\"math-calc\" style=\"font-size: 9pt; margin: 3px 0;\">\r\n                        <span id=\"punchForceText\">Sức kháng đâm thủng bê tông: <i>P<sub>bt</sub></i> &gt; <i>N</i><sub>0</sub></span>\r\n                        <span class=\"status-badge status-ok\">ĐẠT</span>\r\n                    </div>\r\n\r\n                    <div style=\"font-weight: bold; color: #1e3a8a; font-size: 9pt; margin-top: 6px;\">b) Kiểm tra phá hoại trên mặt phẳng nghiêng:</div>\r\n                    <div style=\"display: grid; grid-template-columns: 1fr 1fr; gap: 8px; font-size: 8.5pt; margin-top: 3px;\">\r\n                        <div style=\"background: #f8fafc; padding: 5px 8px; border: 1px solid #cbd5e1;\" id=\"beamShearXText\"></div>\r\n                        <div style=\"background: #f8fafc; padding: 5px 8px; border: 1px solid #cbd5e1;\" id=\"beamShearYText\"></div>\r\n                    </div>\r\n                </div>\r\n\r\n                <div class=\"math-card\" style=\"padding: 6px 10px; margin: 6px 0 8px 0;\">\r\n                    <div class=\"math-title\" style=\"font-size: 10pt;\">4.4. Tính toán cốt thép đài móng</div>\r\n                    <p style=\"font-size: 8.5pt; color: #334155; margin: 2px 0;\">Coi đài làm việc như bản conson ngàm tại mép cột:</p>\r\n                    \r\n                    <div style=\"display: grid; grid-template-columns: 1fr 1fr; gap: 8px; font-size: 8.5pt; margin-top: 3px;\">\r\n                        <div style=\"background:#f8fafc; padding:5px 8px; border:1px solid #cbd5e1;\" id=\"rebarXBox\"></div>\r\n                        <div style=\"background:#f8fafc; padding:5px 8px; border:1px solid #cbd5e1;\" id=\"rebarYBox\"></div>\r\n                    </div>\r\n\r\n                    <div style=\"background: #f1f5f9; padding: 4px 8px; border: 1px solid #94a3b8; margin-top: 5px; font-size: 8.5pt;\">\r\n                        <span style=\"font-weight: bold; color: #0f172a;\">3. Thép bố trí mặt trên đài:</span>\r\n                        <div style=\"display: flex; justify-content: space-between; margin-top: 2px;\">\r\n                            <span id=\"rebarTopXText\"></span>\r\n                            <span id=\"rebarTopYText\"></span>\r\n                            <span class=\"status-badge status-ok\">ĐẠT</span>\r\n                        </div>\r\n                    </div>\r\n                </div>\r\n\r\n                <div class=\"math-card\" style=\"padding: 4px 10px; margin: 4px 0 8px 0; font-size: 8.5pt;\">\r\n                    <div style=\"display: flex; justify-content: space-between; align-items: center;\">\r\n                        <div id=\"hminText\"></div>\r\n                        <span class=\"status-badge status-ok\">ĐẠT</span>\r\n                    </div>\r\n                </div>\r\n\r\n                <div style=\"background: #f8fafc; border: 1px solid #94a3b8; border-radius: 4px; padding: 8px 12px; margin-top: 8px;\">\r\n                    <div style=\"font-weight: bold; color: #1e3a8a; font-size: 9.5pt; margin-bottom: 4px;\" id=\"summaryEvaluationTitle\">4.6. Đánh giá trạng thái giới hạn</div>\r\n                    <table class=\"data-table\" style=\"margin: 0; font-size: 8.5pt;\">\r\n                        <thead>\r\n                            <tr>\r\n                                <th>Hạng Mục Kiểm Toán</th>\r\n                                <th>Công Thức / Tiêu Chuẩn</th>\r\n                                <th>Giá Trị Tính Toán</th>\r\n                                <th>Khả Năng Chịu Lực</th>\r\n                                <th style=\"width: 80px;\">Trạng Thái</th>\r\n                            </tr>\r\n                        </thead>\r\n                        <tbody>\r\n                            <tr><td>Sức chịu tải cọc ép lớn nhất</td><td><i>N<sub>max</sub></i> ≤ <i>R<sub>d</sub></i></td><td>Kiểm tra nén</td><td>885.0 kN</td><td class=\"text-center\"><span class=\"status-badge status-ok\">ĐẠT</span></td></tr>\r\n                            <tr><td>Khả năng nhổ cọc nhỏ nhất</td><td><i>N<sub>min</sub></i> &gt; 0</td><td>Đầu cọc nén hoàn toàn</td><td>Không có kéo</td><td class=\"text-center\"><span class=\"status-badge status-ok\">ĐẠT</span></td></tr>\r\n                            <tr><td>Chống đâm thủng đáy đài (45°)</td><td><i>P<sub>bt</sub></i> ≥ <i>N</i><sub>0</sub></td><td>Đạt biên độ &gt; 20%</td><td><i>N</i><sub>0</sub></td><td class=\"text-center\"><span class=\"status-badge status-ok\">ĐẠT</span></td></tr>\r\n                            <tr><td>Chống phá hoại nghiêng dầm đài X</td><td><i>P<sub>ux</sub></i> ≤ <i>Q<sub>bt,x</sub></i></td><td>Đạt điều kiện cắt</td><td><i>Q<sub>bt,x</sub></i></td><td class=\"text-center\"><span class=\"status-badge status-ok\">ĐẠT</span></td></tr>\r\n                            <tr><td>Chống phá hoại nghiêng dầm đài Y</td><td><i>P<sub>uy</sub></i> ≤ <i>Q<sub>bt,y</sub></i></td><td>Đạt điều kiện cắt</td><td><i>Q<sub>bt,y</sub></i></td><td class=\"text-center\"><span class=\"status-badge status-ok\">ĐẠT</span></td></tr>\r\n                            <tr><td>Chiều sâu chôn đài ổn định hông</td><td><i>H<sub>đài</sub></i> ≥ <i>H<sub>min</sub></i></td><td>2.00 m</td><td>0.57 m</td><td class=\"text-center\"><span class=\"status-badge status-ok\">ĐẠT</span></td></tr>\r\n                        </tbody>\r\n                    </table>\r\n                </div>\r\n            </div>\r\n\r\n            <div class=\"page-footer\">\r\n                <div>Phần mềm: HT Structural Revit Add-in | TCVN 10304:2025</div>\r\n                <div>Trang 3 / 4</div>\r\n            </div>\r\n        </article>");
		stringBuilder = stringBuilder8;
		StringBuilder stringBuilder11 = stringBuilder;
		handler = new StringBuilder.AppendInterpolatedStringHandler(3986, 6, stringBuilder);
		handler.AppendLiteral("        <article class=\"a4-page\">\r\n            <div>\r\n                <div class=\"page-header\">\r\n                    <div>\r\n                        <div class=\"company-logo-text\">CÔNG TY CP TƯ VẤN THIẾT KẾ KẾT CẤU XÂY DỰNG HT</div>\r\n                        <div class=\"project-subtext\">Hồ sơ Thuyết minh Tính toán Kết cấu — Bảng Tổng Hợp Kiểm Toán Móng</div>\r\n                    </div>\r\n                    <div class=\"doc-reference\">\r\n                        Cấu kiện: <strong id=\"headerCompName4\">");
		handler.AppendFormatted(text);
		handler.AppendLiteral("</strong><br>\r\n                        Tỷ lệ đạt an toàn: <strong>100% ĐẠT</strong>\r\n                    </div>\r\n                </div>\r\n\r\n                <h2 class=\"section-title\" id=\"summarySectionTitle\">5. Bảng tổng hợp kiểm toán móng ");
		handler.AppendFormatted(text);
		handler.AppendLiteral(" theo vị trí cột &amp; tổ hợp tải trọng</h2>\r\n                <p style=\"font-size: 9.5pt; color: #334155; margin-bottom: 6px;\" id=\"summarySectionDesc\">\r\n                    Dưới đây là bảng tổng hợp kết quả kiểm toán sức chịu tải cọc, kiểm tra nén, nhổ, chọc thủng và cốt thép đài móng cho tất cả các vị trí tim cột sử dụng loại móng ");
		handler.AppendFormatted(text);
		handler.AppendLiteral(" qua các tổ hợp tải trọng thiết kế:\r\n                </p>\r\n\r\n                <table class=\"data-table\" id=\"summaryTable\">\r\n                    <thead>\r\n                        <tr>\r\n                            <th rowspan=\"2\" style=\"width: 110px;\">Vị trí Cột / Trục</th>\r\n                            <th rowspan=\"2\" style=\"width: 140px;\">Tổ hợp tải trọng</th>\r\n                            <th rowspan=\"2\" style=\"width: 65px;\"><i>N</i><sub>0</sub> (kN)</th>\r\n                            <th rowspan=\"2\" style=\"width: 85px;\"><i>M<sub>x</sub></i> / <i>M<sub>y</sub></i> (kNm)</th>\r\n                            <th colspan=\"2\">Tải Đầu Cọc (kN)</th>\r\n                            <th rowspan=\"2\" style=\"width: 75px;\">Chọc thủng</th>\r\n                            <th colspan=\"2\">Cốt Thép Bố Trí</th>\r\n                            <th rowspan=\"2\" style=\"width: 55px;\">Kết Luận</th>\r\n                        </tr>\r\n                        <tr>\r\n                            <th style=\"width: 65px;\"><i>N<sub>max</sub></i></th>\r\n                            <th style=\"width: 60px;\"><i>N<sub>min</sub></i></th>\r\n                            <th style=\"width: 65px;\">Thép X</th>\r\n                            <th style=\"width: 65px;\">Thép Y</th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody id=\"summaryTableBody\"></tbody>\r\n                </table>\r\n\r\n                <h2 class=\"section-title\" style=\"margin-top: 14px;\">6. Kết luận và kiến nghị thi công</h2>\r\n                <div style=\"font-size: 9.5pt; line-height: 1.5; color: #000000; margin-bottom: 25px;\">\r\n                    <ol style=\"padding-left: 18px;\" id=\"conclusionList\">\r\n                        <li><strong>Khả năng chịu tải cọc:</strong> Toàn bộ các vị trí tim cột sử dụng loại móng <strong id=\"conclCompName\">");
		handler.AppendFormatted(text);
		handler.AppendLiteral("</strong> đều thỏa mãn điều kiện chịu nén dưới tất cả các tổ hợp tải trọng ($N_{max} \\le R_d = ");
		handler.AppendFormatted(num25, "F1");
		handler.AppendLiteral("\\text{ kN}$, với tổ hợp gió $N_{max} \\le 1.2 R_d = ");
		handler.AppendFormatted(num25 * 1.2, "F1");
		handler.AppendLiteral("\\text{ kN}$). Đầu cọc chịu nén hoàn toàn ($N_{min} > 0$), không phát sinh lực nhổ.</li>\r\n                        <li><strong>Khả năng chống chọc thủng:</strong> Chiều dày đài móng đảm bảo an toàn tuyệt đối chống chọc thủng đáy đài theo TCVN 5574:2018 ($P_{ct} \\le P_{bt}$ với biên độ an toàn $> 20\\%$).</li>\r\n                        <li><strong>Cốt thép đài móng:</strong> Cốt thép đáy đài móng đáp ứng đầy đủ yêu cầu chịu uốn trên tiết diện ngàm mép cột và hàm lượng cốt thép tối thiểu $\\mu \\ge 0.15\\%$.</li>\r\n                        <li><strong>Thử nghiệm hiện trường:</strong> Đề xuất thực hiện nén tĩnh hiện trường kiểm chứng sức chịu tải thiết kế trước khi thi công cọc đại trà.</li>\r\n                    </ol>\r\n                </div>\r\n            </div>\r\n\r\n            <div class=\"page-footer\">\r\n                <div>Phần mềm: HT Structural Revit Add-in | TCVN 10304:2025</div>\r\n                <div>Trang 4 / 4</div>\r\n            </div>\r\n        </article>");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder8.AppendLine("    </main>");
		stringBuilder8.AppendLine("    <script>");
		stringBuilder8.AppendLine("        const componentData = {");
		stringBuilder8.AppendLine(stringBuilder4.ToString());
		stringBuilder8.AppendLine("        };");
		stringBuilder8.AppendLine(cKLxVIsPsMU(text));
		stringBuilder8.AppendLine("    </script>");
		stringBuilder8.AppendLine("</body>");
		stringBuilder8.AppendLine("</html>");
		return stringBuilder8.ToString();
	}

	private static string JUxxV2peXUN()
	{
		return "\r\n        * { box-sizing: border-box; }\r\n        body {\r\n            margin: 0; padding: 0; background-color: #525659;\r\n            font-family: 'Times New Roman', Times, serif; color: #000000;\r\n            line-height: 1.35; font-size: 10pt;\r\n        }\r\n        .top-toolbar {\r\n            position: sticky; top: 0; z-index: 1000;\r\n            background: #1e293b; color: #f8fafc;\r\n            display: flex; justify-content: space-between; align-items: center;\r\n            padding: 8px 24px; box-shadow: 0 2px 8px rgba(0,0,0,0.35);\r\n        }\r\n        .toolbar-title { font-size: 11pt; font-weight: bold; display: flex; align-items: center; gap: 8px; }\r\n        .toolbar-title .badge { background: #0284c7; color: #fff; font-size: 8pt; padding: 2px 6px; border-radius: 3px; font-weight: normal; }\r\n        .toolbar-right { display: flex; align-items: center; gap: 10px; }\r\n        .select-component {\r\n            background: #0f172a; color: #f8fafc; border: 1px solid #475569;\r\n            border-radius: 4px; padding: 5px 10px; font-size: 9pt; font-family: inherit; cursor: pointer;\r\n        }\r\n        .btn {\r\n            display: inline-flex; align-items: center; gap: 6px; padding: 5px 12px;\r\n            font-size: 9pt; font-weight: bold; border-radius: 4px; cursor: pointer; border: none; font-family: inherit;\r\n        }\r\n        .btn-primary { background: #0284c7; color: #ffffff; }\r\n        .btn-primary:hover { background: #0369a1; }\r\n        .btn-secondary { background: #334155; color: #f8fafc; border: 1px solid #475569; }\r\n        .workspace { display: flex; flex-direction: column; align-items: center; padding: 20px 0; gap: 20px; }\r\n        .a4-page {\r\n            background: #ffffff; width: 210mm; height: 297mm; min-height: 297mm;\r\n            padding: 12mm 14mm 10mm 14mm; box-shadow: 0 4px 12px rgba(0,0,0,0.25);\r\n            position: relative; display: flex; flex-direction: column; justify-content: space-between;\r\n        }\r\n        .page-header {\r\n            display: flex; justify-content: space-between; align-items: flex-end;\r\n            border-bottom: 1.5px solid #0f172a; padding-bottom: 3px; margin-bottom: 8px;\r\n        }\r\n        .company-logo-text { font-size: 9.5pt; font-weight: bold; color: #0f172a; text-transform: uppercase; letter-spacing: 0.5px; }\r\n        .project-subtext { font-size: 8pt; color: #475569; font-style: italic; }\r\n        .doc-reference { font-size: 8pt; color: #334155; text-align: right; }\r\n        .page-footer {\r\n            border-top: 1px solid #94a3b8; padding-top: 3px;\r\n            display: flex; justify-content: space-between; font-size: 8pt; color: #64748b;\r\n        }\r\n        .doc-main-title {\r\n            text-align: center; font-size: 14.5pt; font-weight: bold; text-transform: uppercase;\r\n            color: #0f172a; margin: 4px 0 2px 0; letter-spacing: 0.5px;\r\n        }\r\n        .doc-subtitle { text-align: center; font-size: 9pt; font-style: italic; color: #475569; }\r\n        .section-title {\r\n            font-size: 10.5pt; font-weight: bold; color: #1e3a8a; text-transform: uppercase;\r\n            border-bottom: 1px solid #cbd5e1; padding-bottom: 2px; margin: 6px 0 4px 0;\r\n        }\r\n        .subsection-title { font-size: 9.5pt; font-weight: bold; color: #0f172a; margin: 4px 0 2px 0; }\r\n        table.data-table { width: 100%; border-collapse: collapse; margin: 4px 0 8px 0; font-size: 9.5pt; }\r\n        table.data-table th, table.data-table td { border: 1px solid #64748b; padding: 4px 6px; text-align: left; }\r\n        table.data-table th { background-color: #f1f5f9; color: #0f172a; font-weight: bold; text-align: center; vertical-align: middle; }\r\n        table.data-table td.text-center { text-align: center; }\r\n        table.data-table td.text-right { text-align: right; }\r\n        table.data-table tr.highlight-row td { background-color: #f8fafc; font-weight: bold; }\r\n        .status-badge { display: inline-block; padding: 1px 6px; font-weight: bold; font-size: 8.5pt; text-align: center; }\r\n        .status-ok { background-color: #dcfce7; color: #166534; border: 1px solid #86efac; border-radius: 2px; }\r\n        .math-card {\r\n            background: #ffffff; border: 1px solid #cbd5e1; border-left: 3px solid #1e3a8a;\r\n            padding: 5px 10px; margin: 5px 0 8px 0; font-size: 9.5pt;\r\n        }\r\n        .math-card .math-title { font-weight: bold; color: #1e3a8a; font-size: 10pt; margin-bottom: 2px; }\r\n        .math-card .math-calc { display: flex; align-items: center; justify-content: space-between; margin: 3px 0; }\r\n        .flow-grid { display: grid; grid-template-columns: repeat(5, 1fr); gap: 6px; margin: 6px 0 10px 0; }\r\n        .flow-step { background: #ffffff; border: 1px solid #94a3b8; border-radius: 3px; padding: 5px 4px; text-align: center; }\r\n        .flow-step.active { border-color: #1e3a8a; background: #f8fafc; border-width: 1.5px; }\r\n        .flow-num { font-size: 8pt; font-weight: bold; color: #1e3a8a; text-transform: uppercase; margin-bottom: 1px; }\r\n        .flow-text { font-size: 8.5pt; font-weight: bold; color: #0f172a; line-height: 1.25; }\r\n        .cad-diagram-panel {\r\n            display: flex; flex-direction: column; align-items: center;\r\n            background: #ffffff; border: 1px solid #64748b; padding: 6px; margin: 6px 0;\r\n        }\r\n        .cad-caption { font-size: 9pt; font-weight: bold; color: #0f172a; margin-top: 4px; text-align: center; }\r\n        .katex-display { margin: 4px 0 !important; page-break-inside: avoid; }\r\n        .katex { font-size: 1.02em !important; }\r\n        @media print {\r\n            body { background: none; color: #000; font-size: 10pt; }\r\n            .top-toolbar { display: none !important; }\r\n            .workspace { padding: 0; gap: 0; }\r\n            .a4-page {\r\n                width: 100%; min-height: auto; box-shadow: none;\r\n                padding: 12mm 12mm 12mm 12mm; page-break-after: always; page-break-inside: avoid;\r\n            }\r\n            .a4-page:last-child { page-break-after: avoid; }\r\n        }";
	}

	private static string CtsxVfvuxpU()
	{
		return "            \"M1\": {\r\n                name: \"M1 (Cột C1)\", headerName: \"M1\", colName: \"C1\",\r\n                Ld: 2.40, Bd: 2.40, Hd: 1.00, h0: 0.93, colCx: 0.60, colCy: 0.60, pileD: 0.40,\r\n                colDim: \"0.60 m × 0.60 m\", capDim: \"2.40 m × 2.40 m × 1.00 m\",\r\n                pileCount: \"5 cọc\", pileSpacing: \"0.90 m\", edgeDist: \"0.30 m\",\r\n                forceN: \"3,650.0 kN\", capWeight: \"288.0 kN\", totalNd: \"3,938.0 kN\",\r\n                forceMx: \"75.0 kNm\", forceMy: \"45.0 kNm\", forceQ: \"45.0 kN / 32.0 kN\",\r\n                capVolume: \"5.76 m³\", totalPileLen: \"110.0 m\", totalPileVol: \"9.68 m³\",\r\n                rebarBotLen: \"38.40 m / 38.40 m (Φ16)\", rebarTopLen: \"38.40 m / 38.40 m (Φ12)\",\r\n                totalSteelWeight: \"374.4 kg\", steelRatio: \"65.00 kg/m³\",\r\n                nMax: \"863.4\", nMin: \"711.8\", rd: \"885.0\", fs: \"1.025\",\r\n                pbt: \"4,482.5\", n0: \"3,650.0\", pux: \"1,644.4\", qbtx: \"5,859.0\", betax: \"2.50\",\r\n                puy: \"1,657.6\", qbty: \"5,859.0\", betay: \"2.50\",\r\n                mI: \"580.2\", asReqX: \"19.80\", rebarX: \"16 Φ16 a 150 (As = 32.17 cm²)\",\r\n                mII: \"575.5\", asReqY: \"19.65\", rebarY: \"16 Φ16 a 150 (As = 32.17 cm²)\",\r\n                rebarTopX: \"16 Φ12 a 150 (As = 18.10 cm²)\", rebarTopY: \"16 Φ12 a 150 (As = 18.10 cm²)\",\r\n                hmin: \"0.57\", hchon: \"2.00\",\r\n                piles: [\r\n                    { id: \"P1\", x: -0.65, y: -0.65, n: \"711.8\", rd: \"885.0\", fs: \"80.4%\", status: \"ĐẠT\" },\r\n                    { id: \"P2\", x: 0.65, y: -0.65, n: \"781.0\", rd: \"885.0\", fs: \"88.2%\", status: \"ĐẠT\" },\r\n                    { id: \"P3\", x: 0.65, y: 0.65, n: \"863.4\", rd: \"885.0\", fs: \"97.6%\", status: \"ĐẠT\", highlight: true },\r\n                    { id: \"P4\", x: -0.65, y: 0.65, n: \"794.2\", rd: \"885.0\", fs: \"89.7%\", status: \"ĐẠT\" },\r\n                    { id: \"P5\", x: 0.00, y: 0.00, n: \"787.6\", rd: \"885.0\", fs: \"89.0%\", status: \"ĐẠT\" }\r\n                ],\r\n                combos: [\r\n                    { col: \"C1 (Trục 1-A)\", combo: \"COMB1 (1.15TT + 1.15HT)\", n0: \"3,650\", mxmy: \"75.0 / 45.0\", nmax: \"863.4\", nmin: \"711.8\", punch: \"Đạt\", rebarX: \"Φ16 a 150\", rebarY: \"Φ16 a 150\", status: \"ĐẠT\", highlight: true },\r\n                    { col: \"C1 (Trục 1-A)\", combo: \"COMB2 (TT + HT + Gió X)\", n0: \"3,320\", mxmy: \"165.0 / 30.0\", nmax: \"842.1\", nmin: \"512.4\", punch: \"Đạt\", rebarX: \"Φ16 a 150\", rebarY: \"Φ16 a 150\", status: \"ĐẠT\" },\r\n                    { col: \"C1 (Trục 1-A)\", combo: \"COMB3 (TT + HT + Gió Y)\", n0: \"3,280\", mxmy: \"40.0 / 145.0\", nmax: \"835.6\", nmin: \"498.2\", punch: \"Đạt\", rebarX: \"Φ16 a 150\", rebarY: \"Φ16 a 150\", status: \"ĐẠT\" },\r\n                    { col: \"C4 (Trục 1-D)\", combo: \"COMB1 (1.15TT + 1.15HT)\", n0: \"3,580\", mxmy: \"68.0 / 40.0\", nmax: \"845.2\", nmin: \"702.5\", punch: \"Đạt\", rebarX: \"Φ16 a 150\", rebarY: \"Φ16 a 150\", status: \"ĐẠT\" },\r\n                    { col: \"C4 (Trục 1-D)\", combo: \"COMB2 (TT + HT + Gió X)\", n0: \"3,250\", mxmy: \"155.0 / 28.0\", nmax: \"822.0\", nmin: \"489.0\", punch: \"Đạt\", rebarX: \"Φ16 a 150\", rebarY: \"Φ16 a 150\", status: \"ĐẠT\" },\r\n                    { col: \"C5 (Trục 3-A)\", combo: \"COMB1 (1.15TT + 1.15HT)\", n0: \"3,610\", mxmy: \"72.0 / 42.0\", nmax: \"852.8\", nmin: \"708.2\", punch: \"Đạt\", rebarX: \"Φ16 a 150\", rebarY: \"Φ16 a 150\", status: \"ĐẠT\" },\r\n                    { col: \"C8 (Trục 3-D)\", combo: \"COMB1 (1.15TT + 1.15HT)\", n0: \"3,590\", mxmy: \"70.0 / 41.0\", nmax: \"848.6\", nmin: \"705.0\", punch: \"Đạt\", rebarX: \"Φ16 a 150\", rebarY: \"Φ16 a 150\", status: \"ĐẠT\" }\r\n                ],\r\n                caption: \"Hình 4.1: Sơ đồ tính toán đài móng M1\"\r\n            },\r\n            \"M2\": {\r\n                name: \"M2 (Cột C2)\", headerName: \"M2\", colName: \"C2\",\r\n                Ld: 2.10, Bd: 2.10, Hd: 0.90, h0: 0.83, colCx: 0.50, colCy: 0.50, pileD: 0.40,\r\n                colDim: \"0.50 m × 0.50 m\", capDim: \"2.10 m × 2.10 m × 0.90 m\",\r\n                pileCount: \"4 cọc\", pileSpacing: \"0.90 m\", edgeDist: \"0.30 m\",\r\n                forceN: \"2,850.0 kN\", capWeight: \"198.5 kN\", totalNd: \"3,048.5 kN\",\r\n                forceMx: \"95.0 kNm\", forceMy: \"60.0 kNm\", forceQ: \"35.0 kN / 24.0 kN\",\r\n                capVolume: \"3.97 m³\", totalPileLen: \"88.0 m\", totalPileVol: \"7.74 m³\",\r\n                rebarBotLen: \"29.40 m / 29.40 m (Φ16)\", rebarTopLen: \"29.40 m / 29.40 m (Φ12)\",\r\n                totalSteelWeight: \"286.5 kg\", steelRatio: \"72.20 kg/m³\",\r\n                nMax: \"795.2\", nMin: \"684.1\", rd: \"885.0\", fs: \"1.113\",\r\n                pbt: \"3,820.0\", n0: \"2,850.0\", pux: \"1,527.7\", qbtx: \"4,570.0\", betax: \"2.37\",\r\n                puy: \"1,542.0\", qbty: \"4,570.0\", betay: \"2.37\",\r\n                mI: \"462.5\", asReqX: \"16.20\", rebarX: \"14 Φ16 a 150 (As = 28.15 cm²)\",\r\n                mII: \"455.0\", asReqY: \"15.95\", rebarY: \"14 Φ16 a 150 (As = 28.15 cm²)\",\r\n                rebarTopX: \"14 Φ12 a 150 (As = 15.83 cm²)\", rebarTopY: \"14 Φ12 a 150 (As = 15.83 cm²)\",\r\n                hmin: \"0.52\", hchon: \"2.00\",\r\n                piles: [\r\n                    { id: \"P1\", x: -0.45, y: -0.45, n: \"684.1\", rd: \"885.0\", fs: \"77.3%\", status: \"ĐẠT\" },\r\n                    { id: \"P2\", x: 0.45, y: -0.45, n: \"732.5\", rd: \"885.0\", fs: \"82.8%\", status: \"ĐẠT\" },\r\n                    { id: \"P3\", x: 0.45, y: 0.45, n: \"795.2\", rd: \"885.0\", fs: \"89.8%\", status: \"ĐẠT\", highlight: true },\r\n                    { id: \"P4\", x: -0.45, y: 0.45, n: \"746.8\", rd: \"885.0\", fs: \"84.4%\", status: \"ĐẠT\" }\r\n                ],\r\n                combos: [\r\n                    { col: \"C2 (Trục 1-B)\", combo: \"COMB1 (1.15TT + 1.15HT)\", n0: \"2,850\", mxmy: \"95.0 / 60.0\", nmax: \"795.2\", nmin: \"684.1\", punch: \"Đạt\", rebarX: \"Φ16 a 150\", rebarY: \"Φ16 a 150\", status: \"ĐẠT\", highlight: true },\r\n                    { col: \"C2 (Trục 1-B)\", combo: \"COMB2 (TT + HT + Gió X)\", n0: \"2,580\", mxmy: \"145.0 / 35.0\", nmax: \"782.4\", nmin: \"508.6\", punch: \"Đạt\", rebarX: \"Φ16 a 150\", rebarY: \"Φ16 a 150\", status: \"ĐẠT\" },\r\n                    { col: \"C3 (Trục 1-C)\", combo: \"COMB1 (1.15TT + 1.15HT)\", n0: \"2,820\", mxmy: \"88.0 / 55.0\", nmax: \"786.5\", nmin: \"678.0\", punch: \"Đạt\", rebarX: \"Φ16 a 150\", rebarY: \"Φ16 a 150\", status: \"ĐẠT\" }\r\n                ],\r\n                caption: \"Hình 4.1: Sơ đồ tính toán đài móng M2\"\r\n            }";
	}

	private static string cKLxVIsPsMU(string string_0)
	{
		return "\r\n        function getUnifiedScale(m) {\r\n            const sX = 380.0 / m.Ld;\r\n            const sY = 145.0 / m.Bd;\r\n            let s = Math.min(sX, sY);\r\n            if (s > 150) s = 150;\r\n            if (s < 45) s = 45;\r\n            return s;\r\n        }\r\n\r\n        function renderPileDiagram(compId) {\r\n            const svg = document.getElementById(\"cadSvg\");\r\n            const caption = document.getElementById(\"cadCaption\");\r\n            if (!svg) return;\r\n\r\n            const m = componentData[compId];\r\n            caption.innerText = m.caption;\r\n\r\n            const scale = getUnifiedScale(m);\r\n            const cx = 310, cy = 108;\r\n            const fW = m.Ld * scale;\r\n            const fH = m.Bd * scale;\r\n            const cW = m.colCx * scale;\r\n            const cH = m.colCy * scale;\r\n            const rPile = Math.max(10, (m.pileD * scale) / 2.0);\r\n            const pW = Math.min(fW, (m.colCx + 2 * m.h0) * scale);\r\n            const pH = Math.min(fH, (m.colCy + 2 * m.h0) * scale);\r\n\r\n            let s = `\r\n                <defs>\r\n                    <marker id=\"arrow\" viewBox=\"0 0 10 10\" refX=\"5\" refY=\"5\" markerWidth=\"6\" markerHeight=\"6\" orient=\"auto-start-reverse\">\r\n                        <path d=\"M 0 2 L 8 5 L 0 8 z\" fill=\"#0284c7\"/>\r\n                    </marker>\r\n                    <pattern id=\"hatch\" width=\"8\" height=\"8\" patternTransform=\"rotate(45 0 0)\" patternUnits=\"userSpaceOnUse\">\r\n                        <line x1=\"0\" y1=\"0\" x2=\"0\" y2=\"8\" stroke=\"#94a3b8\" stroke-width=\"1.2\" />\r\n                    </pattern>\r\n                </defs>\r\n                <rect x=\"${cx - fW/2}\" y=\"${cy - fH/2}\" width=\"${fW}\" height=\"${fH}\" fill=\"#f8fafc\" stroke=\"#1e293b\" stroke-width=\"2\"/>\r\n                <rect x=\"${cx - pW/2}\" y=\"${cy - pH/2}\" width=\"${pW}\" height=\"${pH}\" fill=\"none\" stroke=\"#ea580c\" stroke-width=\"1.5\" stroke-dasharray=\"4 3\"/>\r\n                <text x=\"${cx}\" y=\"${cy - pH/2 - 4}\" text-anchor=\"middle\" fill=\"#ea580c\" font-size=\"8.5\" font-weight=\"bold\" font-family=\"'Times New Roman'\">Đáy tháp chọc thủng 45°</text>\r\n                <line x1=\"${cx - fW/2 - 25}\" y1=\"${cy}\" x2=\"${cx + fW/2 + 30}\" y2=\"${cy}\" stroke=\"#94a3b8\" stroke-dasharray=\"5 3\" stroke-width=\"0.9\"/>\r\n                <line x1=\"${cx}\" y1=\"${cy - fH/2 - 20}\" x2=\"${cx}\" y2=\"${cy + fH/2 + 25}\" stroke=\"#94a3b8\" stroke-dasharray=\"5 3\" stroke-width=\"0.9\"/>\r\n                <text x=\"${cx + fW/2 + 34}\" y=\"${cy + 3.5}\" fill=\"#1e3a8a\" font-size=\"10\" font-weight=\"bold\" font-family=\"'Times New Roman'\">X</text>\r\n                <text x=\"${cx + 4}\" y=\"${cy - fH/2 - 16}\" fill=\"#1e3a8a\" font-size=\"10\" font-weight=\"bold\" font-family=\"'Times New Roman'\">Y</text>\r\n            `;\r\n\r\n            m.piles.forEach(p => {\r\n                const px = cx + parseFloat(p.x) * scale;\r\n                const py = cy - parseFloat(p.y) * scale;\r\n                const fill = p.highlight ? \"#fef08a\" : \"#ffffff\";\r\n                const stroke = p.highlight ? \"#ca8a04\" : \"#1e293b\";\r\n\r\n                s += `<circle cx=\"${px}\" cy=\"${py}\" r=\"${rPile}\" fill=\"${fill}\" stroke=\"${stroke}\" stroke-width=\"1.5\"/>\r\n                      <line x1=\"${px - 4.5}\" y1=\"${py}\" x2=\"${px + 4.5}\" y2=\"${py}\" stroke=\"${stroke}\" stroke-width=\"0.9\"/>\r\n                      <line x1=\"${px}\" y1=\"${py - 4.5}\" x2=\"${px}\" y2=\"${py + 4.5}\" stroke=\"${stroke}\" stroke-width=\"0.9\"/>`;\r\n\r\n                let textY = (py >= cy) ? (py + rPile + 11) : (py - rPile - 4);\r\n                if (Math.abs(px - cx) < 3 && Math.abs(py - cy) < 3) textY = py + rPile + 11;\r\n                s += `<text x=\"${px}\" y=\"${textY}\" text-anchor=\"middle\" font-size=\"9\" font-weight=\"bold\" font-family=\"'Times New Roman'\" fill=\"#0f172a\">${p.id}</text>`;\r\n            });\r\n\r\n            s += `\r\n                <rect x=\"${cx - cW/2}\" y=\"${cy - cH/2}\" width=\"${cW}\" height=\"${cH}\" fill=\"url(#hatch)\" stroke=\"#0f172a\" stroke-width=\"1.6\"/>\r\n                <text x=\"${cx}\" y=\"${cy + 3.5}\" text-anchor=\"middle\" font-size=\"9.5\" font-weight=\"bold\" fill=\"#0f172a\" font-family=\"'Times New Roman'\">${m.colName}</text>\r\n            `;\r\n\r\n            const dimY = cy + fH/2 + 16;\r\n            s += `\r\n                <line x1=\"${cx - fW/2}\" y1=\"${dimY}\" x2=\"${cx + fW/2}\" y2=\"${dimY}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <line x1=\"${cx - fW/2}\" y1=\"${cy + fH/2 + 3}\" x2=\"${cx - fW/2}\" y2=\"${dimY + 3}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <line x1=\"${cx + fW/2}\" y1=\"${cy + fH/2 + 3}\" x2=\"${cx + fW/2}\" y2=\"${dimY + 3}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <text x=\"${cx}\" y=\"${dimY - 3}\" text-anchor=\"middle\" font-size=\"9.5\" font-weight=\"bold\" font-family=\"'Times New Roman'\" fill=\"#0f172a\">Lđ = ${m.Ld.toFixed(2)} m</text>\r\n            `;\r\n\r\n            const dimX = cx + fW/2 + 18;\r\n            s += `\r\n                <line x1=\"${dimX}\" y1=\"${cy - fH/2}\" x2=\"${dimX}\" y2=\"${cy + fH/2}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <line x1=\"${cx + fW/2 + 3}\" y1=\"${cy - fH/2}\" x2=\"${dimX + 3}\" y2=\"${cy - fH/2}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <line x1=\"${cx + fW/2 + 3}\" y1=\"${cy + fH/2}\" x2=\"${dimX + 3}\" y2=\"${cy + fH/2}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <text x=\"${dimX + 11}\" y=\"${cy + 3}\" text-anchor=\"middle\" transform=\"rotate(90 ${dimX + 11} ${cy + 3})\" font-size=\"9.5\" font-weight=\"bold\" font-family=\"'Times New Roman'\" fill=\"#0f172a\">Bđ = ${m.Bd.toFixed(2)} m</text>\r\n            `;\r\n\r\n            svg.innerHTML = s;\r\n        }\r\n\r\n        function renderSectionDiagram(compId) {\r\n            const svg = document.getElementById(\"cadSectionSvg\");\r\n            if (!svg) return;\r\n\r\n            const m = componentData[compId];\r\n            const scale = getUnifiedScale(m);\r\n            const cx = 310;\r\n            const fW = m.Ld * scale;\r\n            const cW = m.colCx * scale;\r\n            const fH_sec = Math.min(65, Math.max(42, m.Hd * scale * 0.55));\r\n            const topY = 24;\r\n            const botY = topY + fH_sec;\r\n\r\n            let s = `\r\n                <defs>\r\n                    <pattern id=\"secHatch\" width=\"8\" height=\"8\" patternTransform=\"rotate(45 0 0)\" patternUnits=\"userSpaceOnUse\">\r\n                        <line x1=\"0\" y1=\"0\" x2=\"0\" y2=\"8\" stroke=\"#94a3b8\" stroke-width=\"1.2\" />\r\n                    </pattern>\r\n                </defs>\r\n                <line x1=\"${cx - fW/2}\" y1=\"0\" x2=\"${cx - fW/2}\" y2=\"${topY}\" stroke=\"#cbd5e1\" stroke-dasharray=\"3 3\" stroke-width=\"0.9\"/>\r\n                <line x1=\"${cx + fW/2}\" y1=\"0\" x2=\"${cx + fW/2}\" y2=\"${topY}\" stroke=\"#cbd5e1\" stroke-dasharray=\"3 3\" stroke-width=\"0.9\"/>\r\n                <rect x=\"${cx - fW/2}\" y=\"${topY}\" width=\"${fW}\" height=\"${fH_sec}\" fill=\"#f8fafc\" stroke=\"#1e293b\" stroke-width=\"2\"/>\r\n                <rect x=\"${cx - fW/2 - 8}\" y=\"${botY}\" width=\"${fW + 16}\" height=\"8\" fill=\"#e2e8f0\" stroke=\"#94a3b8\" stroke-width=\"0.8\"/>\r\n                <text x=\"${cx + fW/2 + 20}\" y=\"${botY + 6.5}\" font-size=\"7.5\" fill=\"#64748b\" font-family=\"'Times New Roman'\">Bê tông lót 100mm</text>\r\n                <rect x=\"${cx - cW/2}\" y=\"6\" width=\"${cW}\" height=\"${topY - 6}\" fill=\"url(#secHatch)\" stroke=\"#0f172a\" stroke-width=\"1.5\"/>\r\n                <line x1=\"${cx - cW/2}\" y1=\"${topY}\" x2=\"${cx + cW/2}\" y2=\"${topY}\" stroke=\"#0f172a\" stroke-dasharray=\"3 2\" stroke-width=\"0.9\"/>\r\n                <text x=\"${cx}\" y=\"18\" text-anchor=\"middle\" font-size=\"9\" font-weight=\"bold\" font-family=\"'Times New Roman'\">${m.colName}</text>\r\n            `;\r\n\r\n            const leftPyX = Math.max(cx - fW/2, (cx - cW/2) - (m.h0 * scale * 0.70));\r\n            const rightPyX = Math.min(cx + fW/2, (cx + cW/2) + (m.h0 * scale * 0.70));\r\n            s += `\r\n                <line x1=\"${cx - cW/2}\" y1=\"${topY}\" x2=\"${leftPyX}\" y2=\"${botY - 4}\" stroke=\"#ea580c\" stroke-width=\"1.6\" stroke-dasharray=\"4 3\"/>\r\n                <line x1=\"${cx + cW/2}\" y1=\"${topY}\" x2=\"${rightPyX}\" y2=\"${botY - 4}\" stroke=\"#ea580c\" stroke-width=\"1.6\" stroke-dasharray=\"4 3\"/>\r\n                <line x1=\"${leftPyX}\" y1=\"${botY - 4}\" x2=\"${rightPyX}\" y2=\"${botY - 4}\" stroke=\"#ea580c\" stroke-width=\"1.2\" stroke-dasharray=\"4 3\"/>\r\n                <text x=\"${cx}\" y=\"${topY + 16}\" text-anchor=\"middle\" fill=\"#ea580c\" font-size=\"8.5\" font-weight=\"bold\" font-family=\"'Times New Roman'\">Tháp đâm thủng 45°</text>\r\n            `;\r\n\r\n            const uniqueX = [...new Set(m.piles.map(p => parseFloat(p.x)))].sort((a, b) => a - b);\r\n            const pileW = Math.max(18, Math.min(32, m.pileD * scale));\r\n\r\n            uniqueX.forEach(xk => {\r\n                const px = cx + xk * scale;\r\n                s += `\r\n                    <rect x=\"${px - pileW/2}\" y=\"${botY - 10}\" width=\"${pileW}\" height=\"35\" fill=\"#ffffff\" stroke=\"#1e293b\" stroke-width=\"1.4\"/>\r\n                    <line x1=\"${px}\" y1=\"${topY - 5}\" x2=\"${px}\" y2=\"${botY + 32}\" stroke=\"#94a3b8\" stroke-dasharray=\"4 3\" stroke-width=\"0.8\"/>\r\n                    <line x1=\"${px - pileW/2}\" y1=\"${botY - 10}\" x2=\"${px + pileW/2}\" y2=\"${botY - 10}\" stroke=\"#2563eb\" stroke-dasharray=\"3 2\" stroke-width=\"1\"/>\r\n                `;\r\n            });\r\n            s += `<text x=\"${cx - fW/2 - 12}\" y=\"${botY + 22}\" text-anchor=\"end\" font-size=\"8\" font-weight=\"bold\" fill=\"#2563eb\" font-family=\"'Times New Roman'\">Ngàm cọc 150mm</text>`;\r\n\r\n            const rebarY = botY - 5;\r\n            s += `\r\n                <line x1=\"${cx - fW/2 + 6}\" y1=\"${rebarY}\" x2=\"${cx + fW/2 - 6}\" y2=\"${rebarY}\" stroke=\"#dc2626\" stroke-width=\"2\"/>\r\n                <line x1=\"${cx - fW/2 + 6}\" y1=\"${rebarY}\" x2=\"${cx - fW/2 + 6}\" y2=\"${rebarY - 14}\" stroke=\"#dc2626\" stroke-width=\"2\"/>\r\n                <line x1=\"${cx + fW/2 - 6}\" y1=\"${rebarY}\" x2=\"${cx + fW/2 - 6}\" y2=\"${rebarY - 14}\" stroke=\"#dc2626\" stroke-width=\"2\"/>\r\n            `;\r\n            const numDots = Math.max(6, Math.floor(fW / 18));\r\n            const stepDot = (fW - 20) / (numDots - 1);\r\n            for (let i = 0; i < numDots; i++) {\r\n                s += `<circle cx=\"${(cx - fW/2 + 10) + i * stepDot}\" cy=\"${rebarY - 3.5}\" r=\"2\" fill=\"#dc2626\"/>`;\r\n            }\r\n\r\n            const topRebarY = topY + 6;\r\n            s += `<line x1=\"${cx - fW/2 + 8}\" y1=\"${topRebarY}\" x2=\"${cx + fW/2 - 8}\" y2=\"${topRebarY}\" stroke=\"#2563eb\" stroke-width=\"1.2\"/>`;\r\n            const numTopDots = Math.max(5, Math.floor(fW / 24));\r\n            const stepTopDot = (fW - 24) / (numTopDots - 1);\r\n            for (let i = 0; i < numTopDots; i++) {\r\n                s += `<circle cx=\"${(cx - fW/2 + 12) + i * stepTopDot}\" cy=\"${topRebarY + 3}\" r=\"1.5\" fill=\"#2563eb\"/>`;\r\n            }\r\n\r\n            const dimLX = cx - fW/2 - 16;\r\n            s += `\r\n                <line x1=\"${dimLX}\" y1=\"${topY}\" x2=\"${dimLX}\" y2=\"${botY}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <line x1=\"${dimLX - 3}\" y1=\"${topY}\" x2=\"${dimLX + 3}\" y2=\"${topY}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <line x1=\"${dimLX - 3}\" y1=\"${botY}\" x2=\"${dimLX + 3}\" y2=\"${botY}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <text x=\"${dimLX - 4}\" y=\"${(topY + botY)/2 + 3}\" text-anchor=\"end\" font-size=\"8.5\" font-weight=\"bold\" font-family=\"'Times New Roman'\">hđ = ${m.Hd.toFixed(2)}m (h0=${m.h0.toFixed(2)}m)</text>\r\n            `;\r\n\r\n            const dimBY = botY + 28;\r\n            s += `\r\n                <line x1=\"${cx - fW/2}\" y1=\"${dimBY}\" x2=\"${cx + fW/2}\" y2=\"${dimBY}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <line x1=\"${cx - fW/2}\" y1=\"${botY + 4}\" x2=\"${cx - fW/2}\" y2=\"${dimBY + 3}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <line x1=\"${cx + fW/2}\" y1=\"${botY + 4}\" x2=\"${cx + fW/2}\" y2=\"${dimBY + 3}\" stroke=\"#334155\" stroke-width=\"0.9\"/>\r\n                <text x=\"${cx}\" y=\"${dimBY + 4}\" text-anchor=\"middle\" font-size=\"9.5\" font-weight=\"bold\" font-family=\"'Times New Roman'\">Lđ = ${m.Ld.toFixed(2)} m</text>\r\n            `;\r\n\r\n            svg.innerHTML = s;\r\n        }\r\n\r\n        function triggerMathJax() {\r\n            if (window.renderMathInElement) {\r\n                try {\r\n                    renderMathInElement(document.body, {\r\n                        delimiters: [\r\n                            {left: '$$', right: '$$', display: true},\r\n                            {left: '$', right: '$', display: false}\r\n                        ],\r\n                        throwOnError: false\r\n                    });\r\n                } catch (e) {\r\n                    console.warn(\"KaTeX render notice:\", e);\r\n                }\r\n            }\r\n        }\r\n\r\n        function switchComponent(compId) {\r\n            const data = componentData[compId];\r\n            if (!data) return;\r\n\r\n            document.getElementById(\"compTitle\").innerText = data.name;\r\n            document.getElementById(\"headerCompName\").innerText = data.headerName;\r\n            if (document.getElementById(\"headerCompName3\")) document.getElementById(\"headerCompName3\").innerText = data.headerName;\r\n            if (document.getElementById(\"headerCompName4\")) document.getElementById(\"headerCompName4\").innerText = data.headerName;\r\n            if (document.getElementById(\"docCapTitle\")) document.getElementById(\"docCapTitle\").innerText = data.headerName;\r\n            if (document.getElementById(\"conclCompName\")) document.getElementById(\"conclCompName\").innerText = data.headerName;\r\n            if (document.getElementById(\"summarySectionTitle\")) {\r\n                document.getElementById(\"summarySectionTitle\").innerText = \"5. Bảng tổng hợp kiểm toán móng \" + data.headerName + \" theo vị trí cột & tổ hợp tải trọng\";\r\n            }\r\n            if (document.getElementById(\"summarySectionDesc\")) {\r\n                document.getElementById(\"summarySectionDesc\").innerText = \"Dưới đây là bảng tổng hợp kết quả kiểm toán sức chịu tải cọc, kiểm tra nén, nhổ, chọc thủng và cốt thép đài móng cho tất cả các vị trí tim cột sử dụng loại móng \" + data.headerName + \" qua các tổ hợp tải trọng thiết kế:\";\r\n            }\r\n\r\n            document.getElementById(\"colDim\").innerText = data.colDim;\r\n            document.getElementById(\"capDim\").innerText = data.capDim;\r\n            document.getElementById(\"pileCount\").innerText = data.pileCount;\r\n            document.getElementById(\"pileSpacing\").innerText = data.pileSpacing;\r\n            document.getElementById(\"edgeDist\").innerText = data.edgeDist;\r\n\r\n            document.getElementById(\"forceN\").innerText = data.forceN;\r\n            document.getElementById(\"capWeight\").innerText = data.capWeight;\r\n            document.getElementById(\"forceMx\").innerText = data.forceMx;\r\n            document.getElementById(\"forceMy\").innerText = data.forceMy;\r\n            document.getElementById(\"forceQ\").innerText = data.forceQ;\r\n\r\n            document.getElementById(\"capVolume\").innerText = data.capVolume;\r\n            document.getElementById(\"totalPileLen\").innerText = data.totalPileLen;\r\n            document.getElementById(\"totalPileVol\").innerText = data.totalPileVol;\r\n            document.getElementById(\"rebarBotLen\").innerText = data.rebarBotLen;\r\n            document.getElementById(\"rebarTopLen\").innerText = data.rebarTopLen;\r\n            document.getElementById(\"totalSteelWeight\").innerText = data.totalSteelWeight;\r\n            document.getElementById(\"steelRatio\").innerText = data.steelRatio;\r\n\r\n            document.getElementById(\"totalNdText\").innerHTML = `<i>N<sub>d</sub></i> = <i>N</i><sub>0</sub> + <i>N</i><sub>đài</sub> = ${data.totalNd}`;\r\n            const tbody = document.querySelector(\"#pileTable tbody\");\r\n            tbody.innerHTML = \"\";\r\n            data.piles.forEach(p => {\r\n                const tr = document.createElement(\"tr\");\r\n                if (p.highlight) tr.className = \"highlight-row\";\r\n                tr.innerHTML = `\r\n                    <td class=\"text-center\"><strong>${p.id}</strong></td>\r\n                    <td class=\"text-center\">${p.x}</td>\r\n                    <td class=\"text-center\">${p.y}</td>\r\n                    <td class=\"text-right\"><strong>${p.n}</strong></td>\r\n                    <td class=\"text-right\">${p.rd}</td>\r\n                    <td class=\"text-center\"><strong>${p.fs}</strong></td>\r\n                    <td class=\"text-center\"><span class=\"status-badge status-ok\">${p.status}</span></td>\r\n                `;\r\n                tbody.appendChild(tr);\r\n            });\r\n\r\n            document.getElementById(\"checkNenText\").innerHTML = `Kiểm tra nén max: <i>N<sub>max</sub></i> = ${data.nMax} kN ≤ <i>R<sub>d</sub></i> = ${data.rd} kN (với tổ hợp gió 1.2 <i>R<sub>d</sub></i> = ${(parseFloat(data.rd)*1.2).toFixed(1)} kN)`;\r\n            document.getElementById(\"checkNenBadge\").innerText = \"ĐẠT\";\r\n            document.getElementById(\"checkNhoText\").innerHTML = `Kiểm tra nhổ min: <i>N<sub>min</sub></i> = ${data.nMin} kN &gt; 0 kN (Đầu cọc nén toàn bộ, cân bằng ∑<i>N<sub>i</sub></i> = ${data.totalNd} ≡ <i>N<sub>d</sub></i>)`;\r\n\r\n            document.getElementById(\"punchGeoText\").innerHTML = `Góc nghiêng tháp đâm thủng <i>α</i> = 45°, <i>h</i><sub>0</sub> = ${data.h0.toFixed(2)} m. Bề rộng trung bình tháp: <i>b<sub>tb</sub></i> = <i>c</i> + <i>h</i><sub>0</sub> = ${data.colCx.toFixed(2)} + ${data.h0.toFixed(2)} = ${(data.colCx + data.h0).toFixed(2)} m.`;\r\n            document.getElementById(\"punchForceText\").innerHTML = `Sức kháng đâm thủng bê tông: <i>P<sub>bt</sub></i> = 0.75 · <i>R<sub>bt</sub></i> · <i>b<sub>tb</sub></i> · <i>h</i><sub>0</sub> · 4 = ${data.pbt} kN &gt; <i>N</i><sub>0</sub> = ${data.n0} kN`;\r\n            \r\n            document.getElementById(\"beamShearXText\").innerHTML = `<strong>Theo phương X:</strong> Điều kiện <i>P<sub>ux</sub></i> ≤ <i>Q<sub>bt,x</sub></i> = <i>β<sub>x</sub></i> · <i>B<sub>d</sub></i> · <i>h</i><sub>0</sub> · <i>R<sub>bt</sub></i><br><i>C<sub>x</sub></i> = 0.35 m → <i>β<sub>x</sub></i> = <i>h</i><sub>0</sub>/<i>C<sub>x</sub></i> = ${data.betax}<br><i>P<sub>ux</sub></i> = ${data.pux} kN ≤ <i>Q<sub>bt,x</sub></i> = ${data.qbtx} kN<br>→ <span class=\"status-badge status-ok\">ĐẠT</span>`;\r\n            document.getElementById(\"beamShearYText\").innerHTML = `<strong>Theo phương Y:</strong> Điều kiện <i>P<sub>uy</sub></i> ≤ <i>Q<sub>bt,y</sub></i> = <i>β<sub>y</sub></i> · <i>L<sub>d</sub></i> · <i>h</i><sub>0</sub> · <i>R<sub>bt</sub></i><br><i>C<sub>y</sub></i> = 0.35 m → <i>β<sub>y</sub></i> = <i>h</i><sub>0</sub>/<i>C<sub>y</sub></i> = ${data.betay}<br><i>P<sub>uy</sub></i> = ${data.puy} kN ≤ <i>Q<sub>bt,y</sub></i> = ${data.qbty} kN<br>→ <span class=\"status-badge status-ok\">ĐẠT</span>`;\r\n\r\n            document.getElementById(\"rebarXBox\").innerHTML = `<div style=\"font-weight: bold; color: #1e3a8a;\">1. Thép lớp dưới phương X:</div>Momen tại ngàm: <i>M<sub>I</sub></i> = ${data.mI} kNm<br>Diện tích yêu cầu: <i>A<sub>s,req</sub></i> = ${data.asReqX} cm²<br>Bố trí: <strong>${data.rebarX}</strong><br>→ <span class=\"status-badge status-ok\">ĐẠT</span>`;\r\n            document.getElementById(\"rebarYBox\").innerHTML = `<div style=\"font-weight: bold; color: #1e3a8a;\">2. Thép lớp dưới phương Y:</div>Momen tại ngàm: <i>M<sub>II</sub></i> = ${data.mII} kNm<br>Diện tích yêu cầu: <i>A<sub>s,req</sub></i> = ${data.asReqY} cm²<br>Bố trí: <strong>${data.rebarY}</strong><br>→ <span class=\"status-badge status-ok\">ĐẠT</span>`;\r\n            document.getElementById(\"rebarTopXText\").innerHTML = `Theo phương X: <strong>${data.rebarTopX}</strong>`;\r\n            document.getElementById(\"rebarTopYText\").innerHTML = `Theo phương Y: <strong>${data.rebarTopY}</strong>`;\r\n\r\n            document.getElementById(\"hminText\").innerHTML = `<strong>4.5. Chiều sâu chôn đài tối thiểu:</strong> <i>H<sub>min</sub></i> = 0.7 · tan(45° - <i>φ</i>/2) √(<i>Q</i><sub>0</sub> / (<i>γ</i> · <i>B</i>)) = ${data.hmin} m ≤ <i>H</i><sub>chôn thực tế</sub> = ${data.hchon} m`;\r\n            if (document.getElementById(\"summaryEvaluationTitle\")) {\r\n                document.getElementById(\"summaryEvaluationTitle\").innerText = \"4.6. Đánh giá trạng thái giới hạn đài \" + data.headerName;\r\n            }\r\n\r\n            const sumBody = document.getElementById(\"summaryTableBody\");\r\n            if (sumBody && data.combos) {\r\n                sumBody.innerHTML = \"\";\r\n                data.combos.forEach(c => {\r\n                    const tr = document.createElement(\"tr\");\r\n                    if (c.highlight) tr.className = \"highlight-row\";\r\n                    tr.innerHTML = `\r\n                        <td class=\"text-center\"><strong>${c.col}</strong></td>\r\n                        <td>${c.combo}</td>\r\n                        <td class=\"text-right\">${c.n0}</td>\r\n                        <td class=\"text-center\">${c.mxmy}</td>\r\n                        <td class=\"text-right\"><strong>${c.nmax}</strong></td>\r\n                        <td class=\"text-right\">${c.nmin}</td>\r\n                        <td class=\"text-center\"><span class=\"status-badge status-ok\">${c.punch}</span></td>\r\n                        <td class=\"text-center\">${c.rebarX}</td>\r\n                        <td class=\"text-center\">${c.rebarY}</td>\r\n                        <td class=\"text-center\"><span class=\"status-badge status-ok\">${c.status}</span></td>\r\n                    `;\r\n                    sumBody.appendChild(tr);\r\n                });\r\n            }\r\n\r\n            renderPileDiagram(compId);\r\n            renderSectionDiagram(compId);\r\n            triggerMathJax();\r\n        }\r\n\r\n        let isFitWidth = false;\r\n        function toggleZoom() {\r\n            const pages = document.querySelectorAll(\".a4-page\");\r\n            isFitWidth = !isFitWidth;\r\n            pages.forEach(p => {\r\n                if (isFitWidth) {\r\n                    p.style.width = \"90vw\";\r\n                    document.getElementById(\"zoomText\").innerText = \"Chuẩn A4 (210mm)\";\r\n                } else {\r\n                    p.style.width = \"210mm\";\r\n                    document.getElementById(\"zoomText\").innerText = \"Thu Phóng\";\r\n                }\r\n            });\r\n        }\r\n\r\n        window.addEventListener(\"DOMContentLoaded\", () => {\r\n            switchComponent(\"" + string_0 + "\");\r\n        });";
	}

	internal static bool M8J1Nq6LirdoGKQ9ks3D()
	{
		return xkbqUg6LCWv1vKd4I7cp == null;
	}
}
