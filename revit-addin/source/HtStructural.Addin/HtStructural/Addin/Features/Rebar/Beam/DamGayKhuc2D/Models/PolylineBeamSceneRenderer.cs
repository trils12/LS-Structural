using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public static class PolylineBeamSceneRenderer
{
	internal static object I3pKoVQmlNhnehBK4O6x;

	public static PolylineBeamDrawingPage Se9eRxug0Yo(PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, double double_0, double double_1 = 420.0, double double_2 = 297.0, double double_3 = 22.0, double double_4 = 10.0, double double_5 = 58.0, double double_6 = 10.0, IList<Tuple<double, double, double, double>> ilist_0 = null, double double_7 = 20.0)
	{
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		PolylineBeamContour polylineBeamContour = PolylineBeamGeometryBuilder.YHIePPVXiLl(ilfscAebLjMWyAgdBfn7_0);
		ilfscAebLjMWyAgdBfn7_0.wnNebiyfaNg();
		w1deRTmaFm8(ilfscAebLjMWyAgdBfn7_0, polylineBeamContour);
		double num = Math.Max(150.0, double_1 - double_3 - double_5);
		double num2 = Math.Max(100.0, double_2 - double_4 - double_6);
		double num3 = nEVeRmb68pR(ilfscAebLjMWyAgdBfn7_0, polylineBeamContour, num, num2);
		double num4 = ((double_0 <= 1.0) ? num3 : double_0);
		double num5 = num4;
		double num6 = ((double_7 <= 1.0) ? 20.0 : double_7);
		DrawingScene scene = new DrawingScene();
		PolylineBeamDrawingPage polylineBeamDrawingPage = new PolylineBeamDrawingPage
		{
			Scene = scene,
			Contour = polylineBeamContour,
			FrameScale = num5,
			McdScale = num4,
			McnScale = num6,
			OuterWidthMm = double_1,
			OuterHeightMm = double_2
		};
		double num7 = double_3 * num5;
		double num8 = double_4 * num5;
		double num9 = num * num5;
		double num10 = num2 * num5;
		polylineBeamDrawingPage.InnerLeftScene = num7;
		polylineBeamDrawingPage.InnerBottomScene = num8;
		polylineBeamDrawingPage.InnerWidthScene = num9;
		polylineBeamDrawingPage.InnerHeightScene = num10;
		double num11 = ((!ilfscAebLjMWyAgdBfn7_0.ShowSchedule) ? 0.0 : Math.Min(num9 * 0.43, 148.0 * num5));
		double num12 = num9 - ((!ilfscAebLjMWyAgdBfn7_0.ShowSchedule) ? 0.0 : (num11 + 6.0 * num5));
		double num13 = num7;
		double num14 = ((!ilfscAebLjMWyAgdBfn7_0.ShowMcn) ? 0.0 : Math.Min(num10 * 0.42, 96.0 * num5));
		double num15 = Math.Max(60.0 * num5, num10 - num14);
		double num16 = 1.0;
		if (!(double_0 > 1.0))
		{
			double num17 = Math.Max(1000.0, polylineBeamContour.TotalHorizontalLengthMm + 1100.0);
			double num18 = Math.Max(800.0, polylineBeamContour.TotalVerticalSpanMm + 1350.0);
			double num19 = Math.Max(60.0 * num5, num12 - 26.0 * num5);
			double num20 = Math.Max(45.0 * num5, num15 - 26.0 * num5);
			num16 = Math.Min(1.0, Math.Min(num19 / num17, num20 / num18));
		}
		double double_8 = num13 + 22.0 * num5 - polylineBeamContour.MinX * num16 + ilfscAebLjMWyAgdBfn7_0.McdOffsetXScene;
		double double_9 = num8 + num10 - 14.0 * num5 + ilfscAebLjMWyAgdBfn7_0.McdOffsetYScene - polylineBeamContour.MaxY * num16;
		if (ilfscAebLjMWyAgdBfn7_0.ShowMcd)
		{
			A8meRjp3r8y(polylineBeamDrawingPage, ilfscAebLjMWyAgdBfn7_0, polylineBeamContour, num5, num16, num4, double_8, double_9);
		}
		if (ilfscAebLjMWyAgdBfn7_0.ShowMcn)
		{
			JAOeRcMfWmY(polylineBeamDrawingPage, ilfscAebLjMWyAgdBfn7_0, polylineBeamContour, num5, num6, num13 + 4.0 * num5, num8 + 5.0 * num5, num12 - 8.0 * num5, num14 - 4.0 * num5);
		}
		polylineBeamDrawingPage.Scene.IRfsjULxh4C(num5);
		if (ilfscAebLjMWyAgdBfn7_0.ShowSchedule)
		{
			double double_10 = num7 + num9 - num11 + ilfscAebLjMWyAgdBfn7_0.ScheduleOffsetXScene;
			double double_11 = num8 + num10 - 4.0 * num5 + ilfscAebLjMWyAgdBfn7_0.ScheduleOffsetYScene;
			Y7OeRZ4gGPa(polylineBeamDrawingPage, ilfscAebLjMWyAgdBfn7_0, polylineBeamContour, num5, double_10, double_11, num11);
		}
		if (ilist_0 == null || ilist_0.Count <= 0)
		{
			double num21 = double_1 * num5;
			double num22 = double_2 * num5;
			polylineBeamDrawingPage.TitleBlockPreviewLinesScene.Add(Tuple.Create(0.0, 0.0, num21, 0.0));
			polylineBeamDrawingPage.TitleBlockPreviewLinesScene.Add(Tuple.Create(num21, 0.0, num21, num22));
			polylineBeamDrawingPage.TitleBlockPreviewLinesScene.Add(Tuple.Create(num21, num22, 0.0, num22));
			polylineBeamDrawingPage.TitleBlockPreviewLinesScene.Add(Tuple.Create(0.0, num22, 0.0, 0.0));
			polylineBeamDrawingPage.TitleBlockPreviewLinesScene.Add(Tuple.Create(num7, num8, num7 + num9, num8));
			polylineBeamDrawingPage.TitleBlockPreviewLinesScene.Add(Tuple.Create(num7 + num9, num8, num7 + num9, num8 + num10));
			polylineBeamDrawingPage.TitleBlockPreviewLinesScene.Add(Tuple.Create(num7 + num9, num8 + num10, num7, num8 + num10));
			polylineBeamDrawingPage.TitleBlockPreviewLinesScene.Add(Tuple.Create(num7, num8 + num10, num7, num8));
		}
		else
		{
			foreach (Tuple<double, double, double, double> item in ilist_0)
			{
				polylineBeamDrawingPage.TitleBlockPreviewLinesScene.Add(Tuple.Create(item.Item1 * num5, item.Item2 * num5, item.Item3 * num5, item.Item4 * num5));
			}
		}
		return polylineBeamDrawingPage;
	}

	private static double nEVeRmb68pR(PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, double double_0, double double_1)
	{
		double val = (ilfscAebLjMWyAgdBfn7_0.ShowSchedule ? (double_0 * 0.55) : (double_0 * 0.9));
		double val2 = double_1 * (ilfscAebLjMWyAgdBfn7_0.ShowMcn ? 0.56 : 0.8);
		double val3 = (mkMtV9eDO7Y2053Mysc3_0.TotalHorizontalLengthMm + 1100.0) / Math.Max(80.0, val);
		double val4 = (mkMtV9eDO7Y2053Mysc3_0.TotalVerticalSpanMm + 1350.0) / Math.Max(50.0, val2);
		double num = Math.Max(val3, val4);
		double[] array = new double[6] { 20.0, 25.0, 30.0, 35.0, 40.0, 50.0 };
		int num2 = 0;
		double num3;
		while (true)
		{
			if (num2 < array.Length)
			{
				num3 = array[num2];
				if (!(num3 < num))
				{
					break;
				}
				num2++;
				continue;
			}
			return 50.0;
		}
		return num3;
	}

	private static double A8meRjp3r8y(PolylineBeamDrawingPage polylineBeamDrawingPage_0, PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		//IL_0f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1067: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa3: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = polylineBeamDrawingPage_0.Scene;
		double num = 2.5 * double_0;
		Func<double, double> p5iJnNcCIYa = (double num40) => double_3 + num40 * double_1;
		Func<double, double> in9Jnc6sE9h = (double num40) => double_4 + num40 * double_1;
		Func<DamGayKhuc2DVec2, DamGayKhuc2DVec2> func = (DamGayKhuc2DVec2 p) => new DamGayKhuc2DVec2(p5iJnNcCIYa(p.X), in9Jnc6sE9h(p.Y));
		int count = ilfscAebLjMWyAgdBfn7_0.Segments.Count;
		int num2 = count + 1;
		double num3 = in9Jnc6sE9h(mkMtV9eDO7Y2053Mysc3_0.MaxY) + 15.0 * double_0;
		double num4 = in9Jnc6sE9h(mkMtV9eDO7Y2053Mysc3_0.MinY) - 4.0 * double_0;
		double num5 = 3.5 * double_0;
		for (int num6 = 0; num6 < num2; num6++)
		{
			PolylineBeamNode polylineBeamNode2 = ilfscAebLjMWyAgdBfn7_0.Nodes[num6];
			double num7 = p5iJnNcCIYa(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num6].X);
			scene.Lines.Add(new SceneLine
			{
				X1 = num7,
				Y1 = num4 - 12.0 * double_0,
				X2 = num7,
				Y2 = num3,
				Layer = "HT_grid",
				fswsmQdDQEI = "CENTER"
			});
			double num8 = num3 + num5;
			scene.Circles.Add(new SceneCircle
			{
				CX = num7,
				CY = num8,
				R = num5,
				Layer = "HT_grid",
				FYQsm1I9AK3 = "SOLID",
				Symbol = true
			});
			string text = (polylineBeamNode2.NodeName ?? $"N{num6 + 1}").Split(' ')[0];
			scene.Texts.Add(new SceneText
			{
				X = num7,
				Y = num8,
				Text = text,
				Height = num,
				Layer = "HT_Name",
				Align = "CENTER"
			});
			double value = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num6].Y / 1000.0;
			string string_ = ((Math.Abs(value) < 0.0001) ? "±0.000" : value.ToString("+0.000;-0.000", CultureInfo.InvariantCulture));
			DamGayKhuc2DVec2 damGayKhuc2DVec22 = func(mkMtV9eDO7Y2053Mysc3_0.TopContourPts[num6]);
			bool flag = (num6 < count && ilfscAebLjMWyAgdBfn7_0.Segments[num6].ElevationDeltaMm > 1.0) & (num6 > 0 && ilfscAebLjMWyAgdBfn7_0.Segments[num6 - 1].ElevationDeltaMm <= 1.0);
			double num9 = ((!polylineBeamNode2.HasUpperSupport) ? 0.0 : (0.5 * polylineBeamNode2.EffectiveSupportWidthMm * double_1));
			double num10 = (flag ? (damGayKhuc2DVec22.X - num9) : (damGayKhuc2DVec22.X + num9));
			double double_5 = (flag ? (num10 - 2.2 * double_0) : (num10 + 2.2 * double_0));
			M5geR2xI5Kj(scene, num10, double_5, damGayKhuc2DVec22.Y, string_, double_0, !flag);
		}
		for (int num11 = 0; num11 < count; num11++)
		{
			DamGayKhuc2DVec2 damGayKhuc2DVec23 = mkMtV9eDO7Y2053Mysc3_0.TopContourPts[num11];
			DamGayKhuc2DVec2 damGayKhuc2DVec24 = mkMtV9eDO7Y2053Mysc3_0.TopContourPts[num11 + 1];
			DamGayKhuc2DVec2 damGayKhuc2DVec25 = mkMtV9eDO7Y2053Mysc3_0.BotContourPts[num11];
			DamGayKhuc2DVec2 damGayKhuc2DVec26 = mkMtV9eDO7Y2053Mysc3_0.BotContourPts[num11 + 1];
			PolylineBeamNode polylineBeamNode3 = ilfscAebLjMWyAgdBfn7_0.Nodes[num11];
			PolylineBeamNode polylineBeamNode4 = ilfscAebLjMWyAgdBfn7_0.Nodes[num11 + 1];
			double effectiveSupportWidthMm = polylineBeamNode3.EffectiveSupportWidthMm;
			double effectiveSupportWidthMm2 = polylineBeamNode4.EffectiveSupportWidthMm;
			DamGayKhuc2DVec2 pkroWreJN4ddHaeVfuwU_ = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[num11];
			DamGayKhuc2DVec2 damGayKhuc2DVec2_2 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num11];
			DamGayKhuc2DVec2 damGayKhuc2DVec2_3 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num11] + ilfscAebLjMWyAgdBfn7_0.Segments[num11].HeightMm * mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[num11];
			double double_6 = ((!polylineBeamNode3.HasUpperSupport || effectiveSupportWidthMm <= 0.0) ? damGayKhuc2DVec23.X : (mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num11].X + 0.5 * effectiveSupportWidthMm));
			double double_7 = ((polylineBeamNode4.HasUpperSupport && !(effectiveSupportWidthMm2 <= 0.0)) ? (mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num11 + 1].X - 0.5 * effectiveSupportWidthMm2) : damGayKhuc2DVec24.X);
			DamGayKhuc2DVec2 arg = ((num11 == 0 && !polylineBeamNode3.HasUpperSupport) ? damGayKhuc2DVec23 : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_2, pkroWreJN4ddHaeVfuwU_, double_6));
			DamGayKhuc2DVec2 arg2 = ((num11 == count - 1 && !polylineBeamNode4.HasUpperSupport) ? damGayKhuc2DVec24 : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_2, pkroWreJN4ddHaeVfuwU_, double_7));
			if (!(arg2.X <= arg.X + 5.0))
			{
				AddLine(scene, func(arg), func(arg2), "HT_net thay");
			}
			double double_8 = ((polylineBeamNode3.HasLowerSupport && !(effectiveSupportWidthMm <= 0.0)) ? (mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num11].X + 0.5 * effectiveSupportWidthMm) : damGayKhuc2DVec25.X);
			double double_9 = ((polylineBeamNode4.HasLowerSupport && !(effectiveSupportWidthMm2 <= 0.0)) ? (mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num11 + 1].X - 0.5 * effectiveSupportWidthMm2) : damGayKhuc2DVec26.X);
			DamGayKhuc2DVec2 arg3 = ((num11 != 0 || polylineBeamNode3.HasLowerSupport) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_3, pkroWreJN4ddHaeVfuwU_, double_8) : damGayKhuc2DVec25);
			DamGayKhuc2DVec2 arg4 = ((num11 == count - 1 && !polylineBeamNode4.HasLowerSupport) ? damGayKhuc2DVec26 : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_3, pkroWreJN4ddHaeVfuwU_, double_9));
			if (!(arg4.X <= arg3.X + 5.0))
			{
				AddLine(scene, func(arg3), func(arg4), "HT_net thay");
			}
		}
		for (int num12 = 0; num12 < num2; num12++)
		{
			PolylineBeamNode polylineBeamNode5 = ilfscAebLjMWyAgdBfn7_0.Nodes[num12];
			double x = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num12].X;
			double effectiveSupportWidthMm3 = polylineBeamNode5.EffectiveSupportWidthMm;
			if (!polylineBeamNode5.HasSupport || !(effectiveSupportWidthMm3 > 1.0))
			{
				if (num12 == 0 || num12 == num2 - 1)
				{
					AddLine(scene, func(mkMtV9eDO7Y2053Mysc3_0.TopContourPts[num12]), func(mkMtV9eDO7Y2053Mysc3_0.BotContourPts[num12]), "HT_net thay");
				}
				continue;
			}
			double num13 = x - 0.5 * effectiveSupportWidthMm3;
			double num14 = x + 0.5 * effectiveSupportWidthMm3;
			int index = Math.Max(0, num12 - 1);
			int index2 = Math.Min(count - 1, num12);
			DamGayKhuc2DVec2 damGayKhuc2DVec2_4 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[index];
			DamGayKhuc2DVec2 damGayKhuc2DVec2_5 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[index] + ilfscAebLjMWyAgdBfn7_0.Segments[index].HeightMm * mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[index];
			DamGayKhuc2DVec2 damGayKhuc2DVec2_6 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[index2];
			DamGayKhuc2DVec2 damGayKhuc2DVec2_7 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[index2] + ilfscAebLjMWyAgdBfn7_0.Segments[index2].HeightMm * mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[index2];
			DamGayKhuc2DVec2 damGayKhuc2DVec27 = ((num12 == 0) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_6, mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[index2], num13) : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_4, mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[index], num13));
			DamGayKhuc2DVec2 damGayKhuc2DVec28 = ((num12 == 0) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_7, mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[index2], num13) : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_5, mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[index], num13));
			DamGayKhuc2DVec2 damGayKhuc2DVec29 = ((num12 != num2 - 1) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_6, mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[index2], num14) : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_4, mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[index], num14));
			DamGayKhuc2DVec2 damGayKhuc2DVec210 = ((num12 != num2 - 1) ? PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_7, mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[index2], num14) : PolylineBeamGeometryBuilder.apYePJyjxdG(damGayKhuc2DVec2_5, mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[index], num14));
			if (polylineBeamNode5.SupportKind != PolylineBeamSupportKind.Beam)
			{
				if (polylineBeamNode5.SupportKind != PolylineBeamSupportKind.BeamAbove)
				{
					bool hasLowerSupport = polylineBeamNode5.HasLowerSupport;
					bool hasUpperSupport = polylineBeamNode5.HasUpperSupport;
					double num15 = Math.Min(damGayKhuc2DVec28.Y, damGayKhuc2DVec210.Y) - Math.Max(350.0, polylineBeamNode5.SupportHeightBelowMm);
					double num16 = Math.Max(damGayKhuc2DVec27.Y, damGayKhuc2DVec29.Y) + Math.Max(450.0, polylineBeamNode5.SupportHeightAboveMm);
					if (!(hasLowerSupport & hasUpperSupport))
					{
						if (hasUpperSupport)
						{
							DamGayKhuc2DVec2 arg5 = ((num12 != 0) ? damGayKhuc2DVec27 : damGayKhuc2DVec28);
							DamGayKhuc2DVec2 arg6 = ((num12 != num2 - 1) ? damGayKhuc2DVec29 : damGayKhuc2DVec210);
							AddLine(scene, func(arg5), func(new DamGayKhuc2DVec2(num13, num16)), "HT_net thay");
							AddLine(scene, func(arg6), func(new DamGayKhuc2DVec2(num14, num16)), "HT_net thay");
							r3feR0p4Pxh(scene, p5iJnNcCIYa(num13) - 1.2 * double_0, p5iJnNcCIYa(num14) + 1.2 * double_0, in9Jnc6sE9h(num16), double_0);
						}
						else
						{
							DamGayKhuc2DVec2 arg7 = ((num12 != 0) ? damGayKhuc2DVec28 : damGayKhuc2DVec27);
							DamGayKhuc2DVec2 arg8 = ((num12 == num2 - 1) ? damGayKhuc2DVec29 : damGayKhuc2DVec210);
							AddLine(scene, func(arg7), func(new DamGayKhuc2DVec2(num13, num15)), "HT_net thay");
							AddLine(scene, func(arg8), func(new DamGayKhuc2DVec2(num14, num15)), "HT_net thay");
							r3feR0p4Pxh(scene, p5iJnNcCIYa(num13) - 1.2 * double_0, p5iJnNcCIYa(num14) + 1.2 * double_0, in9Jnc6sE9h(num15), double_0);
						}
						continue;
					}
					if (num12 != 0)
					{
						if (num12 != num2 - 1)
						{
							AddLine(scene, func(damGayKhuc2DVec28), func(new DamGayKhuc2DVec2(num13, num15)), "HT_net thay");
							AddLine(scene, func(damGayKhuc2DVec210), func(new DamGayKhuc2DVec2(num14, num15)), "HT_net thay");
							AddLine(scene, func(damGayKhuc2DVec27), func(new DamGayKhuc2DVec2(num13, num16)), "HT_net thay");
							AddLine(scene, func(damGayKhuc2DVec29), func(new DamGayKhuc2DVec2(num14, num16)), "HT_net thay");
						}
						else
						{
							AddLine(scene, func(damGayKhuc2DVec28), func(new DamGayKhuc2DVec2(num13, num15)), "HT_net thay");
							AddLine(scene, func(damGayKhuc2DVec27), func(new DamGayKhuc2DVec2(num13, num16)), "HT_net thay");
							AddLine(scene, func(new DamGayKhuc2DVec2(num14, num15)), func(new DamGayKhuc2DVec2(num14, num16)), "HT_net thay");
						}
					}
					else
					{
						AddLine(scene, func(new DamGayKhuc2DVec2(num13, num15)), func(new DamGayKhuc2DVec2(num13, num16)), "HT_net thay");
						AddLine(scene, func(damGayKhuc2DVec210), func(new DamGayKhuc2DVec2(num14, num15)), "HT_net thay");
						AddLine(scene, func(damGayKhuc2DVec29), func(new DamGayKhuc2DVec2(num14, num16)), "HT_net thay");
					}
					r3feR0p4Pxh(scene, p5iJnNcCIYa(num13) - 1.2 * double_0, p5iJnNcCIYa(num14) + 1.2 * double_0, in9Jnc6sE9h(num15), double_0);
					r3feR0p4Pxh(scene, p5iJnNcCIYa(num13) - 1.2 * double_0, p5iJnNcCIYa(num14) + 1.2 * double_0, in9Jnc6sE9h(num16), double_0);
				}
				else
				{
					double double_10 = Math.Min(damGayKhuc2DVec28.Y, damGayKhuc2DVec210.Y);
					double double_11 = Math.Max(damGayKhuc2DVec27.Y, damGayKhuc2DVec29.Y) + Math.Max(300.0, polylineBeamNode5.SupportHeightAboveMm);
					DamGayKhuc2DVec2 damGayKhuc2DVec211 = func(new DamGayKhuc2DVec2(num13, double_11));
					DamGayKhuc2DVec2 damGayKhuc2DVec212 = func(new DamGayKhuc2DVec2(num14, double_11));
					DamGayKhuc2DVec2 damGayKhuc2DVec213 = func(new DamGayKhuc2DVec2(num14, double_10));
					DamGayKhuc2DVec2 damGayKhuc2DVec214 = func(new DamGayKhuc2DVec2(num13, double_10));
					AddLine(scene, damGayKhuc2DVec211, damGayKhuc2DVec212, "HT_net thay");
					AddLine(scene, damGayKhuc2DVec212, damGayKhuc2DVec213, "HT_net thay");
					AddLine(scene, damGayKhuc2DVec213, damGayKhuc2DVec214, "HT_net thay");
					AddLine(scene, damGayKhuc2DVec214, damGayKhuc2DVec211, "HT_net thay");
					AddLine(scene, damGayKhuc2DVec211, damGayKhuc2DVec213, "HT_manh", "SOLID", symbol: true);
					AddLine(scene, damGayKhuc2DVec212, damGayKhuc2DVec214, "HT_manh", "SOLID", symbol: true);
				}
			}
			else
			{
				double double_12 = ((num12 != 0 && num12 != num2 - 1) ? Math.Max(damGayKhuc2DVec28.Y, damGayKhuc2DVec210.Y) : Math.Max(damGayKhuc2DVec27.Y, damGayKhuc2DVec29.Y));
				double double_13 = Math.Min(damGayKhuc2DVec28.Y, damGayKhuc2DVec210.Y) - Math.Max(300.0, polylineBeamNode5.SupportHeightBelowMm * 0.55);
				DamGayKhuc2DVec2 damGayKhuc2DVec215 = func(new DamGayKhuc2DVec2(num13, double_12));
				DamGayKhuc2DVec2 damGayKhuc2DVec216 = func(new DamGayKhuc2DVec2(num14, double_12));
				DamGayKhuc2DVec2 damGayKhuc2DVec217 = func(new DamGayKhuc2DVec2(num14, double_13));
				DamGayKhuc2DVec2 damGayKhuc2DVec218 = func(new DamGayKhuc2DVec2(num13, double_13));
				AddLine(scene, damGayKhuc2DVec215, damGayKhuc2DVec216, "HT_net thay");
				AddLine(scene, damGayKhuc2DVec216, damGayKhuc2DVec217, "HT_net thay");
				AddLine(scene, damGayKhuc2DVec217, damGayKhuc2DVec218, "HT_net thay");
				AddLine(scene, damGayKhuc2DVec218, damGayKhuc2DVec215, "HT_net thay");
				AddLine(scene, damGayKhuc2DVec215, damGayKhuc2DVec217, "HT_manh", "SOLID", symbol: true);
				AddLine(scene, damGayKhuc2DVec216, damGayKhuc2DVec218, "HT_manh", "SOLID", symbol: true);
			}
		}
		for (int num17 = 0; num17 < count; num17++)
		{
			PolylineBeamSegment polylineBeamSegment2 = ilfscAebLjMWyAgdBfn7_0.Segments[num17];
			PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q8 = mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups[num17];
			foreach (Tuple<DamGayKhuc2DVec2, DamGayKhuc2DVec2> stirrupLine in yjKXnyeDDjuqmu4HZ1Q8.StirrupLines)
			{
				AddLine(scene, func(stirrupLine.Item1), func(stirrupLine.Item2), "HT_thep dai");
			}
			foreach (PolylineBeamStirrupSubZone subZone in yjKXnyeDDjuqmu4HZ1Q8.SubZones)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec219 = func(subZone.ZoneStartBot);
				DamGayKhuc2DVec2 damGayKhuc2DVec2_8 = func(subZone.ZoneEndBot);
				if (damGayKhuc2DVec219.QXyeJ3dOjwH(damGayKhuc2DVec2_8) > 4.0 * double_0)
				{
					double value2 = Math.Round(subZone.EndDistAlongSpanMm - subZone.StartDistAlongSpanMm);
					scene.Dims.Add(new SceneDimension
					{
						X1 = damGayKhuc2DVec219.X,
						Y1 = damGayKhuc2DVec219.Y,
						X2 = damGayKhuc2DVec2_8.X,
						Y2 = damGayKhuc2DVec2_8.Y,
						N0AsmoeEyRh = -5.2 * double_0,
						Orientation = "A",
						Layer = "HT_dim",
						XYSsmklBOOc = 1.0 / double_1,
						Text = $"{subZone.Label} ({value2:0})"
					});
				}
			}
			DamGayKhuc2DVec2 damGayKhuc2DVec220 = func(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num17]);
			DamGayKhuc2DVec2 damGayKhuc2DVec221 = func(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num17 + 1]);
			string text2 = ((!(Math.Abs(polylineBeamSegment2.ElevationDeltaMm) <= 1.0)) ? $"L={polylineBeamSegment2.SlopeLengthMm:0} ({polylineBeamSegment2.SlopeAngleDeg:0.0}°)" : $"{polylineBeamSegment2.SlopeLengthMm:0}");
			scene.Dims.Add(new SceneDimension
			{
				X1 = damGayKhuc2DVec220.X,
				Y1 = damGayKhuc2DVec220.Y,
				X2 = damGayKhuc2DVec221.X,
				Y2 = damGayKhuc2DVec221.Y,
				N0AsmoeEyRh = 11.8 * double_0,
				Orientation = "A",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / double_1,
				Text = text2
			});
		}
		foreach (PolylineBeamSectionCut sectionCut in ilfscAebLjMWyAgdBfn7_0.SectionCuts)
		{
			if (!sectionCut.SuppressedOnMcd)
			{
				int num18 = Math.Max(0, Math.Min(count - 1, sectionCut.SegmentIndex));
				PolylineBeamSegment polylineBeamSegment3 = ilfscAebLjMWyAgdBfn7_0.Segments[num18];
				DamGayKhuc2DVec2 damGayKhuc2DVec222 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[num18];
				DamGayKhuc2DVec2 damGayKhuc2DVec223 = mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[num18];
				double num19 = Math.Max(0.08, Math.Min(0.92, sectionCut.RatioAlongSegment));
				DamGayKhuc2DVec2 damGayKhuc2DVec224 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num18] + num19 * polylineBeamSegment3.SlopeLengthMm * damGayKhuc2DVec222;
				DamGayKhuc2DVec2 arg9 = damGayKhuc2DVec224 + polylineBeamSegment3.HeightMm * damGayKhuc2DVec223;
				DamGayKhuc2DVec2 damGayKhuc2DVec225 = func(damGayKhuc2DVec224);
				DamGayKhuc2DVec2 damGayKhuc2DVec226 = func(arg9);
				DamGayKhuc2DVec2 damGayKhuc2DVec2_9 = func(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num18] + damGayKhuc2DVec222 * 100.0) - func(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num18]);
				dVGeRQLB2K9(scene, damGayKhuc2DVec225, damGayKhuc2DVec226, damGayKhuc2DVec2_9, sectionCut.CutLabel, double_0);
				double num20 = Math.Min(damGayKhuc2DVec225.X, damGayKhuc2DVec226.X) - 4.5 * double_0;
				double num21 = Math.Max(damGayKhuc2DVec225.X, damGayKhuc2DVec226.X) + 4.5 * double_0;
				double num22 = Math.Min(damGayKhuc2DVec225.Y, damGayKhuc2DVec226.Y) - 5.5 * double_0;
				double num23 = Math.Max(damGayKhuc2DVec225.Y, damGayKhuc2DVec226.Y) + 5.5 * double_0;
				polylineBeamDrawingPage_0.SectionCutHandles.Add(new PolylineBeamCutHitInfo
				{
					CutIndex = sectionCut.CutIndex,
					SegmentIndex = num18,
					SegStartScene = func(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num18]),
					SegEndScene = func(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num18 + 1]),
					CutTopScene = damGayKhuc2DVec225,
					CutBotScene = damGayKhuc2DVec226,
					HitBoundsScene = new Rect(new Point(num20, num22), new Point(num21, num23))
				});
			}
		}
		foreach (PolylineBeamBarPath item in mkMtV9eDO7Y2053Mysc3_0.PulloutBars.Where((PolylineBeamBarPath b) => !b.IsStirrup))
		{
			string layer = ((item.LayerGroup == "SIDE") ? "HT_thep dai" : "HT_thep chu");
			ScenePolyline scenePolyline = new ScenePolyline
			{
				kjdsmf7ri0R = false,
				Layer = layer,
				JSxsmINC5fp = ((item.LayerGroup == "SIDE") ? "DASHED" : "SOLID")
			};
			foreach (DamGayKhuc2DVec2 item2 in item.Points2D)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec227 = func(item2);
				scenePolyline.gl8sm2foyLO.Add(new Point(damGayKhuc2DVec227.X, damGayKhuc2DVec227.Y));
			}
			scene.Polys.Add(scenePolyline);
			if (item.LayerGroup == "TOP_ADD" || item.LayerGroup == "BOT_ADD")
			{
				HXieRvkyWDr(scene, item, func, double_0);
			}
			XOteRN68ZOw(polylineBeamDrawingPage_0, ilfscAebLjMWyAgdBfn7_0, item, func, double_0);
		}
		double num24 = num4 - 5.5 * double_0;
		double num25 = num24 - 5.5 * double_0;
		for (int num26 = 0; num26 < count; num26++)
		{
			double x2 = p5iJnNcCIYa(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num26].X);
			double x3 = p5iJnNcCIYa(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num26 + 1].X);
			scene.Dims.Add(new SceneDimension
			{
				X1 = x2,
				Y1 = num4,
				X2 = x3,
				Y2 = num4,
				N0AsmoeEyRh = num24,
				Orientation = "H",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / double_1,
				Text = $"{ilfscAebLjMWyAgdBfn7_0.Segments[num26].HorizontalLengthMm:0}"
			});
		}
		if (count > 1)
		{
			double x4 = p5iJnNcCIYa(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[0].X);
			double x5 = p5iJnNcCIYa(mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num2 - 1].X);
			double value3 = ilfscAebLjMWyAgdBfn7_0.Segments.Sum((PolylineBeamSegment s) => s.HorizontalLengthMm);
			scene.Dims.Add(new SceneDimension
			{
				X1 = x4,
				Y1 = num4,
				X2 = x5,
				Y2 = num4,
				N0AsmoeEyRh = num25,
				Orientation = "H",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / double_1,
				Text = $"{value3:0}"
			});
		}
		List<double> list = (from p in mkMtV9eDO7Y2053Mysc3_0.SpineNodes
			select p.Y into result
			orderby result
			select result).ToList();
		List<double> list2 = new List<double>();
		foreach (double item3 in list)
		{
			if (list2.Count == 0 || Math.Abs(item3 - list2[list2.Count - 1]) >= 10.0)
			{
				list2.Add(item3);
			}
		}
		double num27 = p5iJnNcCIYa(mkMtV9eDO7Y2053Mysc3_0.MinX) - 1.5 * double_0;
		double num28 = p5iJnNcCIYa(mkMtV9eDO7Y2053Mysc3_0.MinX) - 6.5 * double_0;
		double num29 = num28 - 5.5 * double_0;
		if (list2.Count >= 2)
		{
			for (int num30 = 0; num30 + 1 < list2.Count; num30++)
			{
				double num31 = list2[num30];
				double num32 = list2[num30 + 1];
				double value4 = Math.Abs(num32 - num31);
				scene.Dims.Add(new SceneDimension
				{
					X1 = num27,
					Y1 = in9Jnc6sE9h(num31),
					X2 = num27,
					Y2 = in9Jnc6sE9h(num32),
					N0AsmoeEyRh = num28,
					Orientation = "V",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / double_1,
					Text = $"{value4:0}"
				});
			}
			if (list2.Count >= 3)
			{
				double num33 = list2[0];
				double num34 = list2[list2.Count - 1];
				double value5 = Math.Abs(num34 - num33);
				scene.Dims.Add(new SceneDimension
				{
					X1 = num27,
					Y1 = in9Jnc6sE9h(num33),
					X2 = num27,
					Y2 = in9Jnc6sE9h(num34),
					N0AsmoeEyRh = num29,
					Orientation = "V",
					Layer = "HT_dim",
					XYSsmklBOOc = 1.0 / double_1,
					Text = $"{value5:0}"
				});
			}
		}
		else if (mkMtV9eDO7Y2053Mysc3_0.TopContourPts.Count > 0 && mkMtV9eDO7Y2053Mysc3_0.BotContourPts.Count > 0)
		{
			double y = in9Jnc6sE9h(mkMtV9eDO7Y2053Mysc3_0.TopContourPts[0].Y);
			double y2 = in9Jnc6sE9h(mkMtV9eDO7Y2053Mysc3_0.BotContourPts[0].Y);
			double value6 = Math.Abs(mkMtV9eDO7Y2053Mysc3_0.TopContourPts[0].Y - mkMtV9eDO7Y2053Mysc3_0.BotContourPts[0].Y);
			scene.Dims.Add(new SceneDimension
			{
				X1 = num27,
				Y1 = y2,
				X2 = num27,
				Y2 = y,
				N0AsmoeEyRh = num28,
				Orientation = "V",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / double_1,
				Text = $"{value6:0}"
			});
		}
		double value7 = Math.Round(double_0 / Math.Max(0.1, double_1));
		double num35 = ((count <= 1) ? num24 : num25) - 5.5 * double_0;
		double x6 = 0.5 * (p5iJnNcCIYa(mkMtV9eDO7Y2053Mysc3_0.MinX) + p5iJnNcCIYa(mkMtV9eDO7Y2053Mysc3_0.MaxX));
		scene.Texts.Add(new SceneText
		{
			X = x6,
			Y = num35,
			Text = $"MẶT CẮT DỌC DẦM {ilfscAebLjMWyAgdBfn7_0.BeamName} (SL: {ilfscAebLjMWyAgdBfn7_0.BeamCount} CK)",
			Height = num,
			Layer = "HT_Name",
			Align = "CENTER",
			Underline = true
		});
		scene.Texts.Add(new SceneText
		{
			X = x6,
			Y = num35 - 3.2 * double_0,
			Text = $"TL 1 : {value7:0}",
			Height = num * 0.78,
			Layer = "HT_text",
			Align = "CENTER",
			Underline = false
		});
		double num36 = ((list2.Count >= 3) ? num29 : num28) - 4.0 * double_0;
		double num37 = p5iJnNcCIYa(mkMtV9eDO7Y2053Mysc3_0.MaxX) + 12.0 * double_0;
		double num38 = num35 - 5.5 * double_0;
		double num39 = num3 + 8.0 * double_0;
		polylineBeamDrawingPage_0.ViewBlockHandles.Add(new PolylineBeamBlockHitInfo
		{
			Kind = "MCD",
			CutIndex = -1,
			Title = "Khối Mặt cắt dọc " + ilfscAebLjMWyAgdBfn7_0.BeamName,
			BoundsScene = new Rect(new Point(num36, num38), new Point(num37, num39))
		});
		return num38;
	}

	private static void XOteRN68ZOw(PolylineBeamDrawingPage polylineBeamDrawingPage_0, PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, PolylineBeamBarPath polylineBeamBarPath_0, Func<DamGayKhuc2DVec2, DamGayKhuc2DVec2> func_0, double double_0)
	{
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		if (polylineBeamBarPath_0.Points2D == null || polylineBeamBarPath_0.Points2D.Count < 2)
		{
			return;
		}
		DrawingScene scene = polylineBeamDrawingPage_0.Scene;
		int num = 0;
		double num2 = -1.0;
		for (int i = 0; i + 1 < polylineBeamBarPath_0.Points2D.Count; i++)
		{
			double num3 = Math.Abs(polylineBeamBarPath_0.Points2D[i + 1].X - polylineBeamBarPath_0.Points2D[i].X);
			double num4 = polylineBeamBarPath_0.Points2D[i].QXyeJ3dOjwH(polylineBeamBarPath_0.Points2D[i + 1]);
			double num5 = ((num3 <= 50.0) ? (num4 * 0.1) : num4);
			if (!(num5 <= num2))
			{
				num2 = num5;
				num = i;
			}
		}
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = func_0(polylineBeamBarPath_0.Points2D[num]);
		DamGayKhuc2DVec2 damGayKhuc2DVec23 = func_0(polylineBeamBarPath_0.Points2D[num + 1]);
		if (!(damGayKhuc2DVec23.X >= damGayKhuc2DVec22.X))
		{
			DamGayKhuc2DVec2 damGayKhuc2DVec24 = damGayKhuc2DVec22;
			damGayKhuc2DVec22 = damGayKhuc2DVec23;
			damGayKhuc2DVec23 = damGayKhuc2DVec24;
		}
		DamGayKhuc2DVec2 damGayKhuc2DVec25 = (damGayKhuc2DVec23 - damGayKhuc2DVec22).V10eJTTfZ6g();
		DamGayKhuc2DVec2 damGayKhuc2DVec26 = new DamGayKhuc2DVec2(0.0 - damGayKhuc2DVec25.Y, damGayKhuc2DVec25.X);
		if (!(damGayKhuc2DVec26.Y >= 0.0))
		{
			damGayKhuc2DVec26 = -1.0 * damGayKhuc2DVec26;
		}
		double num6 = 0.3;
		double num7 = 5.8 * double_0;
		if (!(polylineBeamBarPath_0.LayerGroup == "TOP_MAIN"))
		{
			if (!(polylineBeamBarPath_0.LayerGroup == "TOP_ADD"))
			{
				if (!(polylineBeamBarPath_0.LayerGroup == "BOT_MAIN"))
				{
					if (!(polylineBeamBarPath_0.LayerGroup == "BOT_ADD"))
					{
						num6 = 0.38;
						num7 = 3.2 * double_0;
					}
					else
					{
						num6 = 0.72;
						num7 = -13.5 * double_0;
					}
				}
				else
				{
					num6 = 0.32;
					num7 = -10.8 * double_0;
				}
			}
			else
			{
				num6 = 0.72;
				num7 = 4.2 * double_0;
			}
		}
		else
		{
			num6 = 0.3;
			num7 = 5.8 * double_0;
		}
		DamGayKhuc2DVec2 damGayKhuc2DVec27 = damGayKhuc2DVec22 + (damGayKhuc2DVec23 - damGayKhuc2DVec22) * num6;
		OojeRB1VEHF(scene, damGayKhuc2DVec27.X, damGayKhuc2DVec27.Y, 0.38 * double_0);
		double num8 = ((num7 < 0.0) ? (-1.0) : 1.0);
		DamGayKhuc2DVec2 damGayKhuc2DVec28 = damGayKhuc2DVec27 + num7 * damGayKhuc2DVec26 + 1.2 * double_0 * damGayKhuc2DVec25;
		if (ilfscAebLjMWyAgdBfn7_0.McdTagOffsetsScene != null && ilfscAebLjMWyAgdBfn7_0.McdTagOffsetsScene.TryGetValue(polylineBeamBarPath_0.BarMark, out var value))
		{
			damGayKhuc2DVec28 = new DamGayKhuc2DVec2(damGayKhuc2DVec28.X + value.X, damGayKhuc2DVec28.Y + value.Y);
		}
		string text = $"{polylineBeamBarPath_0.CountPerBeam}Ø{polylineBeamBarPath_0.DiameterMm}";
		double num9 = Math.Max(8.5 * double_0, ((double)text.Length * 1.45 + 2.0) * double_0);
		DamGayKhuc2DVec2 damGayKhuc2DVec29 = damGayKhuc2DVec28 + num9 * damGayKhuc2DVec25;
		AddLine(scene, damGayKhuc2DVec27, damGayKhuc2DVec28, "HT_dim", "SOLID", symbol: true);
		AddLine(scene, damGayKhuc2DVec28, damGayKhuc2DVec29, "HT_dim", "SOLID", symbol: true);
		double num10 = Math.Atan2(damGayKhuc2DVec25.Y, damGayKhuc2DVec25.X) * 180.0 / Math.PI;
		if (!(num10 <= 90.0))
		{
			num10 -= 180.0;
		}
		if (num10 < -90.0)
		{
			num10 += 180.0;
		}
		double height = 2.0 * double_0;
		DamGayKhuc2DVec2 damGayKhuc2DVec210 = 0.5 * (damGayKhuc2DVec28 + damGayKhuc2DVec29) + 1.25 * double_0 * damGayKhuc2DVec26;
		scene.Texts.Add(new SceneText
		{
			X = damGayKhuc2DVec210.X,
			Y = damGayKhuc2DVec210.Y,
			Text = text,
			Height = height,
			Layer = "HT_text",
			Align = "CENTER",
			omusmaMeFcL = num10
		});
		double num11 = 1.65 * double_0;
		DamGayKhuc2DVec2 damGayKhuc2DVec211 = damGayKhuc2DVec29 + num11 * damGayKhuc2DVec25 + 0.2 * double_0 * num8 * damGayKhuc2DVec26;
		DEreRf9USFQ(scene, damGayKhuc2DVec211.X, damGayKhuc2DVec211.Y, polylineBeamBarPath_0.BarMark, double_0);
		double num12 = Math.Min(damGayKhuc2DVec28.X, damGayKhuc2DVec211.X) - 3.0 * double_0;
		double num13 = Math.Max(damGayKhuc2DVec28.X, damGayKhuc2DVec211.X) + 3.0 * double_0;
		double num14 = Math.Min(damGayKhuc2DVec28.Y, damGayKhuc2DVec211.Y) - 3.0 * double_0;
		double num15 = Math.Max(damGayKhuc2DVec28.Y, damGayKhuc2DVec211.Y) + 3.5 * double_0;
		polylineBeamDrawingPage_0.McdTagHandles.Add(new PolylineBeamBarTagHitInfo
		{
			BarMark = polylineBeamBarPath_0.BarMark,
			AnchorScene = damGayKhuc2DVec27,
			HitBoundsScene = new Rect(new Point(num12, num14), new Point(num13, num15))
		});
	}

	private static void JAOeRcMfWmY(PolylineBeamDrawingPage polylineBeamDrawingPage_0, PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_0b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene scene = polylineBeamDrawingPage_0.Scene;
		if (ilfscAebLjMWyAgdBfn7_0.SectionCuts == null || ilfscAebLjMWyAgdBfn7_0.SectionCuts.Count == 0)
		{
			return;
		}
		List<PolylineBeamSectionCut> list = ilfscAebLjMWyAgdBfn7_0.SectionCuts.Where((PolylineBeamSectionCut c) => c.IsUniqueRepresentative).ToList();
		if (list.Count == 0)
		{
			return;
		}
		int count = list.Count;
		double num = 2.5 * double_0;
		double num2 = double_4 / (double)count;
		double num3 = double_0 / Math.Max(5.0, double_1);
		for (int num4 = 0; num4 < count; num4++)
		{
			PolylineBeamSectionCut polylineBeamSectionCut2 = list[num4];
			int lQ2JnPxkZSU = Math.Max(0, Math.Min(ilfscAebLjMWyAgdBfn7_0.Segments.Count - 1, polylineBeamSectionCut2.SegmentIndex));
			PolylineBeamSegment polylineBeamSegment2 = ilfscAebLjMWyAgdBfn7_0.Segments[lQ2JnPxkZSU];
			double num5 = polylineBeamSegment2.WidthMm * num3;
			double num6 = polylineBeamSegment2.HeightMm * num3;
			double num7 = double_2 + ((double)num4 + 0.34) * num2 + polylineBeamSectionCut2.OffsetXScene;
			double num8 = num7 - 0.5 * num5;
			double num9 = double_3 + 14.0 * double_0 + polylineBeamSectionCut2.OffsetYScene;
			double num10 = Math.Max(0.08, Math.Min(0.92, polylineBeamSectionCut2.RatioAlongSegment));
			double aSvJnZQcKx8 = num10 * polylineBeamSegment2.SlopeLengthMm;
			List<PolylineBeamBarPath> source = WhTeR3UJPww(mkMtV9eDO7Y2053Mysc3_0, lQ2JnPxkZSU, aSvJnZQcKx8);
			PolylineBeamBarPath polylineBeamBarPath = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "TOP_MAIN");
			PolylineBeamBarPath polylineBeamBarPath2 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "BOT_MAIN");
			PolylineBeamBarPath polylineBeamBarPath3 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "TOP_ADD");
			PolylineBeamBarPath polylineBeamBarPath4 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "BOT_ADD");
			PolylineBeamBarPath polylineBeamBarPath5 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "SIDE");
			PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q8 = mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups[lQ2JnPxkZSU];
			PolylineBeamStirrupSubZone polylineBeamStirrupSubZone = yjKXnyeDDjuqmu4HZ1Q8.SubZones.FirstOrDefault((PolylineBeamStirrupSubZone z) => !(aSvJnZQcKx8 < z.StartDistAlongSpanMm - 40.0) && aSvJnZQcKx8 <= z.EndDistAlongSpanMm + 40.0) ?? yjKXnyeDDjuqmu4HZ1Q8.SubZones.FirstOrDefault();
			string string_ = ((polylineBeamStirrupSubZone == null) ? $"Ø{polylineBeamSegment2.StirrupDiameter}a{polylineBeamSegment2.SpacingSupportMm:0}/{polylineBeamSegment2.SpacingMidMm:0}" : $"Ø{polylineBeamSegment2.StirrupDiameter}a{polylineBeamStirrupSubZone.SpacingMm:0}");
			c2heRrURa4U(scene, num8, num9, num5, num6, "HT_net thay");
			int num11 = polylineBeamBarPath?.CountPerBeam ?? ilfscAebLjMWyAgdBfn7_0.TopMainCount;
			int num12 = polylineBeamBarPath?.DiameterMm ?? ilfscAebLjMWyAgdBfn7_0.TopMainDiameter;
			int num13 = polylineBeamBarPath2?.CountPerBeam ?? ilfscAebLjMWyAgdBfn7_0.BotMainCount;
			int num14 = polylineBeamBarPath2?.DiameterMm ?? ilfscAebLjMWyAgdBfn7_0.BotMainDiameter;
			double num15 = Math.Max(0.32 * double_0, Math.Min(0.46 * double_0, 0.5 * (double)num12 * num3));
			double num16 = Math.Max(0.32 * double_0, Math.Min(0.46 * double_0, 0.5 * (double)num14 * num3));
			double num17 = Math.Max(num15, num16);
			double num18 = ilfscAebLjMWyAgdBfn7_0.CoverMm * num3;
			double num19 = (double)polylineBeamSegment2.StirrupDiameter * num3;
			double num20 = num8 + num18;
			double num21 = num9 + num18;
			double num22 = Math.Max(10.0, num5 - 2.0 * num18);
			double num23 = Math.Max(10.0, num6 - 2.0 * num18);
			double val = Math.Max(0.78 * double_0, num19 + num17);
			val = Math.Min(val, 0.25 * Math.Min(num22, num23));
			oE6eRDtiXIG(scene, num20, num21, num22, num23, val, double_0);
			if (polylineBeamSegment2.StirrupLegs > 2)
			{
				int num24 = polylineBeamSegment2.StirrupLegs - 2;
				for (int num25 = 1; num25 <= num24; num25++)
				{
					double num26 = num20 + num22 * (double)num25 / ((double)num24 + 1.0);
					scene.Lines.Add(new SceneLine
					{
						X1 = num26,
						Y1 = num21,
						X2 = num26,
						Y2 = num21 + num23,
						Layer = "HT_thep dai"
					});
				}
			}
			double num27 = num21 + num23 - val;
			double num28 = num21 + val;
			double num29 = num20 + val;
			double num30 = num20 + num22 - val;
			List<double> list2 = jm4eRR3Pi91(num29, num30, num11);
			List<double> list3 = jm4eRR3Pi91(num29, num30, num13);
			foreach (double item in list2)
			{
				booeRXOr9o5(scene, item, num27, num15);
			}
			foreach (double item2 in list3)
			{
				booeRXOr9o5(scene, item2, num28, num16);
			}
			bool flag;
			double double_6 = ((flag = polylineBeamBarPath3 != null && polylineBeamBarPath3.CountPerBeam > 0) ? Math.Max(0.3 * double_0, Math.Min(0.44 * double_0, 0.5 * (double)polylineBeamBarPath3.DiameterMm * num3)) : num15);
			double num31 = num27 - Math.Max(2.8 * num15, 26.0 * num3);
			List<double> list4 = null;
			if (flag)
			{
				list4 = AxoeRJWHfNZ(num29, num30, polylineBeamBarPath3.CountPerBeam);
				foreach (double item3 in list4)
				{
					booeRXOr9o5(scene, item3, num31, double_6);
				}
				double num32 = 0.5 * (num27 + num31);
				scene.Lines.Add(new SceneLine
				{
					X1 = num20 + num19,
					Y1 = num32,
					X2 = num20 + num22 - num19,
					Y2 = num32,
					Layer = "HT_net khuat",
					fswsmQdDQEI = "DASHED"
				});
			}
			bool flag2;
			double double_7 = ((flag2 = polylineBeamBarPath4 != null && polylineBeamBarPath4.CountPerBeam > 0) ? Math.Max(0.3 * double_0, Math.Min(0.44 * double_0, 0.5 * (double)polylineBeamBarPath4.DiameterMm * num3)) : num16);
			double num33 = num28 + Math.Max(2.8 * num16, 26.0 * num3);
			List<double> list5 = null;
			if (flag2)
			{
				list5 = AxoeRJWHfNZ(num29, num30, polylineBeamBarPath4.CountPerBeam);
				foreach (double item4 in list5)
				{
					booeRXOr9o5(scene, item4, num33, double_7);
				}
				double num34 = 0.5 * (num28 + num33);
				scene.Lines.Add(new SceneLine
				{
					X1 = num20 + num19,
					Y1 = num34,
					X2 = num20 + num22 - num19,
					Y2 = num34,
					Layer = "HT_net khuat",
					fswsmQdDQEI = "DASHED"
				});
			}
			bool flag3 = polylineBeamBarPath5 != null && polylineBeamBarPath5.CountPerBeam > 0;
			double double_8 = num9 + 0.52 * num6;
			if (flag3)
			{
				double double_9 = Math.Max(0.26 * double_0, Math.Min(0.38 * double_0, 0.5 * (double)polylineBeamBarPath5.DiameterMm * num3));
				int num35 = Math.Max(1, polylineBeamBarPath5.CountPerBeam / 2);
				for (int num36 = 1; num36 <= num35; num36++)
				{
					double num37 = num21 + num23 * (double)num36 / ((double)num35 + 1.0);
					if (num36 == 1)
					{
						double_8 = num37;
					}
					booeRXOr9o5(scene, num29, num37, double_9);
					booeRXOr9o5(scene, num30, num37, double_9);
				}
			}
			double num38 = num8 + num5 + 4.5 * double_0;
			double num39 = 10.0 * double_0;
			double num40 = num9 + num6 + 3.8 * double_0;
			KnWeRGT2gnk(scene, list2, num27, num40, num38, num39, $"{num11}Ø{num12}", polylineBeamBarPath?.BarMark ?? 1, double_0);
			double num41 = num9 - 3.6 * double_0;
			KnWeRGT2gnk(scene, list3, num28, num41, num38, num39, $"{num13}Ø{num14}", polylineBeamBarPath2?.BarMark ?? 2, double_0);
			if (flag && list4 != null && list4.Count > 0)
			{
				ynQeRh07tU0(scene, list4, num31, num38, num39, $"{polylineBeamBarPath3.CountPerBeam}Ø{polylineBeamBarPath3.DiameterMm}", polylineBeamBarPath3.BarMark, double_0);
			}
			if (flag3)
			{
				ynQeRh07tU0(scene, new List<double> { num29, num30 }, double_8, num38, num39, $"{polylineBeamBarPath5.CountPerBeam}Ø{polylineBeamBarPath5.DiameterMm}", polylineBeamBarPath5.BarMark, double_0);
			}
			int int_ = mkMtV9eDO7Y2053Mysc3_0.PulloutBars.FirstOrDefault((PolylineBeamBarPath b) => b.IsStirrup && b.SegmentIndex == lQ2JnPxkZSU)?.BarMark ?? mkMtV9eDO7Y2053Mysc3_0.PulloutBars.LastOrDefault((PolylineBeamBarPath b) => b.IsStirrup)?.BarMark ?? 0;
			double double_10 = (flag3 ? (num9 + 0.36 * num6) : (num9 + 0.5 * num6));
			wkaeRwV8RbU(scene, num20 + num22, double_10, num38, num39, string_, int_, double_0);
			if (flag2 && list5 != null && list5.Count > 0)
			{
				ynQeRh07tU0(scene, list5, num33, num38, num39, $"{polylineBeamBarPath4.CountPerBeam}Ø{polylineBeamBarPath4.DiameterMm}", polylineBeamBarPath4.BarMark, double_0);
			}
			double num42 = num41 - 4.0 * double_0;
			scene.Dims.Add(new SceneDimension
			{
				X1 = num8,
				Y1 = num9,
				X2 = num8 + num5,
				Y2 = num9,
				N0AsmoeEyRh = num42,
				Orientation = "H",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / num3,
				Text = $"{polylineBeamSegment2.WidthMm:0}"
			});
			scene.Dims.Add(new SceneDimension
			{
				X1 = num8,
				Y1 = num9,
				X2 = num8,
				Y2 = num9 + num6,
				N0AsmoeEyRh = num8 - 4.6 * double_0,
				Orientation = "V",
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / num3,
				Text = $"{polylineBeamSegment2.HeightMm:0}"
			});
			double num43 = num42 - 4.2 * double_0;
			scene.Texts.Add(new SceneText
			{
				X = num7,
				Y = num43,
				Text = $"MC: {polylineBeamSectionCut2.CutLabel}-{polylineBeamSectionCut2.CutLabel} ({polylineBeamSegment2.WidthMm:0}×{polylineBeamSegment2.HeightMm:0})",
				Height = num,
				Layer = "HT_Name",
				Align = "CENTER",
				Underline = true
			});
			scene.Texts.Add(new SceneText
			{
				X = num7,
				Y = num43 - 3.0 * double_0,
				Text = $"TL 1 : {double_1:0}",
				Height = num * 0.78,
				Layer = "HT_text",
				Align = "CENTER",
				Underline = false
			});
			polylineBeamDrawingPage_0.ViewBlockHandles.Add(new PolylineBeamBlockHitInfo
			{
				Kind = "MCN",
				CutIndex = polylineBeamSectionCut2.CutIndex,
				Title = "Mặt cắt " + polylineBeamSectionCut2.CutLabel + "-" + polylineBeamSectionCut2.CutLabel,
				BoundsScene = new Rect(new Point(num8 - 8.0 * double_0, num43 - 5.2 * double_0), new Point(num38 + num39 + 4.5 * double_0, num40 + 3.5 * double_0))
			});
		}
	}

	private static void w1deRTmaFm8(PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0)
	{
		if (ilfscAebLjMWyAgdBfn7_0?.SectionCuts == null || ilfscAebLjMWyAgdBfn7_0.Segments == null || ilfscAebLjMWyAgdBfn7_0.Segments.Count == 0)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		int num = 1;
		foreach (PolylineBeamSectionCut sectionCut in ilfscAebLjMWyAgdBfn7_0.SectionCuts)
		{
			int num2 = Math.Max(0, Math.Min(ilfscAebLjMWyAgdBfn7_0.Segments.Count - 1, sectionCut.SegmentIndex));
			PolylineBeamSegment polylineBeamSegment2 = ilfscAebLjMWyAgdBfn7_0.Segments[num2];
			double num3 = Math.Max(0.08, Math.Min(0.92, sectionCut.RatioAlongSegment));
			double bGOJnJIqGv3 = num3 * polylineBeamSegment2.SlopeLengthMm;
			List<PolylineBeamBarPath> source = WhTeR3UJPww(mkMtV9eDO7Y2053Mysc3_0, num2, bGOJnJIqGv3);
			PolylineBeamBarPath polylineBeamBarPath = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "TOP_MAIN");
			PolylineBeamBarPath polylineBeamBarPath2 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "BOT_MAIN");
			PolylineBeamBarPath polylineBeamBarPath3 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "TOP_ADD");
			PolylineBeamBarPath polylineBeamBarPath4 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "BOT_ADD");
			PolylineBeamBarPath polylineBeamBarPath5 = source.FirstOrDefault((PolylineBeamBarPath b) => b.LayerGroup == "SIDE");
			PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q8 = mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups[num2];
			double num4 = (yjKXnyeDDjuqmu4HZ1Q8.SubZones.FirstOrDefault((PolylineBeamStirrupSubZone z) => !(bGOJnJIqGv3 < z.StartDistAlongSpanMm - 40.0) && bGOJnJIqGv3 <= z.EndDistAlongSpanMm + 40.0) ?? yjKXnyeDDjuqmu4HZ1Q8.SubZones.FirstOrDefault())?.SpacingMm ?? polylineBeamSegment2.SpacingMidMm;
			int num5 = polylineBeamBarPath?.CountPerBeam ?? ilfscAebLjMWyAgdBfn7_0.TopMainCount;
			int num6 = polylineBeamBarPath?.DiameterMm ?? ilfscAebLjMWyAgdBfn7_0.TopMainDiameter;
			int num7 = polylineBeamBarPath2?.CountPerBeam ?? ilfscAebLjMWyAgdBfn7_0.BotMainCount;
			int num8 = polylineBeamBarPath2?.DiameterMm ?? ilfscAebLjMWyAgdBfn7_0.BotMainDiameter;
			string text = ((polylineBeamBarPath3 != null && polylineBeamBarPath3.CountPerBeam > 0) ? $"{polylineBeamBarPath3.CountPerBeam}D{polylineBeamBarPath3.DiameterMm}" : "0");
			string text2 = ((polylineBeamBarPath4 != null && polylineBeamBarPath4.CountPerBeam > 0) ? $"{polylineBeamBarPath4.CountPerBeam}D{polylineBeamBarPath4.DiameterMm}" : "0");
			string text3 = ((polylineBeamBarPath5 != null && polylineBeamBarPath5.CountPerBeam > 0) ? $"{polylineBeamBarPath5.CountPerBeam}D{polylineBeamBarPath5.DiameterMm}" : "0");
			string text4 = (sectionCut.SectionSignature = string.Format(CultureInfo.InvariantCulture, "{0:0}x{1:0}|T1:{2}D{3}|B1:{4}D{5}|T2:{6}|B2:{7}|SD:{8}|ST:{9}L-D{10}-A{11:0}", polylineBeamSegment2.WidthMm, polylineBeamSegment2.HeightMm, num5, num6, num7, num8, text, text2, text3, polylineBeamSegment2.StirrupLegs, polylineBeamSegment2.StirrupDiameter, num4));
			string item = $"{num2}|{text4}";
			if (!hashSet.Add(item))
			{
				sectionCut.SuppressedOnMcd = true;
				sectionCut.IsUniqueRepresentative = false;
				if (dictionary.TryGetValue(text4, out var value))
				{
					sectionCut.DisplayLabel = value;
				}
				continue;
			}
			sectionCut.SuppressedOnMcd = false;
			if (!dictionary.TryGetValue(text4, out var value2))
			{
				value2 = num.ToString(CultureInfo.InvariantCulture);
				num++;
				dictionary[text4] = value2;
				sectionCut.DisplayLabel = value2;
				sectionCut.IsUniqueRepresentative = true;
			}
			else
			{
				sectionCut.DisplayLabel = value2;
				sectionCut.IsUniqueRepresentative = false;
			}
		}
	}

	private static List<PolylineBeamBarPath> WhTeR3UJPww(PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, int int_0, double double_0)
	{
		List<PolylineBeamBarPath> list = new List<PolylineBeamBarPath>();
		if (mkMtV9eDO7Y2053Mysc3_0 == null || int_0 < 0 || int_0 >= mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors.Count)
		{
			return list;
		}
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[int_0];
		DamGayKhuc2DVec2 damGayKhuc2DVec23 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[int_0 + 1];
		DamGayKhuc2DVec2 b = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[int_0];
		double num = Math.Min(damGayKhuc2DVec22.X, damGayKhuc2DVec23.X) - 20.0;
		double num2 = Math.Max(damGayKhuc2DVec22.X, damGayKhuc2DVec23.X) + 20.0;
		foreach (PolylineBeamBarPath pulloutBar in mkMtV9eDO7Y2053Mysc3_0.PulloutBars)
		{
			if (pulloutBar.IsStirrup || pulloutBar.Points2D == null || pulloutBar.Points2D.Count < 2)
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i + 1 < pulloutBar.Points2D.Count; i++)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec24 = pulloutBar.Points2D[i];
				DamGayKhuc2DVec2 damGayKhuc2DVec25 = pulloutBar.Points2D[i + 1];
				if (!(Math.Abs(damGayKhuc2DVec25.X - damGayKhuc2DVec24.X) >= 20.0))
				{
					continue;
				}
				double num3 = Math.Min(damGayKhuc2DVec24.X, damGayKhuc2DVec25.X);
				if (!(Math.Max(damGayKhuc2DVec24.X, damGayKhuc2DVec25.X) < num) && !(num3 > num2) && !(Math.Abs(DamGayKhuc2DVec2.Dot((damGayKhuc2DVec25 - damGayKhuc2DVec24).V10eJTTfZ6g(), b)) < 0.8))
				{
					double val = DamGayKhuc2DVec2.Dot(damGayKhuc2DVec24 - damGayKhuc2DVec22, b);
					double val2 = DamGayKhuc2DVec2.Dot(damGayKhuc2DVec25 - damGayKhuc2DVec22, b);
					double num4 = Math.Min(val, val2) - 15.0;
					double num5 = Math.Max(val, val2) + 15.0;
					if (double_0 >= num4 && double_0 <= num5)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				list.Add(pulloutBar);
			}
		}
		return list;
	}

	private static void Y7OeRZ4gGPa(PolylineBeamDrawingPage polylineBeamDrawingPage_0, PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_0d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da4: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene BQIJnDZOFtP = polylineBeamDrawingPage_0.Scene;
		List<PolylineBeamBarScheduleItem> scheduleRows = mkMtV9eDO7Y2053Mysc3_0.ScheduleRows;
		if (scheduleRows == null || scheduleRows.Count == 0)
		{
			return;
		}
		double[] array = new double[11]
		{
			0.0, 1405.292, 2405.292, 7405.292, 8405.292, 10405.292, 11405.292, 12405.292, 13405.292, 15405.292,
			17405.292
		};
		double VmbJnbN28Ds = double_3 / array[10];
		double num = 3000.0 * VmbJnbN28Ds;
		double num2 = 2000.0 * VmbJnbN28Ds;
		double num3 = 900.0 * VmbJnbN28Ds;
		double num4 = double_2 - num - num2;
		RAbeRyOTXSG(double_1, num4, "BẢNG THỐNG KÊ CỐT THÉP", 8702.646, 2550.0, 380.0, "HT_Name", 0.0, bool_0: true);
		tqleRIvjHUG(double_1, num4, 0.0, 0.0, array[10], 0.0, "HT_net thay");
		tqleRIvjHUG(double_1, num4, 0.0, 2000.0, array[10], 2000.0, "HT_net thay");
		tqleRIvjHUG(double_1, num4, array[6], 1000.0, array[8], 1000.0);
		int[] array2 = new int[10] { 0, 1, 2, 3, 4, 5, 6, 8, 9, 10 };
		foreach (int num5 in array2)
		{
			string string_ = ((num5 != 0 && num5 != 10) ? "HT_manh" : "HT_net thay");
			tqleRIvjHUG(double_1, num4, array[num5], 0.0, array[num5], 2000.0, string_);
		}
		tqleRIvjHUG(double_1, num4, array[7], 0.0, array[7], 1000.0);
		RAbeRyOTXSG(double_1, num4, "TÊN", 702.646, 1320.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "CẤU KIỆN", 702.646, 680.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "SỐ", 1905.292, 1320.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "HIỆU", 1905.292, 680.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "HÌNH DẠNG &", 4905.292, 1320.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "KÍCH THƯỚC (mm)", 4905.292, 680.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "Ø", 7905.292, 1320.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "(mm)", 7905.292, 680.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "CHIỀU DÀI", 9405.292, 1480.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "1 THANH", 9405.292, 1000.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "(mm)", 9405.292, 520.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "SỐ", 10905.292, 1320.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "C.KIỆN", 10905.292, 680.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "SỐ THANH", 12405.292, 1500.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "MỘT", 11905.292, 680.0, 190.0);
		RAbeRyOTXSG(double_1, num4, "CK", 11905.292, 280.0, 190.0);
		RAbeRyOTXSG(double_1, num4, "TOÀN", 12905.292, 680.0, 190.0);
		RAbeRyOTXSG(double_1, num4, "BỘ", 12905.292, 280.0, 190.0);
		RAbeRyOTXSG(double_1, num4, "TỔNG", 14405.292, 1480.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "CHIỀU DÀI", 14405.292, 1000.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "(m)", 14405.292, 520.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "TỔNG", 16405.292, 1480.0, 200.0);
		RAbeRyOTXSG(double_1, num4, "TRỌNG LƯỢNG", 16405.292, 1000.0, 190.0);
		RAbeRyOTXSG(double_1, num4, "(kg)", 16405.292, 520.0, 200.0);
		double num6 = num4;
		for (int j = 0; j < scheduleRows.Count; j++)
		{
			PolylineBeamBarScheduleItem oDWCnFeDXhwwOVk1Bnx7 = scheduleRows[j];
			bool flag;
			double double_4 = ((!(flag = j == scheduleRows.Count - 1)) ? array[1] : array[0]);
			tqleRIvjHUG(double_1, num6, double_4, -900.0, array[10], -900.0, flag ? "HT_net thay" : "HT_manh");
			for (int k = 0; k < array.Length; k++)
			{
				string string_2 = ((k != 0 && k != 10) ? "HT_manh" : "HT_net thay");
				tqleRIvjHUG(double_1, num6, array[k], 0.0, array[k], -900.0, string_2);
			}
			DEreRf9USFQ(BQIJnDZOFtP, double_1 + 1905.292 * VmbJnbN28Ds, num6 - 450.0 * VmbJnbN28Ds, oDWCnFeDXhwwOVk1Bnx7.BarMark, double_0 * 0.82);
			yqDeRPCBKgX(BQIJnDZOFtP, oDWCnFeDXhwwOVk1Bnx7, double_1, num6, VmbJnbN28Ds);
			RAbeRyOTXSG(double_1, num6, $"{oDWCnFeDXhwwOVk1Bnx7.DiameterMm}", 7905.292, -450.0, 220.0);
			RAbeRyOTXSG(double_1, num6, $"{oDWCnFeDXhwwOVk1Bnx7.LengthOneBarMm:0}", 9405.292, -450.0, 220.0);
			RAbeRyOTXSG(double_1, num6, $"{oDWCnFeDXhwwOVk1Bnx7.BeamQuantity}", 10905.292, -450.0, 220.0);
			RAbeRyOTXSG(double_1, num6, $"{oDWCnFeDXhwwOVk1Bnx7.CountPerBeam}", 11905.292, -450.0, 220.0);
			RAbeRyOTXSG(double_1, num6, $"{oDWCnFeDXhwwOVk1Bnx7.TotalCount}", 12905.292, -450.0, 220.0);
			RAbeRyOTXSG(double_1, num6, oDWCnFeDXhwwOVk1Bnx7.TotalLengthM.ToString("0.00", CultureInfo.InvariantCulture), 14405.292, -450.0, 220.0);
			RAbeRyOTXSG(double_1, num6, oDWCnFeDXhwwOVk1Bnx7.TotalWeightKg.ToString("0.00", CultureInfo.InvariantCulture), 16405.292, -450.0, 220.0);
			num6 -= num3;
		}
		double double_5 = -0.5 * (double)scheduleRows.Count * 900.0;
		RAbeRyOTXSG(double_1, num4, ilfscAebLjMWyAgdBfn7_0.BeamName, 702.646, double_5, 250.0, "HT_Name", 90.0);
		double num7 = scheduleRows.Sum((PolylineBeamBarScheduleItem x) => x.TotalLengthM);
		double num8 = scheduleRows.Sum((PolylineBeamBarScheduleItem x) => x.TotalWeightKg);
		tqleRIvjHUG(double_1, num6, array[0], -900.0, array[10], -900.0, "HT_net thay");
		tqleRIvjHUG(double_1, num6, array[0], 0.0, array[0], -900.0, "HT_net thay");
		tqleRIvjHUG(double_1, num6, array[8], 0.0, array[8], -900.0);
		tqleRIvjHUG(double_1, num6, array[9], 0.0, array[9], -900.0);
		tqleRIvjHUG(double_1, num6, array[10], 0.0, array[10], -900.0, "HT_net thay");
		RAbeRyOTXSG(double_1, num6, "TỔNG CỘNG KHỐI LƯỢNG THÉP DẦM", 0.5 * array[8], -450.0, 220.0, "HT_Name");
		RAbeRyOTXSG(double_1, num6, num7.ToString("0.00", CultureInfo.InvariantCulture), 14405.292, -450.0, 220.0, "HT_Name");
		RAbeRyOTXSG(double_1, num6, num8.ToString("0.00", CultureInfo.InvariantCulture), 16405.292, -450.0, 220.0, "HT_Name");
		double num9 = num6 - num3;
		polylineBeamDrawingPage_0.ViewBlockHandles.Add(new PolylineBeamBlockHitInfo
		{
			Kind = "BOM",
			CutIndex = -1,
			Title = "Bảng thống kê cốt thép",
			BoundsScene = new Rect(new Point(double_1, num9), new Point(double_1 + double_3, double_2))
		});
		void RAbeRyOTXSG(double num10, double num12, string text, double num11, double num13, double num14, string layer = "HT_text", double omusmaMeFcL = 0.0, bool bool_0 = false)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				BQIJnDZOFtP.Texts.Add(new SceneText
				{
					X = num10 + num11 * VmbJnbN28Ds,
					Y = num12 + num13 * VmbJnbN28Ds,
					Text = text,
					Height = num14 * VmbJnbN28Ds,
					Layer = layer,
					Align = "CENTER",
					omusmaMeFcL = omusmaMeFcL,
					Underline = bool_0
				});
			}
		}
		void tqleRIvjHUG(double num10, double num12, double num11, double num13, double num14, double num15, string layer = "HT_manh")
		{
			BQIJnDZOFtP.Lines.Add(new SceneLine
			{
				X1 = num10 + num11 * VmbJnbN28Ds,
				Y1 = num12 + num13 * VmbJnbN28Ds,
				X2 = num10 + num14 * VmbJnbN28Ds,
				Y2 = num12 + num15 * VmbJnbN28Ds,
				Layer = layer,
				Symbol = true
			});
		}
	}

	private static void yqDeRPCBKgX(DrawingScene drawingScene_0, PolylineBeamBarScheduleItem polylineBeamBarScheduleItem_0, double double_0, double double_1, double double_2)
	{
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		if (!polylineBeamBarScheduleItem_0.IsStirrup)
		{
			if (polylineBeamBarScheduleItem_0.ShapePoints == null || polylineBeamBarScheduleItem_0.ShapePoints.Count < 2)
			{
				return;
			}
			if (polylineBeamBarScheduleItem_0.ShapePoints.Count != 2 || !(Math.Abs(polylineBeamBarScheduleItem_0.ShapePoints[1].Y - polylineBeamBarScheduleItem_0.ShapePoints[0].Y) < 5.0))
			{
				double num = polylineBeamBarScheduleItem_0.ShapePoints.Min((DamGayKhuc2DVec2 p) => p.X);
				double num2 = polylineBeamBarScheduleItem_0.ShapePoints.Max((DamGayKhuc2DVec2 p) => p.X);
				double num3 = polylineBeamBarScheduleItem_0.ShapePoints.Min((DamGayKhuc2DVec2 p) => p.Y);
				double num4 = polylineBeamBarScheduleItem_0.ShapePoints.Max((DamGayKhuc2DVec2 p) => p.Y);
				double num5 = Math.Max(150.0, num2 - num);
				double num6 = Math.Max(100.0, num4 - num3);
				double num7 = 440.0;
				double num8 = 3100.0 / num5;
				double num9 = num7 / num6;
				double num10 = 4905.292;
				double num11 = -490.0;
				List<DamGayKhuc2DVec2> list = new List<DamGayKhuc2DVec2>(polylineBeamBarScheduleItem_0.ShapePoints.Count);
				ScenePolyline scenePolyline = new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					JSxsmINC5fp = "SOLID",
					Symbol = true
				};
				foreach (DamGayKhuc2DVec2 shapePoint in polylineBeamBarScheduleItem_0.ShapePoints)
				{
					double num12 = num10 + (shapePoint.X - 0.5 * (num + num2)) * num8;
					double num13 = num11 + (shapePoint.Y - 0.5 * (num3 + num4)) * num9;
					list.Add(new DamGayKhuc2DVec2(num12, num13));
					scenePolyline.gl8sm2foyLO.Add(new Point(double_0 + num12 * double_2, double_1 + num13 * double_2));
				}
				drawingScene_0.Polys.Add(scenePolyline);
				int num14 = list.Count - 1;
				for (int num15 = 0; num15 < num14; num15++)
				{
					double num16 = ((polylineBeamBarScheduleItem_0.SegmentLengthsMm != null && num15 < polylineBeamBarScheduleItem_0.SegmentLengthsMm.Count) ? polylineBeamBarScheduleItem_0.SegmentLengthsMm[num15] : polylineBeamBarScheduleItem_0.ShapePoints[num15].QXyeJ3dOjwH(polylineBeamBarScheduleItem_0.ShapePoints[num15 + 1]));
					if (!(num16 >= 1.0))
					{
						continue;
					}
					string string_ = $"{num16:0}";
					DamGayKhuc2DVec2 damGayKhuc2DVec22 = list[num15];
					DamGayKhuc2DVec2 damGayKhuc2DVec23 = list[num15 + 1];
					double num17 = damGayKhuc2DVec23.X - damGayKhuc2DVec22.X;
					double num18 = damGayKhuc2DVec23.Y - damGayKhuc2DVec22.Y;
					double num19 = Math.Sqrt(num17 * num17 + num18 * num18);
					if (num19 < 0.001)
					{
						continue;
					}
					double num20 = 0.5 * (damGayKhuc2DVec22.X + damGayKhuc2DVec23.X);
					double num21 = 0.5 * (damGayKhuc2DVec22.Y + damGayKhuc2DVec23.Y);
					if (Math.Abs(num17) > 0.25 * Math.Abs(num18))
					{
						double num22 = num17 / num19;
						double num23 = num18 / num19;
						if (!(num22 >= 0.0))
						{
							num22 = 0.0 - num22;
							num23 = 0.0 - num23;
						}
						double num24 = 0.0 - num23;
						double num25 = num22;
						double double_3 = Math.Atan2(num23, num22) * 180.0 / Math.PI;
						double num26 = 165.0;
						double double_4 = num20 + num24 * num26;
						double double_5 = num21 + num25 * num26;
						dgweRWxFm5Z(string_, double_4, double_5, 160.0, double_3);
					}
					else
					{
						double num27 = ((num20 > num10) ? 1.0 : (-1.0));
						double double_6 = num20 + num27 * 285.0;
						double double_7 = num21;
						dgweRWxFm5Z(string_, double_6, double_7, 160.0, 90.0);
					}
				}
			}
			else
			{
				bw9eRSPHhiY(3405.292, -630.0, 6405.292, -630.0);
				dgweRWxFm5Z((polylineBeamBarScheduleItem_0.SegmentLengthsMm == null || polylineBeamBarScheduleItem_0.SegmentLengthsMm.Count <= 0) ? $"{polylineBeamBarScheduleItem_0.LengthOneBarMm:0}" : $"{polylineBeamBarScheduleItem_0.SegmentLengthsMm[0]:0}", 4905.292, -400.0);
			}
		}
		else
		{
			double num28 = 3555.292;
			double num29 = 6255.292;
			double num30 = -660.0;
			double num31 = -240.0;
			double value = 0.41421356;
			ScenePolyline scenePolyline2 = new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = "HT_thep dai",
				Symbol = true,
				gl8sm2foyLO = new List<Point>
				{
					new Point(double_0 + 3610.292 * double_2, double_1 + num30 * double_2),
					new Point(double_0 + 6200.292 * double_2, double_1 + num30 * double_2),
					new Point(double_0 + num29 * double_2, double_1 + -605.0 * double_2),
					new Point(double_0 + num29 * double_2, double_1 + -295.0 * double_2),
					new Point(double_0 + 6200.292 * double_2, double_1 + num31 * double_2),
					new Point(double_0 + 3610.292 * double_2, double_1 + num31 * double_2),
					new Point(double_0 + num28 * double_2, double_1 + -295.0 * double_2),
					new Point(double_0 + num28 * double_2, double_1 + -605.0 * double_2)
				}
			};
			scenePolyline2.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(1, value));
			scenePolyline2.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(3, value));
			scenePolyline2.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(5, value));
			scenePolyline2.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(7, value));
			drawingScene_0.Polys.Add(scenePolyline2);
			bw9eRSPHhiY(6200.292, num31, 6025.292, -415.0, "HT_thep dai");
			bw9eRSPHhiY(num29, -295.0, 6080.292, -470.0, "HT_thep dai");
			string string_2 = $"{polylineBeamBarScheduleItem_0.StirrupWidthMm:0}";
			string string_3 = $"{polylineBeamBarScheduleItem_0.StirrupHeightMm:0}";
			string string_4 = $"{Math.Max(60.0, 10.0 * (double)polylineBeamBarScheduleItem_0.DiameterMm):0}";
			dgweRWxFm5Z(string_2, 4905.292, -125.0);
			dgweRWxFm5Z(string_2, 4905.292, -775.0);
			dgweRWxFm5Z(string_3, 3230.0, -450.0, 165.0, 90.0);
			dgweRWxFm5Z(string_3, 6580.0, -450.0, 165.0, 90.0);
			dgweRWxFm5Z(string_4, 5935.0, -315.0, 145.0, 45.0);
		}
		void bw9eRSPHhiY(double num32, double num33, double num34, double num35, string layer = "HT_thep chu")
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_0 + num32 * double_2,
				Y1 = double_1 + num33 * double_2,
				X2 = double_0 + num34 * double_2,
				Y2 = double_1 + num35 * double_2,
				Layer = layer,
				Symbol = true
			});
		}
		void dgweRWxFm5Z(string text, double num32, double num33, double num34 = 165.0, double omusmaMeFcL = 0.0)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				drawingScene_0.Texts.Add(new SceneText
				{
					X = double_0 + num32 * double_2,
					Y = double_1 + num33 * double_2,
					Text = text,
					Height = num34 * double_2,
					Layer = "HT_text",
					Align = "CENTER",
					omusmaMeFcL = omusmaMeFcL
				});
			}
		}
	}

	private static List<double> jm4eRR3Pi91(double double_0, double double_1, int int_0)
	{
		int num = Math.Max(1, int_0);
		List<double> list = new List<double>(num);
		if (num != 1)
		{
			for (int i = 0; i < num; i++)
			{
				list.Add(double_0 + (double_1 - double_0) * (double)i / ((double)num - 1.0));
			}
			return list;
		}
		list.Add(0.5 * (double_0 + double_1));
		return list;
	}

	private static List<double> AxoeRJWHfNZ(double double_0, double double_1, int int_0)
	{
		int num = Math.Max(1, int_0);
		return num switch
		{
			1 => new List<double> { 0.5 * (double_0 + double_1) }, 
			2 => new List<double> { double_0, double_1 }, 
			_ => jm4eRR3Pi91(double_0, double_1, num), 
		};
	}

	private static void oE6eRDtiXIG(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		double num = double_0 + double_2;
		double num2 = double_1 + double_3;
		double item = Math.Tan(Math.PI / 8.0);
		double item2 = Math.Tan(Math.PI * 3.0 / 16.0);
		double num3 = Math.Sqrt(0.5);
		double num4 = Math.Max(1.65 * double_5, Math.Min(double_2, double_3) * 0.22);
		double num5 = num - double_4;
		double num6 = num2 - double_4;
		Point item3 = new Point(num5 + double_4 * num3, num6 - double_4 * num3);
		Point item4 = new Point(item3.X - num4 * num3, item3.Y - num4 * num3);
		Point item5 = new Point(num5, num2);
		Point item6 = new Point(num, num6);
		Point item7 = new Point(num5 - double_4 * num3, num6 + double_4 * num3);
		Point item8 = new Point(item7.X - num4 * num3, item7.Y - num4 * num3);
		List<Point> list_ = new List<Point>
		{
			item4,
			item3,
			item5,
			new Point(double_0 + double_4, num2),
			new Point(double_0, num2 - double_4),
			new Point(double_0, double_1 + double_4),
			new Point(double_0 + double_4, double_1),
			new Point(num - double_4, double_1),
			new Point(num, double_1 + double_4),
			item6,
			item7,
			item8
		};
		List<double> list_2 = new List<double>
		{
			0.0, item2, 0.0, item, 0.0, item, 0.0, item, 0.0, item2,
			0.0, 0.0
		};
		ScenePolyline item9 = new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = "HT_thep dai",
			gl8sm2foyLO = eI7eRbwEQDC(list_, list_2, bool_0: false)
		};
		drawingScene_0.Polys.Add(item9);
	}

	private static List<Point> eI7eRbwEQDC(List<Point> list_0, List<double> list_1, bool bool_0, int int_0 = 8)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count < 2 || list_1 == null || list_1.Count != list_0.Count)
		{
			if (list_0 != null)
			{
				return new List<Point>(list_0);
			}
			return new List<Point>();
		}
		List<Point> list = new List<Point>(list_0.Count * 3);
		int count = list_0.Count;
		int num = ((!bool_0) ? (count - 1) : count);
		for (int i = 0; i < num; i++)
		{
			Point item = list_0[i];
			Point val = list_0[(i + 1) % count];
			list.Add(item);
			double num2 = list_1[i];
			if (Math.Abs(num2) <= 0.0001)
			{
				continue;
			}
			double num3 = val.X - item.X;
			double num4 = val.Y - item.Y;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 > 1E-06)
			{
				double num6 = 4.0 * Math.Atan(num2);
				double num7 = num5 / (2.0 * Math.Sin(Math.Abs(num6) * 0.5));
				double num8 = num7 * Math.Cos(num6 * 0.5);
				double num9 = 0.5 * (item.X + val.X);
				double num10 = 0.5 * (item.Y + val.Y);
				double num11 = ((num2 < 0.0) ? (-1.0) : 1.0);
				double num12 = (0.0 - num4) / num5 * num11;
				double num13 = num3 / num5 * num11;
				double num14 = num9 + num12 * num8;
				double num15 = num10 + num13 * num8;
				double num16 = Math.Atan2(item.Y - num15, item.X - num14);
				for (int j = 1; j < int_0; j++)
				{
					double num17 = num16 + num6 * (double)j / (double)int_0;
					list.Add(new Point(num14 + num7 * Math.Cos(num17), num15 + num7 * Math.Sin(num17)));
				}
			}
		}
		if (!bool_0 && count > 0)
		{
			list.Add(list_0[count - 1]);
		}
		return list;
	}

	private static void HXieRvkyWDr(DrawingScene drawingScene_0, PolylineBeamBarPath polylineBeamBarPath_0, Func<DamGayKhuc2DVec2, DamGayKhuc2DVec2> func_0, double double_0)
	{
		if (polylineBeamBarPath_0.Points2D != null && polylineBeamBarPath_0.Points2D.Count >= 2)
		{
			double num = 1.05 * double_0;
			double num2 = Math.Sqrt(0.5);
			DamGayKhuc2DVec2 damGayKhuc2DVec22 = func_0(polylineBeamBarPath_0.Points2D[0]);
			DamGayKhuc2DVec2 damGayKhuc2DVec23 = func_0(polylineBeamBarPath_0.Points2D[1]);
			if (!(Math.Abs(damGayKhuc2DVec23.X - damGayKhuc2DVec22.X) <= 1.5 * double_0))
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec24 = (damGayKhuc2DVec23 - damGayKhuc2DVec22).V10eJTTfZ6g();
				DamGayKhuc2DVec2 damGayKhuc2DVec25 = ((!polylineBeamBarPath_0.IsTop) ? new DamGayKhuc2DVec2(0.0 - damGayKhuc2DVec24.Y, damGayKhuc2DVec24.X) : new DamGayKhuc2DVec2(damGayKhuc2DVec24.Y, 0.0 - damGayKhuc2DVec24.X));
				DamGayKhuc2DVec2 b = damGayKhuc2DVec22 + num * (num2 * damGayKhuc2DVec24 + num2 * damGayKhuc2DVec25);
				AddLine(drawingScene_0, damGayKhuc2DVec22, b, "HT_thep chu", "SOLID", symbol: true);
			}
			int num3 = polylineBeamBarPath_0.Points2D.Count - 1;
			DamGayKhuc2DVec2 damGayKhuc2DVec26 = func_0(polylineBeamBarPath_0.Points2D[num3 - 1]);
			DamGayKhuc2DVec2 damGayKhuc2DVec27 = func_0(polylineBeamBarPath_0.Points2D[num3]);
			if (Math.Abs(damGayKhuc2DVec27.X - damGayKhuc2DVec26.X) > 1.5 * double_0)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec28 = (damGayKhuc2DVec27 - damGayKhuc2DVec26).V10eJTTfZ6g();
				DamGayKhuc2DVec2 damGayKhuc2DVec29 = ((!polylineBeamBarPath_0.IsTop) ? new DamGayKhuc2DVec2(0.0 - damGayKhuc2DVec28.Y, damGayKhuc2DVec28.X) : new DamGayKhuc2DVec2(damGayKhuc2DVec28.Y, 0.0 - damGayKhuc2DVec28.X));
				DamGayKhuc2DVec2 b2 = damGayKhuc2DVec27 + num * ((0.0 - num2) * damGayKhuc2DVec28 + num2 * damGayKhuc2DVec29);
				AddLine(drawingScene_0, damGayKhuc2DVec27, b2, "HT_thep chu", "SOLID", symbol: true);
			}
		}
	}

	private static void OojeRB1VEHF(DrawingScene drawingScene_0, double double_0, double double_1, double double_2)
	{
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_0 - double_2,
			Y1 = double_1 - double_2,
			X2 = double_0 + double_2,
			Y2 = double_1 + double_2,
			Layer = "HT_dim",
			Symbol = true
		});
	}

	private static void KnWeRGT2gnk(DrawingScene drawingScene_0, List<double> list_0, double double_0, double double_1, double double_2, double double_3, string string_0, int int_0, double double_4)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		double double_5 = 0.34 * double_4;
		foreach (double item in list_0)
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = item,
				Y1 = double_0,
				X2 = item,
				Y2 = double_1,
				Layer = "HT_dim",
				Symbol = true
			});
			OojeRB1VEHF(drawingScene_0, item, double_0, double_5);
		}
		double x = list_0.Min();
		double height = 2.0 * double_4;
		double num = double_2 + double_3;
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_1,
			X2 = num,
			Y2 = double_1,
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_2 + 0.5 * double_3,
			Y = double_1 + 1.25 * double_4,
			Text = string_0,
			Height = height,
			Layer = "HT_text",
			Align = "CENTER"
		});
		if (int_0 > 0)
		{
			double num2 = 1.65 * double_4;
			DEreRf9USFQ(drawingScene_0, num + num2, double_1, int_0, double_4);
		}
	}

	private static void ynQeRh07tU0(DrawingScene drawingScene_0, List<double> list_0, double double_0, double double_1, double double_2, string string_0, int int_0, double double_3)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		double double_4 = 0.34 * double_3;
		foreach (double item in list_0)
		{
			OojeRB1VEHF(drawingScene_0, item, double_0, double_4);
		}
		double x = list_0.Min();
		double height = 2.0 * double_3;
		double num = double_1 + double_2;
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_0,
			X2 = num,
			Y2 = double_0,
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_1 + 0.5 * double_2,
			Y = double_0 + 1.25 * double_3,
			Text = string_0,
			Height = height,
			Layer = "HT_text",
			Align = "CENTER"
		});
		if (int_0 > 0)
		{
			double num2 = 1.65 * double_3;
			DEreRf9USFQ(drawingScene_0, num + num2, double_0, int_0, double_3);
		}
	}

	private static void wkaeRwV8RbU(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, string string_0, int int_0, double double_4)
	{
		OojeRB1VEHF(drawingScene_0, double_0, double_1, 0.34 * double_4);
		double height = 2.0 * double_4;
		double num = double_2 + double_3;
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_0,
			Y1 = double_1,
			X2 = num,
			Y2 = double_1,
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_2 + 0.5 * double_3,
			Y = double_1 + 1.25 * double_4,
			Text = string_0,
			Height = height,
			Layer = "HT_text",
			Align = "CENTER"
		});
		if (int_0 > 0)
		{
			double num2 = 1.65 * double_4;
			DEreRf9USFQ(drawingScene_0, num + num2, double_1, int_0, double_4);
		}
	}

	private static void dVGeRQLB2K9(DrawingScene drawingScene_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1, DamGayKhuc2DVec2 damGayKhuc2DVec2_2, string string_0, double double_0)
	{
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = (damGayKhuc2DVec2_0 - damGayKhuc2DVec2_1).V10eJTTfZ6g();
		DamGayKhuc2DVec2 damGayKhuc2DVec23 = damGayKhuc2DVec2_2.V10eJTTfZ6g();
		DamGayKhuc2DVec2 damGayKhuc2DVec24 = damGayKhuc2DVec2_0 + 8.0 * double_0 * damGayKhuc2DVec22;
		DamGayKhuc2DVec2 damGayKhuc2DVec25 = damGayKhuc2DVec2_1 - 8.8 * double_0 * damGayKhuc2DVec22;
		AddLine(drawingScene_0, damGayKhuc2DVec25, damGayKhuc2DVec24, "HT_manh", "DASHED", symbol: true);
		DamGayKhuc2DVec2 damGayKhuc2DVec26 = -1.0 * damGayKhuc2DVec23;
		double num = 2.6 * double_0;
		DamGayKhuc2DVec2 damGayKhuc2DVec27 = damGayKhuc2DVec24 + num * damGayKhuc2DVec26;
		DamGayKhuc2DVec2 damGayKhuc2DVec28 = damGayKhuc2DVec25 + num * damGayKhuc2DVec26;
		AddLine(drawingScene_0, damGayKhuc2DVec24, damGayKhuc2DVec27, "HT_Name", "SOLID", symbol: true);
		AddLine(drawingScene_0, damGayKhuc2DVec25, damGayKhuc2DVec28, "HT_Name", "SOLID", symbol: true);
		oXaeR6Os2A6(drawingScene_0, damGayKhuc2DVec27, damGayKhuc2DVec26, damGayKhuc2DVec22, double_0);
		oXaeR6Os2A6(drawingScene_0, damGayKhuc2DVec28, damGayKhuc2DVec26, damGayKhuc2DVec22, double_0);
		double num2 = Math.Atan2(damGayKhuc2DVec23.Y, damGayKhuc2DVec23.X) * 180.0 / Math.PI;
		if (!(num2 <= 90.0))
		{
			num2 -= 180.0;
		}
		if (num2 < -90.0)
		{
			num2 += 180.0;
		}
		double height = 2.2 * double_0;
		DamGayKhuc2DVec2 damGayKhuc2DVec29 = damGayKhuc2DVec24 + 1.6 * double_0 * damGayKhuc2DVec22 - 1.2 * double_0 * damGayKhuc2DVec26;
		DamGayKhuc2DVec2 damGayKhuc2DVec210 = damGayKhuc2DVec25 - 1.6 * double_0 * damGayKhuc2DVec22 - 1.2 * double_0 * damGayKhuc2DVec26;
		drawingScene_0.Texts.Add(new SceneText
		{
			X = damGayKhuc2DVec29.X,
			Y = damGayKhuc2DVec29.Y,
			Text = string_0,
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER",
			omusmaMeFcL = num2
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = damGayKhuc2DVec210.X,
			Y = damGayKhuc2DVec210.Y,
			Text = string_0,
			Height = height,
			Layer = "HT_Name",
			Align = "CENTER",
			omusmaMeFcL = num2
		});
	}

	private static void oXaeR6Os2A6(DrawingScene drawingScene_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1, DamGayKhuc2DVec2 damGayKhuc2DVec2_2, double double_0)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.25 * double_0;
		double num2 = 0.45 * double_0;
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = damGayKhuc2DVec2_0 - num * damGayKhuc2DVec2_1;
		DamGayKhuc2DVec2 damGayKhuc2DVec23 = damGayKhuc2DVec22 + num2 * damGayKhuc2DVec2_2;
		DamGayKhuc2DVec2 damGayKhuc2DVec24 = damGayKhuc2DVec22 - num2 * damGayKhuc2DVec2_2;
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_Name",
			Symbol = true
		};
		scenePolyline.gl8sm2foyLO.Add(new Point(damGayKhuc2DVec2_0.X, damGayKhuc2DVec2_0.Y));
		scenePolyline.gl8sm2foyLO.Add(new Point(damGayKhuc2DVec23.X, damGayKhuc2DVec23.Y));
		scenePolyline.gl8sm2foyLO.Add(new Point(damGayKhuc2DVec24.X, damGayKhuc2DVec24.Y));
		drawingScene_0.Polys.Add(scenePolyline);
	}

	private static void AddLine(DrawingScene scene, DamGayKhuc2DVec2 a, DamGayKhuc2DVec2 b, string layer, string style = "SOLID", bool symbol = false)
	{
		if (a.QXyeJ3dOjwH(b) >= 0.001)
		{
			scene.Lines.Add(new SceneLine
			{
				X1 = a.X,
				Y1 = a.Y,
				X2 = b.X,
				Y2 = b.Y,
				Layer = layer,
				fswsmQdDQEI = style,
				Symbol = symbol
			});
		}
	}

	private static void c2heRrURa4U(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3, string string_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = string_0,
			JSxsmINC5fp = "SOLID"
		};
		scenePolyline.gl8sm2foyLO.Add(new Point(double_0, double_1));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_0 + double_2, double_1));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_0 + double_2, double_1 + double_3));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_0, double_1 + double_3));
		drawingScene_0.Polys.Add(scenePolyline);
	}

	private static void booeRXOr9o5(DrawingScene drawingScene_0, double double_0, double double_1, double double_2)
	{
		drawingScene_0.Circles.Add(new SceneCircle
		{
			CX = double_0,
			CY = double_1,
			R = double_2,
			Fill = "#FF453A",
			Layer = "HT_thep chu",
			Symbol = true
		});
	}

	private static void r3feR0p4Pxh(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, double double_3)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.5 * (double_0 + double_1);
		double num2 = 1.2 * double_3;
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = "HT_manh",
			Symbol = true
		};
		scenePolyline.gl8sm2foyLO.Add(new Point(double_0, double_2));
		scenePolyline.gl8sm2foyLO.Add(new Point(num - num2, double_2));
		scenePolyline.gl8sm2foyLO.Add(new Point(num - 0.4 * num2, double_2 + 1.3 * num2));
		scenePolyline.gl8sm2foyLO.Add(new Point(num + 0.4 * num2, double_2 - 1.3 * num2));
		scenePolyline.gl8sm2foyLO.Add(new Point(num + num2, double_2));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_1, double_2));
		drawingScene_0.Polys.Add(scenePolyline);
	}

	private static void M5geR2xI5Kj(DrawingScene drawingScene_0, double double_0, double double_1, double double_2, string string_0, double double_3, bool bool_0 = true)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.45 * double_3;
		double num2 = 0.85 * double_3;
		double num3 = 5.6 * double_3;
		double x = Math.Min(double_0, double_1 - 1.1 * double_3);
		double x2 = Math.Max(double_0, double_1 + 1.1 * double_3);
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_2,
			X2 = x2,
			Y2 = double_2,
			Layer = "HT_dim",
			Symbol = true
		});
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_dim",
			Symbol = true
		};
		scenePolyline.gl8sm2foyLO.Add(new Point(double_1, double_2));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_1 - num2, double_2 + num));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_1 + num2, double_2 + num));
		drawingScene_0.Polys.Add(scenePolyline);
		double x3 = (bool_0 ? (double_1 - num2) : (double_1 - num3));
		double x4 = ((!bool_0) ? (double_1 + num2) : (double_1 + num3));
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x3,
			Y1 = double_2 + num,
			X2 = x4,
			Y2 = double_2 + num,
			Layer = "HT_dim",
			Symbol = true
		});
		double x5 = (bool_0 ? (double_1 + 0.52 * num3) : (double_1 - 0.52 * num3));
		drawingScene_0.Texts.Add(new SceneText
		{
			X = x5,
			Y = double_2 + num + 0.95 * double_3,
			Text = string_0,
			Height = 1.65 * double_3,
			Layer = "HT_text",
			Align = "CENTER"
		});
	}

	private static void DEreRf9USFQ(DrawingScene drawingScene_0, double double_0, double double_1, int int_0, double double_2)
	{
		double r = 1.65 * double_2;
		drawingScene_0.Circles.Add(new SceneCircle
		{
			CX = double_0,
			CY = double_1,
			R = r,
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_0,
			Y = double_1,
			Text = int_0.ToString(CultureInfo.InvariantCulture),
			Height = 1.8 * double_2,
			Layer = "HT_Name",
			Align = "CENTER"
		});
	}

	internal static bool xPk4LUQmMHpgWPwg13As()
	{
		return I3pKoVQmlNhnehBK4O6x == null;
	}
}
