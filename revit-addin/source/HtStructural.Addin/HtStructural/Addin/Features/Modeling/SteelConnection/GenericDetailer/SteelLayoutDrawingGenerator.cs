using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

internal static class SteelLayoutDrawingGenerator
{
	internal static object LQq3csQWNJOA7a8oICKq;

	public static List<ShopDrawingSheet> viUMUCWYkua(HtSteelModel htSteelModel_0, ModelSliceFilter? filter = null)
	{
		if (htSteelModel_0 == null)
		{
			throw new ArgumentNullException("model");
		}
		ModelSliceFilter modelSliceFilter2 = filter ?? new ModelSliceFilter();
		List<ShopDrawingSheet> list = new List<ShopDrawingSheet>
		{
			nBNMUiX0mp6(htSteelModel_0, modelSliceFilter2, 0),
			kogMUe8bFlZ(htSteelModel_0, modelSliceFilter2, 1),
			e37MUlkn8Bl(htSteelModel_0, modelSliceFilter2, 2),
			kmBMUM0rsEc(htSteelModel_0, modelSliceFilter2, 3),
			dMKMU9iyqVI(htSteelModel_0, modelSliceFilter2, 4)
		};
		po0MUxWMDsQ(htSteelModel_0, modelSliceFilter2, list);
		ShopDrawingGenerator.RrWMUEd8rC1(htSteelModel_0, modelSliceFilter2, list);
		ShopDrawingGenerator.BQKMUo3afhe(htSteelModel_0, modelSliceFilter2, list);
		list.Add(icHMUveBHmJ(htSteelModel_0, list.Count));
		return list;
	}

	private static ShopDrawingSheet nBNMUiX0mp6(HtSteelModel htSteelModel_0, ModelSliceFilter modelSliceFilter_0, int int_0)
	{
		//IL_2368: Unknown result type (might be due to invalid IL or missing references)
		//IL_238e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2870: Unknown result type (might be due to invalid IL or missing references)
		//IL_2875: Unknown result type (might be due to invalid IL or missing references)
		//IL_2883: Unknown result type (might be due to invalid IL or missing references)
		//IL_2888: Unknown result type (might be due to invalid IL or missing references)
		//IL_2899: Unknown result type (might be due to invalid IL or missing references)
		//IL_289e: Unknown result type (might be due to invalid IL or missing references)
		//IL_28af: Unknown result type (might be due to invalid IL or missing references)
		//IL_28b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_28c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_28c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_28d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_28da: Unknown result type (might be due to invalid IL or missing references)
		//IL_1740: Unknown result type (might be due to invalid IL or missing references)
		//IL_1745: Unknown result type (might be due to invalid IL or missing references)
		//IL_1753: Unknown result type (might be due to invalid IL or missing references)
		//IL_1758: Unknown result type (might be due to invalid IL or missing references)
		//IL_1766: Unknown result type (might be due to invalid IL or missing references)
		//IL_176b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1783: Unknown result type (might be due to invalid IL or missing references)
		//IL_1788: Unknown result type (might be due to invalid IL or missing references)
		//IL_186c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1871: Unknown result type (might be due to invalid IL or missing references)
		//IL_1882: Unknown result type (might be due to invalid IL or missing references)
		//IL_1887: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_18bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1919: Unknown result type (might be due to invalid IL or missing references)
		//IL_191e: Unknown result type (might be due to invalid IL or missing references)
		//IL_192f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1934: Unknown result type (might be due to invalid IL or missing references)
		//IL_1964: Unknown result type (might be due to invalid IL or missing references)
		//IL_1969: Unknown result type (might be due to invalid IL or missing references)
		//IL_197e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1983: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_19cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_35a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_35a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3647: Unknown result type (might be due to invalid IL or missing references)
		//IL_364c: Unknown result type (might be due to invalid IL or missing references)
		//IL_36f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_36f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_37ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_143c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1441: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = WcOMUSpFWRc(int_0, 100.0, "KC-NX-01", "MẶT BẰNG CHÂN CỘT & ĐỊNH VỊ BU LÔNG NEO (EL ±0.000)", "1:100 / 1:15", htSteelModel_0.Name);
		DrawingScene scene = drawingSheetPage.Scene;
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "GableColumn", StringComparison.OrdinalIgnoreCase)).ToList();
		double UWyJ1ZXqdKI = ((list.Count <= 0) ? 0.0 : list.Min((HtPart c) => c.Start.X));
		double num = ((list.Count <= 0) ? 33000.0 : list.Max((HtPart c) => c.Start.X));
		double XdVJ1TW7b4t = ((list.Count <= 0) ? 0.0 : list.Min((HtPart c) => c.Start.Y));
		double num2 = ((list.Count <= 0) ? 34000.0 : list.Max((HtPart c) => c.Start.Y));
		double num3 = Math.Max(1000.0, num - UWyJ1ZXqdKI);
		double num4 = Math.Max(1000.0, num2 - XdVJ1TW7b4t);
		double num5 = 20000.0;
		double num6 = 18500.0;
		double k = Math.Min(num5 / num4, num6 / num3);
		double r3vJ1cFBk8u = 4200.0 + (num5 - num4 * k) * 0.5;
		double vC7J13sqUK1 = 5800.0 + (num6 - num3 * k) * 0.5;
		Func<double, double> func = (double yModel) => r3vJ1cFBk8u + (yModel - XdVJ1TW7b4t) * k;
		Func<double, double> func2 = (double xModel) => vC7J13sqUK1 + (xModel - UWyJ1ZXqdKI) * k;
		List<double> list3 = (from v in list.Select((HtPart c) => Math.Round(c.Start.Y, 0)).Distinct()
			orderby v
			select v).ToList();
		if (list3.Count == 0)
		{
			list3 = new List<double> { XdVJ1TW7b4t, num2 };
		}
		List<double> XqCJ1PsbiT3 = (from v in list.Select((HtPart c) => Math.Round(c.Start.X, 0)).Distinct()
			orderby v
			select v).ToList();
		if (XqCJ1PsbiT3.Count < 2)
		{
			XqCJ1PsbiT3 = new List<double> { UWyJ1ZXqdKI, num };
		}
		List<double> list4 = (from v in list2.Select((HtPart gc) => Math.Round(gc.Start.X, 0)).Distinct()
			where XqCJ1PsbiT3.All((double mx) => Math.Abs(mx - v) > 200.0)
			orderby v
			select v).ToList();
		List<double> list5 = (from v in XqCJ1PsbiT3.Concat(list4)
			orderby v
			select v).ToList();
		double num7 = func(XdVJ1TW7b4t) - 850.0;
		double x = func(num2) + 850.0;
		double num8 = func2(UWyJ1ZXqdKI) - 850.0;
		double y = func2(num) + 850.0;
		for (int num9 = 0; num9 < list3.Count; num9++)
		{
			double num10 = func(list3[num9]);
			AddLine(scene, num10, num8, num10, y, "HT_grid", "CENTER");
			JWUMUOyUFMk(scene, num10, num8 - 420.0, (num9 + 1).ToString(CultureInfo.InvariantCulture), 100.0);
		}
		for (int num11 = 0; num11 < XqCJ1PsbiT3.Count; num11++)
		{
			double num12 = func2(XqCJ1PsbiT3[num11]);
			AddLine(scene, num7, num12, x, num12, "HT_grid", "CENTER");
			string string_ = ((char)(65 + num11)).ToString(CultureInfo.InvariantCulture);
			JWUMUOyUFMk(scene, num7 - 420.0, num12, string_, 100.0);
		}
		for (int num13 = 0; num13 < list4.Count; num13++)
		{
			double num14 = func2(list4[num13]);
			AddLine(scene, num7, num14, x, num14, "HT_grid", "CENTER");
			string string_2 = "A" + (num13 + 1).ToString(CultureInfo.InvariantCulture);
			JWUMUOyUFMk(scene, num7 - 420.0, num14, string_2, 85.0);
		}
		double[] array;
		if (modelSliceFilter_0.ShowColumns || modelSliceFilter_0.ShowPlatesAndStiffeners)
		{
			foreach (HtPart item in list)
			{
				double num15 = func(item.Start.Y);
				double num16 = func2(item.Start.X);
				double num17 = ((item.Start.X > (UWyJ1ZXqdKI + num) * 0.5) ? (-140.0) : 140.0);
				BuZMU1Nh12A(drawingSheetPage, 0, item, num15 - 200.0, num16 + num17 - 300.0, 400.0, 600.0);
				yEfMUWapfG6(scene, num15 - 300.0, num16 + num17 - 400.0, 600.0, 800.0, "HT_net manh");
				if (modelSliceFilter_0.ShowPlatesAndStiffeners)
				{
					yEfMUWapfG6(scene, num15 - 200.0, num16 + num17 - 300.0, 400.0, 600.0, "HT_net thay");
				}
				if (modelSliceFilter_0.ShowColumns)
				{
					yEfMUWapfG6(scene, num15 - 130.0, num16 + num17 - 210.0, 260.0, 25.0, "HT_net thay");
					yEfMUWapfG6(scene, num15 - 130.0, num16 + num17 + 185.0, 260.0, 25.0, "HT_net thay");
					AddLine(scene, num15, num16 + num17 - 185.0, num15, num16 + num17 + 185.0, "HT_net thay");
				}
				if (modelSliceFilter_0.ShowBoltsAndAnchors)
				{
					array = new double[2] { -130.0, 130.0 };
					foreach (double num19 in array)
					{
						double[] array2 = new double[3] { -220.00000000000003, 0.0, 220.00000000000003 };
						foreach (double num21 in array2)
						{
							double num22 = num15 + num19;
							double num23 = num16 + num17 + num21;
							AddCircle(scene, num22, num23, 32.0, "HT_net thay", "", "SOLID", symbol: true);
							AddLine(scene, num22 - 52.0, num23, num22 + 52.0, num23, "HT_grid", "CENTER");
							AddLine(scene, num22, num23 - 52.0, num22, num23 + 52.0, "HT_grid", "CENTER");
						}
					}
				}
				if (modelSliceFilter_0.ShowDimensionsAndTags)
				{
					AddText(scene, num15 + 330.0, num16 + num17, "BP-1 (6M24)", 125.0, "HT_text", "LEFT");
				}
			}
			if (list.Count > 0 && modelSliceFilter_0.ShowDimensionsAndTags)
			{
				HtPart htPart = (from c in list
					orderby c.Start.Y, c.Start.X
					select c).First();
				double num24 = func(htPart.Start.Y);
				double num25 = func2(htPart.Start.X) + 140.0;
				DrawingSheetLayoutEngine.hrpTZZtnSmR(drawingSheetPage, 0, "CALLOUT_CT1", new Point(num24, num25), 459.99999999999994, new Point(num24 + 850.0, num25 + 720.0), "XEM CT-1", "TL 1:15");
			}
			foreach (HtPart item2 in list2)
			{
				double num26 = func(item2.Start.Y);
				double num27 = func2(item2.Start.X);
				BuZMU1Nh12A(drawingSheetPage, 0, item2, num26 - 150.0, num27 - 150.0, 300.0, 300.0);
				yEfMUWapfG6(scene, num26 - 229.99999999999997, num27 - 229.99999999999997, 459.99999999999994, 459.99999999999994, "HT_net manh");
				if (modelSliceFilter_0.ShowPlatesAndStiffeners)
				{
					yEfMUWapfG6(scene, num26 - 150.0, num27 - 150.0, 300.0, 300.0, "HT_net thay");
				}
				if (modelSliceFilter_0.ShowColumns)
				{
					yEfMUWapfG6(scene, num26 - 100.0, num27 - 90.0, 200.0, 20.0, "HT_net thay");
					yEfMUWapfG6(scene, num26 - 100.0, num27 + 70.0, 200.0, 20.0, "HT_net thay");
					AddLine(scene, num26, num27 - 70.0, num26, num27 + 70.0, "HT_net thay");
				}
				if (modelSliceFilter_0.ShowBoltsAndAnchors)
				{
					array = new double[2] { -90.0, 90.0 };
					foreach (double num28 in array)
					{
						double[] array2 = new double[2] { -90.0, 90.0 };
						foreach (double num29 in array2)
						{
							double num30 = num26 + num28;
							double num31 = num27 + num29;
							AddCircle(scene, num30, num31, 28.000000000000004, "HT_net thay", "", "SOLID", symbol: true);
							AddLine(scene, num30 - 45.0, num31, num30 + 45.0, num31, "HT_grid", "CENTER");
							AddLine(scene, num30, num31 - 45.0, num30, num31 + 45.0, "HT_grid", "CENTER");
						}
					}
				}
				if (modelSliceFilter_0.ShowDimensionsAndTags)
				{
					AddText(scene, num26 + 250.0, num27 + 100.0, item2.Mark + " (4M20)", 122.0, "HT_text", "LEFT");
				}
			}
		}
		if (modelSliceFilter_0.ShowDimensionsAndTags)
		{
			double double_ = num8 - 1050.0;
			double double_2 = num8 - 1600.0;
			for (int num32 = 0; num32 + 1 < list3.Count; num32++)
			{
				double num33 = list3[num32 + 1] - list3[num32];
				dmjMU5WHuvN(scene, func(list3[num32]), num8, func(list3[num32 + 1]), num8, double_, num33.ToString("0", CultureInfo.InvariantCulture), "H", k);
			}
			if (list3.Count >= 2)
			{
				double num34 = list3[list3.Count - 1] - list3[0];
				dmjMU5WHuvN(scene, func(list3[0]), num8, func(list3[list3.Count - 1]), num8, double_2, num34.ToString("0", CultureInfo.InvariantCulture), "H", k);
			}
			double double_3 = num7 - 1000.0;
			double double_4 = num7 - 1580.0;
			if (list5.Count <= XqCJ1PsbiT3.Count)
			{
				for (int num35 = 0; num35 + 1 < XqCJ1PsbiT3.Count; num35++)
				{
					double num36 = XqCJ1PsbiT3[num35 + 1] - XqCJ1PsbiT3[num35];
					dmjMU5WHuvN(scene, num7, func2(XqCJ1PsbiT3[num35]), num7, func2(XqCJ1PsbiT3[num35 + 1]), double_3, num36.ToString("0", CultureInfo.InvariantCulture), "V", k);
				}
			}
			else
			{
				for (int num37 = 0; num37 + 1 < list5.Count; num37++)
				{
					double num38 = list5[num37 + 1] - list5[num37];
					dmjMU5WHuvN(scene, num7, func2(list5[num37]), num7, func2(list5[num37 + 1]), double_3, num38.ToString("0", CultureInfo.InvariantCulture), "V", k);
				}
				for (int num39 = 0; num39 + 1 < XqCJ1PsbiT3.Count; num39++)
				{
					double num40 = XqCJ1PsbiT3[num39 + 1] - XqCJ1PsbiT3[num39];
					dmjMU5WHuvN(scene, num7, func2(XqCJ1PsbiT3[num39]), num7, func2(XqCJ1PsbiT3[num39 + 1]), double_4, num40.ToString("0", CultureInfo.InvariantCulture), "V", k);
				}
			}
		}
		AddText(scene, (func(XdVJ1TW7b4t) + func(num2)) * 0.5, vC7J13sqUK1 - 3100.0, "MẶT BẰNG CHÂN CỘT & ĐỊNH VỊ BU LÔNG NEO TẠI CAO ĐỘ ±0.000 — TL 1:100", 210.0, "HT_Name", "CENTER", bold: true);
		HtConnectionComponent htConnectionComponent = htSteelModel_0.Components.FirstOrDefault((HtConnectionComponent c) => c.Kind == "BasePlate");
		double num41 = ((htConnectionComponent == null || htConnectionComponent.EndPlateWidthMm <= 50.0) ? 360.0 : htConnectionComponent.EndPlateWidthMm);
		double num42 = htConnectionComponent?.ExtensionMm ?? 100.0;
		double num43 = 400.0 + 2.0 * num42;
		double num44 = htConnectionComponent?.EndPlateThicknessMm ?? 25.0;
		double num45 = htConnectionComponent?.BoltDiameterMm ?? 24.0;
		int num46 = htConnectionComponent?.BoltRows ?? 3;
		int num47 = htConnectionComponent?.BoltCols ?? 2;
		double num48 = 25800.0;
		double num49 = 18000.0;
		double num50 = 7400.0;
		double num51 = 10400.0;
		yEfMUWapfG6(scene, num48, num49, num50, num51, "HT_net manh");
		double num52 = 29796.0;
		double num53 = 23720.0;
		double num54 = Math.Min(3400.0 / num41, 5000.0 / num43);
		double num55 = num41 * num54;
		double num56 = num43 * num54;
		yEfMUWapfG6(scene, num52 - num55 * 0.66, num53 - num56 * 0.62, num55 * 1.32, num56 * 1.24, "HT_net manh", "", "DASHED");
		AddLine(scene, num52 - num55 * 0.78, num53, num52 + num55 * 0.88, num53, "HT_grid", "CENTER");
		AddLine(scene, num52, num53 - num56 * 0.74, num52, num53 + num56 * 0.8, "HT_grid", "CENTER");
		JWUMUOyUFMk(scene, num52 + num55 * 0.94, num53, "A", 55.00000000000001);
		JWUMUOyUFMk(scene, num52, num53 + num56 * 0.85, "1", 55.00000000000001);
		yEfMUWapfG6(scene, num52 - num55 * 0.5, num53 - num56 * 0.5, num55, num56, "HT_net thay");
		double num57 = num55 * 0.66;
		double num58 = num56 * 0.68;
		double num59 = Math.Max(100.0, 14.0 * num54);
		double num60 = Math.Max(70.0, 8.0 * num54);
		yEfMUWapfG6(scene, num52 - num57 * 0.5, num53 - num58 * 0.5, num57, num59, "HT_net thay");
		yEfMUWapfG6(scene, num52 - num57 * 0.5, num53 + num58 * 0.5 - num59, num57, num59, "HT_net thay");
		yEfMUWapfG6(scene, num52 - num60 * 0.5, num53 - num58 * 0.5 + num59, num60, num58 - 2.0 * num59, "HT_net thay");
		yEfMUWapfG6(scene, num52 - num60 * 0.5, num53 - num56 * 0.5, num60, (num56 - num58) * 0.5, "HT_net thay");
		yEfMUWapfG6(scene, num52 - num60 * 0.5, num53 + num58 * 0.5, num60, (num56 - num58) * 0.5, "HT_net thay");
		double num61 = Math.Round(num41 * 0.19 / 5.0) * 5.0;
		double num62 = num41 - 2.0 * num61;
		double num63 = Math.Round(num43 * 0.15 / 5.0) * 5.0;
		double num64 = ((num46 <= 1) ? 0.0 : (Math.Round((num43 - 2.0 * num63) / (double)(num46 - 1) / 5.0) * 5.0));
		for (int num65 = 0; num65 < num46; num65++)
		{
			double num66 = ((num46 != 1) ? (-0.5 * (double)(num46 - 1) * num64 + (double)num65 * num64) : 0.0) * num54;
			for (int num67 = 0; num67 < num47; num67++)
			{
				double num68 = ((num47 != 1) ? (-0.5 * num62 + (double)num67 * num62) : 0.0) * num54;
				double num69 = num52 + num68;
				double num70 = num53 + num66;
				double num71 = Math.Max(114.99999999999999, (num45 + 4.0) * 0.5 * num54);
				AddCircle(scene, num69, num70, num71, "HT_net thay", "", "SOLID", symbol: true);
				AddCircle(scene, num69, num70, num71 * 0.68, "HT_net manh", "", "SOLID", symbol: true);
				AddLine(scene, num69 - num71 * 1.55, num70, num69 + num71 * 1.55, num70, "HT_grid", "CENTER");
				AddLine(scene, num69, num70 - num71 * 1.55, num69, num70 + num71 * 1.55, "HT_grid", "CENTER");
			}
		}
		double num72 = num52 - num55 * 0.5;
		double double_5 = num52 + num55 * 0.5;
		double num73 = num52 - num62 * 0.5 * num54;
		double num74 = num52 + num62 * 0.5 * num54;
		double num75 = num53 - num56 * 0.5;
		double double_6 = num53 + num56 * 0.5;
		dmjMU5WHuvN(scene, num72, num75, num73, num75, num75 - 420.0, num61.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num54);
		dmjMU5WHuvN(scene, num73, num75, num74, num75, num75 - 420.0, num62.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num54);
		dmjMU5WHuvN(scene, num74, num75, double_5, num75, num75 - 420.0, num61.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num54);
		dmjMU5WHuvN(scene, num72, num75, double_5, num75, num75 - 819.9999999999999, num41.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num54);
		double num76 = num53 - 0.5 * (double)(num46 - 1) * num64 * num54;
		double num77 = num53 + 0.5 * (double)(num46 - 1) * num64 * num54;
		dmjMU5WHuvN(scene, num72, num75, num72, num76, num72 - 420.0, num63.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num54);
		dmjMU5WHuvN(scene, num72, num76, num72, num77, num72 - 420.0, string.Format(CultureInfo.InvariantCulture, "{0}x{1:0}", Math.Max(1, num46 - 1), num64), "V", 1.0 / num54);
		dmjMU5WHuvN(scene, num72, num77, num72, double_6, num72 - 420.0, num63.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num54);
		dmjMU5WHuvN(scene, num72, num75, num72, double_6, num72 - 850.0, num43.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num54);
		AddText(scene, num48 + num50 * 0.5, num49 + num51 - 420.0, string.Format(CultureInfo.InvariantCulture, "CT-1: CHÂN CỘT CHÍNH BP-1 (PL{0:0}x{1:0}x{2:0})", num44, num41, num43), 142.0, "HT_Name", "CENTER", bold: true);
		AddText(scene, num48 + num50 * 0.5, num49 + 320.0, string.Format(CultureInfo.InvariantCulture, "{0} BU LÔNG NEO M{1:0} (LỖ Ø{2:0}) — TL 1:15", num46 * num47, num45, num45 + 4.0), 128.0, "HT_text", "CENTER", bold: true);
		double num78 = 33500.0;
		double num79 = 18000.0;
		double num80 = 7500.0;
		double num81 = 10400.0;
		yEfMUWapfG6(scene, num78, num79, num80, num81, "HT_net manh");
		double num82 = 37550.0;
		double num83 = 23720.0;
		double num84 = 275.0;
		double num85 = 380.0;
		double num86 = 55.0;
		double num87 = 165.0;
		double num88 = 70.0;
		double num89 = 240.0;
		double num90 = num84 * num54;
		double num91 = num85 * num54;
		yEfMUWapfG6(scene, num82 - num90 * 0.68, num83 - num91 * 0.64, num90 * 1.36, num91 * 1.28, "HT_net manh", "", "DASHED");
		AddLine(scene, num82 - num90 * 0.8, num83, num82 + num90 * 0.9, num83, "HT_grid", "CENTER");
		AddLine(scene, num82, num83 - num91 * 0.76, num82, num83 + num91 * 0.86, "HT_grid", "CENTER");
		JWUMUOyUFMk(scene, num82 + num90 * 0.98, num83, "A1", 55.00000000000001);
		JWUMUOyUFMk(scene, num82, num83 + num91 * 0.93, "1", 55.00000000000001);
		yEfMUWapfG6(scene, num82 - num90 * 0.5, num83 - num91 * 0.5, num90, num91, "HT_net thay");
		double num92 = 175.0 * num54;
		double num93 = 250.0 * num54;
		yEfMUWapfG6(scene, num82 - num92 * 0.5, num83 - num93 * 0.5, num92, num59 * 0.85, "HT_net thay");
		yEfMUWapfG6(scene, num82 - num92 * 0.5, num83 + num93 * 0.5 - num59 * 0.85, num92, num59 * 0.85, "HT_net thay");
		yEfMUWapfG6(scene, num82 - num60 * 0.45, num83 - num93 * 0.5 + num59 * 0.85, num60 * 0.9, num93 - 1.7 * num59, "HT_net thay");
		array = new double[2] { -82.5, 82.5 };
		foreach (double num94 in array)
		{
			double[] array2 = new double[2]
			{
				(0.0 - num89) * 0.5,
				num89 * 0.5
			};
			foreach (double num95 in array2)
			{
				double num96 = num82 + num94 * num54;
				double num97 = num83 + num95 * num54;
				double num98 = Math.Max(105.0, 12.0 * num54);
				AddCircle(scene, num96, num97, num98, "HT_net thay", "", "SOLID", symbol: true);
				AddCircle(scene, num96, num97, num98 * 0.68, "HT_net manh", "", "SOLID", symbol: true);
				AddLine(scene, num96 - num98 * 1.55, num97, num96 + num98 * 1.55, num97, "HT_grid", "CENTER");
				AddLine(scene, num96, num97 - num98 * 1.55, num96, num97 + num98 * 1.55, "HT_grid", "CENTER");
			}
		}
		double num99 = num82 - num90 * 0.5;
		double double_7 = num82 + num90 * 0.5;
		double num100 = num82 - num87 * 0.5 * num54;
		double num101 = num82 + num87 * 0.5 * num54;
		double num102 = num83 - num91 * 0.5;
		double double_8 = num83 + num91 * 0.5;
		dmjMU5WHuvN(scene, num99, num102, num100, num102, num102 - 420.0, num86.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num54);
		dmjMU5WHuvN(scene, num100, num102, num101, num102, num102 - 420.0, num87.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num54);
		dmjMU5WHuvN(scene, num101, num102, double_7, num102, num102 - 420.0, num86.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num54);
		dmjMU5WHuvN(scene, num99, num102, double_7, num102, num102 - 819.9999999999999, num84.ToString("0", CultureInfo.InvariantCulture), "H", 1.0 / num54);
		double num103 = num83 - num89 * 0.5 * num54;
		double num104 = num83 + num89 * 0.5 * num54;
		dmjMU5WHuvN(scene, num99, num102, num99, num103, num99 - 420.0, num88.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num54);
		dmjMU5WHuvN(scene, num99, num103, num99, num104, num99 - 420.0, num89.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num54);
		dmjMU5WHuvN(scene, num99, num104, num99, double_8, num99 - 420.0, num88.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num54);
		dmjMU5WHuvN(scene, num99, num102, num99, double_8, num99 - 850.0, num85.ToString("0", CultureInfo.InvariantCulture), "V", 1.0 / num54);
		AddText(scene, num78 + num80 * 0.5, num79 + num81 - 420.0, "CT-2: CHÂN CỘT ĐẦU HỒI BP-CDH (PL18x275x380)", 142.0, "HT_Name", "CENTER", bold: true);
		AddText(scene, num78 + num80 * 0.5, num79 + 320.0, "4 BU LÔNG NEO M20 (LỖ Ø24) — TL 1:15", 128.0, "HT_text", "CENTER", bold: true);
		double num105 = 25800.0;
		double num106 = 9200.0;
		double num107 = 15200.0;
		double num108 = 8400.0;
		yEfMUWapfG6(scene, num105, num106, num107, num108, "HT_net manh");
		double num109 = 30200.0;
		double num110 = 10300.0;
		double num111 = 14100.0;
		double num112 = 14440.0;
		double num113 = 14640.0;
		double num114 = 16450.0;
		double num115 = 2150.0;
		double num116 = 1600.0;
		double num117 = 1050.0;
		AddLine(scene, 28050.0, num110, 28050.0, num111, "HT_net thay");
		AddLine(scene, 32350.0, num110, 32350.0, num111, "HT_net thay");
		AddLine(scene, 28050.0, num111, 32350.0, num111, "HT_net thay");
		Qm1MU8J6gxu(scene, new Point[6]
		{
			new Point(27900.0, num110),
			new Point(29980.0, num110),
			new Point(30110.0, 10480.0),
			new Point(30290.0, 10120.0),
			new Point(30420.0, num110),
			new Point(32500.0, num110)
		}, bool_0: false, "HT_net manh");
		double num118 = 1910.0;
		AddLine(scene, 28290.0, 10450.0, 28290.0, 13900.0, "HT_net manh", "DASHED");
		AddLine(scene, 32110.0, 10450.0, 32110.0, 13900.0, "HT_net manh", "DASHED");
		for (double num119 = 10900.0; num119 <= num111 - 300.0; num119 += 750.0)
		{
			AddLine(scene, num109 - num118, num119, num109 + num118, num119, "HT_net manh", "DASHED");
		}
		Qm1MU8J6gxu(scene, new Point[4]
		{
			new Point(num109 - num116 - 280.0, num111),
			new Point(num109 - num116, num112),
			new Point(num109 + num116, num112),
			new Point(num109 + num116 + 280.0, num111)
		}, bool_0: true, "HT_net manh");
		yEfMUWapfG6(scene, num109 - num116, num112, num116 * 2.0, num113 - num112, "HT_net thay");
		double num120 = 110.00000000000001;
		yEfMUWapfG6(scene, num109 - num117, num113, num120, num114 - num113, "HT_net thay");
		yEfMUWapfG6(scene, num109 + num117 - num120, num113, num120, num114 - num113, "HT_net thay");
		AddLine(scene, num109, num113, num109, num114, "HT_grid", "CENTER");
		double num121 = num116 - num117 - 120.0;
		double num122 = 1050.0;
		Qm1MU8J6gxu(scene, new Point[4]
		{
			new Point(num109 - num117, num113),
			new Point(num109 - num117 - num121, num113),
			new Point(num109 - num117 - num121, num113 + 240.0),
			new Point(num109 - num117, num113 + num122)
		}, bool_0: true, "HT_net thay");
		Qm1MU8J6gxu(scene, new Point[4]
		{
			new Point(num109 + num117, num113),
			new Point(num109 + num117 + num121, num113),
			new Point(num109 + num117 + num121, num113 + 240.0),
			new Point(num109 + num117, num113 + num122)
		}, bool_0: true, "HT_net thay");
		Qm1MU8J6gxu(scene, new Point[6]
		{
			new Point(num109 - num117 - 200.0, num114),
			new Point(num109 - 180.0, num114),
			new Point(num109 - 70.0, num114 + 150.0),
			new Point(num109 + 70.0, num114 - 150.0),
			new Point(num109 + 180.0, num114),
			new Point(num109 + num117 + 200.0, num114)
		}, bool_0: false, "HT_net manh");
		double num123 = 72.0;
		double num124 = num106 + 1950.0;
		double num125 = num106 + 6250.0;
		double num126 = 260.0;
		array = new double[2] { -1300.0, 1300.0 };
		foreach (double num127 in array)
		{
			double num128 = num109 + num127;
			double num129 = ((!(num127 >= 0.0)) ? 1.0 : (-1.0));
			AddLine(scene, num128, num124 - num126 - 150.0, num128, num125 + 200.0, "HT_grid", "CENTER");
			AddLine(scene, num128 - num123, num124, num128 - num123, num112, "HT_net thay");
			AddLine(scene, num128 + num123, num124, num128 + num123, num112, "HT_net thay");
			AddLine(scene, num128 - num123 * 1.15, num112, num128 - num123 * 1.15, num113, "HT_net khuat", "DASHED");
			AddLine(scene, num128 + num123 * 1.15, num112, num128 + num123 * 1.15, num113, "HT_net khuat", "DASHED");
			AddLine(scene, num128 - num123, num113, num128 - num123, num125, "HT_net thay");
			AddLine(scene, num128 + num123, num113, num128 + num123, num125, "HT_net thay");
			AddLine(scene, num128 - num123, num125, num128 + num123, num125, "HT_net thay");
			AddLine(scene, num128 - num123 * 0.65, num113 + 320.0, num128 - num123 * 0.65, num125 - 40.0, "HT_net manh");
			AddLine(scene, num128 + num123 * 0.65, num113 + 320.0, num128 + num123 * 0.65, num125 - 40.0, "HT_net manh");
			double num130 = num128 + num129 * num126;
			List<Point> list6 = new List<Point>();
			List<Point> list7 = new List<Point>();
			int num131 = 8;
			for (int num132 = 0; num132 <= num131; num132++)
			{
				double num133 = Math.PI + num129 * (Math.PI * (double)num132 / (double)num131);
				num133 = ((!(num127 <= 0.0)) ? (-Math.PI * (double)num132 / (double)num131) : (Math.PI + Math.PI * (double)num132 / (double)num131));
				double num134 = Math.Cos(num133);
				double num135 = Math.Sin(num133);
				list6.Add(new Point(num130 + (num126 + num123) * num134, num124 + (num126 + num123) * num135));
				list7.Add(new Point(num130 + (num126 - num123) * num134, num124 + (num126 - num123) * num135));
			}
			Qm1MU8J6gxu(scene, list6, bool_0: false, "HT_net thay");
			Qm1MU8J6gxu(scene, list7, bool_0: false, "HT_net thay");
			double num136 = num128 + num129 * (2.0 * num126);
			double num137 = num124 + 480.0;
			AddLine(scene, num136 - num123, num124, num136 - num123, num137, "HT_net thay");
			AddLine(scene, num136 + num123, num124, num136 + num123, num137, "HT_net thay");
			AddLine(scene, num136 - num123, num137, num136 + num123, num137, "HT_net thay");
			double double_9 = 280.0;
			double num138 = 45.0;
			double double_10 = 240.0;
			double num139 = 125.0;
			yEfMUWapfG6(scene, num128 - 140.0, num113, double_9, num138, "HT_net thay");
			double num140 = num113 + num138;
			yEfMUWapfG6(scene, num128 - 120.0, num140, double_10, num139, "HT_net thay");
			AddLine(scene, num128 - 52.8, num140, num128 - 52.8, num140 + num139, "HT_net manh");
			AddLine(scene, num128 + 52.8, num140, num128 + 52.8, num140 + num139, "HT_net manh");
			double num141 = num140 + num139;
			yEfMUWapfG6(scene, num128 - 120.0, num141, double_10, num139, "HT_net thay");
			AddLine(scene, num128 - 52.8, num141, num128 - 52.8, num141 + num139, "HT_net manh");
			AddLine(scene, num128 + 52.8, num141, num128 + 52.8, num141 + num139, "HT_net manh");
			yEfMUWapfG6(scene, num128 - 140.0, num112 - num138, double_9, num138, "HT_net thay");
			double num142 = num112 - num138 - num139;
			yEfMUWapfG6(scene, num128 - 120.0, num142, double_10, num139, "HT_net thay");
			AddLine(scene, num128 - 52.8, num142, num128 - 52.8, num142 + num139, "HT_net manh");
			AddLine(scene, num128 + 52.8, num142, num128 + 52.8, num142 + num139, "HT_net manh");
		}
		double double_11 = num106 + 3400.0;
		yEfMUWapfG6(scene, num109 - 1450.0, double_11, 2900.0, 110.00000000000001, "HT_net manh");
		FxKMUqRWraQ(scene, num109 + num115 + 350.0, num112, "±0.000", 65.0);
		dmjMU5WHuvN(scene, num109 + num116, num111, num109 + num116, num112, num109 + num115 + 250.0, "50 (Grout)", "V", 1.0);
		dmjMU5WHuvN(scene, num109 - num116, num124 - num126, num109 - num116, num111, num109 - num115 - 450.0, "L_chôn = 600", "V", 1.0);
		dmjMU5WHuvN(scene, num109 - num116, num111, num109 - num116, num125, num109 - num115 - 450.0, "L_nhô = 150", "V", 1.0);
		double x2 = num105 + 8000.0;
		AddText(scene, x2, num106 + num108 - 600.0, "MẶT CẮT ĐỨNG LẮP ĐẶT BU LÔNG NEO:", 145.0, "HT_Name", "LEFT", bold: true);
		AddText(scene, x2, num106 + num108 - 1300.0, "• Cao độ mặt trên bê tông cổ móng: -0.050m", 128.0, "HT_text", "LEFT");
		AddText(scene, x2, num106 + num108 - 1900.0, "• Đai ốc cân chỉnh dưới bản đế + Vữa SikaGrout 214-11 dày 50mm", 128.0, "HT_text", "LEFT");
		AddText(scene, x2, num106 + num108 - 2500.0, "• Cao độ mặt dưới bản đế thép BP-1: ±0.000m", 128.0, "HT_text", "LEFT");
		AddText(scene, x2, num106 + num108 - 3100.0, "• Bu lông neo cấp bền 8.8, đầu bẻ móc J 180° (R=2.5d) + Khung định vị L50x5", 128.0, "HT_text", "LEFT");
		AddText(scene, x2, num106 + num108 - 3700.0, "• Mỗi bu lông: 02 Đai ốc khóa trên + 01 Đai ốc cân chỉnh dưới + 02 Long đen", 128.0, "HT_text", "LEFT");
		AddText(scene, x2, num106 + num108 - 4300.0, "• Sai số định vị tim cụm bu lông neo ≤ ±2.0mm", 128.0, "HT_text", "LEFT");
		double num143 = 25800.0;
		double num144 = 8800.0;
		double[] array3 = new double[6] { 1800.0, 3400.0, 2400.0, 2400.0, 2400.0, 2800.0 };
		string[] array4 = new string[6] { "Ký hiệu", "Quy cách Neo", "Cấp bền", "Chôn/Nhô", "Số cụm", "Tổng SL (cây)" };
		double num145 = array3.Sum();
		double num146 = 620.0;
		yEfMUWapfG6(scene, num143, 8087.0, num145, 713.0, "HT_net thay");
		AddText(scene, num143 + num145 * 0.5, 8440.4, "BẢNG THỐNG KÊ BU LÔNG NEO & BẢN ĐẾ CHÂN CỘT", 155.0, "HT_Name", "CENTER", bold: true);
		double num147 = 8087.0;
		yEfMUWapfG6(scene, num143, 7467.0, num145, num146, "HT_net thay");
		double num148 = num143;
		for (int num149 = 0; num149 < array4.Length; num149++)
		{
			if (num149 > 0)
			{
				AddLine(scene, num148, num147, num148, num147 - num146, "HT_net manh");
			}
			AddText(scene, num148 + array3[num149] * 0.5, num147 - num146 * 0.5, array4[num149], 132.0, "HT_text", "CENTER", bold: true);
			num148 += array3[num149];
		}
		num147 -= num146;
		int num150 = Math.Max(1, list.Count);
		int count = list2.Count;
		string[][] array5 = new string[4][]
		{
			new string[6]
			{
				"AB-M24",
				string.Format(CultureInfo.InvariantCulture, "M{0:0}x750 (Bẻ J100)", num45),
				"8.8",
				"600 / 150",
				num150.ToString(CultureInfo.InvariantCulture),
				(num150 * num46 * num47).ToString(CultureInfo.InvariantCulture)
			},
			new string[6]
			{
				"AB-M20",
				"M20x600 (Bẻ J80)",
				"8.8",
				"480 / 120",
				count.ToString(CultureInfo.InvariantCulture),
				(count * 4).ToString(CultureInfo.InvariantCulture)
			},
			new string[6]
			{
				"BP-1",
				string.Format(CultureInfo.InvariantCulture, "PL{0:0}x{1:0}x{2:0}", num44, num41, num43),
				"Q355B",
				"Lỗ Ø28",
				num150.ToString(CultureInfo.InvariantCulture),
				num150.ToString(CultureInfo.InvariantCulture)
			},
			new string[6]
			{
				"BP-CDH",
				"PL18x275x380",
				"Q355B",
				"Lỗ Ø24",
				count.ToString(CultureInfo.InvariantCulture),
				count.ToString(CultureInfo.InvariantCulture)
			}
		};
		foreach (string[] array6 in array5)
		{
			yEfMUWapfG6(scene, num143, num147 - num146, num145, num146, "HT_net manh");
			num148 = num143;
			for (int num151 = 0; num151 < array6.Length; num151++)
			{
				if (num151 > 0)
				{
					AddLine(scene, num148, num147, num148, num147 - num146, "HT_net manh");
				}
				AddText(scene, num148 + array3[num151] * 0.5, num147 - num146 * 0.5, array6[num151], 128.0, "HT_text");
				num148 += array3[num151];
			}
			num147 -= num146;
		}
		aekMU758gDr(drawingSheetPage, r3vJ1cFBk8u, vC7J13sqUK1, k, XdVJ1TW7b4t, UWyJ1ZXqdKI, num4, num3, "MẶT BẰNG CHÂN CỘT");
		if (drawingSheetPage.Placements.Count > 0)
		{
			drawingSheetPage.Placements[0].x5IT3yhYw7K = new Rect(2000.0, 2200.0, 23400.0, 26200.0);
		}
		drawingSheetPage.Placements.Add(new SheetViewPlacement
		{
			JiVT3QQGQI8 = 1,
			uJWT3XIls78 = new DrawingViewDef
			{
				Name = "CT-1: CHÂN CỘT CHÍNH BP-1",
				Scale = 15
			},
			SufT30BaJOO = num48,
			ugcT32IDRCI = num49,
			K = num54,
			Width = num41,
			Height = num43,
			lfqT36P49bV = "BOX_CT1",
			x5IT3yhYw7K = new Rect(num48 - 100.0, num49 - 100.0, num50 + 200.0, num51 + 200.0)
		});
		drawingSheetPage.Placements.Add(new SheetViewPlacement
		{
			JiVT3QQGQI8 = 2,
			uJWT3XIls78 = new DrawingViewDef
			{
				Name = "CT-2: CHÂN CỘT ĐẦU HỒI BP-CDH",
				Scale = 15
			},
			SufT30BaJOO = num78,
			ugcT32IDRCI = num79,
			K = num54,
			Width = num84,
			Height = num85,
			lfqT36P49bV = "BOX_CT2",
			x5IT3yhYw7K = new Rect(num78 - 100.0, num79 - 100.0, num80 + 200.0, num81 + 200.0)
		});
		drawingSheetPage.Placements.Add(new SheetViewPlacement
		{
			JiVT3QQGQI8 = 3,
			uJWT3XIls78 = new DrawingViewDef
			{
				Name = "MẶT CẮT ĐỨNG LẮP ĐẶT BU LÔNG NEO",
				Scale = 15
			},
			SufT30BaJOO = num105,
			ugcT32IDRCI = num106,
			K = 1.0,
			Width = num107,
			Height = num108,
			lfqT36P49bV = "BOX_SEC_AB",
			x5IT3yhYw7K = new Rect(num105 - 100.0, num106 - 100.0, num107 + 200.0, num108 + 200.0)
		});
		drawingSheetPage.Placements.Add(new SheetViewPlacement
		{
			JiVT3QQGQI8 = 4,
			lBET3rWG4Ne = true,
			uJWT3XIls78 = new DrawingViewDef
			{
				Name = "BẢNG THỐNG KÊ BU LÔNG NEO",
				Scale = 1
			},
			SufT30BaJOO = num143,
			ugcT32IDRCI = num147,
			K = 1.0,
			Width = num145,
			Height = num144 - num147,
			lfqT36P49bV = "BOX_BOM_AB",
			x5IT3yhYw7K = new Rect(num143 - 100.0, num147 - 100.0, num145 + 200.0, num144 - num147 + 200.0)
		});
		return new ShopDrawingSheet
		{
			Index = int_0,
			SheetNumber = "KC-NX-01",
			SheetTitle = "MẶT BẰNG CHÂN CỘT & BU LÔNG NEO (EL ±0.000)",
			DrawingCategory = "G",
			Mark = "GA-AB",
			Quantity = num150 + count,
			ScaleText = "1:100 / 1:15",
			ViewName = "HT_NX_01_MAT BANG CHAN COT",
			Page = drawingSheetPage
		};
	}

	private static ShopDrawingSheet kogMUe8bFlZ(HtSteelModel htSteelModel_0, ModelSliceFilter modelSliceFilter_0, int int_0)
	{
		double num = ((string.Equals(modelSliceFilter_0.SliceMode, "PlanLevel", StringComparison.OrdinalIgnoreCase) && !(modelSliceFilter_0.SliceCoordMm <= 500.0)) ? modelSliceFilter_0.SliceCoordMm : (htSteelModel_0.Levels.FirstOrDefault((HtLevel l) => !(l.ElevationMm < 3000.0) && l.ElevationMm <= 8500.0)?.ElevationMm ?? 8000.0));
		string text = string.Format(CultureInfo.InvariantCulture, "EL +{0:0.000}", num / 1000.0);
		DrawingSheetPage drawingSheetPage = WcOMUSpFWRc(int_0, 100.0, "KC-NX-02", "MẶT BẰNG KẾT CẤU KHUNG & HỆ GIẰNG (" + text + ")", "1:100", htSteelModel_0.Name);
		DrawingScene scene = drawingSheetPage.Scene;
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "GableColumn", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list3 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase) && !p.Mark.StartsWith("MD-", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list4 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "TieStrut", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list5 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Bracing", StringComparison.OrdinalIgnoreCase) && p.Mark.StartsWith("GM", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list6 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "MezzanineBeam", StringComparison.OrdinalIgnoreCase) || string.Equals(p.Role, "CraneBeam", StringComparison.OrdinalIgnoreCase)).ToList();
		double nRmJ16cRakT = ((list.Count <= 0) ? 0.0 : list.Min((HtPart c) => c.Start.X));
		double num2 = ((list.Count <= 0) ? 33000.0 : list.Max((HtPart c) => c.Start.X));
		double H7TJ1wSVKl5 = ((list.Count <= 0) ? 0.0 : list.Min((HtPart c) => c.Start.Y));
		double num3 = ((list.Count <= 0) ? 34000.0 : list.Max((HtPart c) => c.Start.Y));
		double num4 = Math.Max(1000.0, num2 - nRmJ16cRakT);
		double num5 = Math.Max(1000.0, num3 - H7TJ1wSVKl5);
		double num6 = 30500.0;
		double num7 = 19000.0;
		double k = Math.Min(num6 / num5, num7 / num4);
		double fmqJ1hWu6rv = 5600.0 + (num6 - num5 * k) * 0.5;
		double ahQJ1QhpVwa = 5400.0 + (num7 - num4 * k) * 0.5;
		Func<double, double> func = (double yModel) => fmqJ1hWu6rv + (yModel - H7TJ1wSVKl5) * k;
		Func<double, double> func2 = (double xModel) => ahQJ1QhpVwa + (xModel - nRmJ16cRakT) * k;
		List<double> list7 = (from v in list.Select((HtPart c) => Math.Round(c.Start.Y, 0)).Distinct()
			orderby v
			select v).ToList();
		if (list7.Count == 0)
		{
			list7 = new List<double> { H7TJ1wSVKl5, num3 };
		}
		List<double> ptgJ1r0OOal = (from v in list.Select((HtPart c) => Math.Round(c.Start.X, 0)).Distinct()
			orderby v
			select v).ToList();
		if (ptgJ1r0OOal.Count < 2)
		{
			ptgJ1r0OOal = new List<double> { nRmJ16cRakT, num2 };
		}
		List<double> list8 = (from v in list2.Select((HtPart gc) => Math.Round(gc.Start.X, 0)).Distinct()
			where ptgJ1r0OOal.All((double mx) => Math.Abs(mx - v) > 200.0)
			orderby v
			select v).ToList();
		double num8 = func(H7TJ1wSVKl5) - 1000.0;
		double x = func(num3) + 1000.0;
		double num9 = func2(nRmJ16cRakT) - 1000.0;
		double y = func2(num2) + 1000.0;
		for (int num10 = 0; num10 < list7.Count; num10++)
		{
			double num11 = func(list7[num10]);
			AddLine(scene, num11, num9, num11, y, "HT_grid", "CENTER");
			JWUMUOyUFMk(scene, num11, num9 - 450.0, (num10 + 1).ToString(CultureInfo.InvariantCulture), 100.0);
		}
		for (int num12 = 0; num12 < ptgJ1r0OOal.Count; num12++)
		{
			double num13 = func2(ptgJ1r0OOal[num12]);
			AddLine(scene, num8, num13, x, num13, "HT_grid", "CENTER");
			string string_ = ((char)(65 + num12)).ToString(CultureInfo.InvariantCulture);
			JWUMUOyUFMk(scene, num8 - 450.0, num13, string_, 100.0);
		}
		for (int num14 = 0; num14 < list8.Count; num14++)
		{
			double num15 = func2(list8[num14]);
			AddLine(scene, num8, num15, x, num15, "HT_grid", "CENTER");
			string string_2 = "A" + (num14 + 1).ToString(CultureInfo.InvariantCulture);
			JWUMUOyUFMk(scene, num8 - 450.0, num15, string_2, 85.0);
		}
		double num16 = func2((nRmJ16cRakT + num2) * 0.5);
		AddLine(scene, func(H7TJ1wSVKl5), num16, func(num3), num16, "HT_grid", "DASHED");
		AddText(scene, (func(H7TJ1wSVKl5) + func(num3)) * 0.5, num16 + 180.0, "ĐỈNH MÁI (RIDGE)", 180.0, "HT_text");
		if (modelSliceFilter_0.ShowRaftersAndBeams)
		{
			foreach (HtPart item in list6)
			{
				AddLine(scene, func(item.Start.Y), func2(item.Start.X), func(item.End.Y), func2(item.End.X), "HT_net thay");
			}
		}
		if (modelSliceFilter_0.ShowBracingAndStruts)
		{
			foreach (HtPart item2 in list4)
			{
				double num17 = func(item2.Start.Y);
				double num18 = func2(item2.Start.X);
				double num19 = func(item2.End.Y);
				double num20 = func2(item2.End.X);
				AddLine(scene, num17, num18, num19, num20, "HT_net thay");
				o8eMUutG3iY(drawingSheetPage, 0, item2, num17, num18, num19, num20);
			}
			foreach (HtPart item3 in list5)
			{
				double num21 = func(item3.Start.Y);
				double num22 = func2(item3.Start.X);
				double num23 = func(item3.End.Y);
				double num24 = func2(item3.End.X);
				AddLine(scene, num21, num22, num23, num24, "HT_net thay", "DASHED");
				o8eMUutG3iY(drawingSheetPage, 0, item3, num21, num22, num23, num24);
			}
		}
		if (modelSliceFilter_0.ShowRaftersAndBeams)
		{
			foreach (HtPart item4 in list3)
			{
				double num25 = func(item4.Start.Y);
				double num26 = func2(item4.Start.X);
				double num27 = func(item4.End.Y);
				double num28 = func2(item4.End.X);
				double num29 = 75.0;
				AddLine(scene, num25 - num29, num26, num27 - num29, num28, "HT_net thay");
				AddLine(scene, num25 + num29, num26, num27 + num29, num28, "HT_net thay");
				o8eMUutG3iY(drawingSheetPage, 0, item4, num25, num26, num27, num28);
				if (string.Equals(item4.Mark, "K1-L", StringComparison.OrdinalIgnoreCase) || string.Equals(item4.Mark, "K1-R", StringComparison.OrdinalIgnoreCase))
				{
					double num30 = ((!string.Equals(item4.Mark, "K1-L", StringComparison.OrdinalIgnoreCase)) ? num26 : num28);
					AddLine(scene, num25 - 150.0, num30, num25 + 150.0, num30, "HT_net thay");
				}
			}
		}
		if (modelSliceFilter_0.ShowColumns)
		{
			foreach (HtPart item5 in list)
			{
				double num31 = func(item5.Start.Y);
				double num32 = func2(item5.Start.X);
				double num33 = 160.0;
				double num34 = 260.0;
				double num35 = ((item5.Start.X > (nRmJ16cRakT + num2) * 0.5) ? ((0.0 - num34) * 0.5) : (num34 * 0.5));
				yEfMUWapfG6(scene, num31 - num33 * 0.5, num32 + num35 - num34 * 0.5, num33, num34, "HT_net thay");
				BuZMU1Nh12A(drawingSheetPage, 0, item5, num31 - num33 * 0.5, num32 + num35 - num34 * 0.5, num33, num34);
				if (modelSliceFilter_0.ShowDimensionsAndTags)
				{
					AddText(scene, num31 + 260.0, num32 + num35, (!string.IsNullOrEmpty(item5.Mark)) ? item5.Mark : "C1", 170.0, "HT_text", "LEFT");
				}
			}
			foreach (HtPart item6 in list2)
			{
				double num36 = func(item6.Start.Y);
				double num37 = func2(item6.Start.X);
				yEfMUWapfG6(scene, num36 - 110.00000000000001, num37 - 80.0, 220.00000000000003, 160.0, "HT_net thay");
				BuZMU1Nh12A(drawingSheetPage, 0, item6, num36 - 110.00000000000001, num37 - 80.0, 220.00000000000003, 160.0);
				if (modelSliceFilter_0.ShowDimensionsAndTags)
				{
					AddText(scene, num36 + 220.00000000000003, num37 + 120.0, item6.Mark, 160.0, "HT_text", "LEFT");
				}
			}
		}
		if (modelSliceFilter_0.ShowDimensionsAndTags)
		{
			double double_ = num9 - 1150.0;
			double double_2 = num9 - 1750.0;
			for (int num38 = 0; num38 + 1 < list7.Count; num38++)
			{
				double num39 = list7[num38 + 1] - list7[num38];
				dmjMU5WHuvN(scene, func(list7[num38]), num9, func(list7[num38 + 1]), num9, double_, num39.ToString("0", CultureInfo.InvariantCulture), "H", k);
			}
			if (list7.Count >= 2)
			{
				double num40 = list7[list7.Count - 1] - list7[0];
				dmjMU5WHuvN(scene, func(list7[0]), num9, func(list7[list7.Count - 1]), num9, double_2, num40.ToString("0", CultureInfo.InvariantCulture), "H", k);
			}
			if (ptgJ1r0OOal.Count >= 2)
			{
				List<double> list9 = (from v in list2.Select((HtPart g) => Math.Round(g.Start.X, 0)).Distinct()
					orderby v
					select v).ToList();
				double double_3 = num8 - 1100.0;
				double double_4 = num8 - 1700.0;
				if (list9.Count > 0)
				{
					List<double> list10 = new List<double> { nRmJ16cRakT };
					list10.AddRange(list9);
					list10.Add(num2);
					for (int num41 = 0; num41 + 1 < list10.Count; num41++)
					{
						double num42 = list10[num41 + 1] - list10[num41];
						dmjMU5WHuvN(scene, num8, func2(list10[num41]), num8, func2(list10[num41 + 1]), double_3, num42.ToString("0", CultureInfo.InvariantCulture), "V", k);
					}
					dmjMU5WHuvN(scene, num8, func2(nRmJ16cRakT), num8, func2(num2), double_4, num4.ToString("0", CultureInfo.InvariantCulture), "V", k);
				}
				else
				{
					dmjMU5WHuvN(scene, num8, func2(nRmJ16cRakT), num8, func2(num2), double_3, num4.ToString("0", CultureInfo.InvariantCulture), "V", k);
				}
			}
		}
		AddText(scene, (func(H7TJ1wSVKl5) + func(num3)) * 0.5, ahQJ1QhpVwa - 3400.0, string.Format(CultureInfo.InvariantCulture, "MẶT BẰNG KẾT CẤU KHUNG & HỆ GIẰNG ({0} · {1:0}x{2:0} mm) — TL 1:100", text, num4, num5), 280.0, "HT_Name", "CENTER", bold: true);
		aekMU758gDr(drawingSheetPage, fmqJ1hWu6rv, ahQJ1QhpVwa, k, H7TJ1wSVKl5, nRmJ16cRakT, num5, num4, "MẶT BẰNG KẾT CẤU KHUNG");
		return new ShopDrawingSheet
		{
			Index = int_0,
			SheetNumber = "KC-NX-02",
			SheetTitle = "MẶT BẰNG KẾT CẤU KHUNG & GIẰNG (" + text + ")",
			ViewName = "HT_NX_02_MAT BANG KHUNG",
			Page = drawingSheetPage
		};
	}

	private static ShopDrawingSheet e37MUlkn8Bl(HtSteelModel htSteelModel_0, ModelSliceFilter modelSliceFilter_0, int int_0)
	{
		DrawingSheetPage drawingSheetPage = WcOMUSpFWRc(int_0, 100.0, "KC-NX-03", "MẶT BẰNG BỐ TRÍ XÀ GỒ MÁI & TY GIẰNG", "1:100", htSteelModel_0.Name);
		DrawingScene scene = drawingSheetPage.Scene;
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase) && !p.Mark.StartsWith("MD-", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list3 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Purlin", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list4 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "SagRod", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list5 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Bracing", StringComparison.OrdinalIgnoreCase) && p.Mark.StartsWith("GM", StringComparison.OrdinalIgnoreCase)).ToList();
		double AhYJ1WKfU9s = ((list.Count <= 0) ? 0.0 : list.Min((HtPart c) => c.Start.X));
		double num = ((list.Count <= 0) ? 33000.0 : list.Max((HtPart c) => c.Start.X));
		double j0NJ1yfghIR = ((list.Count <= 0) ? 0.0 : list.Min((HtPart c) => c.Start.Y));
		double num2 = ((list.Count <= 0) ? 34000.0 : list.Max((HtPart c) => c.Start.Y));
		double num3 = Math.Max(1000.0, num - AhYJ1WKfU9s);
		double num4 = Math.Max(1000.0, num2 - j0NJ1yfghIR);
		double num5 = 30500.0;
		double num6 = 19000.0;
		double k = Math.Min(num5 / num4, num6 / num3);
		double sCLJ1IFX3YF = 5600.0 + (num5 - num4 * k) * 0.5;
		double bJ9J1S5nvZ9 = 5400.0 + (num6 - num3 * k) * 0.5;
		Func<double, double> func = (double yModel) => sCLJ1IFX3YF + (yModel - j0NJ1yfghIR) * k;
		Func<double, double> func2 = (double xModel) => bJ9J1S5nvZ9 + (xModel - AhYJ1WKfU9s) * k;
		List<double> list6 = (from v in list.Select((HtPart c) => Math.Round(c.Start.Y, 0)).Distinct()
			orderby v
			select v).ToList();
		if (list6.Count == 0)
		{
			list6 = new List<double> { j0NJ1yfghIR, num2 };
		}
		List<double> list7 = new List<double> { AhYJ1WKfU9s, num };
		double num7 = func(j0NJ1yfghIR) - 1000.0;
		double x = func(num2) + 1000.0;
		double num8 = func2(AhYJ1WKfU9s) - 1000.0;
		double y = func2(num) + 1000.0;
		for (int num9 = 0; num9 < list6.Count; num9++)
		{
			double num10 = func(list6[num9]);
			AddLine(scene, num10, num8, num10, y, "HT_grid", "CENTER");
			JWUMUOyUFMk(scene, num10, num8 - 450.0, (num9 + 1).ToString(CultureInfo.InvariantCulture), 100.0);
		}
		for (int num11 = 0; num11 < list7.Count; num11++)
		{
			double num12 = func2(list7[num11]);
			AddLine(scene, num7, num12, x, num12, "HT_grid", "CENTER");
			string string_ = ((char)(65 + num11)).ToString(CultureInfo.InvariantCulture);
			JWUMUOyUFMk(scene, num7 - 450.0, num12, string_, 100.0);
		}
		if (modelSliceFilter_0.ShowRaftersAndBeams)
		{
			foreach (HtPart item in list2)
			{
				AddLine(scene, func(item.Start.Y), func2(item.Start.X), func(item.End.Y), func2(item.End.X), "HT_net manh");
			}
		}
		if (modelSliceFilter_0.ShowBracingAndStruts)
		{
			foreach (HtPart item2 in list5)
			{
				double num13 = func(item2.Start.Y);
				double num14 = func2(item2.Start.X);
				double num15 = func(item2.End.Y);
				double num16 = func2(item2.End.X);
				AddLine(scene, num13, num14, num15, num16, "HT_net manh", "DASHED");
				o8eMUutG3iY(drawingSheetPage, 0, item2, num13, num14, num15, num16);
			}
			foreach (HtPart item3 in list4)
			{
				double num17 = func(item3.Start.Y);
				double num18 = func2(item3.Start.X);
				double num19 = func(item3.End.Y);
				double num20 = func2(item3.End.X);
				AddLine(scene, num17, num18, num19, num20, "HT_grid", "DASHED");
				o8eMUutG3iY(drawingSheetPage, 0, item3, num17, num18, num19, num20);
			}
		}
		List<double> list8 = new List<double>();
		if (modelSliceFilter_0.ShowPurlinsAndGirts)
		{
			foreach (HtPart item4 in list3)
			{
				double num21 = func(item4.Start.Y);
				double num22 = func2(item4.Start.X);
				double num23 = func(item4.End.Y);
				double num24 = func2(item4.End.X);
				AddLine(scene, num21, num22, num23, num24, "HT_net thay");
				o8eMUutG3iY(drawingSheetPage, 0, item4, num21, num22, num23, num24);
			}
			list8 = (from result in list3.Select((HtPart p) => Math.Round(p.Start.X, 0)).Distinct()
				orderby result
				select result).ToList();
		}
		object obj;
		if (modelSliceFilter_0.ShowDimensionsAndTags)
		{
			HtPart? htPart = list3.FirstOrDefault();
			if (htPart != null)
			{
				HtISection? section = htPart.Section;
				if (section == null)
				{
					obj = null;
				}
				else
				{
					obj = section.Name;
					if (obj != null)
					{
						goto IL_056b;
					}
				}
			}
			else
			{
				obj = null;
			}
			obj = "XG-Z200x68x20x2.2";
			goto IL_056b;
		}
		goto IL_0a96;
		IL_0a96:
		AddText(scene, (func(j0NJ1yfghIR) + func(num2)) * 0.5, bJ9J1S5nvZ9 - 3400.0, string.Format(CultureInfo.InvariantCulture, "MẶT BẰNG BỐ TRÍ XÀ GỒ MÁI & TY GIẰNG ({0} DÃY XÀ GỒ) — TL 1:100", list8.Count), 280.0, "HT_Name", "CENTER", bold: true);
		aekMU758gDr(drawingSheetPage, sCLJ1IFX3YF, bJ9J1S5nvZ9, k, j0NJ1yfghIR, AhYJ1WKfU9s, num4, num3, "MẶT BẰNG XÀ GỒ MÁI");
		return new ShopDrawingSheet
		{
			Index = int_0,
			SheetNumber = "KC-NX-03",
			SheetTitle = "MẶT BẰNG BỐ TRÍ XÀ GỒ MÁI & TY GIẰNG",
			ViewName = "HT_NX_03_MAT BANG XA GO MAI",
			Page = drawingSheetPage
		};
		IL_056b:
		string text = (string)obj;
		AddText(scene, (func(j0NJ1yfghIR) + func(num2)) * 0.5, func2(AhYJ1WKfU9s + num3 * 0.25) + 180.0, "XÀ GỒ MÁI: " + text + " + TY GIẰNG TG-D12", 180.0, "HT_text", "CENTER", bold: true);
		double double_ = num8 - 1150.0;
		for (int num25 = 0; num25 + 1 < list6.Count; num25++)
		{
			double num26 = list6[num25 + 1] - list6[num25];
			dmjMU5WHuvN(scene, func(list6[num25]), num8, func(list6[num25 + 1]), num8, double_, num26.ToString("0", CultureInfo.InvariantCulture), "H", k);
		}
		double double_2 = num7 - 1100.0;
		double double_3 = num7 - 1750.0;
		if (list8.Count >= 2)
		{
			for (int num27 = 0; num27 + 1 < list8.Count; num27++)
			{
				double num28 = list8[num27 + 1] - list8[num27];
				if (!(num28 < 250.0))
				{
					dmjMU5WHuvN(scene, num7, func2(list8[num27]), num7, func2(list8[num27 + 1]), double_2, num28.ToString("0", CultureInfo.InvariantCulture), "V", k);
				}
			}
		}
		dmjMU5WHuvN(scene, num7, func2(AhYJ1WKfU9s), num7, func2(num), double_3, num3.ToString("0", CultureInfo.InvariantCulture), "V", k);
		goto IL_0a96;
	}

	private static ShopDrawingSheet kmBMUM0rsEc(HtSteelModel htSteelModel_0, ModelSliceFilter modelSliceFilter_0, int int_0)
	{
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		HtWarehouseParameters htWarehouseParameters = Hx9MUBus9u9(htSteelModel_0);
		List<HtPart> list = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
		List<HtPart> list2 = htSteelModel_0.Parts.Where((HtPart p) => string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase) && !p.Mark.StartsWith("MD-", StringComparison.OrdinalIgnoreCase)).ToList();
		List<double> list3 = (from v in list.Select((HtPart c) => Math.Round(c.Start.Y, 0)).Distinct()
			orderby v
			select v).ToList();
		double TlSJ1YiCepY = ((list3.Count <= 1) ? list3.FirstOrDefault() : list3[1]);
		if (string.Equals(modelSliceFilter_0.SliceMode, "GridY", StringComparison.OrdinalIgnoreCase) && list3.Count > 0)
		{
			TlSJ1YiCepY = list3.OrderBy((double y) => Math.Abs(y - modelSliceFilter_0.SliceCoordMm)).First();
		}
		int num = Math.Max(0, list3.IndexOf(TlSJ1YiCepY)) + 1;
		bool TRPJ7VSGoR1 = list3.Count > 0 && (!(Math.Abs(TlSJ1YiCepY - list3.First()) >= 400.0) || Math.Abs(TlSJ1YiCepY - list3.Last()) < 400.0);
		string text = (TRPJ7VSGoR1 ? string.Format(CultureInfo.InvariantCulture, "MẶT ĐỨNG KHUNG ĐẦU HỒI TRỤC {0} (HÌNH CHIẾU TỪ 3D)", num) : string.Format(CultureInfo.InvariantCulture, "MẶT ĐỨNG KHUNG ĐIỂN HÌNH TRỤC {0} (HÌNH CHIẾU TỪ 3D)", num));
		DrawingSheetPage drawingSheetPage = WcOMUSpFWRc(int_0, 100.0, "KC-NX-04", text, "1:100", htSteelModel_0.Name);
		DrawingScene scene = drawingSheetPage.Scene;
		List<HtPart> list4 = (from c in list
			where Math.Abs(c.Start.Y - TlSJ1YiCepY) <= 400.0
			orderby c.Start.X
			select c).ToList();
		if (list4.Count == 0)
		{
			list4 = list;
		}
		double MSvJ1pIXY52 = ((list4.Count <= 0) ? 0.0 : list4.Min((HtPart c) => Math.Min(c.Start.X, c.End.X)));
		double num2 = ((list4.Count > 0) ? list4.Max((HtPart c) => Math.Max(c.Start.X, c.End.X)) : (htWarehouseParameters?.SpanMm ?? 33000.0));
		double fFwJ7HpDdnO = Math.Max(1000.0, num2 - MSvJ1pIXY52);
		double WvaJ7s7Tsk9;
		if (htWarehouseParameters != null && !(htWarehouseParameters.EaveHeightMm <= 1000.0))
		{
			WvaJ7s7Tsk9 = htWarehouseParameters.EaveHeightMm;
		}
		else
		{
			WvaJ7s7Tsk9 = ((list4.Count <= 0) ? 8000.0 : (Math.Round(list4.Max((HtPart c) => Math.Max(c.Start.Z, c.End.Z)) / 100.0) * 100.0));
		}
		double num3 = ((list2.Count <= 0) ? (WvaJ7s7Tsk9 + fFwJ7HpDdnO * 0.5 * ((htWarehouseParameters?.RoofPitchPercent ?? 10.0) / 100.0)) : Math.Max(WvaJ7s7Tsk9 + 300.0, list2.Max((HtPart r) => Math.Max(r.Start.Z, r.End.Z))));
		double xoNJ1zdBJYK = fFwJ7HpDdnO * 0.5;
		double num4 = (num3 - WvaJ7s7Tsk9) / Math.Max(1.0, xoNJ1zdBJYK);
		HtPart htPart = list4.FirstOrDefault();
		HtPart htPart2 = list2.FirstOrDefault((HtPart r) => !(Math.Abs(r.Start.Y - TlSJ1YiCepY) > 400.0) && r.Mark.StartsWith("K1", StringComparison.OrdinalIgnoreCase)) ?? list2.FirstOrDefault((HtPart r) => Math.Abs(r.Start.Y - TlSJ1YiCepY) <= 400.0);
		HtPart htPart3 = list2.FirstOrDefault((HtPart r) => !(Math.Abs(r.Start.Y - TlSJ1YiCepY) > 400.0) && r.Mark.StartsWith("K2", StringComparison.OrdinalIgnoreCase)) ?? htPart2;
		double num5 = htPart?.Section?.DepthStart ?? 400.0;
		double num6 = htPart?.Section?.DepthEnd ?? 750.0;
		double num7 = htPart2?.Section?.DepthStart ?? 750.0;
		double num8 = htPart2?.Section?.DepthEnd ?? 450.0;
		double num9 = htPart3?.Section?.DepthEnd ?? 600.0;
		double num10 = ((htPart2 != null && htPart2.End.X > 500.0 && !(htPart2.End.X >= xoNJ1zdBJYK - 500.0)) ? htPart2.End.X : (Math.Round(xoNJ1zdBJYK * 0.28 / 50.0) * 50.0));
		double arg = WvaJ7s7Tsk9 + num10 * num4;
		object obj;
		if (htPart != null)
		{
			HtISection? section = htPart.Section;
			if (section == null)
			{
				obj = null;
			}
			else
			{
				obj = section.Name;
				if (obj != null)
				{
					goto IL_0401;
				}
			}
		}
		else
		{
			obj = null;
		}
		obj = "CT-I-(400-750)x250x8x14";
		goto IL_0401;
		IL_0abf:
		string text2;
		object obj2;
		string string_ = text2 + " (" + (string?)obj2 + ")";
		Func<double, double> func;
		HtPart htPart4;
		Func<double, double> func2;
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_GIRT", new Point(func(htPart4.Start.X), func2(htPart4.Start.Z)), string_, -28.0, -5.0, bool_0: false, htPart4.Id);
		goto IL_1b9a;
		IL_07d2:
		Point point_;
		string string_2;
		object obj3;
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_COL_L", point_, string_2, -28.0, 4.0, bool_0: false, (string)obj3);
		double num11;
		Point point_2 = new Point(num11, func2(WvaJ7s7Tsk9 * 0.45));
		string text3;
		string string_3 = "C-R (" + text3 + ")";
		HtPart htPart5;
		object obj4;
		if (htPart5 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = htPart5.Id;
			if (obj4 != null)
			{
				goto IL_0833;
			}
		}
		obj4 = "";
		goto IL_0833;
		IL_0401:
		text3 = (string)obj;
		object obj5;
		if (htPart2 == null)
		{
			obj5 = null;
		}
		else
		{
			HtISection? section2 = htPart2.Section;
			if (section2 != null)
			{
				obj5 = section2.Name;
				if (obj5 != null)
				{
					goto IL_0412;
				}
			}
			else
			{
				obj5 = null;
			}
		}
		obj5 = "K1-I-(750-450)x250x8x12";
		goto IL_0412;
		IL_0423:
		object obj6;
		string text4 = (string)obj6;
		double num12 = 29500.0;
		double num13 = 15200.0;
		double k = Math.Min(num12 / fFwJ7HpDdnO, num13 / num3);
		double xKZJ1dhahaA = 6200.0 + (num12 - fFwJ7HpDdnO * k) * 0.5;
		double fn1J1tnTkWD = 7400.0;
		func = (double x) => xKZJ1dhahaA + (x - MSvJ1pIXY52) * k;
		func2 = (double z) => fn1J1tnTkWD + z * k;
		double num14 = func(MSvJ1pIXY52);
		double num15 = func(MSvJ1pIXY52 + num10);
		double num16 = func(MSvJ1pIXY52 + xoNJ1zdBJYK);
		double num17 = func(MSvJ1pIXY52 + fFwJ7HpDdnO - num10);
		num11 = func(MSvJ1pIXY52 + fFwJ7HpDdnO);
		double num18 = func2(0.0);
		double num19 = func2(WvaJ7s7Tsk9);
		double num20 = func2(arg);
		double num21 = func2(num3);
		List<double> list5 = (from x in list4.Select((HtPart c) => Math.Round(c.Start.X, 0)).Distinct()
			orderby x
			select x).ToList();
		if (list5.Count < 2)
		{
			list5 = new List<double>
			{
				MSvJ1pIXY52,
				MSvJ1pIXY52 + fFwJ7HpDdnO
			};
		}
		for (int num22 = 0; num22 < list5.Count; num22++)
		{
			double num23 = func(list5[num22]);
			AddLine(scene, num23, num18 - 1200.0, num23, num21 + 1000.0, "HT_grid", "CENTER");
			string string_4 = ((char)(65 + num22)).ToString(CultureInfo.InvariantCulture);
			JWUMUOyUFMk(scene, num23, num18 - 1650.0, string_4, 100.0);
		}
		if (!list5.Any((double x) => Math.Abs(x - (MSvJ1pIXY52 + xoNJ1zdBJYK)) < 200.0))
		{
			AddLine(scene, num16, num18 - 600.0, num16, num21 + 1000.0, "HT_grid", "DASHED");
		}
		AddLine(scene, num14 - 1800.0, num18, num11 + 1800.0, num18, "HT_net manh");
		if (htSteelModel_0.Levels.Count <= 0)
		{
			AddLine(scene, num14 - 1800.0, num19, num11 + 1800.0, num19, "HT_grid", "DASHED");
			FxKMUqRWraQ(scene, num11 + 1800.0, num18, "±0.000", 100.0);
			FxKMUqRWraQ(scene, num11 + 1800.0, num19, "+" + (WvaJ7s7Tsk9 / 1000.0).ToString("0.000", CultureInfo.InvariantCulture), 100.0);
			FxKMUqRWraQ(scene, num16 + 1400.0, num21, "+" + (num3 / 1000.0).ToString("0.000", CultureInfo.InvariantCulture), 100.0);
		}
		else
		{
			foreach (HtLevel level in htSteelModel_0.Levels)
			{
				double num24 = func2(level.ElevationMm);
				if (Math.Abs(level.ElevationMm) > 50.0 && Math.Abs(level.ElevationMm - num3) > 150.0)
				{
					AddLine(scene, num14 - 1600.0, num24, num11 + 1800.0, num24, "HT_grid", "DASHED");
				}
				double double_ = ((!(Math.Abs(level.ElevationMm - num3) <= 150.0)) ? (num11 + 1800.0) : (num16 + 1400.0));
				FxKMUqRWraQ(scene, double_, num24, level.Name.Replace("EL ", ""), 100.0);
			}
		}
		double LN2J7n3RT3M = (from p in htSteelModel_0.Parts
			where string.Equals(p.Role, "SagRod", StringComparison.OrdinalIgnoreCase) && Math.Abs(p.End.X - p.Start.X) > 200.0
			select 0.5 * (p.Start.Y + p.End.Y) into y
			orderby Math.Abs(y - TlSJ1YiCepY)
			select y).FirstOrDefault();
		List<HtPart> list6 = (from p in htSteelModel_0.Parts
			where VLKMUGaihKo(p, TlSJ1YiCepY, TRPJ7VSGoR1, LN2J7n3RT3M, WvaJ7s7Tsk9) && modelSliceFilter_0.xaWMGDTDM87(p.Role)
			orderby viVMUwxlMVh(p.Role)
			select p).ToList();
		Q1gMU6Ywv0K(scene, list6, MSvJ1pIXY52 - 6000.0, -600.0, num2 + 6000.0, num3 + 2500.0, func, func2, drawingSheetPage);
		if (modelSliceFilter_0.ShowDimensionsAndTags)
		{
			double num25 = Math.Round(num4 * 100.0, 1);
			AddText(scene, (num16 + num11) * 0.5, (num19 + num21) * 0.5 + 550.0, string.Format(CultureInfo.InvariantCulture, "ĐỘ DỐC MÁI i = {0:0.#}%", num25), 190.0, "HT_text");
			double double_2 = num18 - 2050.0;
			double double_3 = num18 - 2600.0;
			double double_4 = num18 - 3150.0;
			dmjMU5WHuvN(scene, num14, num18, num15, num18, double_2, num10.ToString("0", CultureInfo.InvariantCulture), "H", k);
			dmjMU5WHuvN(scene, num15, num18, num16, num18, double_2, (xoNJ1zdBJYK - num10).ToString("0", CultureInfo.InvariantCulture), "H", k);
			dmjMU5WHuvN(scene, num16, num18, num17, num18, double_2, (xoNJ1zdBJYK - num10).ToString("0", CultureInfo.InvariantCulture), "H", k);
			dmjMU5WHuvN(scene, num17, num18, num11, num18, double_2, num10.ToString("0", CultureInfo.InvariantCulture), "H", k);
			if (list5.Count > 2)
			{
				for (int num26 = 0; num26 + 1 < list5.Count; num26++)
				{
					double num27 = list5[num26 + 1] - list5[num26];
					dmjMU5WHuvN(scene, func(list5[num26]), num18, func(list5[num26 + 1]), num18, double_3, num27.ToString("0", CultureInfo.InvariantCulture), "H", k);
				}
			}
			else
			{
				dmjMU5WHuvN(scene, num14, num18, num16, num18, double_3, xoNJ1zdBJYK.ToString("0", CultureInfo.InvariantCulture), "H", k);
				dmjMU5WHuvN(scene, num16, num18, num11, num18, double_3, xoNJ1zdBJYK.ToString("0", CultureInfo.InvariantCulture), "H", k);
			}
			dmjMU5WHuvN(scene, num14, num18, num11, num18, double_4, fFwJ7HpDdnO.ToString("0", CultureInfo.InvariantCulture), "H", k);
			double double_5 = num14 - 1350.0;
			double double_6 = num14 - 2000.0;
			dmjMU5WHuvN(scene, num14, num18, num14, num19, double_5, WvaJ7s7Tsk9.ToString("0", CultureInfo.InvariantCulture), "V", k);
			dmjMU5WHuvN(scene, num14, num19, num14, num21, double_5, (num3 - WvaJ7s7Tsk9).ToString("0", CultureInfo.InvariantCulture), "V", k);
			dmjMU5WHuvN(scene, num14, num18, num14, num21, double_6, num3.ToString("0", CultureInfo.InvariantCulture), "V", k);
			List<double> list7 = (from x in (from p in list6
					where string.Equals(p.Role, "Purlin", StringComparison.OrdinalIgnoreCase) && p.Start.X >= MSvJ1pIXY52 - 50.0 && p.Start.X <= MSvJ1pIXY52 + xoNJ1zdBJYK + 50.0
					select Math.Round(p.Start.X, 0)).Distinct()
				orderby x
				select x).ToList();
			if (list7.Count >= 2)
			{
				List<double> list8 = new List<double> { MSvJ1pIXY52 };
				foreach (double item in list7)
				{
					if (item - list8[list8.Count - 1] >= 120.0 && MSvJ1pIXY52 + xoNJ1zdBJYK - item >= 120.0)
					{
						list8.Add(item);
					}
				}
				list8.Add(MSvJ1pIXY52 + xoNJ1zdBJYK);
				for (int num28 = 0; num28 + 1 < list8.Count; num28++)
				{
					double num29 = list8[num28];
					double num30 = list8[num28 + 1];
					double num31 = WvaJ7s7Tsk9 + (num29 - MSvJ1pIXY52) * num4;
					double num32 = WvaJ7s7Tsk9 + (num30 - MSvJ1pIXY52) * num4;
					double num33 = Math.Sqrt((num30 - num29) * (num30 - num29) + (num32 - num31) * (num32 - num31));
					dmjMU5WHuvN(scene, func(num29), func2(num31), func(num30), func2(num32), 850.0, num33.ToString("0", CultureInfo.InvariantCulture), "A", k);
				}
				dmjMU5WHuvN(scene, num14, num19, num16, num21, 1400.0, Math.Sqrt(xoNJ1zdBJYK * xoNJ1zdBJYK + (num3 - WvaJ7s7Tsk9) * (num3 - WvaJ7s7Tsk9)).ToString("0", CultureInfo.InvariantCulture), "A", k);
			}
			List<double> list9 = (from z in (from p in htSteelModel_0.Parts
					where string.Equals(p.Role, "Girt", StringComparison.OrdinalIgnoreCase) && Math.Abs(p.Start.X - (MSvJ1pIXY52 + fFwJ7HpDdnO)) <= 600.0
					select Math.Round(p.Start.Z, 0)).Distinct()
				orderby z
				select z).ToList();
			if (list9.Count > 0)
			{
				List<double> list10 = new List<double> { 0.0 };
				foreach (double item2 in list9)
				{
					if (item2 - list10[list10.Count - 1] >= 200.0 && WvaJ7s7Tsk9 - item2 >= 150.0)
					{
						list10.Add(item2);
					}
				}
				list10.Add(WvaJ7s7Tsk9);
				double double_7 = num11 + 1050.0;
				for (int num34 = 0; num34 + 1 < list10.Count; num34++)
				{
					double num35 = list10[num34 + 1] - list10[num34];
					dmjMU5WHuvN(scene, num11, func2(list10[num34]), num11, func2(list10[num34 + 1]), double_7, num35.ToString("0", CultureInfo.InvariantCulture), "V", k);
				}
			}
		}
		aekMU758gDr(drawingSheetPage, xKZJ1dhahaA, fn1J1tnTkWD, k, MSvJ1pIXY52, 0.0, fFwJ7HpDdnO, num3, text);
		if (modelSliceFilter_0.ShowDimensionsAndTags)
		{
			double num36 = Math.Max(140.0, num5 * k);
			double num37 = Math.Max(260.0, num6 * k);
			double num38 = Math.Max(260.0, num7 * k);
			double num39 = Math.Max(160.0, num8 * k);
			double num40 = Math.Max(210.0, num9 * k);
			H9fMUgiN7cZ(drawingSheetPage, 0, num14 + num36 * 0.5, num18 + 150.0, 5.0, "A", "CHI TIẾT A - CHÂN CỘT", -22.0, 11.0);
			H9fMUgiN7cZ(drawingSheetPage, 0, num14 + num37 * 0.6, num19 - num38 * 0.4, 6.2, "B", "CHI TIẾT B - NÁCH KHUNG", -22.0, 10.0);
			H9fMUgiN7cZ(drawingSheetPage, 0, num15, num20 - num39 * 0.5, 5.0, "C", "CHI TIẾT C - NỐI KÈO K1-K2", -8.0, 11.0);
			H9fMUgiN7cZ(drawingSheetPage, 0, num16, num21 - num40 * 0.4, 5.5, "D", "CHI TIẾT D - ĐỈNH KÈO", 14.0, 10.0);
			htPart5 = ((list4.Count > 1) ? list4[list4.Count - 1] : htPart);
			point_ = new Point(num14, func2(WvaJ7s7Tsk9 * 0.45));
			string_2 = "C-L (" + text3 + ")";
			if (htPart == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = htPart.Id;
				if (obj3 != null)
				{
					goto IL_07d2;
				}
			}
			obj3 = "";
			goto IL_07d2;
		}
		goto IL_1b9a;
		IL_0989:
		string text5;
		object obj7;
		string string_5 = text5 + " (" + (string?)obj7 + ")";
		HtPart htPart6;
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_PURLIN", new Point(func(htPart6.Start.X), func2(htPart6.Start.Z + 120.0)), string_5, 8.0, 9.0, bool_0: false, htPart6.Id);
		goto IL_09f6;
		IL_09f6:
		HtPart htPart7 = (from p in list6
			where string.Equals(p.Role, "SagRod", StringComparison.OrdinalIgnoreCase) && p.Start.X > MSvJ1pIXY52 + xoNJ1zdBJYK + 1000.0
			orderby p.Start.X
			select p).Skip(1).FirstOrDefault();
		if (htPart7 != null)
		{
			double arg2 = 0.5 * (htPart7.Start.X + htPart7.End.X);
			double arg3 = 0.5 * (htPart7.Start.Z + htPart7.End.Z);
			DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_SAGROD", new Point(func(arg2), func2(arg3)), "TG-D12 (Ty giằng Ø12)", 10.0, -8.5, bool_0: false, htPart7.Id);
		}
		htPart4 = (from p in list6
			where string.Equals(p.Role, "Girt", StringComparison.OrdinalIgnoreCase) && Math.Abs(p.Start.X - MSvJ1pIXY52) <= 600.0
			orderby p.Start.Z
			select p).Skip(1).FirstOrDefault();
		if (htPart4 != null)
		{
			text2 = ((!string.IsNullOrWhiteSpace(htPart4.Mark)) ? htPart4.Mark : "XG-V");
			HtISection? section3 = htPart4.Section;
			if (section3 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = section3.Name;
				if (obj2 != null)
				{
					goto IL_0abf;
				}
			}
			obj2 = "C200";
			goto IL_0abf;
		}
		goto IL_1b9a;
		IL_0919:
		Point point_3;
		string string_6;
		object obj8;
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_K2_L", point_3, string_6, 4.0, -10.0, bool_0: false, (string)obj8);
		htPart6 = (from p in list6
			where string.Equals(p.Role, "Purlin", StringComparison.OrdinalIgnoreCase) && p.Start.X > MSvJ1pIXY52 + xoNJ1zdBJYK + 1500.0
			orderby p.Start.X
			select p).Skip(2).FirstOrDefault();
		if (htPart6 != null)
		{
			text5 = ((!string.IsNullOrWhiteSpace(htPart6.Mark)) ? htPart6.Mark : "XG-M");
			HtISection? section4 = htPart6.Section;
			if (section4 == null)
			{
				obj7 = null;
			}
			else
			{
				obj7 = section4.Name;
				if (obj7 != null)
				{
					goto IL_0989;
				}
			}
			obj7 = "Z200";
			goto IL_0989;
		}
		goto IL_09f6;
		IL_0412:
		string text6 = (string)obj5;
		if (htPart3 == null)
		{
			obj6 = null;
		}
		else
		{
			HtISection? section5 = htPart3.Section;
			if (section5 != null)
			{
				obj6 = section5.Name;
				if (obj6 != null)
				{
					goto IL_0423;
				}
			}
			else
			{
				obj6 = null;
			}
		}
		obj6 = "K2-I-(450-600)x240x8x12";
		goto IL_0423;
		IL_08a9:
		Point point_4;
		string string_7;
		object obj9;
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_K1_L", point_4, string_7, -12.0, -10.0, bool_0: false, (string)obj9);
		point_3 = new Point((num15 + num16) * 0.5, (num20 + num21) * 0.5 - 180.0);
		string_6 = "K2-L (" + text4 + ")";
		if (htPart3 == null)
		{
			obj8 = null;
		}
		else
		{
			obj8 = htPart3.Id;
			if (obj8 != null)
			{
				goto IL_0919;
			}
		}
		obj8 = "";
		goto IL_0919;
		IL_1b9a:
		AddText(scene, (num14 + num11) * 0.5, num18 - 4100.0, string.Format(CultureInfo.InvariantCulture, "{0} (NHỊP {1:0} mm - CAO VAI {2:0} mm) — TL 1:100", text, fFwJ7HpDdnO, WvaJ7s7Tsk9), 300.0, "HT_Name", "CENTER", bold: true);
		return new ShopDrawingSheet
		{
			Index = int_0,
			SheetNumber = "KC-NX-04",
			SheetTitle = text,
			ViewName = "HT_NX_04_MAT DUNG KHUNG TRUC " + num,
			Page = drawingSheetPage
		};
		IL_0833:
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_COL_R", point_2, string_3, 14.0, 4.0, bool_0: false, (string)obj4);
		point_4 = new Point((num14 + num15) * 0.5, (num19 + num20) * 0.5 - 200.0);
		string_7 = "K1-L (" + text6 + ")";
		if (htPart2 != null)
		{
			obj9 = htPart2.Id;
			if (obj9 != null)
			{
				goto IL_08a9;
			}
		}
		else
		{
			obj9 = null;
		}
		obj9 = "";
		goto IL_08a9;
	}

	private static ShopDrawingSheet dMKMU9iyqVI(HtSteelModel htSteelModel_0, ModelSliceFilter modelSliceFilter_0, int int_0)
	{
		//IL_0b5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		HtWarehouseParameters htWarehouseParameters = Hx9MUBus9u9(htSteelModel_0);
		List<HtPart> source = htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList();
		List<double> list = (from v in source.Select((HtPart c) => Math.Round(c.Start.X, 0)).Distinct()
			orderby v
			select v).ToList();
		if (list.Count == 0)
		{
			list = new List<double>
			{
				0.0,
				htWarehouseParameters?.SpanMm ?? 33000.0
			};
		}
		List<double> list2 = (from v in source.Select((HtPart c) => Math.Round(c.Start.Y, 0)).Distinct()
			orderby v
			select v).ToList();
		if (list2.Count < 2)
		{
			list2 = new List<double> { 0.0, 8500.0, 17000.0, 25500.0, 34000.0, 42500.0 };
		}
		double E7IJ7jE8ajg = list.First();
		if (string.Equals(modelSliceFilter_0.SliceMode, "GridX", StringComparison.OrdinalIgnoreCase) && list.Count > 0)
		{
			E7IJ7jE8ajg = list.OrderBy((double num21) => Math.Abs(num21 - modelSliceFilter_0.SliceCoordMm)).First();
		}
		int num = Math.Max(0, list.IndexOf(E7IJ7jE8ajg));
		string text = ((char)(65 + num)).ToString(CultureInfo.InvariantCulture);
		string text2 = string.Format(CultureInfo.InvariantCulture, "MẶT ĐỨNG DỌC NHÀ TRỤC {0} (HỆ GIẰNG CỘT & XÀ GỒ VÁCH)", text);
		DrawingSheetPage drawingSheetPage = WcOMUSpFWRc(int_0, 100.0, "KC-NX-05", text2, "1:100", htSteelModel_0.Name);
		DrawingScene scene = drawingSheetPage.Scene;
		double SQQJ79Ln1JL = list2.First();
		double num2 = list2.Last();
		double num3 = Math.Max(1000.0, num2 - SQQJ79Ln1JL);
		double CPyJ7m3qc58 = ((htWarehouseParameters != null && !(htWarehouseParameters.EaveHeightMm <= 1000.0)) ? htWarehouseParameters.EaveHeightMm : 8000.0);
		double num4 = CPyJ7m3qc58 + 1200.0;
		double num5 = 30500.0;
		double num6 = 14800.0;
		double k = Math.Min(num5 / num3, num6 / num4);
		double WXEJ7M5X8s7 = 5600.0 + (num5 - num3 * k) * 0.5;
		double LfTJ7xv5OrT = 7600.0;
		Func<double, double> func = (double y) => WXEJ7M5X8s7 + (y - SQQJ79Ln1JL) * k;
		Func<double, double> func2 = (double z) => LfTJ7xv5OrT + z * k;
		double num7 = func(SQQJ79Ln1JL);
		double num8 = func(num2);
		double num9 = func2(0.0);
		double num10 = func2(CPyJ7m3qc58);
		for (int num11 = 0; num11 < list2.Count; num11++)
		{
			double num12 = func(list2[num11]);
			AddLine(scene, num12, num9 - 1200.0, num12, num10 + 1400.0, "HT_grid", "CENTER");
			JWUMUOyUFMk(scene, num12, num9 - 1650.0, (num11 + 1).ToString(CultureInfo.InvariantCulture), 100.0);
		}
		AddLine(scene, num7 - 1600.0, num9, num8 + 1800.0, num9, "HT_net manh");
		if (htSteelModel_0.Levels.Count > 0)
		{
			foreach (HtLevel item in htSteelModel_0.Levels.Where((HtLevel l) => l.ElevationMm <= CPyJ7m3qc58 + 300.0))
			{
				double num13 = func2(item.ElevationMm);
				if (!(Math.Abs(item.ElevationMm) <= 50.0))
				{
					AddLine(scene, num7 - 1400.0, num13, num8 + 1800.0, num13, "HT_grid", "DASHED");
				}
				FxKMUqRWraQ(scene, num8 + 1800.0, num13, item.Name.Replace("EL ", ""), 100.0);
			}
		}
		else
		{
			AddLine(scene, num7 - 1400.0, num10, num8 + 1800.0, num10, "HT_grid", "DASHED");
			FxKMUqRWraQ(scene, num8 + 1800.0, num9, "±0.000", 100.0);
			FxKMUqRWraQ(scene, num8 + 1800.0, num10, "+" + (CPyJ7m3qc58 / 1000.0).ToString("0.000", CultureInfo.InvariantCulture), 100.0);
		}
		List<HtPart> list3 = (from p in htSteelModel_0.Parts
			where QndMUhPGRU7(p, E7IJ7jE8ajg) && modelSliceFilter_0.xaWMGDTDM87(p.Role)
			orderby viVMUwxlMVh(p.Role)
			select p).ToList();
		yQwMUr4Yswv(scene, list3, SQQJ79Ln1JL - 2500.0, -600.0, num2 + 2500.0, CPyJ7m3qc58 + 1500.0, func, func2, E7IJ7jE8ajg < (list.First() + list.Last()) * 0.5, drawingSheetPage);
		if (modelSliceFilter_0.ShowDimensionsAndTags)
		{
			double double_ = num9 - 2250.0;
			double double_2 = num9 - 2850.0;
			for (int num14 = 0; num14 + 1 < list2.Count; num14++)
			{
				double num15 = list2[num14 + 1] - list2[num14];
				dmjMU5WHuvN(scene, func(list2[num14]), num9, func(list2[num14 + 1]), num9, double_, num15.ToString("0", CultureInfo.InvariantCulture), "H", k);
			}
			dmjMU5WHuvN(scene, num7, num9, num8, num9, double_2, num3.ToString("0", CultureInfo.InvariantCulture), "H", k);
			double double_3 = num7 - 1350.0;
			dmjMU5WHuvN(scene, num7, num9, num7, num10, double_3, CPyJ7m3qc58.ToString("0", CultureInfo.InvariantCulture), "V", k);
			List<double> list4 = (from z in (from p in list3
					where string.Equals(p.Role, "Girt", StringComparison.OrdinalIgnoreCase)
					select Math.Round(p.Start.Z, 0)).Distinct()
				orderby z
				select z).ToList();
			if (list4.Count > 0)
			{
				List<double> list5 = new List<double> { 0.0 };
				foreach (double item2 in list4)
				{
					if (item2 - list5[list5.Count - 1] >= 200.0 && CPyJ7m3qc58 - item2 >= 150.0)
					{
						list5.Add(item2);
					}
				}
				list5.Add(CPyJ7m3qc58);
				double double_4 = num8 + 1050.0;
				for (int num16 = 0; num16 + 1 < list5.Count; num16++)
				{
					double num17 = list5[num16 + 1] - list5[num16];
					dmjMU5WHuvN(scene, num8, func2(list5[num16]), num8, func2(list5[num16 + 1]), double_4, num17.ToString("0", CultureInfo.InvariantCulture), "V", k);
				}
			}
			if (list2.Count >= 2)
			{
				double zI1J7Tck5Oq = list2[0];
				double NLqJ73kiRwT = list2[1];
				List<double> list6 = (from y in (from p in list3
						where string.Equals(p.Role, "SagRod", StringComparison.OrdinalIgnoreCase)
						select Math.Round(0.5 * (p.Start.Y + p.End.Y), 0) into y
						where !(y <= zI1J7Tck5Oq + 200.0) && y < NLqJ73kiRwT - 200.0
						select y).Distinct()
					orderby y
					select y).ToList();
				if (list6.Count > 0)
				{
					List<double> list7 = new List<double> { zI1J7Tck5Oq };
					list7.AddRange(list6);
					list7.Add(NLqJ73kiRwT);
					double double_5 = num10 + 900.0;
					for (int num18 = 0; num18 + 1 < list7.Count; num18++)
					{
						double num19 = list7[num18 + 1] - list7[num18];
						dmjMU5WHuvN(scene, func(list7[num18]), num10, func(list7[num18 + 1]), num10, double_5, num19.ToString("0", CultureInfo.InvariantCulture), "H", k);
					}
				}
			}
			for (int num20 = 0; num20 < list2.Count; num20++)
			{
				double x = func(list2[num20]);
				AddText(scene, x, num10 + 450.0, "C-" + text + (num20 + 1), 165.0, "HT_text", "CENTER", bold: true);
			}
		}
		aekMU758gDr(drawingSheetPage, WXEJ7M5X8s7, LfTJ7xv5OrT, k, SQQJ79Ln1JL, 0.0, num3, num4, text2);
		HtPart htPart;
		string text3;
		object obj;
		if (modelSliceFilter_0.ShowDimensionsAndTags)
		{
			htPart = list3.FirstOrDefault((HtPart p) => string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase));
			if (htPart == null)
			{
				goto IL_0383;
			}
			text3 = (string.IsNullOrWhiteSpace(htPart.Mark) ? "C-L" : htPart.Mark);
			HtISection? section = htPart.Section;
			if (section == null)
			{
				obj = null;
			}
			else
			{
				obj = section.Name;
				if (obj != null)
				{
					goto IL_0b31;
				}
			}
			obj = "CT-I";
			goto IL_0b31;
		}
		goto IL_1108;
		IL_059b:
		HtPart htPart2 = list3.Where((HtPart p) => string.Equals(p.Role, "SagRod", StringComparison.OrdinalIgnoreCase)).Skip(1).FirstOrDefault();
		if (htPart2 != null)
		{
			double arg = 0.5 * (htPart2.Start.Y + htPart2.End.Y);
			double arg2 = 0.5 * (htPart2.Start.Z + htPart2.End.Z);
			DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_L_SAG", new Point(func(arg), func2(arg2)), "TG-D12 (Ty giằng vách Ø12)", 8.0, -7.0, bool_0: false, htPart2.Id);
		}
		goto IL_1108;
		IL_0b31:
		string string_ = text3 + " (" + (string?)obj + ")";
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_L_COL", new Point(num7, func2(CPyJ7m3qc58 * 0.55)), string_, -28.0, 5.0, bool_0: false, htPart.Id);
		goto IL_0383;
		IL_039e:
		HtPart htPart3 = list3.FirstOrDefault((HtPart p) => string.Equals(p.Role, "TieStrut", StringComparison.OrdinalIgnoreCase));
		double arg3;
		double arg4;
		string text4;
		object obj2;
		if (htPart3 != null)
		{
			arg3 = 0.5 * (htPart3.Start.Y + htPart3.End.Y);
			arg4 = 0.5 * (htPart3.Start.Z + htPart3.End.Z);
			text4 = ((!string.IsNullOrWhiteSpace(htPart3.Mark)) ? htPart3.Mark : "TC-VAI");
			HtISection? section2 = htPart3.Section;
			if (section2 != null)
			{
				obj2 = section2.Name;
				if (obj2 != null)
				{
					goto IL_043c;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "H200x100x5.5x8";
			goto IL_043c;
		}
		goto IL_048b;
		IL_1108:
		AddText(scene, (num7 + num8) * 0.5, num9 - 3800.0, string.Format(CultureInfo.InvariantCulture, "{0} (CHIỀU DÀI {1:0} mm - CAO VAI {2:0} mm) — TL 1:100", text2, num3, CPyJ7m3qc58), 300.0, "HT_Name", "CENTER", bold: true);
		return new ShopDrawingSheet
		{
			Index = int_0,
			SheetNumber = "KC-NX-05",
			SheetTitle = text2,
			ViewName = "HT_NX_05_MAT DUNG DOC TRUC " + text,
			Page = drawingSheetPage
		};
		IL_043c:
		string string_2 = text4 + " (" + (string?)obj2 + ")";
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_L_STRUT", new Point(func(arg3), func2(arg4)), string_2, 6.0, 12.0, bool_0: false, htPart3.Id);
		goto IL_048b;
		IL_048b:
		HtPart htPart4 = (from p in list3
			where string.Equals(p.Role, "Girt", StringComparison.OrdinalIgnoreCase)
			orderby p.Start.Y, p.Start.Z
			select p).Skip(2).FirstOrDefault();
		double arg5;
		string text5;
		object obj3;
		if (htPart4 != null)
		{
			arg5 = ((list2.Count < 3) ? (0.5 * (htPart4.Start.Y + htPart4.End.Y)) : (0.5 * (list2[1] + list2[2])));
			text5 = ((!string.IsNullOrWhiteSpace(htPart4.Mark)) ? htPart4.Mark : "XG-V");
			HtISection? section3 = htPart4.Section;
			if (section3 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = section3.Name;
				if (obj3 != null)
				{
					goto IL_0542;
				}
			}
			obj3 = "C200x65x20x2.0";
			goto IL_0542;
		}
		goto IL_059b;
		IL_0383:
		HtPart htPart5 = list3.FirstOrDefault((HtPart p) => string.Equals(p.Role, "Bracing", StringComparison.OrdinalIgnoreCase));
		if (htPart5 == null)
		{
			goto IL_039e;
		}
		double arg6 = 0.5 * (htPart5.Start.Y + htPart5.End.Y);
		double arg7 = 0.5 * (htPart5.Start.Z + htPart5.End.Z);
		string text6 = (string.IsNullOrWhiteSpace(htPart5.Mark) ? "GC-X" : htPart5.Mark);
		HtISection? section4 = htPart5.Section;
		object obj4;
		if (section4 != null)
		{
			obj4 = section4.Name;
			if (obj4 != null)
			{
				goto IL_0ce0;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "L90x90x8";
		goto IL_0ce0;
		IL_0ce0:
		string string_3 = text6 + " (" + (string?)obj4 + ")";
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_L_BRACE", new Point(func(arg6), func2(arg7)), string_3, 8.0, 7.0, bool_0: false, htPart5.Id);
		goto IL_039e;
		IL_0542:
		string string_4 = text5 + " (" + (string?)obj3 + ")";
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, 0, "TAG_L_GIRT", new Point(func(arg5), func2(htPart4.Start.Z)), string_4, 6.0, 6.0, bool_0: false, htPart4.Id);
		goto IL_059b;
	}

	private static void po0MUxWMDsQ(HtSteelModel htSteelModel_0, object object_1, List<ShopDrawingSheet> list_0)
	{
		List<double> list = (from v in (from c in htSteelModel_0.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column && string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)).ToList()
				select Math.Round(c.Start.Y, 0)).Distinct()
			orderby v
			select v).ToList();
		double double_ = ((list.Count <= 1) ? list.FirstOrDefault() : list[1]);
		HtConnectionComponent htConnectionComponent = BkwMUmdU1Bn(htSteelModel_0, "BasePlate", "PEB_BASE_PLATE", double_);
		if (htConnectionComponent != null)
		{
			int count = list_0.Count;
			string string_ = string.Format(CultureInfo.InvariantCulture, "KC-NX-{0:00}", count + 1);
			list_0.Add(WkXMUjJU7UX(htSteelModel_0, htConnectionComponent, count, string_, "CHI TIẾT A — LIÊN KẾT CHÂN CỘT & BU LÔNG NEO", "HT_NX_" + (count + 1).ToString("00", CultureInfo.InvariantCulture) + "_CHI TIET A CHAN COT", 12));
		}
		HtConnectionComponent htConnectionComponent2 = BkwMUmdU1Bn(htSteelModel_0, "EaveMoment", "PEB_EAVE_MOMENT", double_);
		if (htConnectionComponent2 != null)
		{
			int count2 = list_0.Count;
			string string_2 = string.Format(CultureInfo.InvariantCulture, "KC-NX-{0:00}", count2 + 1);
			list_0.Add(WkXMUjJU7UX(htSteelModel_0, htConnectionComponent2, count2, string_2, "CHI TIẾT B — LIÊN KẾT NÁCH KHUNG CỘT - KÈO (" + (htConnectionComponent2.Variant ?? "VerticalInner") switch
			{
				"HorizontalCap" => "BẢN BÍCH NGANG ĐỈNH CỘT", 
				"DiagonalMiter" => "BẢN BÍCH CHÉO 45°", 
				"PinnedSeat" => "LIÊN KẾT KHỚP ĐỈNH CỘT", 
				_ => "BẢN BÍCH ĐỨNG MÉP TRONG CỘT", 
			} + ")", "HT_NX_" + (count2 + 1).ToString("00", CultureInfo.InvariantCulture) + "_CHI TIET B NACH KHUNG", 15));
		}
		HtConnectionComponent htConnectionComponent3 = BkwMUmdU1Bn(htSteelModel_0, "RafterSplice", "PEB_RAFTER_SPLICE", double_);
		if (htConnectionComponent3 != null)
		{
			int count3 = list_0.Count;
			string string_3 = string.Format(CultureInfo.InvariantCulture, "KC-NX-{0:00}", count3 + 1);
			list_0.Add(WkXMUjJU7UX(htSteelModel_0, htConnectionComponent3, count3, string_3, "CHI TIẾT C — MỐI NỐI KÈO MÁI K1 - K2 (BÍCH VUÔNG GÓC CẠNH TRÊN)", "HT_NX_" + (count3 + 1).ToString("00", CultureInfo.InvariantCulture) + "_CHI TIET C NOI KEO K1 K2", 12));
		}
		HtConnectionComponent htConnectionComponent4 = BkwMUmdU1Bn(htSteelModel_0, "ApexMoment", "PEB_APEX_SPLICE", double_);
		if (htConnectionComponent4 != null)
		{
			int count4 = list_0.Count;
			string string_4 = string.Format(CultureInfo.InvariantCulture, "KC-NX-{0:00}", count4 + 1);
			list_0.Add(WkXMUjJU7UX(htSteelModel_0, htConnectionComponent4, count4, string_4, "CHI TIẾT D — LIÊN KẾT ĐỈNH KÈO 2 MÁI", "HT_NX_" + (count4 + 1).ToString("00", CultureInfo.InvariantCulture) + "_CHI TIET D DINH KEO", 14));
		}
		foreach (IGrouping<string, HtConnectionComponent> item in htSteelModel_0.Components.Where((HtConnectionComponent c) => !string.IsNullOrWhiteSpace(c.ComponentCode) && c.ComponentCode.StartsWith("LK", StringComparison.OrdinalIgnoreCase)).GroupBy((HtConnectionComponent c) => c.ComponentCode, StringComparer.OrdinalIgnoreCase).Take(4)
			.ToList())
		{
			HtConnectionComponent htConnectionComponent5 = item.First();
			int count5 = list_0.Count;
			string string_5 = string.Format(CultureInfo.InvariantCulture, "KC-NX-{0:00}", count5 + 1);
			string string_6 = "CHI TIẾT LIÊN KẾT " + ((!string.IsNullOrWhiteSpace(htConnectionComponent5.Name)) ? htConnectionComponent5.Name.ToUpperInvariant() : htConnectionComponent5.ComponentCode);
			list_0.Add(WkXMUjJU7UX(htSteelModel_0, htConnectionComponent5, count5, string_5, string_6, "HT_NX_" + (count5 + 1).ToString("00", CultureInfo.InvariantCulture) + "_" + htConnectionComponent5.ComponentCode, 12));
		}
	}

	private static HtConnectionComponent? BkwMUmdU1Bn(HtSteelModel htSteelModel_0, string string_0, string string_1, double double_0)
	{
		List<HtConnectionComponent> list = htSteelModel_0.Components.Where((HtConnectionComponent c) => string.Equals(c.Kind, string_0, StringComparison.OrdinalIgnoreCase) || string.Equals(c.ComponentCode, string_1, StringComparison.OrdinalIgnoreCase)).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		return (from c in list
			orderby Math.Abs(c.Origin.Y - double_0), c.Origin.X
			select c).First();
	}

	private static ShopDrawingSheet WkXMUjJU7UX(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, int int_0, string string_0, string string_1, string string_2, int int_1)
	{
		ConnectionModel connectionModel = ADOMUN7Wgud(htSteelModel_0, htConnectionComponent_0, string_1, int_1, out var list_, out var list_2, out var _);
		connectionModel.Sheet.Paper = "A3";
		connectionModel.Sheet.FrameScale = int_1;
		connectionModel.Sheet.SheetPrefix = string_0;
		connectionModel.Sheet.TrimMembers = true;
		connectionModel.Sheet.TrimMargin = 240.0;
		connectionModel.Sheet.SimpleBolts = true;
		connectionModel.Sheet.CenterLines = true;
		connectionModel.Sheet.ShowBomTable = true;
		connectionModel.Sheet.IncludePlateDetails = true;
		connectionModel.Sheet.SeparatePlateShopSheet = false;
		connectionModel.Sheet.GroupIdenticalPlates = true;
		connectionModel.Sheet.ShowAutoWeldTags = true;
		connectionModel.Sheet.TrimDimExtensions = true;
		List<DrawingViewDef> list = new List<DrawingViewDef>
		{
			new DrawingViewDef
			{
				Name = "MẶT ĐỨNG",
				Kind = DrawingViewKind.Front,
				Scale = int_1,
				ShowHidden = true,
				ShowDims = true,
				ShowTags = true
			},
			new DrawingViewDef
			{
				Name = "MẶT CẠNH",
				Kind = DrawingViewKind.Right,
				Scale = int_1,
				ShowHidden = true,
				ShowDims = true,
				ShowTags = true
			},
			new DrawingViewDef
			{
				Name = "MẶT BẰNG",
				Kind = DrawingViewKind.Top,
				Scale = int_1,
				ShowHidden = true,
				ShowDims = true,
				ShowTags = true
			},
			new DrawingViewDef
			{
				Name = "HÌNH CHIẾU 3D",
				Kind = DrawingViewKind.Iso,
				Yaw = -42.0,
				Pitch = 26.0,
				Scale = int_1 + 3,
				ShowHidden = false,
				ShowDims = false,
				ShowTags = false
			}
		};
		List<ProjectedDrawingView> list2 = new List<ProjectedDrawingView>();
		for (int i = 0; i < list.Count; i++)
		{
			ProjectedDrawingView projectedDrawingView2 = ConnectionDrawingAnnotator.jfwTc0lu9vc(connectionModel, list_, list_2, list[i], connectionModel.Sheet, i);
			if (!projectedDrawingView2.IsEmpty)
			{
				list2.Add(projectedDrawingView2);
			}
		}
		List<ProjectedDrawingView> collection = ConnectionBomBuilder.CvCTTu1XGjH(connectionModel, list_2, connectionModel.Sheet, list2.Count);
		list2.AddRange(collection);
		ConnectionBomResult bom = ConnectionBomBuilder.FcbTTWAb5rp(connectionModel, list_2, connectionModel.Sheet.GroupIdenticalPlates);
		List<DrawingSheetPage> list3 = DrawingSheetLayoutEngine.OCST3prSsYo(list2, connectionModel.Sheet, string_1, bom);
		DrawingSheetPage drawingSheetPage = ((list3.Count > 0) ? list3[0] : WcOMUSpFWRc(int_0, int_1, string_0, string_1, "1:" + int_1, htSteelModel_0.Name));
		drawingSheetPage.Index = int_0;
		y7sMUbVNksn(drawingSheetPage, string_0, string_1, "1:" + int_1, htSteelModel_0.Name);
		foreach (ProjectedDrawingView tKFJutNsdP5 in list2)
		{
			SheetViewPlacement sheetViewPlacement = drawingSheetPage.Placements.FirstOrDefault((SheetViewPlacement p) => p.JiVT3QQGQI8 == tKFJutNsdP5.ViewIndex && !p.lBET3rWG4Ne);
			if (sheetViewPlacement == null)
			{
				continue;
			}
			foreach (DrawingSegment segment in tKFJutNsdP5.Segments)
			{
				if (!segment.Hidden && !string.IsNullOrWhiteSpace(segment.gcTTDyMJ6cp))
				{
					HtPart htPart = RmqMUPL37KB(htSteelModel_0, segment.gcTTDyMJ6cp);
					if (htPart != null)
					{
						o8eMUutG3iY(drawingSheetPage, tKFJutNsdP5.ViewIndex, htPart, sheetViewPlacement.OasT3heArv3(segment.A.X), sheetViewPlacement.DOjT3wRFIQj(segment.A.Y), sheetViewPlacement.OasT3heArv3(segment.B.X), sheetViewPlacement.DOjT3wRFIQj(segment.B.Y));
					}
				}
			}
		}
		return new ShopDrawingSheet
		{
			Index = int_0,
			SheetNumber = string_0,
			SheetTitle = string_1,
			ViewName = string_2,
			Page = drawingSheetPage
		};
	}

	private static ConnectionModel ADOMUN7Wgud(HtSteelModel htSteelModel_0, HtConnectionComponent htConnectionComponent_0, string string_0, int int_0, out List<PartSolid> list_0, out List<BoltGripInfo> list_1, out bool bool_0)
	{
		list_0 = new List<PartSolid>();
		list_1 = new List<BoltGripInfo>();
		bool_0 = false;
		ConnectionModel connectionModel = new ConnectionModel
		{
			Name = string_0
		};
		V3 v = new V3(htConnectionComponent_0.Origin.X, htConnectionComponent_0.Origin.Y, htConnectionComponent_0.Origin.Z);
		HashSet<string> hashSet = new HashSet<string>(htConnectionComponent_0.PartIds ?? new List<string>(), StringComparer.Ordinal);
		List<HtPart> list = new List<HtPart>();
		HtPart htPart = RmqMUPL37KB(htSteelModel_0, htConnectionComponent_0.PrimaryPartId);
		HtPart htPart2 = RmqMUPL37KB(htSteelModel_0, htConnectionComponent_0.SecondaryPartId);
		if (htPart != null && !hashSet.Contains(htPart.Id))
		{
			list.Add(htPart);
		}
		if (htPart2 != null && !hashSet.Contains(htPart2.Id) && !list.Contains(htPart2))
		{
			list.Add(htPart2);
		}
		if (list.Count == 0)
		{
			foreach (HtPart part in htSteelModel_0.Parts)
			{
				if (!hashSet.Contains(part.Id) && (part.Kind == HtPartKind.Column || part.Kind == HtPartKind.Beam) && (!(part.Start.DistanceTo(htConnectionComponent_0.Origin) > 950.0) || part.End.DistanceTo(htConnectionComponent_0.Origin) <= 950.0))
				{
					list.Add(part);
					if (list.Count >= 2)
					{
						break;
					}
				}
			}
		}
		foreach (HtPart item4 in list)
		{
			try
			{
				PartSolid item = BafMUJXhT2x(HtPartSolidBuilder.RUOMwCVryiR(item4), -v, item4.Id, PartKind.Member, item4.Mark);
				list_0.Add(item);
				PartAxisFrame partAxisFrame = PartAxisFrame.Create(item4);
				bool flag = item4.Start.DistanceTo(htConnectionComponent_0.Origin) <= item4.End.DistanceTo(htConnectionComponent_0.Origin);
				double num = item4.Section?.DepthStart ?? 500.0;
				double num2 = item4.Section?.DepthEnd ?? 500.0;
				double h = ((!flag) ? num2 : num);
				double b = (flag ? (item4.Section?.TopFlangeWidthStart ?? 240.0) : (item4.Section?.TopFlangeWidthEnd ?? 240.0));
				V3 v2 = new V3(item4.Start.X, item4.Start.Y, item4.Start.Z) + partAxisFrame.Depth * VuqMURjXc0x(item4.Anchor, num) - v;
				V3 v3 = new V3(item4.End.X, item4.End.Y, item4.End.Z) + partAxisFrame.Depth * VuqMURjXc0x(item4.Anchor, num2) - v;
				connectionModel.Members.Add(new MemberPart
				{
					Id = item4.Id,
					Name = (string.IsNullOrWhiteSpace(item4.Mark) ? "M1" : item4.Mark),
					Profile = ProfileKind.I,
					H = h,
					B = b,
					Tw = Math.Max(4.0, item4.Section?.WebThickness ?? 8.0),
					Tf = Math.Max(6.0, item4.Section?.TopFlangeThickness ?? 12.0),
					StartX = v2.X,
					StartY = v2.Y,
					StartZ = v2.Z,
					EndX = v3.X,
					EndY = v3.Y,
					EndZ = v3.Z
				});
			}
			catch
			{
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item5 in hashSet)
		{
			HtPart htPart3 = RmqMUPL37KB(htSteelModel_0, item5);
			if (htPart3 == null)
			{
				continue;
			}
			if (string.Equals(htPart3.Role, "Weld", StringComparison.OrdinalIgnoreCase) || (htPart3.Mark != null && htPart3.Mark.StartsWith("W-z", StringComparison.OrdinalIgnoreCase)))
			{
				try
				{
					PartSolid cguYPNTJXhq2BXiUG8vq_ = HtPartSolidBuilder.RUOMwCVryiR(htPart3);
					list_0.Add(BafMUJXhT2x(cguYPNTJXhq2BXiUG8vq_, -v, htPart3.Id, PartKind.Weld, htPart3.Mark));
				}
				catch
				{
				}
				double size = Math.Max(4.0, htPart3.Section?.DepthStart ?? 6.0);
				string text = (htPart3.Mark ?? string.Empty).ToUpperInvariant();
				int num3 = text.IndexOf('Z');
				if (num3 >= 0 && num3 + 1 < text.Length && double.TryParse(new string(text.Substring(num3 + 1).TakeWhile((char c) => char.IsDigit(c) || c == '.').ToArray()), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result >= 3.0 && result <= 30.0)
				{
					size = result;
				}
				V3 v4 = new V3(htPart3.Start.X, htPart3.Start.Y, htPart3.Start.Z) - v;
				V3 v5 = new V3(htPart3.End.X, htPart3.End.Y, htPart3.End.Z) - v;
				double length = (v5 - v4).Length;
				_ = size.ToString("0.#", CultureInfo.InvariantCulture) + "_" + (Math.Round(length / 50.0) * 50.0).ToString("0", CultureInfo.InvariantCulture);
				if (connectionModel.Welds.Count < 3 && hashSet2.Add(size.ToString("0.#", CultureInfo.InvariantCulture)))
				{
					connectionModel.Welds.Add(new WeldPart
					{
						Id = htPart3.Id,
						Name = (string.IsNullOrWhiteSpace(htPart3.Mark) ? ("W" + (connectionModel.Welds.Count + 1)) : htPart3.Mark),
						Size = size,
						Start = v4,
						End = v5,
						Leg1Dir = V3.UnitX,
						Leg2Dir = V3.UnitZ
					});
				}
			}
			else if (htPart3.Kind != HtPartKind.Beam && htPart3.Kind != HtPartKind.Column)
			{
				if (htPart3.Kind != HtPartKind.Plate)
				{
					if (htPart3.Kind != HtPartKind.BoltGroup)
					{
						continue;
					}
					try
					{
						PartSolid partSolid_2 = HtPartSolidBuilder.RUOMwCVryiR(htPart3);
						list_0.Add(BafMUJXhT2x(partSolid_2, -v, htPart3.Id, PartKind.Bolt, htPart3.Mark));
						BoltGroup item2 = P9sMUTbU6vp(htPart3, v, list_1, out var bool_1);
						if (bool_1)
						{
							bool_0 = true;
						}
						connectionModel.Bolts.Add(item2);
					}
					catch
					{
					}
				}
				else
				{
					try
					{
						PartSolid partSolid_3 = HtPartSolidBuilder.RUOMwCVryiR(htPart3);
						list_0.Add(BafMUJXhT2x(partSolid_3, -v, htPart3.Id, PartKind.Plate, htPart3.Mark));
						PlatePart item3 = guhMUcPQWmE(htPart3, v);
						connectionModel.Plates.Add(item3);
					}
					catch
					{
					}
				}
			}
			else
			{
				try
				{
					PartSolid partSolid_4 = HtPartSolidBuilder.RUOMwCVryiR(htPart3);
					list_0.Add(BafMUJXhT2x(partSolid_4, -v, htPart3.Id, PartKind.Member, htPart3.Mark));
				}
				catch
				{
				}
			}
		}
		if (connectionModel.Welds.Count == 0 && connectionModel.Plates.Count > 0)
		{
			PlatePart platePart = connectionModel.Plates[0];
			V2 v6 = ((platePart.Outline.Count <= 0) ? new V2(0.0, 0.0) : platePart.Outline[0]);
			V2 v7 = ((platePart.Outline.Count <= 1) ? new V2(0.0, 240.0) : platePart.Outline[1]);
			double y = Math.Max(150.0, (v7 - v6).Length);
			V3 v8 = PartPlaneHelper.CspTPVf2uGx(platePart.Plane, v6, platePart.Depth);
			connectionModel.Welds.Add(new WeldPart
			{
				Id = "W_FLANGE_" + htConnectionComponent_0.Id,
				Name = "W-z8",
				Size = 8.0,
				Start = v8,
				End = v8 + new V3(0.0, y, 0.0),
				Leg1Dir = V3.UnitX,
				Leg2Dir = V3.UnitZ
			});
			if (connectionModel.Plates.Count > 1)
			{
				PlatePart platePart2 = connectionModel.Plates[connectionModel.Plates.Count - 1];
				V2 v9 = ((platePart2.Outline.Count > 0) ? platePart2.Outline[0] : new V2(0.0, 0.0));
				V2 v10 = ((platePart2.Outline.Count <= 1) ? new V2(0.0, 180.0) : platePart2.Outline[1]);
				double z = Math.Max(120.0, (v10 - v9).Length);
				V3 v11 = PartPlaneHelper.CspTPVf2uGx(platePart2.Plane, v9, platePart2.Depth);
				connectionModel.Welds.Add(new WeldPart
				{
					Id = "W_STIFF_" + htConnectionComponent_0.Id,
					Name = "W-z6",
					Size = 6.0,
					Start = v11,
					End = v11 + new V3(0.0, 0.0, z),
					Leg1Dir = V3.UnitX,
					Leg2Dir = V3.UnitY
				});
			}
		}
		return connectionModel;
	}

	private static PlatePart guhMUcPQWmE(HtPart htPart_0, V3 v3_0)
	{
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		nfOMUZfSFiA(htPart_0, partAxisFrame, out var v3_1, out var v3_2);
		double num = htPart_0.Section?.DepthStart ?? 12.0;
		double num2 = htPart_0.Section?.TopFlangeWidthStart ?? 120.0;
		V3 v = partAxisFrame.Start + v3_2 * VuqMURjXc0x(htPart_0.Anchor, num) - v3_0;
		V3 v2 = partAxisFrame.End + v3_2 * VuqMURjXc0x(htPart_0.Anchor, num) - v3_0;
		V3 v3 = (v + v2) * 0.5;
		double length = (v2 - v).Length;
		double thickness;
		PartPlane partPlane;
		List<V2> outline;
		PlatePart platePart;
		object obj;
		if (htPart_0.Outline2D == null || htPart_0.Outline2D.Count < 3)
		{
			V3 v3_3;
			V3 a;
			double num3;
			V3 a2;
			double num4;
			if (num > length || !(num <= num2))
			{
				if (length > num || !(length <= num2))
				{
					v3_3 = v3_1;
					thickness = Math.Max(4.0, num2);
					a = partAxisFrame.Axis;
					num3 = length;
					a2 = v3_2;
					num4 = num;
				}
				else
				{
					v3_3 = partAxisFrame.Axis;
					thickness = Math.Max(4.0, length);
					a = v3_1;
					num3 = num2;
					a2 = v3_2;
					num4 = num;
				}
			}
			else
			{
				v3_3 = v3_2;
				thickness = Math.Max(4.0, num);
				a = v3_1;
				num3 = num2;
				a2 = partAxisFrame.Axis;
				num4 = length;
			}
			partPlane = QMKMU3Txsdu(v3_3);
			V3 b = PartPlaneHelper.yRxTZtIs2jy(partPlane);
			V3 v4 = ((v3_3.Length <= 0.0001) ? V3.UnitX : v3_3.Normalize());
			V3 p = v3 - v4 * V3.Dot(v3, v4);
			V2 v5 = PartPlaneHelper.Project(partPlane, p);
			bool flag = Math.Abs(V3.Dot(a, b)) >= Math.Abs(V3.Dot(a2, b));
			double num5 = 0.5 * (flag ? num3 : num4);
			double num6 = 0.5 * (flag ? num4 : num3);
			outline = new List<V2>
			{
				new V2(v5.X - num5, v5.Y - num6),
				new V2(v5.X + num5, v5.Y - num6),
				new V2(v5.X + num5, v5.Y + num6),
				new V2(v5.X - num5, v5.Y + num6)
			};
			platePart = new PlatePart
			{
				Id = htPart_0.Id,
				Name = ((!string.IsNullOrWhiteSpace(htPart_0.Mark)) ? htPart_0.Mark : "PL")
			};
			HtISection? section = htPart_0.Section;
			if (section != null)
			{
				obj = section.Material;
				if (obj != null)
				{
					goto IL_026d;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Q355";
			goto IL_026d;
		}
		double thickness2 = Math.Max(4.0, length);
		PartPlane partPlane2 = QMKMU3Txsdu(partAxisFrame.Axis);
		V3 b2 = PartPlaneHelper.yRxTZtIs2jy(partPlane2);
		V3 b3 = PartPlaneHelper.hgkTZzDFgQu(partPlane2);
		V2 v6 = PartPlaneHelper.Project(partPlane2, v3);
		V2 v7 = new V2(V3.Dot(v3_1, b2), V3.Dot(v3_1, b3));
		if (!(v7.Length <= 0.05))
		{
			v7 *= 1.0 / v7.Length;
		}
		else
		{
			v7 = new V2(1.0, 0.0);
		}
		V2 v8 = new V2(V3.Dot(v3_2, b2), V3.Dot(v3_2, b3));
		if (!(v8.Length > 0.05))
		{
			v8 = new V2(0.0, 1.0);
		}
		else
		{
			v8 *= 1.0 / v8.Length;
		}
		List<V2> list = new List<V2>();
		List<V2> list2 = new List<V2>();
		foreach (HtPoint2 item in htPart_0.Outline2D)
		{
			list.Add(v6 + v7 * item.X + v8 * item.Y);
			list2.Add(new V2(item.X, item.Y));
		}
		PlatePart platePart2 = new PlatePart
		{
			Id = htPart_0.Id,
			Name = ((!string.IsNullOrWhiteSpace(htPart_0.Mark)) ? htPart_0.Mark : "PL")
		};
		HtISection? section2 = htPart_0.Section;
		object obj2;
		if (section2 != null)
		{
			obj2 = section2.Material;
			if (obj2 != null)
			{
				goto IL_0546;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "Q355";
		goto IL_0546;
		IL_0546:
		platePart2.Material = (string)obj2;
		platePart2.Plane = partPlane2;
		platePart2.Depth = PartPlaneHelper.gK4TPnATRBh(partPlane2, v3);
		platePart2.Thickness = thickness2;
		platePart2.Side = ThicknessSide.Center;
		platePart2.Outline = list;
		platePart2.ShopOutline = list2;
		return platePart2;
		IL_026d:
		platePart.Material = (string)obj;
		platePart.Plane = partPlane;
		platePart.Depth = PartPlaneHelper.gK4TPnATRBh(partPlane, v3);
		platePart.Thickness = thickness;
		platePart.Side = ThicknessSide.Center;
		platePart.Outline = outline;
		return platePart;
	}

	private static BoltGroup P9sMUTbU6vp(HtPart htPart_0, V3 v3_0, List<BoltGripInfo> list_0, out bool bool_0)
	{
		PartAxisFrame partAxisFrame = PartAxisFrame.Create(htPart_0);
		nfOMUZfSFiA(htPart_0, partAxisFrame, out var v3_1, out var v3_2);
		Gy2MUD0FRiA(htPart_0, out var _, out var double_, out var bool_1, out var string_);
		V3 v = partAxisFrame.Start - v3_0;
		double length = (partAxisFrame.End - v3_0 - v).Length;
		double num = Math.Max(Math.Abs(partAxisFrame.Axis.X), Math.Max(Math.Abs(partAxisFrame.Axis.Y), Math.Abs(partAxisFrame.Axis.Z)));
		bool_0 = num < 0.992;
		PartPlane partPlane = QMKMU3Txsdu(partAxisFrame.Axis);
		V3 b = PartPlaneHelper.yRxTZtIs2jy(partPlane);
		V3 b2 = PartPlaneHelper.hgkTZzDFgQu(partPlane);
		double num2 = ((!bool_1) ? Math.Max(16.0, length - 2.05 * double_) : 25.0);
		V3 v2 = ((!bool_1) ? (v + partAxisFrame.Axis * (0.7 * double_ + num2 * 0.5)) : new V3(v.X, v.Y, 12.5 - v3_0.Z));
		V3 p = ((!bool_1) ? (v2 - partAxisFrame.Axis * V3.Dot(v2, partAxisFrame.Axis)) : v2);
		V2 v3 = PartPlaneHelper.Project(partPlane, p);
		double num3 = PartPlaneHelper.gK4TPnATRBh(partPlane, v2);
		V2 v4 = new V2(V3.Dot(v3_1, b), V3.Dot(v3_1, b2));
		if (v4.Length <= 0.05)
		{
			v4 = new V2(1.0, 0.0);
		}
		else
		{
			v4 *= 1.0 / v4.Length;
		}
		V2 v5 = new V2(V3.Dot(v3_2, b), V3.Dot(v3_2, b2));
		if (v5.Length <= 0.05)
		{
			v5 = new V2(0.0, 1.0);
		}
		else
		{
			v5 *= 1.0 / v5.Length;
		}
		List<V2> list = new List<V2>();
		List<V3> list2 = new List<V3>();
		if (htPart_0.BoltPoints2D == null || htPart_0.BoltPoints2D.Count <= 0)
		{
			list.Add(v3);
			list2.Add(v2);
		}
		else
		{
			foreach (HtPoint2 item in htPart_0.BoltPoints2D)
			{
				list.Add(v3 + v4 * item.X + v5 * item.Y);
				list2.Add(v2 + v3_1 * item.X + v3_2 * item.Y);
			}
		}
		double num4 = ((!bool_1) ? 0.0 : Math.Max(280.0, length - 60.0));
		double suggestedLength = ((!bool_1) ? (Math.Round((num2 + 1.45 * double_ + 8.0) / 5.0) * 5.0) : (Math.Round((num4 + 90.0) / 10.0) * 10.0));
		for (int i = 0; i < list.Count; i++)
		{
			list_0.Add(new BoltGripInfo
			{
				GroupId = htPart_0.Id,
				Index = i,
				GripStart = num3 - num2 * 0.5,
				GripEnd = num3 + num2 * 0.5,
				SuggestedLength = suggestedLength,
				GripFound = true
			});
		}
		return new BoltGroup
		{
			Id = htPart_0.Id,
			Name = ((!string.IsNullOrWhiteSpace(htPart_0.Mark)) ? htPart_0.Mark : "BL"),
			Plane = partPlane,
			Depth = num3,
			Diameter = double_,
			Grade = string_,
			BoltType = (bool_1 ? BoltKind.AnchorL : BoltKind.Standard),
			IsAnchorBolt = bool_1,
			AnchorEmbedLength = ((!bool_1) ? 320.0 : num4),
			AnchorHookLength = ((!bool_1) ? 100.0 : Math.Max(80.0, double_ * 4.0)),
			Points = list,
			CustomAxis3D = partAxisFrame.Axis,
			CustomCenters3D = list2
		};
	}

	private static PartPlane QMKMU3Txsdu(V3 v3_0)
	{
		double num = Math.Abs(v3_0.X);
		double num2 = Math.Abs(v3_0.Y);
		double num3 = Math.Abs(v3_0.Z);
		if (num2 < num || !(num2 >= num3))
		{
			if (num < num2 || !(num >= num3))
			{
				return PartPlane.XY;
			}
			return PartPlane.YZ;
		}
		return PartPlane.XZ;
	}

	private static void nfOMUZfSFiA(HtPart htPart_0, PartAxisFrame partAxisFrame_0, out V3 v3_0, out V3 v3_1)
	{
		if (htPart_0.LocalU != null && htPart_0.LocalV != null)
		{
			V3 v = new V3(htPart_0.LocalU.X, htPart_0.LocalU.Y, htPart_0.LocalU.Z);
			V3 v2 = new V3(htPart_0.LocalV.X, htPart_0.LocalV.Y, htPart_0.LocalV.Z);
			if (v.Length > 0.0001 && v2.Length > 0.0001)
			{
				v3_0 = v.Normalize();
				v3_1 = v2.Normalize();
				return;
			}
		}
		v3_0 = partAxisFrame_0.Width;
		v3_1 = partAxisFrame_0.Depth;
	}

	private static HtPart? RmqMUPL37KB(HtSteelModel model, string? string_0)
	{
		if (model == null || string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		return model.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Id, string_0, StringComparison.Ordinal));
	}

	private static double VuqMURjXc0x(HtSectionAnchor htSectionAnchor_0, double double_0)
	{
		return htSectionAnchor_0 switch
		{
			HtSectionAnchor.BottomCenter => double_0 * 0.5, 
			HtSectionAnchor.TopCenter => (0.0 - double_0) * 0.5, 
			_ => 0.0, 
		};
	}

	private static PartSolid BafMUJXhT2x(PartSolid partSolid_0, V3 v3_0, string string_0, PartKind partKind_0, string? tag)
	{
		PartSolid partSolid = new PartSolid
		{
			PartId = string_0,
			Kind = partKind_0,
			Tag = (tag ?? string.Empty)
		};
		for (int i = 0; i < partSolid_0.Faces.Count; i++)
		{
			SolidFace solidFace2 = partSolid_0.Faces[i];
			int int_ = ((i < partSolid_0.SmoothGroups.Count) ? partSolid_0.SmoothGroups[i] : 0);
			List<V3> list = new List<V3>(solidFace2.Vertices.Count);
			for (int j = 0; j < solidFace2.Vertices.Count; j++)
			{
				list.Add(solidFace2.Vertices[j] + v3_0);
			}
			partSolid.vMZTJ2S4Chp(list, int_);
		}
		return partSolid;
	}

	private static void Gy2MUD0FRiA(HtPart htPart_0, out int int_0, out double double_0, out bool bool_0, out string string_0)
	{
		int_0 = ((htPart_0.BoltPoints2D == null || htPart_0.BoltPoints2D.Count <= 0) ? 4 : htPart_0.BoltPoints2D.Count);
		double_0 = 20.0;
		string text = (htPart_0.Mark ?? string.Empty).ToUpperInvariant();
		HtISection? section = htPart_0.Section;
		object obj;
		if (section != null)
		{
			obj = section.Name;
			if (obj != null)
			{
				goto IL_0062;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0062;
		IL_0062:
		string text2 = ((string)obj).ToUpperInvariant();
		string text3 = text + " " + text2;
		bool_0 = text3.Contains("AB-") || text3.Contains("NEO") || text3.Contains("ANCHOR");
		string_0 = default;
		string_0 = default;
		ref string reference = ref string_0;
		string text4;
		if (bool_0)
		{
			text4 = "8.8";
		}
		else
		{
			text4 = ((!string.IsNullOrWhiteSpace(htPart_0.Section?.Material)) ? htPart_0.Section.Material : "10.9");
		}
		reference = text4;
		int num = text3.IndexOf('M');
		double result;
		while (true)
		{
			if (num < 0 || num + 2 > text3.Length)
			{
				return;
			}
			int i;
			for (i = 0; num + 1 + i < text3.Length && char.IsDigit(text3[num + 1 + i]); i++)
			{
			}
			if (i < 2 || !double.TryParse(text3.Substring(num + 1, Math.Min(2, i)), NumberStyles.Float, CultureInfo.InvariantCulture, out result) || !(result >= 10.0) || !(result <= 64.0))
			{
				num = text3.IndexOf('M', num + 1);
				continue;
			}
			break;
		}
		double_0 = result;
	}

	private static void y7sMUbVNksn(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, string string_0, string string_1, string string_2, string string_3)
	{
		double num = Math.Max(1.0, x5AtIPT3SQekUNVf6eF3_0.FrameScale);
		double num2 = 420.0 * num;
		double num3 = 297.0 * num;
		x5AtIPT3SQekUNVf6eF3_0.FrameWidth = num2;
		x5AtIPT3SQekUNVf6eF3_0.FrameHeight = num3;
		DrawingScene scene = x5AtIPT3SQekUNVf6eF3_0.Scene;
		yEfMUWapfG6(scene, 0.0, 0.0, num2, num3, "HT_net manh");
		double num4 = 18.0 * num;
		double num5 = 8.0 * num;
		double num6 = 394.0 * num;
		double double_ = 281.0 * num;
		yEfMUWapfG6(scene, num4, num5, num6, double_, "HT_net thay");
		double num7 = 145.0 * num;
		double num8 = 26.0 * num;
		double num9 = num4 + num6 - num7;
		double num10 = num5;
		yEfMUWapfG6(scene, num9, num10, num7, num8, "HT_net thay");
		AddLine(scene, num9, num10 + num8 * 0.52, num9 + num7, num10 + num8 * 0.52, "HT_net manh");
		AddLine(scene, num9 + num7 * 0.72, num10, num9 + num7 * 0.72, num10 + num8, "HT_net manh");
		AddText(scene, num9 + num7 * 0.36, num10 + num8 * 0.76, "DỰ ÁN: " + ((!string.IsNullOrWhiteSpace(string_3)) ? string_3.ToUpperInvariant() : "NHÀ XƯỞNG 2 MÁI DỐC K01"), 2.1 * num, "HT_Name", "CENTER", bold: true);
		AddText(scene, num9 + num7 * 0.36, num10 + num8 * 0.26, string_1, 1.75 * num, "HT_text", "CENTER", bold: true);
		AddText(scene, num9 + num7 * 0.86, num10 + num8 * 0.76, "TL " + string_2, 1.9 * num, "HT_text");
		AddText(scene, num9 + num7 * 0.86, num10 + num8 * 0.26, string_0, 2.3 * num, "HT_Name", "CENTER", bold: true);
	}

	private static ShopDrawingSheet icHMUveBHmJ(HtSteelModel htSteelModel_0, int int_0)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "KC-NX-{0:00}", int_0 + 1);
		string text2 = "BẢNG TỔNG HỢP KHỐI LƯỢNG THÉP TOÀN NHÀ XƯỞNG (MASTER BOM)";
		DrawingSheetPage drawingSheetPage = WcOMUSpFWRc(int_0, 100.0, text, text2, "1:100", htSteelModel_0.Name);
		CH4MUyvTwgq(drawingSheetPage.Scene, htSteelModel_0, 2800.0, 27800.0, 100.0);
		return new ShopDrawingSheet
		{
			Index = int_0,
			SheetNumber = text,
			SheetTitle = text2,
			ViewName = "HT_NX_" + (int_0 + 1).ToString("00", CultureInfo.InvariantCulture) + "_BANG THONG KE THEP",
			Page = drawingSheetPage
		};
	}

	private static HtWarehouseParameters? Hx9MUBus9u9(HtSteelModel htSteelModel_0)
	{
		HtGeneratorRecord htGeneratorRecord = htSteelModel_0.Generators.FirstOrDefault((HtGeneratorRecord g) => g.Kind == "Warehouse");
		if (htGeneratorRecord != null && !string.IsNullOrWhiteSpace(htGeneratorRecord.ParametersJson))
		{
			try
			{
				return JsonConvert.DeserializeObject<HtWarehouseParameters>(htGeneratorRecord.ParametersJson);
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private static bool VLKMUGaihKo(HtPart htPart_0, double double_0, bool bool_0 = false, double double_1 = -999999.0, double double_2 = 8000.0)
	{
		if (htPart_0 != null)
		{
			string a = htPart_0.Role ?? string.Empty;
			if (!string.Equals(a, "Bracing", StringComparison.OrdinalIgnoreCase))
			{
				double num = 0.5 * (htPart_0.Start.Y + htPart_0.End.Y);
				if (string.Equals(a, "SagRod", StringComparison.OrdinalIgnoreCase))
				{
					if (Math.Abs(htPart_0.End.X - htPart_0.Start.X) <= 200.0)
					{
						return false;
					}
					return Math.Abs(num - double_1) <= 300.0;
				}
				if (!string.Equals(htPart_0.Mark, "BL-TG", StringComparison.OrdinalIgnoreCase) || !(htPart_0.Start.Z >= double_2 - 150.0))
				{
					if (!bool_0 && string.Equals(a, "GableColumn", StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					double num2 = Math.Abs(htPart_0.End.Y - htPart_0.Start.Y);
					if (string.Equals(a, "Purlin", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Girt", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "TieStrut", StringComparison.OrdinalIgnoreCase))
					{
						if (!(num2 <= 1500.0))
						{
							return Math.Abs(htPart_0.Start.Y - double_0) <= 250.0;
						}
						if (!bool_0 && string.Equals(a, "Girt", StringComparison.OrdinalIgnoreCase))
						{
							return false;
						}
					}
					if (num2 <= 1500.0)
					{
						return Math.Abs(num - double_0) <= 650.0;
					}
					return false;
				}
				return Math.Abs(num - double_1) <= 300.0;
			}
			return false;
		}
		return false;
	}

	private static bool QndMUhPGRU7(HtPart htPart_0, double double_0)
	{
		if (htPart_0 == null)
		{
			return false;
		}
		string a = htPart_0.Role ?? string.Empty;
		if (string.Equals(a, "Purlin", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "GableColumn", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		double num = 0.5 * (htPart_0.Start.X + htPart_0.End.X);
		if (Math.Abs(htPart_0.End.X - htPart_0.Start.X) > 2500.0)
		{
			return false;
		}
		return Math.Abs(num - double_0) <= 1200.0;
	}

	private static int viVMUwxlMVh(object? object_1)
	{
		string text = (string)(object_1 ?? string.Empty);
		if (text.IndexOf("Column", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text.IndexOf("Rafter", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Chord", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return 20;
			}
			if (text.IndexOf("Web", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Crane", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Mezzanine", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return 25;
			}
			if (text.IndexOf("Plate", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Stiffener", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (text.IndexOf("Bolt", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Anchor", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return 30;
				}
				return 50;
			}
			return 40;
		}
		return 10;
	}

	private static void Q1gMU6Ywv0K(DrawingScene drawingScene_0, IEnumerable<HtPart> ienumerable_0, double double_0, double double_1, double double_2, double double_3, Func<double, double> func_0, Func<double, double> func_1, DrawingSheetPage? page = null)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		foreach (HtPart item in ienumerable_0)
		{
			double num = Math.Min(item.Start.X, item.End.X) - 900.0;
			double num2 = Math.Max(item.Start.X, item.End.X) + 900.0;
			double num3 = Math.Min(item.Start.Z, item.End.Z) - 900.0;
			double num4 = Math.Max(item.Start.Z, item.End.Z) + 900.0;
			if (num2 < double_0 || num > double_2 || num4 < double_1 || num3 > double_3)
			{
				continue;
			}
			PartSolid partSolid;
			try
			{
				partSolid = HtPartSolidBuilder.RUOMwCVryiR(item, bool_0: false);
			}
			catch
			{
				continue;
			}
			string empty = string.Empty;
			foreach (SolidFace item2 in (from f in partSolid.Faces
				where f.Vertices.Count >= 3 && f.Normal.Y < -0.15
				orderby f.Vertices.Average((V3 v2) => v2.Y) descending
				select f).ToList())
			{
				List<Point> list = new List<Point>(item2.Vertices.Count);
				for (int num5 = 0; num5 < item2.Vertices.Count; num5++)
				{
					V3 v = item2.Vertices[num5];
					list.Add(new Point(v.X, v.Z));
				}
				List<Point> list2 = GlQMU07KOTn(list, double_0, double_1, double_2, double_3);
				if (list2.Count < 3 || uqWMUX3XbCH(list2) < 4.0)
				{
					continue;
				}
				List<Point> list3 = new List<Point>(list2.Count);
				for (int num6 = 0; num6 < list2.Count; num6++)
				{
					Point val = list2[num6];
					double num7 = func_0(val.X);
					val = list2[num6];
					list3.Add(new Point(num7, func_1(val.Y)));
				}
				Qm1MU8J6gxu(drawingScene_0, list3, bool_0: true, "HT_net thay", empty);
				if (page != null)
				{
					for (int num8 = 0; num8 < list3.Count; num8++)
					{
						Point val2 = list3[num8];
						Point val3 = list3[(num8 + 1) % list3.Count];
						o8eMUutG3iY(page, 0, item, val2.X, val2.Y, val3.X, val3.Y);
					}
				}
			}
		}
	}

	private static void yQwMUr4Yswv(DrawingScene drawingScene_0, IEnumerable<HtPart> ienumerable_0, double double_0, double double_1, double double_2, double double_3, Func<double, double> func_0, Func<double, double> func_1, bool bool_0, DrawingSheetPage? page = null)
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		foreach (HtPart item in ienumerable_0)
		{
			double num = Math.Min(item.Start.Y, item.End.Y) - 900.0;
			double num2 = Math.Max(item.Start.Y, item.End.Y) + 900.0;
			double num3 = Math.Min(item.Start.Z, item.End.Z) - 900.0;
			double num4 = Math.Max(item.Start.Z, item.End.Z) + 900.0;
			if (num2 < double_0 || num > double_2 || num4 < double_1 || num3 > double_3)
			{
				continue;
			}
			PartSolid partSolid;
			try
			{
				partSolid = HtPartSolidBuilder.RUOMwCVryiR(item, bool_0: false);
			}
			catch
			{
				continue;
			}
			string empty = string.Empty;
			foreach (SolidFace item2 in (!bool_0) ? (from f in partSolid.Faces
				where f.Vertices.Count >= 3 && f.Normal.X > 0.15
				orderby f.Vertices.Average((V3 v2) => v2.X)
				select f).ToList() : (from f in partSolid.Faces
				where f.Vertices.Count >= 3 && f.Normal.X < -0.15
				orderby f.Vertices.Average((V3 v2) => v2.X) descending
				select f).ToList())
			{
				List<Point> list = new List<Point>(item2.Vertices.Count);
				for (int num5 = 0; num5 < item2.Vertices.Count; num5++)
				{
					V3 v = item2.Vertices[num5];
					list.Add(new Point(v.Y, v.Z));
				}
				List<Point> list2 = GlQMU07KOTn(list, double_0, double_1, double_2, double_3);
				if (list2.Count < 3 || uqWMUX3XbCH(list2) < 4.0)
				{
					continue;
				}
				List<Point> list3 = new List<Point>(list2.Count);
				for (int num6 = 0; num6 < list2.Count; num6++)
				{
					Point val = list2[num6];
					double num7 = func_0(val.X);
					val = list2[num6];
					list3.Add(new Point(num7, func_1(val.Y)));
				}
				Qm1MU8J6gxu(drawingScene_0, list3, bool_0: true, "HT_net thay", empty);
				if (page != null)
				{
					for (int num8 = 0; num8 < list3.Count; num8++)
					{
						Point val2 = list3[num8];
						Point val3 = list3[(num8 + 1) % list3.Count];
						o8eMUutG3iY(page, 0, item, val2.X, val2.Y, val3.X, val3.Y);
					}
				}
			}
		}
	}

	private static double uqWMUX3XbCH(IList<Point> ilist_0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			Point val = ilist_0[i];
			Point val2 = ilist_0[(i + 1) % ilist_0.Count];
			num += val.X * val2.Y - val2.X * val.Y;
		}
		return Math.Abs(num) * 0.5;
	}

	private static List<Point> GlQMU07KOTn(List<Point> list_0, double double_0, double double_1, double double_2, double double_3)
	{
		List<Point> list_1 = list_0;
		list_1 = K9EMU2WFiAD(list_1, (Point p) => p.X >= double_0, (Point a, Point b) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return DOkMUfUwCio(a, b, double_0);
		});
		if (list_1.Count != 0)
		{
			list_1 = K9EMU2WFiAD(list_1, (Point p) => p.X <= double_2, (Point a, Point b) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return DOkMUfUwCio(a, b, double_2);
			});
			if (list_1.Count != 0)
			{
				list_1 = K9EMU2WFiAD(list_1, (Point p) => p.Y >= double_1, (Point a, Point b) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0008: Unknown result type (might be due to invalid IL or missing references)
					return Wk5MUIHPXlA(a, b, double_1);
				});
				if (list_1.Count != 0)
				{
					return K9EMU2WFiAD(list_1, (Point p) => p.Y <= double_3, (Point a, Point b) =>
					{
						//IL_0000: Unknown result type (might be due to invalid IL or missing references)
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0008: Unknown result type (might be due to invalid IL or missing references)
						return Wk5MUIHPXlA(a, b, double_3);
					});
				}
				return list_1;
			}
			return list_1;
		}
		return list_1;
	}

	private static List<Point> K9EMU2WFiAD(List<Point> list_0, Func<Point, bool> func_0, Func<Point, Point, Point> func_1)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		if (list_0.Count != 0)
		{
			Point val = list_0[list_0.Count - 1];
			bool flag = func_0(val);
			for (int i = 0; i < list_0.Count; i++)
			{
				Point val2 = list_0[i];
				bool flag2 = func_0(val2);
				if (!flag2)
				{
					if (flag)
					{
						list.Add(func_1(val, val2));
					}
				}
				else
				{
					if (!flag)
					{
						list.Add(func_1(val, val2));
					}
					list.Add(val2);
				}
				val = val2;
				flag = flag2;
			}
			return list;
		}
		return list;
	}

	private static Point DOkMUfUwCio(Point point_0, Point point_1, double double_0)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		double num = point_1.X - point_0.X;
		double num2 = ((Math.Abs(num) >= 1E-09) ? ((double_0 - point_0.X) / num) : 0.0);
		return new Point(double_0, point_0.Y + num2 * (point_1.Y - point_0.Y));
	}

	private static Point Wk5MUIHPXlA(Point point_0, Point point_1, double double_0)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		double num = point_1.Y - point_0.Y;
		double num2 = ((Math.Abs(num) >= 1E-09) ? ((double_0 - point_0.Y) / num) : 0.0);
		return new Point(point_0.X + num2 * (point_1.X - point_0.X), double_0);
	}

	private static void CH4MUyvTwgq(DrawingScene drawingScene_0, HtSteelModel htSteelModel_0, double double_0, double double_1, double double_2)
	{
		double[] array = new double[9]
		{
			11.0 * double_2,
			23.0 * double_2,
			31.0 * double_2,
			46.0 * double_2,
			15.0 * double_2,
			20.0 * double_2,
			14.0 * double_2,
			20.0 * double_2,
			23.0 * double_2
		};
		string[] array2 = new string[9] { "STT", "Mark", "Cấu kiện", "Tiết diện", "Mác", "Dài (mm)", "SL", "Đơn KL", "Tổng (kg)" };
		double num = array.Sum();
		double num2 = 6.5 * double_2;
		yEfMUWapfG6(drawingScene_0, double_0, double_1 - num2 * 1.2, num, num2 * 1.2, "HT_net thay");
		AddText(drawingScene_0, double_0 + num * 0.5, double_1 - num2 * 0.6, "BẢNG TỔNG HỢP KHỐI LƯỢNG THÉP (STEEL BOM)", 2.4 * double_2, "HT_Name", "CENTER", bold: true);
		double num3 = double_1 - num2 * 1.2;
		yEfMUWapfG6(drawingScene_0, double_0, num3 - num2, num, num2, "HT_net thay");
		double num4 = double_0;
		for (int i = 0; i < array2.Length; i++)
		{
			AddLine(drawingScene_0, num4, num3, num4, num3 - num2, "HT_net manh");
			AddText(drawingScene_0, num4 + array[i] * 0.5, num3 - num2 * 0.5, array2[i], 1.7 * double_2, "HT_text", "CENTER", bold: true);
			num4 += array[i];
		}
		num3 -= num2;
		var list = htSteelModel_0.Parts.GroupBy((HtPart p) =>
		{
			string role = p.Role ?? string.Empty;
			string mark = ((!string.IsNullOrEmpty(p.Mark)) ? p.Mark : "-");
			HtISection? section = p.Section;
			object obj;
			if (section != null)
			{
				obj = section.Name;
				if (obj != null)
				{
					goto IL_002d;
				}
			}
			else
			{
				obj = null;
			}
			obj = "-";
			goto IL_002d;
			IL_0064:
			object obj2;
			return new
			{
				Role = role,
				Mark = mark,
				Profile = (string)obj,
				Material = (string)obj2,
				Length = Math.Round(p.LengthMm, 0)
			};
			IL_002d:
			HtISection? section2 = p.Section;
			if (section2 != null)
			{
				obj2 = section2.Material;
				if (obj2 != null)
				{
					goto IL_0064;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "Q355";
			goto IL_0064;
		}).OrderBy(g => g.Key.Role, StringComparer.Ordinal).ThenBy(g => g.Key.Mark, StringComparer.Ordinal)
			.Take(24)
			.ToList();
		int num5 = 0;
		foreach (var item in list)
		{
			num5++;
			int num6 = item.Count();
			double weightKg = item.First().WeightKg;
			double num7 = item.Sum((HtPart p) => p.WeightKg);
			string[] array3 = new string[9]
			{
				num5.ToString(CultureInfo.InvariantCulture),
				item.Key.Mark,
				PartRoleDisplay.Display(item.Key.Role),
				item.Key.Profile,
				item.Key.Material,
				item.Key.Length.ToString("0", CultureInfo.InvariantCulture),
				num6.ToString(CultureInfo.InvariantCulture),
				weightKg.ToString("0.1", CultureInfo.InvariantCulture),
				num7.ToString("0.1", CultureInfo.InvariantCulture)
			};
			yEfMUWapfG6(drawingScene_0, double_0, num3 - num2, num, num2, "HT_net manh");
			num4 = double_0;
			for (int num8 = 0; num8 < array3.Length; num8++)
			{
				if (num8 > 0)
				{
					AddLine(drawingScene_0, num4, num3, num4, num3 - num2, "HT_net manh");
				}
				AddText(drawingScene_0, num4 + array[num8] * 0.5, num3 - num2 * 0.5, array3[num8], 1.6 * double_2, "HT_text");
				num4 += array[num8];
			}
			num3 -= num2;
		}
		double num9 = htSteelModel_0.Parts.Sum((HtPart p) => p.WeightKg);
		yEfMUWapfG6(drawingScene_0, double_0, num3 - num2 * 1.15, num, num2 * 1.15, "HT_net thay");
		AddText(drawingScene_0, double_0 + num * 0.5, num3 - num2 * 0.58, string.Format(CultureInfo.InvariantCulture, "TỔNG KHỐI LƯỢNG THÉP TOÀN NHÀ XƯỞNG: {0:N1} kg ({1:0.00} tấn) · {2} cấu kiện", num9, num9 / 1000.0, htSteelModel_0.Parts.Count), 1.95 * double_2, "HT_Name", "CENTER", bold: true);
	}

	private static DrawingSheetPage WcOMUSpFWRc(int int_0, double double_0, string string_0, string string_1, string string_2, string string_3)
	{
		double num = 420.0 * double_0;
		double num2 = 297.0 * double_0;
		DrawingSheetPage drawingSheetPage = new DrawingSheetPage
		{
			Index = int_0,
			FrameWidth = num,
			FrameHeight = num2,
			FrameScale = double_0,
			ViewNames = { string_0 + " - " + string_1 }
		};
		DrawingScene scene = drawingSheetPage.Scene;
		yEfMUWapfG6(scene, 0.0, 0.0, num, num2, "HT_net manh");
		double num3 = 18.0 * double_0;
		double num4 = 8.0 * double_0;
		double num5 = 394.0 * double_0;
		double double_1 = 281.0 * double_0;
		yEfMUWapfG6(scene, num3, num4, num5, double_1, "HT_net thay");
		double num6 = 145.0 * double_0;
		double num7 = 26.0 * double_0;
		double num8 = num3 + num5 - num6;
		double num9 = num4;
		yEfMUWapfG6(scene, num8, num9, num6, num7, "HT_net thay");
		AddLine(scene, num8, num9 + num7 * 0.52, num8 + num6, num9 + num7 * 0.52, "HT_net manh");
		AddLine(scene, num8 + num6 * 0.72, num9, num8 + num6 * 0.72, num9 + num7, "HT_net manh");
		AddText(scene, num8 + num6 * 0.36, num9 + num7 * 0.76, "DỰ ÁN: " + ((!string.IsNullOrWhiteSpace(string_3)) ? string_3.ToUpperInvariant() : "NHÀ XƯỞNG 2 MÁI DỐC K01"), 2.1 * double_0, "HT_Name", "CENTER", bold: true);
		AddText(scene, num8 + num6 * 0.36, num9 + num7 * 0.26, string_1, 1.85 * double_0, "HT_text", "CENTER", bold: true);
		AddText(scene, num8 + num6 * 0.86, num9 + num7 * 0.76, "TL " + string_2, 1.9 * double_0, "HT_text");
		AddText(scene, num8 + num6 * 0.86, num9 + num7 * 0.26, string_0, 2.3 * double_0, "HT_Name", "CENTER", bold: true);
		drawingSheetPage.wNsT38S6K5E();
		return drawingSheetPage;
	}

	private static void AddLine(DrawingScene s, double x1, double y1, double x2, double y2, string layer, string style = "SOLID", bool symbol = false)
	{
		s.Lines.Add(new SceneLine
		{
			X1 = x1,
			Y1 = y1,
			X2 = x2,
			Y2 = y2,
			Layer = layer,
			fswsmQdDQEI = style,
			Symbol = symbol
		});
	}

	private static void yEfMUWapfG6(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, string string_1 = "", string string_2 = "SOLID")
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (string.Equals(string_2, "SOLID", StringComparison.OrdinalIgnoreCase))
		{
			Qm1MU8J6gxu(drawingScene_0, new Point[4]
			{
				new Point(double_0, double_1),
				new Point(double_0 + double_2, double_1),
				new Point(double_0 + double_2, double_1 + double_3),
				new Point(double_0, double_1 + double_3)
			}, bool_0: true, string_0, string_1);
		}
		else
		{
			AddLine(drawingScene_0, double_0, double_1, double_0 + double_2, double_1, string_0, string_2);
			AddLine(drawingScene_0, double_0 + double_2, double_1, double_0 + double_2, double_1 + double_3, string_0, string_2);
			AddLine(drawingScene_0, double_0 + double_2, double_1 + double_3, double_0, double_1 + double_3, string_0, string_2);
			AddLine(drawingScene_0, double_0, double_1 + double_3, double_0, double_1, string_0, string_2);
		}
	}

	private static void Qm1MU8J6gxu(DrawingScene drawingScene_0, IList<Point> ilist_0, bool bool_0, string string_0, string string_1 = "")
	{
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = bool_0,
			Layer = string_0,
			Fill = string_1
		};
		scenePolyline.gl8sm2foyLO.AddRange(ilist_0);
		drawingScene_0.Polys.Add(scenePolyline);
	}

	private static void AddCircle(DrawingScene s, double cx, double cy, double r, string layer, string fill = "", string style = "SOLID", bool symbol = false)
	{
		s.Circles.Add(new SceneCircle
		{
			CX = cx,
			CY = cy,
			R = r,
			Layer = layer,
			Fill = fill,
			FYQsm1I9AK3 = style,
			Symbol = symbol
		});
	}

	private static void AddText(DrawingScene s, double x, double y, string text, double height, string layer, string align = "CENTER", bool bold = false)
	{
		s.Texts.Add(new SceneText
		{
			X = x,
			Y = y,
			Text = text,
			Height = height,
			Layer = ((!bold) ? layer : "HT_Name"),
			Align = align
		});
	}

	private static void dmjMU5WHuvN(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, string string_0, string string_1, double double_5)
	{
		drawingScene_0.Dims.Add(new SceneDimension
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = double_2,
			Y2 = double_3,
			N0AsmoeEyRh = double_4,
			Text = string_0,
			Orientation = string_1,
			Layer = "HT_dim",
			XYSsmklBOOc = ((!(double_5 <= 1E-06) && !(double_5 >= 1.0)) ? (1.0 / double_5) : double_5)
		});
	}

	private static void o8eMUutG3iY(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, HtPart htPart_0, double double_0, double double_1, double double_2, double double_3)
	{
		if (x5AtIPT3SQekUNVf6eF3_0 == null || htPart_0 == null)
		{
			return;
		}
		double num = double_2 - double_0;
		double num2 = double_3 - double_1;
		if (!(num * num + num2 * num2 >= 0.0001))
		{
			return;
		}
		List<PartHitRegion> partHits = x5AtIPT3SQekUNVf6eF3_0.PartHits;
		PartHitRegion partHitRegion2 = new PartHitRegion
		{
			ntmT3RguCcw = int_0,
			mKbT3Jxyt5U = (htPart_0.Id ?? string.Empty),
			Mark = (htPart_0.Mark ?? string.Empty)
		};
		HtISection? section = htPart_0.Section;
		object obj;
		if (section != null)
		{
			obj = section.Name;
			if (obj != null)
			{
				goto IL_006d;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_006d;
		IL_006d:
		partHitRegion2.Section = (string)obj;
		partHitRegion2.Role = PartRoleDisplay.Display(htPart_0.Role);
		partHitRegion2.X1 = double_0;
		partHitRegion2.Y1 = double_1;
		partHitRegion2.X2 = double_2;
		partHitRegion2.Y2 = double_3;
		partHits.Add(partHitRegion2);
	}

	private static void BuZMU1Nh12A(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, HtPart htPart_0, double double_0, double double_1, double double_2, double double_3)
	{
		o8eMUutG3iY(x5AtIPT3SQekUNVf6eF3_0, int_0, htPart_0, double_0, double_1, double_0 + double_2, double_1);
		o8eMUutG3iY(x5AtIPT3SQekUNVf6eF3_0, int_0, htPart_0, double_0 + double_2, double_1, double_0 + double_2, double_1 + double_3);
		o8eMUutG3iY(x5AtIPT3SQekUNVf6eF3_0, int_0, htPart_0, double_0 + double_2, double_1 + double_3, double_0, double_1 + double_3);
		o8eMUutG3iY(x5AtIPT3SQekUNVf6eF3_0, int_0, htPart_0, double_0, double_1 + double_3, double_0, double_1);
	}

	private static void aekMU758gDr(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, string string_0)
	{
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		if (x5AtIPT3SQekUNVf6eF3_0 == null)
		{
			return;
		}
		double num = Math.Max(1.0, x5AtIPT3SQekUNVf6eF3_0.FrameScale);
		if (!x5AtIPT3SQekUNVf6eF3_0.Placements.Any((SheetViewPlacement p) => p.JiVT3QQGQI8 == 0))
		{
			double num2 = 24.0 * num;
			double num3 = 36.0 * num;
			double num4 = 22.0 * num;
			double num5 = Math.Max(18.0 * num, double_0 - num2);
			double num6 = Math.Max(10.0 * num, double_1 - num3);
			double val = Math.Min(x5AtIPT3SQekUNVf6eF3_0.FrameWidth - num5 - 10.0 * num, double_5 * double_2 + num2 * 2.0);
			double val2 = Math.Min(x5AtIPT3SQekUNVf6eF3_0.FrameHeight - num6 - 10.0 * num, double_6 * double_2 + num3 + num4);
			x5AtIPT3SQekUNVf6eF3_0.Placements.Add(new SheetViewPlacement
			{
				JiVT3QQGQI8 = 0,
				uJWT3XIls78 = new DrawingViewDef
				{
					Name = string_0,
					Kind = DrawingViewKind.Front,
					Scale = (int)Math.Max(1.0, Math.Round(num / Math.Max(double_2, 1E-06))),
					ShowDims = true,
					ShowTags = true
				},
				SufT30BaJOO = double_0,
				ugcT32IDRCI = double_1,
				K = double_2,
				XBKT3fr89jI = double_3,
				hwsT3ID7vAx = double_4,
				Width = double_5,
				Height = double_6,
				lfqT36P49bV = "MAIN_VIEW_0",
				x5IT3yhYw7K = new Rect(num5, num6, Math.Max(10.0, val), Math.Max(10.0, val2))
			});
		}
		int num7 = 0;
		foreach (SceneDimension g2iJ1bFPrdW in x5AtIPT3SQekUNVf6eF3_0.Scene.Dims)
		{
			num7++;
			if (!x5AtIPT3SQekUNVf6eF3_0.Annotations.Any((SheetAnnotationLayer a) => a.Dim == g2iJ1bFPrdW))
			{
				string key = "SHEET_DIM_" + num7.ToString(CultureInfo.InvariantCulture);
				Rect box;
				if (!(g2iJ1bFPrdW.Orientation == "A"))
				{
					box = ((g2iJ1bFPrdW.Orientation == "V") ? new Rect(g2iJ1bFPrdW.N0AsmoeEyRh - 2.5 * num, Math.Min(g2iJ1bFPrdW.Y1, g2iJ1bFPrdW.Y2), 5.0 * num, Math.Max(1.0, Math.Abs(g2iJ1bFPrdW.Y2 - g2iJ1bFPrdW.Y1))) : new Rect(Math.Min(g2iJ1bFPrdW.X1, g2iJ1bFPrdW.X2), g2iJ1bFPrdW.N0AsmoeEyRh - 2.5 * num, Math.Max(1.0, Math.Abs(g2iJ1bFPrdW.X2 - g2iJ1bFPrdW.X1)), 5.0 * num));
				}
				else
				{
					double num8 = g2iJ1bFPrdW.X2 - g2iJ1bFPrdW.X1;
					double num9 = g2iJ1bFPrdW.Y2 - g2iJ1bFPrdW.Y1;
					double num10 = Math.Sqrt(num8 * num8 + num9 * num9);
					double num11 = ((num10 <= 1E-06) ? 0.0 : ((0.0 - num9) / num10));
					double num12 = ((num10 <= 1E-06) ? 1.0 : (num8 / num10));
					Point val3 = new Point(g2iJ1bFPrdW.X1 + num11 * g2iJ1bFPrdW.N0AsmoeEyRh, g2iJ1bFPrdW.Y1 + num12 * g2iJ1bFPrdW.N0AsmoeEyRh);
					Point val4 = new Point(g2iJ1bFPrdW.X2 + num11 * g2iJ1bFPrdW.N0AsmoeEyRh, g2iJ1bFPrdW.Y2 + num12 * g2iJ1bFPrdW.N0AsmoeEyRh);
					box = new Rect(val3, val4);
					box.Inflate(2.5 * num, 2.5 * num);
				}
				x5AtIPT3SQekUNVf6eF3_0.Annotations.Add(new SheetAnnotationLayer
				{
					Kind = AnnItemKind.Dim,
					hwDT3L0Xrdm = 0,
					Key = key,
					Box = box,
					Horizontal = (g2iJ1bFPrdW.Orientation == "H"),
					mI5T3xeVVPP = (g2iJ1bFPrdW.Orientation == "A"),
					jHJT3ifqYgH = true,
					Dim = g2iJ1bFPrdW
				});
			}
		}
	}

	private static void JWUMUOyUFMk(DrawingScene drawingScene_0, double double_0, double double_1, string string_0, double double_2)
	{
		AddCircle(drawingScene_0, double_0, double_1, 3.2 * double_2, "HT_grid", "", "SOLID", symbol: true);
		AddText(drawingScene_0, double_0, double_1, string_0, 2.3 * double_2, "HT_Name", "CENTER", bold: true);
	}

	private static void FxKMUqRWraQ(DrawingScene drawingScene_0, double double_0, double double_1, string string_0, double double_2)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		AddLine(drawingScene_0, double_0 - 3.0 * double_2, double_1, double_0 + 10.0 * double_2, double_1, "HT_net manh", "SOLID", symbol: true);
		Qm1MU8J6gxu(drawingScene_0, new Point[3]
		{
			new Point(double_0, double_1),
			new Point(double_0 - 1.8 * double_2, double_1 + 2.2 * double_2),
			new Point(double_0 + 1.8 * double_2, double_1 + 2.2 * double_2)
		}, bool_0: true, "HT_net thay");
		AddLine(drawingScene_0, double_0, double_1 + 2.2 * double_2, double_0 + 10.0 * double_2, double_1 + 2.2 * double_2, "HT_net manh", "SOLID", symbol: true);
		AddText(drawingScene_0, double_0 + 5.0 * double_2, double_1 + 4.0 * double_2, string_0, 1.9 * double_2, "HT_text");
	}

	private static void H9fMUgiN7cZ(DrawingSheetPage x5AtIPT3SQekUNVf6eF3_0, int int_0, double double_0, double double_1, double double_2, string string_0, string string_1, double double_3, double double_4)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetLayoutEngine.sP0TZPHmu6S(x5AtIPT3SQekUNVf6eF3_0, int_0, "CALLOUT_" + string_0, new Point(double_0, double_1), double_2, string_1, double_3, double_4, 18.0);
	}

	internal static bool JCrjVGQWctAeb5GBbKmX()
	{
		return LQq3csQWNJOA7a8oICKq == null;
	}
}
