using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public static class PolylineBeamGeometryBuilder
{
	internal static object D3ynMDQxFPjvCJ1j2y64;

	public static PolylineBeamModel AtWePZwwK8w(PolylineBeamPresetType polylineBeamPresetType_0)
	{
		PolylineBeamModel polylineBeamModel = new PolylineBeamModel
		{
			CoverMm = 25.0,
			AnchorageFactorD = 40.0,
			EndHookFactorD = 12.0,
			TopMainCount = 2,
			TopMainDiameter = 18,
			BotMainCount = 2,
			BotMainDiameter = 18
		};
		switch (polylineBeamPresetType_0)
		{
		default:
			polylineBeamModel.BeamName = "DX1";
			polylineBeamModel.StartElevationMm = 0.0;
			polylineBeamModel.TopMainDiameter = 20;
			polylineBeamModel.BotMainDiameter = 20;
			polylineBeamModel.DefaultTopAddDiameter = 20;
			polylineBeamModel.DefaultBotAddDiameter = 20;
			polylineBeamModel.EnableSideRebar = true;
			polylineBeamModel.Segments.Add(new PolylineBeamSegment
			{
				Index = 1,
				HorizontalLengthMm = 4500.0,
				ElevationDeltaMm = 1350.0,
				WidthMm = 220.0,
				HeightMm = 450.0,
				SpacingSupportMm = 100.0,
				SpacingMidMm = 200.0,
				BotAddCount = 2,
				BotAddDiameter = 20,
				SideBarCount = 2,
				SideBarDiameter = 12
			});
			polylineBeamModel.Nodes.Add(new PolylineBeamNode
			{
				NodeIndex = 0,
				NodeName = "A",
				SupportKind = PolylineBeamSupportKind.Column,
				SupportWidthMm = 300.0,
				SupportHeightBelowMm = 750.0,
				TopAddCount = 2,
				TopAddDiameter = 20
			});
			polylineBeamModel.Nodes.Add(new PolylineBeamNode
			{
				NodeIndex = 1,
				NodeName = "B",
				SupportKind = PolylineBeamSupportKind.Column,
				SupportWidthMm = 300.0,
				SupportHeightBelowMm = 750.0,
				TopAddCount = 2,
				TopAddDiameter = 20
			});
			break;
		case PolylineBeamPresetType.ApexRoofBeam:
			polylineBeamModel.BeamName = "DM-MAI1";
			polylineBeamModel.StartElevationMm = 3600.0;
			polylineBeamModel.Segments.Add(new PolylineBeamSegment
			{
				Index = 1,
				HorizontalLengthMm = 3600.0,
				ElevationDeltaMm = 1200.0,
				WidthMm = 220.0,
				HeightMm = 400.0,
				StirrupDiameter = 8,
				StirrupLegs = 2,
				StirrupMode = PolylineBeamStirrupMode.ThreeZone,
				SpacingSupportMm = 100.0,
				SpacingMidMm = 200.0,
				BotAddCount = 2,
				BotAddDiameter = 18
			});
			polylineBeamModel.Segments.Add(new PolylineBeamSegment
			{
				Index = 2,
				HorizontalLengthMm = 3600.0,
				ElevationDeltaMm = -1200.0,
				WidthMm = 220.0,
				HeightMm = 400.0,
				StirrupDiameter = 8,
				StirrupLegs = 2,
				StirrupMode = PolylineBeamStirrupMode.ThreeZone,
				SpacingSupportMm = 100.0,
				SpacingMidMm = 200.0,
				BotAddCount = 2,
				BotAddDiameter = 18
			});
			polylineBeamModel.Nodes.Add(new PolylineBeamNode
			{
				NodeIndex = 0,
				NodeName = "A",
				SupportKind = PolylineBeamSupportKind.Column,
				SupportWidthMm = 250.0,
				SupportHeightBelowMm = 700.0,
				TopAddCount = 2,
				TopAddDiameter = 18
			});
			polylineBeamModel.Nodes.Add(new PolylineBeamNode
			{
				NodeIndex = 1,
				NodeName = "B (Đỉnh)",
				SupportKind = PolylineBeamSupportKind.Column,
				SupportWidthMm = 250.0,
				SupportHeightBelowMm = 900.0,
				TopNodeRule = KinkNodeRule.AutoTcvn,
				BottomNodeRule = KinkNodeRule.AutoTcvn,
				TopAddCount = 2,
				TopAddDiameter = 18
			});
			polylineBeamModel.Nodes.Add(new PolylineBeamNode
			{
				NodeIndex = 2,
				NodeName = "C",
				SupportKind = PolylineBeamSupportKind.Column,
				SupportWidthMm = 250.0,
				SupportHeightBelowMm = 700.0,
				TopAddCount = 2,
				TopAddDiameter = 18
			});
			break;
		case PolylineBeamPresetType.StairZBeam:
			polylineBeamModel.BeamName = "DT-THANG1";
			polylineBeamModel.StartElevationMm = 0.0;
			polylineBeamModel.TopMainDiameter = 16;
			polylineBeamModel.BotMainDiameter = 16;
			polylineBeamModel.Segments.Add(new PolylineBeamSegment
			{
				Index = 1,
				HorizontalLengthMm = 1400.0,
				ElevationDeltaMm = 0.0,
				WidthMm = 200.0,
				HeightMm = 300.0,
				StirrupDiameter = 8,
				StirrupLegs = 2,
				StirrupMode = PolylineBeamStirrupMode.Uniform,
				SpacingSupportMm = 120.0,
				SpacingMidMm = 150.0,
				BotAddCount = 0,
				BotAddDiameter = 16
			});
			polylineBeamModel.Segments.Add(new PolylineBeamSegment
			{
				Index = 2,
				HorizontalLengthMm = 2700.0,
				ElevationDeltaMm = 1800.0,
				WidthMm = 200.0,
				HeightMm = 300.0,
				StirrupDiameter = 8,
				StirrupLegs = 2,
				StirrupMode = PolylineBeamStirrupMode.ThreeZone,
				SpacingSupportMm = 100.0,
				SpacingMidMm = 150.0,
				BotAddCount = 2,
				BotAddDiameter = 16
			});
			polylineBeamModel.Segments.Add(new PolylineBeamSegment
			{
				Index = 3,
				HorizontalLengthMm = 1400.0,
				ElevationDeltaMm = 0.0,
				WidthMm = 200.0,
				HeightMm = 300.0,
				StirrupDiameter = 8,
				StirrupLegs = 2,
				StirrupMode = PolylineBeamStirrupMode.Uniform,
				SpacingSupportMm = 120.0,
				SpacingMidMm = 150.0,
				BotAddCount = 0,
				BotAddDiameter = 16
			});
			polylineBeamModel.Nodes.Add(new PolylineBeamNode
			{
				NodeIndex = 0,
				NodeName = "G1",
				SupportKind = PolylineBeamSupportKind.Beam,
				SupportWidthMm = 220.0,
				SupportHeightBelowMm = 450.0,
				TopAddCount = 2,
				TopAddDiameter = 16
			});
			polylineBeamModel.Nodes.Add(new PolylineBeamNode
			{
				NodeIndex = 1,
				NodeName = "N1 (Chân)",
				SupportKind = PolylineBeamSupportKind.FreeKnee,
				SupportWidthMm = 0.0,
				SupportHeightBelowMm = 350.0,
				TopNodeRule = KinkNodeRule.AutoTcvn,
				BottomNodeRule = KinkNodeRule.AutoTcvn,
				TopAddCount = 0,
				TopAddDiameter = 16
			});
			polylineBeamModel.Nodes.Add(new PolylineBeamNode
			{
				NodeIndex = 2,
				NodeName = "N2 (Đỉnh)",
				SupportKind = PolylineBeamSupportKind.FreeKnee,
				SupportWidthMm = 0.0,
				SupportHeightBelowMm = 350.0,
				TopNodeRule = KinkNodeRule.AutoTcvn,
				BottomNodeRule = KinkNodeRule.AutoTcvn,
				TopAddCount = 0,
				TopAddDiameter = 16
			});
			polylineBeamModel.Nodes.Add(new PolylineBeamNode
			{
				NodeIndex = 3,
				NodeName = "G2",
				SupportKind = PolylineBeamSupportKind.Beam,
				SupportWidthMm = 220.0,
				SupportHeightBelowMm = 450.0,
				TopAddCount = 2,
				TopAddDiameter = 16
			});
			break;
		case PolylineBeamPresetType.MultiSlopeRoofBeam:
		{
			polylineBeamModel.BeamName = "DM-GAY4";
			polylineBeamModel.StartElevationMm = 3600.0;
			polylineBeamModel.Segments.Add(new PolylineBeamSegment
			{
				Index = 1,
				HorizontalLengthMm = 1800.0,
				ElevationDeltaMm = 0.0,
				WidthMm = 220.0,
				HeightMm = 400.0,
				SpacingSupportMm = 100.0,
				SpacingMidMm = 200.0,
				BotAddCount = 0
			});
			polylineBeamModel.Segments.Add(new PolylineBeamSegment
			{
				Index = 2,
				HorizontalLengthMm = 2800.0,
				ElevationDeltaMm = 1050.0,
				WidthMm = 220.0,
				HeightMm = 400.0,
				SpacingSupportMm = 100.0,
				SpacingMidMm = 200.0,
				BotAddCount = 2,
				BotAddDiameter = 18
			});
			polylineBeamModel.Segments.Add(new PolylineBeamSegment
			{
				Index = 3,
				HorizontalLengthMm = 2000.0,
				ElevationDeltaMm = 0.0,
				WidthMm = 220.0,
				HeightMm = 400.0,
				SpacingSupportMm = 100.0,
				SpacingMidMm = 200.0,
				BotAddCount = 2,
				BotAddDiameter = 18
			});
			polylineBeamModel.Segments.Add(new PolylineBeamSegment
			{
				Index = 4,
				HorizontalLengthMm = 2800.0,
				ElevationDeltaMm = -1050.0,
				WidthMm = 220.0,
				HeightMm = 400.0,
				SpacingSupportMm = 100.0,
				SpacingMidMm = 200.0,
				BotAddCount = 0
			});
			string[] array = new string[5] { "A", "B", "C", "D", "E" };
			for (int i = 0; i < 5; i++)
			{
				polylineBeamModel.Nodes.Add(new PolylineBeamNode
				{
					NodeIndex = i,
					NodeName = array[i],
					SupportKind = ((i != 0 && i != 1 && i != 3 && i != 4) ? PolylineBeamSupportKind.FreeKnee : PolylineBeamSupportKind.Column),
					SupportWidthMm = ((i != 2) ? 250 : 0),
					SupportHeightBelowMm = 700.0,
					TopAddCount = ((i != 2) ? 2 : 0),
					TopAddDiameter = 18
				});
			}
			break;
		}
		}
		polylineBeamModel.DefaultTopAddDiameter = polylineBeamModel.TopMainDiameter;
		polylineBeamModel.DefaultBotAddDiameter = polylineBeamModel.BotMainDiameter;
		polylineBeamModel.lOWebxjvO6B();
		return polylineBeamModel;
	}

	public static PolylineBeamContour YHIePPVXiLl(PolylineBeamModel ilfscAebLjMWyAgdBfn7_0)
	{
		PolylineBeamContour polylineBeamContour = new PolylineBeamContour();
		if (ilfscAebLjMWyAgdBfn7_0 == null || ilfscAebLjMWyAgdBfn7_0.Segments == null || ilfscAebLjMWyAgdBfn7_0.Segments.Count == 0)
		{
			return polylineBeamContour;
		}
		ilfscAebLjMWyAgdBfn7_0.eMxebjv1Q59();
		int count = ilfscAebLjMWyAgdBfn7_0.Segments.Count;
		int num = count + 1;
		double double_ = 0.0;
		double startElevationMm = ilfscAebLjMWyAgdBfn7_0.StartElevationMm;
		polylineBeamContour.SpineNodes.Add(new DamGayKhuc2DVec2(double_, startElevationMm));
		for (int i = 0; i < count; i++)
		{
			PolylineBeamSegment polylineBeamSegment2 = ilfscAebLjMWyAgdBfn7_0.Segments[i];
			double num2 = Math.Max(0.0, polylineBeamSegment2.HorizontalLengthMm);
			double elevationDeltaMm = polylineBeamSegment2.ElevationDeltaMm;
			if (!(num2 >= 5.0) && Math.Abs(elevationDeltaMm) < 5.0)
			{
				num2 = 100.0;
			}
			DamGayKhuc2DVec2 damGayKhuc2DVec22 = polylineBeamContour.SpineNodes[i];
			DamGayKhuc2DVec2 damGayKhuc2DVec23 = new DamGayKhuc2DVec2(damGayKhuc2DVec22.X + num2, damGayKhuc2DVec22.Y + elevationDeltaMm);
			polylineBeamContour.SpineNodes.Add(damGayKhuc2DVec23);
			DamGayKhuc2DVec2 item = (damGayKhuc2DVec23 - damGayKhuc2DVec22).V10eJTTfZ6g();
			DamGayKhuc2DVec2 item2 = new DamGayKhuc2DVec2(item.Y, 0.0 - item.X);
			polylineBeamContour.SegmentDirVectors.Add(item);
			polylineBeamContour.SegmentDownNormals.Add(item2);
		}
		for (int j = 0; j < num; j++)
		{
			if (j != 0 && j != num - 1)
			{
				double num3 = Math.Atan2(polylineBeamContour.SegmentDirVectors[j - 1].Y, polylineBeamContour.SegmentDirVectors[j - 1].X) * 180.0 / Math.PI;
				double num4 = Math.Atan2(polylineBeamContour.SegmentDirVectors[j].Y, polylineBeamContour.SegmentDirVectors[j].X) * 180.0 / Math.PI - num3;
				polylineBeamContour.NodeTurnAnglesDeg.Add(num4);
				polylineBeamContour.IsTopConcave.Add(num4 > 1.0);
				polylineBeamContour.IsBotConcave.Add(num4 < -1.0);
			}
			else
			{
				polylineBeamContour.NodeTurnAnglesDeg.Add(0.0);
				polylineBeamContour.IsTopConcave.Add(item: false);
				polylineBeamContour.IsBotConcave.Add(item: false);
			}
		}
		double DpEJnlXml06 = Math.Max(15.0, ilfscAebLjMWyAgdBfn7_0.CoverMm);
		double NZbJnigTeD0 = DpEJnlXml06 + 8.0 + 0.5 * (double)ilfscAebLjMWyAgdBfn7_0.TopMainDiameter;
		double EbnJnex3Bw0 = NZbJnigTeD0 + Math.Max(28.0, (double)ilfscAebLjMWyAgdBfn7_0.TopMainDiameter + 12.0);
		polylineBeamContour.TopContourPts = KeJePR1oZCr(ilfscAebLjMWyAgdBfn7_0, polylineBeamContour, (int num7) => 0.0, bool_0: true);
		polylineBeamContour.BotContourPts = KeJePR1oZCr(ilfscAebLjMWyAgdBfn7_0, polylineBeamContour, (int index) => ilfscAebLjMWyAgdBfn7_0.Segments[index].HeightMm, bool_0: true);
		polylineBeamContour.TopRebarLinePts = KeJePR1oZCr(ilfscAebLjMWyAgdBfn7_0, polylineBeamContour, (int num7) => NZbJnigTeD0, bool_0: false);
		polylineBeamContour.TopRebarLayer2Pts = KeJePR1oZCr(ilfscAebLjMWyAgdBfn7_0, polylineBeamContour, (int num7) => EbnJnex3Bw0, bool_0: false, 14.0);
		polylineBeamContour.BotRebarLinePts = KeJePR1oZCr(ilfscAebLjMWyAgdBfn7_0, polylineBeamContour, (int index) => Math.Max(NZbJnigTeD0 + 40.0, ilfscAebLjMWyAgdBfn7_0.Segments[index].HeightMm - (DpEJnlXml06 + 8.0 + 0.5 * (double)ilfscAebLjMWyAgdBfn7_0.BotMainDiameter)), bool_0: false, 28.0);
		polylineBeamContour.BotRebarLayer2Pts = KeJePR1oZCr(ilfscAebLjMWyAgdBfn7_0, polylineBeamContour, (int index) => Math.Max(EbnJnex3Bw0 + 40.0, ilfscAebLjMWyAgdBfn7_0.Segments[index].HeightMm - (DpEJnlXml06 + 8.0 + 0.5 * (double)ilfscAebLjMWyAgdBfn7_0.BotMainDiameter) - Math.Max(28.0, (double)ilfscAebLjMWyAgdBfn7_0.BotMainDiameter + 12.0)), bool_0: false, 42.0);
		FsYePQ0xYni(ilfscAebLjMWyAgdBfn7_0, polylineBeamContour);
		ChZePvj9I4Y(ilfscAebLjMWyAgdBfn7_0, polylineBeamContour);
		List<DamGayKhuc2DVec2> list = new List<DamGayKhuc2DVec2>();
		list.AddRange(polylineBeamContour.TopContourPts);
		list.AddRange(polylineBeamContour.BotContourPts);
		for (int num5 = 0; num5 < num; num5++)
		{
			PolylineBeamNode polylineBeamNode2 = ilfscAebLjMWyAgdBfn7_0.Nodes[num5];
			if (polylineBeamNode2.HasSupport)
			{
				double effectiveSupportWidthMm = polylineBeamNode2.EffectiveSupportWidthMm;
				if (polylineBeamNode2.HasLowerSupport)
				{
					list.Add(new DamGayKhuc2DVec2(polylineBeamContour.SpineNodes[num5].X - effectiveSupportWidthMm * 0.5, polylineBeamContour.BotContourPts[num5].Y - Math.Max(350.0, polylineBeamNode2.SupportHeightBelowMm)));
				}
				if (polylineBeamNode2.HasUpperSupport)
				{
					double num6 = ((polylineBeamNode2.SupportKind != PolylineBeamSupportKind.BeamAbove) ? Math.Max(450.0, polylineBeamNode2.SupportHeightAboveMm) : Math.Max(300.0, polylineBeamNode2.SupportHeightAboveMm));
					list.Add(new DamGayKhuc2DVec2(polylineBeamContour.SpineNodes[num5].X + effectiveSupportWidthMm * 0.5, polylineBeamContour.TopContourPts[num5].Y + num6));
				}
			}
		}
		if (list.Count > 0)
		{
			polylineBeamContour.MinX = list.Min((DamGayKhuc2DVec2 p) => p.X);
			polylineBeamContour.MaxX = list.Max((DamGayKhuc2DVec2 p) => p.X);
			polylineBeamContour.MinY = list.Min((DamGayKhuc2DVec2 p) => p.Y);
			polylineBeamContour.MaxY = list.Max((DamGayKhuc2DVec2 p) => p.Y);
		}
		return polylineBeamContour;
	}

	private static List<DamGayKhuc2DVec2> KeJePR1oZCr(PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, Func<int, double> func_0, bool bool_0, double double_0 = 0.0)
	{
		int count = ilfscAebLjMWyAgdBfn7_0.Segments.Count;
		int num = count + 1;
		List<DamGayKhuc2DVec2> list = new List<DamGayKhuc2DVec2>(num);
		for (int i = 0; i < num; i++)
		{
			if (i != 0)
			{
				if (i != num - 1)
				{
					double num2 = func_0(i - 1);
					double num3 = func_0(i);
					DamGayKhuc2DVec2 pkroWreJN4ddHaeVfuwU_ = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[i] + num2 * mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[i - 1];
					DamGayKhuc2DVec2 damGayKhuc2DVec2_2 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[i - 1];
					DamGayKhuc2DVec2 damGayKhuc2DVec2_3 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[i] + num3 * mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[i];
					DamGayKhuc2DVec2 damGayKhuc2DVec2_4 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[i];
					list.Add(hJ3ePDYJIxO(pkroWreJN4ddHaeVfuwU_, damGayKhuc2DVec2_2, damGayKhuc2DVec2_3, damGayKhuc2DVec2_4, mkMtV9eDO7Y2053Mysc3_0.SpineNodes[i].X));
				}
				else
				{
					int num4 = count - 1;
					double num5 = func_0(num4);
					DamGayKhuc2DVec2 damGayKhuc2DVec2_5 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num4] + num5 * mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[num4];
					DamGayKhuc2DVec2 damGayKhuc2DVec2_6 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[num4];
					PolylineBeamNode polylineBeamNode2 = ilfscAebLjMWyAgdBfn7_0.Nodes[num - 1];
					double num6 = ((!polylineBeamNode2.HasSupport) ? 0.0 : (0.5 * polylineBeamNode2.EffectiveSupportWidthMm));
					double num7 = ((!bool_0) ? Math.Max(0.0 - double_0, num6 - ilfscAebLjMWyAgdBfn7_0.CoverMm - double_0) : num6);
					double double_1 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num - 1].X + num7;
					list.Add(apYePJyjxdG(damGayKhuc2DVec2_5, damGayKhuc2DVec2_6, double_1));
				}
			}
			else
			{
				double num8 = func_0(0);
				DamGayKhuc2DVec2 damGayKhuc2DVec2_7 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[0] + num8 * mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[0];
				DamGayKhuc2DVec2 damGayKhuc2DVec2_8 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[0];
				PolylineBeamNode polylineBeamNode3 = ilfscAebLjMWyAgdBfn7_0.Nodes[0];
				double num9 = ((!polylineBeamNode3.HasSupport) ? 0.0 : (0.5 * polylineBeamNode3.EffectiveSupportWidthMm));
				double num10 = ((!bool_0) ? Math.Max(0.0 - double_0, num9 - ilfscAebLjMWyAgdBfn7_0.CoverMm - double_0) : num9);
				double double_2 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[0].X - num10;
				list.Add(apYePJyjxdG(damGayKhuc2DVec2_7, damGayKhuc2DVec2_8, double_2));
			}
		}
		for (int j = 1; j + 1 < count; j++)
		{
			if (!(ilfscAebLjMWyAgdBfn7_0.Segments[j].HorizontalLengthMm >= 50.0) && list[j].QXyeJ3dOjwH(list[j + 1]) < 80.0)
			{
				double num11 = func_0(j - 1);
				double num12 = func_0(j + 1);
				DamGayKhuc2DVec2 damGayKhuc2DVec2_9 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[j] + num11 * mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[j - 1];
				DamGayKhuc2DVec2 damGayKhuc2DVec2_10 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[j - 1];
				DamGayKhuc2DVec2 damGayKhuc2DVec2_11 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[j + 1] + num12 * mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[j + 1];
				DamGayKhuc2DVec2 damGayKhuc2DVec2_12 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[j + 1];
				DamGayKhuc2DVec2 value = (list[j] = hJ3ePDYJIxO(damGayKhuc2DVec2_9, damGayKhuc2DVec2_10, damGayKhuc2DVec2_11, damGayKhuc2DVec2_12, mkMtV9eDO7Y2053Mysc3_0.SpineNodes[j].X));
				list[j + 1] = value;
			}
		}
		return list;
	}

	public static DamGayKhuc2DVec2 apYePJyjxdG(DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1, double double_0)
	{
		if (Math.Abs(damGayKhuc2DVec2_1.X) >= 1E-06)
		{
			double num = (double_0 - damGayKhuc2DVec2_0.X) / damGayKhuc2DVec2_1.X;
			return new DamGayKhuc2DVec2(double_0, damGayKhuc2DVec2_0.Y + num * damGayKhuc2DVec2_1.Y);
		}
		return new DamGayKhuc2DVec2(double_0, damGayKhuc2DVec2_0.Y);
	}

	public static DamGayKhuc2DVec2 hJ3ePDYJIxO(DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1, DamGayKhuc2DVec2 damGayKhuc2DVec2_2, DamGayKhuc2DVec2 damGayKhuc2DVec2_3, double double_0)
	{
		double num = DamGayKhuc2DVec2.Cross(damGayKhuc2DVec2_1, damGayKhuc2DVec2_3);
		if (Math.Abs(num) >= 0.0001)
		{
			double num2 = DamGayKhuc2DVec2.Cross(damGayKhuc2DVec2_2 - damGayKhuc2DVec2_0, damGayKhuc2DVec2_3) / num;
			return damGayKhuc2DVec2_0 + num2 * damGayKhuc2DVec2_1;
		}
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = apYePJyjxdG(damGayKhuc2DVec2_0, damGayKhuc2DVec2_1, double_0);
		DamGayKhuc2DVec2 damGayKhuc2DVec23 = apYePJyjxdG(damGayKhuc2DVec2_2, damGayKhuc2DVec2_3, double_0);
		return new DamGayKhuc2DVec2(double_0, 0.5 * (damGayKhuc2DVec22.Y + damGayKhuc2DVec23.Y));
	}

	private static bool hJWePbPOLUq(KinkNodeRule kinkNodeRule_0, bool bool_0, double double_0)
	{
		if (double_0 >= 1.5)
		{
			switch (kinkNodeRule_0)
			{
			case KinkNodeRule.CrossAnchorage:
			case KinkNodeRule.HookAnchorage:
				return true;
			case KinkNodeRule.ContinuousBend:
				return false;
			default:
				return bool_0;
			}
		}
		return false;
	}

	private static void ChZePvj9I4Y(PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0)
	{
		int count = ilfscAebLjMWyAgdBfn7_0.Segments.Count;
		int num = count + 1;
		int int_ = 1;
		h2XePBQfJNd(ilfscAebLjMWyAgdBfn7_0, mkMtV9eDO7Y2053Mysc3_0, bool_0: true, ilfscAebLjMWyAgdBfn7_0.TopMainCount, ilfscAebLjMWyAgdBfn7_0.TopMainDiameter, mkMtV9eDO7Y2053Mysc3_0.TopRebarLinePts, mkMtV9eDO7Y2053Mysc3_0.BotRebarLayer2Pts, mkMtV9eDO7Y2053Mysc3_0.IsTopConcave, (PolylineBeamNode nd) => nd.TopNodeRule, "Thép chủ trên", "TOP_MAIN", ref int_);
		h2XePBQfJNd(ilfscAebLjMWyAgdBfn7_0, mkMtV9eDO7Y2053Mysc3_0, bool_0: false, ilfscAebLjMWyAgdBfn7_0.BotMainCount, ilfscAebLjMWyAgdBfn7_0.BotMainDiameter, mkMtV9eDO7Y2053Mysc3_0.BotRebarLinePts, mkMtV9eDO7Y2053Mysc3_0.TopRebarLayer2Pts, mkMtV9eDO7Y2053Mysc3_0.IsBotConcave, (PolylineBeamNode nd) => nd.BottomNodeRule, "Thép chủ dưới", "BOT_MAIN", ref int_);
		if (ilfscAebLjMWyAgdBfn7_0.EnableTopAddRebar)
		{
			for (int num2 = 0; num2 < num; num2++)
			{
				PolylineBeamNode polylineBeamNode2 = ilfscAebLjMWyAgdBfn7_0.Nodes[num2];
				if (polylineBeamNode2.TopAddCount <= 0)
				{
					continue;
				}
				double num3 = polylineBeamNode2.TopAddDiameter;
				double val = b7BePXcPb7G(Math.Max(ilfscAebLjMWyAgdBfn7_0.EndHookFactorD * num3, 220.0));
				double double_ = b7BePXcPb7G(ilfscAebLjMWyAgdBfn7_0.AnchorageFactorD * num3);
				if (num2 == 0)
				{
					PolylineBeamSegment polylineBeamSegment2 = ilfscAebLjMWyAgdBfn7_0.Segments[0];
					PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q8 = mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups[0];
					DamGayKhuc2DVec2 damGayKhuc2DVec22 = mkMtV9eDO7Y2053Mysc3_0.TopRebarLayer2Pts[0];
					DamGayKhuc2DVec2 damGayKhuc2DVec23 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[0];
					double num4 = DamGayKhuc2DVec2.Dot(damGayKhuc2DVec22 - mkMtV9eDO7Y2053Mysc3_0.SpineNodes[0], damGayKhuc2DVec23);
					double num5 = yjKXnyeDDjuqmu4HZ1Q8.LeftClearStartMm + yjKXnyeDDjuqmu4HZ1Q8.LeftSupportZoneLenMm;
					double num6 = b7BePXcPb7G(Math.Max(400.0, num5 - num4));
					bool flag = polylineBeamNode2.HasUpperSupport && !polylineBeamNode2.HasLowerSupport;
					double num7;
					if (polylineBeamNode2.HasSupport)
					{
						num7 = (flag ? b7BePXcPb7G(Math.Max(val, 220.0)) : b7BePXcPb7G(Math.Max(val, polylineBeamSegment2.HeightMm - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm + 40.0)));
					}
					else
					{
						num7 = b7BePXcPb7G(Math.Min(val, Math.Max(120.0, polylineBeamSegment2.HeightMm - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm - 30.0)));
					}
					DamGayKhuc2DVec2 item = ((!flag) ? new DamGayKhuc2DVec2(damGayKhuc2DVec22.X, damGayKhuc2DVec22.Y - num7) : new DamGayKhuc2DVec2(damGayKhuc2DVec22.X, damGayKhuc2DVec22.Y + num7));
					DamGayKhuc2DVec2 item2 = damGayKhuc2DVec22 + num6 * damGayKhuc2DVec23;
					zYYePwE7eEH(mkMtV9eDO7Y2053Mysc3_0, ref int_, "Gia cường gối " + polylineBeamNode2.NodeName, "TOP_ADD", bool_0: true, polylineBeamNode2.TopAddDiameter, polylineBeamNode2.TopAddCount, new List<DamGayKhuc2DVec2> { item, damGayKhuc2DVec22, item2 }, 0);
					continue;
				}
				if (num2 == num - 1)
				{
					int num8 = count - 1;
					PolylineBeamSegment polylineBeamSegment3 = ilfscAebLjMWyAgdBfn7_0.Segments[num8];
					PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q9 = mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups[num8];
					DamGayKhuc2DVec2 damGayKhuc2DVec24 = mkMtV9eDO7Y2053Mysc3_0.TopRebarLayer2Pts[num - 1];
					DamGayKhuc2DVec2 damGayKhuc2DVec25 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[num8];
					double num9 = DamGayKhuc2DVec2.Dot(damGayKhuc2DVec24 - mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num8], damGayKhuc2DVec25);
					double num10 = yjKXnyeDDjuqmu4HZ1Q9.RightClearEndMm - yjKXnyeDDjuqmu4HZ1Q9.RightSupportZoneLenMm;
					double num11 = b7BePXcPb7G(Math.Max(400.0, num9 - num10));
					bool flag2 = polylineBeamNode2.HasUpperSupport && !polylineBeamNode2.HasLowerSupport;
					double num12;
					if (polylineBeamNode2.HasSupport)
					{
						num12 = ((!flag2) ? b7BePXcPb7G(Math.Max(val, polylineBeamSegment3.HeightMm - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm + 40.0)) : b7BePXcPb7G(Math.Max(val, 220.0)));
					}
					else
					{
						num12 = b7BePXcPb7G(Math.Min(val, Math.Max(120.0, polylineBeamSegment3.HeightMm - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm - 30.0)));
					}
					DamGayKhuc2DVec2 item3 = damGayKhuc2DVec24 - num11 * damGayKhuc2DVec25;
					DamGayKhuc2DVec2 item4 = (flag2 ? new DamGayKhuc2DVec2(damGayKhuc2DVec24.X, damGayKhuc2DVec24.Y + num12) : new DamGayKhuc2DVec2(damGayKhuc2DVec24.X, damGayKhuc2DVec24.Y - num12));
					zYYePwE7eEH(mkMtV9eDO7Y2053Mysc3_0, ref int_, "Gia cường gối " + polylineBeamNode2.NodeName, "TOP_ADD", bool_0: true, polylineBeamNode2.TopAddDiameter, polylineBeamNode2.TopAddCount, new List<DamGayKhuc2DVec2> { item3, damGayKhuc2DVec24, item4 }, num8);
					continue;
				}
				PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q10 = mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups[num2 - 1];
				PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q11 = mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups[num2];
				DamGayKhuc2DVec2 damGayKhuc2DVec26 = mkMtV9eDO7Y2053Mysc3_0.TopRebarLayer2Pts[num2];
				DamGayKhuc2DVec2 damGayKhuc2DVec27 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[num2 - 1];
				DamGayKhuc2DVec2 damGayKhuc2DVec28 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[num2];
				double num13 = DamGayKhuc2DVec2.Dot(damGayKhuc2DVec26 - mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num2 - 1], damGayKhuc2DVec27);
				double num14 = yjKXnyeDDjuqmu4HZ1Q10.RightClearEndMm - yjKXnyeDDjuqmu4HZ1Q10.RightSupportZoneLenMm;
				double num15 = b7BePXcPb7G(Math.Max(400.0, num13 - num14));
				double num16 = DamGayKhuc2DVec2.Dot(damGayKhuc2DVec26 - mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num2], damGayKhuc2DVec28);
				double num17 = yjKXnyeDDjuqmu4HZ1Q11.LeftClearStartMm + yjKXnyeDDjuqmu4HZ1Q11.LeftSupportZoneLenMm;
				double num18 = b7BePXcPb7G(Math.Max(400.0, num17 - num16));
				if (hJWePbPOLUq(polylineBeamNode2.TopNodeRule, mkMtV9eDO7Y2053Mysc3_0.IsTopConcave[num2], Math.Abs(mkMtV9eDO7Y2053Mysc3_0.NodeTurnAnglesDeg[num2])))
				{
					DamGayKhuc2DVec2 item5 = damGayKhuc2DVec26 - num15 * damGayKhuc2DVec27;
					List<DamGayKhuc2DVec2> list_ = new List<DamGayKhuc2DVec2> { item5 };
					GyiePGZOYUo(list_, bool_0: true, num2, mkMtV9eDO7Y2053Mysc3_0.TopRebarLayer2Pts, mkMtV9eDO7Y2053Mysc3_0.BotRebarLayer2Pts, mkMtV9eDO7Y2053Mysc3_0, double_, polylineBeamNode2.TopNodeRule);
					zYYePwE7eEH(mkMtV9eDO7Y2053Mysc3_0, ref int_, "Gia cường gối " + polylineBeamNode2.NodeName + " (Trái)", "TOP_ADD", bool_0: true, polylineBeamNode2.TopAddDiameter, polylineBeamNode2.TopAddCount, list_, num2 - 1);
					List<DamGayKhuc2DVec2> list = new List<DamGayKhuc2DVec2>();
					GyiePGZOYUo(list, bool_0: false, num2, mkMtV9eDO7Y2053Mysc3_0.TopRebarLayer2Pts, mkMtV9eDO7Y2053Mysc3_0.BotRebarLayer2Pts, mkMtV9eDO7Y2053Mysc3_0, double_, polylineBeamNode2.TopNodeRule);
					DamGayKhuc2DVec2 item6 = damGayKhuc2DVec26 + num18 * damGayKhuc2DVec28;
					list.Add(item6);
					zYYePwE7eEH(mkMtV9eDO7Y2053Mysc3_0, ref int_, "Gia cường gối " + polylineBeamNode2.NodeName + " (Phải)", "TOP_ADD", bool_0: true, polylineBeamNode2.TopAddDiameter, polylineBeamNode2.TopAddCount, list, num2);
				}
				else
				{
					DamGayKhuc2DVec2 item7 = damGayKhuc2DVec26 - num15 * damGayKhuc2DVec27;
					DamGayKhuc2DVec2 item8 = damGayKhuc2DVec26 + num18 * damGayKhuc2DVec28;
					zYYePwE7eEH(mkMtV9eDO7Y2053Mysc3_0, ref int_, "Gia cường gối " + polylineBeamNode2.NodeName, "TOP_ADD", bool_0: true, polylineBeamNode2.TopAddDiameter, polylineBeamNode2.TopAddCount, new List<DamGayKhuc2DVec2> { item7, damGayKhuc2DVec26, item8 }, num2 - 1);
				}
			}
		}
		for (int num19 = 0; num19 < count; num19++)
		{
			PolylineBeamSegment polylineBeamSegment4 = ilfscAebLjMWyAgdBfn7_0.Segments[num19];
			DamGayKhuc2DVec2 damGayKhuc2DVec29 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[num19];
			if (ilfscAebLjMWyAgdBfn7_0.EnableBotAddRebar && polylineBeamSegment4.BotAddCount > 0)
			{
				PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q12 = mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups[num19];
				DamGayKhuc2DVec2 damGayKhuc2DVec210 = mkMtV9eDO7Y2053Mysc3_0.BotRebarLayer2Pts[num19];
				_ = mkMtV9eDO7Y2053Mysc3_0.BotRebarLayer2Pts[num19 + 1];
				double num20 = DamGayKhuc2DVec2.Dot(damGayKhuc2DVec210 - mkMtV9eDO7Y2053Mysc3_0.SpineNodes[num19], damGayKhuc2DVec29);
				double clearSpanLengthMm = yjKXnyeDDjuqmu4HZ1Q12.ClearSpanLengthMm;
				double num21 = Math.Max(0.0, Math.Min(0.4, polylineBeamSegment4.BotAddTrimRatio));
				double num22 = Math.Round(clearSpanLengthMm * num21 / 50.0) * 50.0;
				double num23 = yjKXnyeDDjuqmu4HZ1Q12.LeftClearStartMm + num22;
				double num24 = yjKXnyeDDjuqmu4HZ1Q12.RightClearEndMm - num22;
				if (!(num24 > num23 + 300.0))
				{
					double num25 = 0.5 * (yjKXnyeDDjuqmu4HZ1Q12.LeftClearStartMm + yjKXnyeDDjuqmu4HZ1Q12.RightClearEndMm);
					num23 = num25 - 200.0;
					num24 = num25 + 200.0;
				}
				DamGayKhuc2DVec2 item9 = damGayKhuc2DVec210 + b7BePXcPb7G(num23 - num20) * damGayKhuc2DVec29;
				DamGayKhuc2DVec2 item10 = damGayKhuc2DVec210 + b7BePXcPb7G(num24 - num20) * damGayKhuc2DVec29;
				zYYePwE7eEH(mkMtV9eDO7Y2053Mysc3_0, ref int_, $"Gia cường bụng nhịp {num19 + 1}", "BOT_ADD", bool_0: false, polylineBeamSegment4.BotAddDiameter, polylineBeamSegment4.BotAddCount, new List<DamGayKhuc2DVec2> { item9, item10 }, num19);
			}
			if (ilfscAebLjMWyAgdBfn7_0.EnableSideRebar && polylineBeamSegment4.SideBarCount > 0)
			{
				DamGayKhuc2DVec2 item11 = 0.5 * (mkMtV9eDO7Y2053Mysc3_0.TopRebarLinePts[num19] + mkMtV9eDO7Y2053Mysc3_0.BotRebarLinePts[num19]);
				DamGayKhuc2DVec2 item12 = 0.5 * (mkMtV9eDO7Y2053Mysc3_0.TopRebarLinePts[num19 + 1] + mkMtV9eDO7Y2053Mysc3_0.BotRebarLinePts[num19 + 1]);
				zYYePwE7eEH(mkMtV9eDO7Y2053Mysc3_0, ref int_, $"Thép giá nhịp {num19 + 1}", "SIDE", bool_0: false, polylineBeamSegment4.SideBarDiameter, polylineBeamSegment4.SideBarCount, new List<DamGayKhuc2DVec2> { item11, item12 }, num19);
			}
		}
		for (int num26 = 0; num26 < count; num26++)
		{
			PolylineBeamSegment polylineBeamSegment5 = ilfscAebLjMWyAgdBfn7_0.Segments[num26];
			PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q13 = mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups[num26];
			if (yjKXnyeDDjuqmu4HZ1Q13.TotalStirrupCount > 0)
			{
				double num27 = Math.Max(80.0, Math.Round(polylineBeamSegment5.WidthMm - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm));
				double num28 = Math.Max(100.0, Math.Round(polylineBeamSegment5.HeightMm - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm));
				double num29 = b7BePXcPb7G(Math.Max(10.0 * (double)polylineBeamSegment5.StirrupDiameter, 75.0));
				double totalLengthMm = qdIeP0blU9U(2.0 * (num27 + num28) + 2.0 * num29);
				int num30 = Math.Max(1, yjKXnyeDDjuqmu4HZ1Q13.TotalStirrupCount);
				PolylineBeamBarPath item13 = new PolylineBeamBarPath
				{
					BarMark = int_++,
					RoleLabel = $"Đai nhịp {num26 + 1} ({string.Join(" / ", yjKXnyeDDjuqmu4HZ1Q13.SubZones.Select((PolylineBeamStirrupSubZone z) => z.Label).Distinct())})",
					LayerGroup = "STIRRUP",
					IsTop = false,
					IsStirrup = true,
					SegmentIndex = num26,
					DiameterMm = polylineBeamSegment5.StirrupDiameter,
					CountPerBeam = num30 * Math.Max(1, polylineBeamSegment5.StirrupLegs / 2),
					StirrupWidthMm = num27,
					StirrupHeightMm = num28,
					StirrupLegs = polylineBeamSegment5.StirrupLegs,
					TotalLengthMm = totalLengthMm,
					SegmentLengthsMm = new List<double> { num27, num28, num29 }
				};
				mkMtV9eDO7Y2053Mysc3_0.PulloutBars.Add(item13);
			}
		}
		foreach (PolylineBeamBarPath pulloutBar in mkMtV9eDO7Y2053Mysc3_0.PulloutBars)
		{
			mkMtV9eDO7Y2053Mysc3_0.ScheduleRows.Add(new PolylineBeamBarScheduleItem
			{
				BarMark = pulloutBar.BarMark,
				DiameterMm = pulloutBar.DiameterMm,
				RoleLabel = pulloutBar.RoleLabel,
				IsStirrup = pulloutBar.IsStirrup,
				ShapePoints = pulloutBar.Points2D.ToList(),
				SegmentLengthsMm = pulloutBar.SegmentLengthsMm.ToList(),
				StirrupWidthMm = pulloutBar.StirrupWidthMm,
				StirrupHeightMm = pulloutBar.StirrupHeightMm,
				LengthOneBarMm = pulloutBar.TotalLengthMm,
				CountPerBeam = pulloutBar.CountPerBeam,
				BeamQuantity = ilfscAebLjMWyAgdBfn7_0.BeamCount
			});
		}
	}

	private static void h2XePBQfJNd(PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, bool bool_0, int int_0, int int_1, List<DamGayKhuc2DVec2> list_0, List<DamGayKhuc2DVec2> list_1, List<bool> list_2, Func<PolylineBeamNode, KinkNodeRule> func_0, string string_0, string string_1, ref int int_2)
	{
		int count = ilfscAebLjMWyAgdBfn7_0.Segments.Count;
		int num = count + 1;
		double double_ = b7BePXcPb7G(ilfscAebLjMWyAgdBfn7_0.AnchorageFactorD * (double)int_1);
		double val = b7BePXcPb7G(Math.Max(ilfscAebLjMWyAgdBfn7_0.EndHookFactorD * (double)int_1, 180.0));
		bool[] array = new bool[num];
		array[0] = true;
		array[num - 1] = true;
		for (int i = 1; i < num - 1; i++)
		{
			KinkNodeRule kinkNodeRule_ = func_0(ilfscAebLjMWyAgdBfn7_0.Nodes[i]);
			array[i] = hJWePbPOLUq(kinkNodeRule_, list_2[i], Math.Abs(mkMtV9eDO7Y2053Mysc3_0.NodeTurnAnglesDeg[i]));
		}
		for (int j = 0; j < count; j++)
		{
			PolylineBeamSegment polylineBeamSegment2 = ilfscAebLjMWyAgdBfn7_0.Segments[j];
			if (!(polylineBeamSegment2.HorizontalLengthMm >= 50.0) && polylineBeamSegment2.SlopeLengthMm <= polylineBeamSegment2.HeightMm * 1.8 && j > 0 && j + 1 < num - 1 && array[j] && array[j + 1])
			{
				if (!list_2[j] || list_2[j + 1])
				{
					array[j] = false;
				}
				else
				{
					array[j + 1] = false;
				}
			}
		}
		int num2 = 0;
		while (num2 < count)
		{
			int k;
			for (k = num2 + 1; k < count && !array[k]; k++)
			{
			}
			List<DamGayKhuc2DVec2> list = new List<DamGayKhuc2DVec2>();
			if (num2 != 0)
			{
				GyiePGZOYUo(list, bool_0: false, num2, list_0, list_1, mkMtV9eDO7Y2053Mysc3_0, double_, func_0(ilfscAebLjMWyAgdBfn7_0.Nodes[num2]));
			}
			else
			{
				PolylineBeamNode polylineBeamNode2 = ilfscAebLjMWyAgdBfn7_0.Nodes[0];
				double heightMm = ilfscAebLjMWyAgdBfn7_0.Segments[0].HeightMm;
				DamGayKhuc2DVec2 damGayKhuc2DVec22;
				double num3;
				if (!polylineBeamNode2.HasSupport)
				{
					damGayKhuc2DVec22 = ((!bool_0) ? new DamGayKhuc2DVec2(0.0, 1.0) : new DamGayKhuc2DVec2(0.0, -1.0));
					double val2 = Math.Max(120.0, heightMm - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm - 20.0);
					num3 = Math.Min(val, val2);
				}
				else if (!polylineBeamNode2.HasUpperSupport || polylineBeamNode2.HasLowerSupport)
				{
					damGayKhuc2DVec22 = new DamGayKhuc2DVec2(0.0, -1.0);
					num3 = ((!bool_0) ? b7BePXcPb7G(Math.Max(val, 200.0)) : b7BePXcPb7G(Math.Max(val, heightMm - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm + 80.0)));
				}
				else
				{
					damGayKhuc2DVec22 = new DamGayKhuc2DVec2(0.0, 1.0);
					num3 = ((!bool_0) ? b7BePXcPb7G(Math.Max(val, heightMm - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm + 80.0)) : b7BePXcPb7G(Math.Max(val, 200.0)));
				}
				list.Add(list_0[0] + num3 * damGayKhuc2DVec22);
				list.Add(list_0[0]);
			}
			for (int l = num2 + 1; l < k; l++)
			{
				list.Add(list_0[l]);
			}
			if (k != count)
			{
				GyiePGZOYUo(list, bool_0: true, k, list_0, list_1, mkMtV9eDO7Y2053Mysc3_0, double_, func_0(ilfscAebLjMWyAgdBfn7_0.Nodes[k]));
			}
			else
			{
				int index = count - 1;
				PolylineBeamNode polylineBeamNode3 = ilfscAebLjMWyAgdBfn7_0.Nodes[count];
				double heightMm2 = ilfscAebLjMWyAgdBfn7_0.Segments[index].HeightMm;
				DamGayKhuc2DVec2 damGayKhuc2DVec23;
				double num4;
				if (!polylineBeamNode3.HasSupport)
				{
					damGayKhuc2DVec23 = ((!bool_0) ? new DamGayKhuc2DVec2(0.0, 1.0) : new DamGayKhuc2DVec2(0.0, -1.0));
					double val3 = Math.Max(120.0, heightMm2 - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm - 20.0);
					num4 = Math.Min(val, val3);
				}
				else if (!polylineBeamNode3.HasUpperSupport || polylineBeamNode3.HasLowerSupport)
				{
					damGayKhuc2DVec23 = new DamGayKhuc2DVec2(0.0, -1.0);
					num4 = ((!bool_0) ? b7BePXcPb7G(Math.Max(val, 200.0)) : b7BePXcPb7G(Math.Max(val, heightMm2 - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm + 80.0)));
				}
				else
				{
					damGayKhuc2DVec23 = new DamGayKhuc2DVec2(0.0, 1.0);
					num4 = ((!bool_0) ? b7BePXcPb7G(Math.Max(val, heightMm2 - 2.0 * ilfscAebLjMWyAgdBfn7_0.CoverMm + 80.0)) : b7BePXcPb7G(Math.Max(val, 200.0)));
				}
				list.Add(list_0[count]);
				list.Add(list_0[count] + num4 * damGayKhuc2DVec23);
			}
			string string_2 = ((num2 == 0 && k == count) ? string_0 : $"{string_0} ({ilfscAebLjMWyAgdBfn7_0.Nodes[num2].NodeName}-{ilfscAebLjMWyAgdBfn7_0.Nodes[k].NodeName})");
			zYYePwE7eEH(mkMtV9eDO7Y2053Mysc3_0, ref int_2, string_2, string_1, bool_0, int_1, int_0, list, num2);
			num2 = k;
		}
	}

	private static void GyiePGZOYUo(List<DamGayKhuc2DVec2> list_0, bool bool_0, int int_0, List<DamGayKhuc2DVec2> list_1, List<DamGayKhuc2DVec2> list_2, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, double double_0, KinkNodeRule kinkNodeRule_0)
	{
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = list_1[int_0];
		if (!bool_0)
		{
			DamGayKhuc2DVec2 pkroWreJN4ddHaeVfuwU_ = -1.0 * mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[Math.Min(mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors.Count - 1, int_0)];
			for (int i = int_0 + 1; i < list_1.Count; i++)
			{
				if (!(damGayKhuc2DVec22.QXyeJ3dOjwH(list_1[i]) <= 5.0))
				{
					pkroWreJN4ddHaeVfuwU_ = (damGayKhuc2DVec22 - list_1[i]).V10eJTTfZ6g();
					break;
				}
			}
			List<DamGayKhuc2DVec2> list = CPsePhQoHHf(damGayKhuc2DVec22, pkroWreJN4ddHaeVfuwU_, bool_0: false, int_0, list_2, mkMtV9eDO7Y2053Mysc3_0, double_0);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				list_0.Add(list[num]);
			}
			list_0.Add(damGayKhuc2DVec22);
			return;
		}
		DamGayKhuc2DVec2 damGayKhuc2DVec2_2 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[Math.Max(0, int_0 - 1)];
		int num2 = int_0 - 1;
		while (num2 >= 0)
		{
			if (damGayKhuc2DVec22.QXyeJ3dOjwH(list_1[num2]) <= 5.0)
			{
				num2--;
				continue;
			}
			damGayKhuc2DVec2_2 = (damGayKhuc2DVec22 - list_1[num2]).V10eJTTfZ6g();
			break;
		}
		list_0.Add(damGayKhuc2DVec22);
		List<DamGayKhuc2DVec2> collection = CPsePhQoHHf(damGayKhuc2DVec22, damGayKhuc2DVec2_2, bool_0: true, int_0, list_2, mkMtV9eDO7Y2053Mysc3_0, double_0);
		list_0.AddRange(collection);
	}

	private static List<DamGayKhuc2DVec2> CPsePhQoHHf(DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1, bool bool_0, int int_0, List<DamGayKhuc2DVec2> list_0, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, double double_0)
	{
		List<DamGayKhuc2DVec2> list = new List<DamGayKhuc2DVec2>();
		List<Tuple<List<DamGayKhuc2DVec2>, bool>> list2 = new List<Tuple<List<DamGayKhuc2DVec2>, bool>>
		{
			Tuple.Create(mkMtV9eDO7Y2053Mysc3_0.TopRebarLayer2Pts, item2: true),
			Tuple.Create(mkMtV9eDO7Y2053Mysc3_0.BotRebarLayer2Pts, item2: false)
		};
		double num = double.MaxValue;
		int num2 = -1;
		List<DamGayKhuc2DVec2> list3 = null;
		foreach (Tuple<List<DamGayKhuc2DVec2>, bool> item3 in list2)
		{
			List<DamGayKhuc2DVec2> item = item3.Item1;
			bool item2 = item3.Item2;
			if (item == null || item.Count < 2)
			{
				continue;
			}
			for (int i = 0; i + 1 < item.Count; i++)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec22 = item[i];
				DamGayKhuc2DVec2 damGayKhuc2DVec23 = item[i + 1] - damGayKhuc2DVec22;
				double length = damGayKhuc2DVec23.Length;
				if (!(length >= 3.0))
				{
					continue;
				}
				DamGayKhuc2DVec2 damGayKhuc2DVec24 = damGayKhuc2DVec23 * (1.0 / length);
				DamGayKhuc2DVec2 b = ((!item2) ? new DamGayKhuc2DVec2(damGayKhuc2DVec24.Y, 0.0 - damGayKhuc2DVec24.X) : new DamGayKhuc2DVec2(0.0 - damGayKhuc2DVec24.Y, damGayKhuc2DVec24.X));
				if (DamGayKhuc2DVec2.Dot(damGayKhuc2DVec2_1, b) <= 0.0001)
				{
					continue;
				}
				double num3 = DamGayKhuc2DVec2.Cross(damGayKhuc2DVec2_1, damGayKhuc2DVec23);
				if (!(Math.Abs(num3) <= 1E-05))
				{
					double num4 = DamGayKhuc2DVec2.Cross(damGayKhuc2DVec22 - damGayKhuc2DVec2_0, damGayKhuc2DVec23) / num3;
					double num5 = DamGayKhuc2DVec2.Cross(damGayKhuc2DVec22 - damGayKhuc2DVec2_0, damGayKhuc2DVec2_1) / num3;
					if (num4 > 20.0 && num5 >= -0.08 && num5 <= 1.08 && num4 < num)
					{
						num = num4;
						num2 = i;
						list3 = item;
					}
				}
			}
		}
		if (list3 == null || num2 < 0 || !(num < 2500.0))
		{
			int index = ((!bool_0) ? Math.Max(0, int_0 - 1) : Math.Min(mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors.Count - 1, int_0));
			DamGayKhuc2DVec2 damGayKhuc2DVec25 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[index];
			DamGayKhuc2DVec2 damGayKhuc2DVec26 = list_0[int_0];
			double num6 = DamGayKhuc2DVec2.Cross(damGayKhuc2DVec2_1, damGayKhuc2DVec25);
			double num7 = double.MaxValue;
			if (!(Math.Abs(num6) <= 0.0001))
			{
				double num8 = DamGayKhuc2DVec2.Cross(damGayKhuc2DVec26 - damGayKhuc2DVec2_0, damGayKhuc2DVec25) / num6;
				if (num8 > 20.0)
				{
					num7 = num8;
				}
			}
			if (num7 >= 2500.0)
			{
				double num9 = Math.Min(double_0, 320.0);
				list.Add(damGayKhuc2DVec2_0 + num9 * damGayKhuc2DVec2_1);
			}
			else
			{
				double num10 = Math.Max(40.0, num7);
				DamGayKhuc2DVec2 damGayKhuc2DVec27 = damGayKhuc2DVec2_0 + num10 * damGayKhuc2DVec2_1;
				list.Add(damGayKhuc2DVec27);
				double num11 = Math.Max(220.0, double_0 - num10);
				DamGayKhuc2DVec2 damGayKhuc2DVec28 = ((!bool_0) ? (-1.0 * damGayKhuc2DVec25) : damGayKhuc2DVec25);
				list.Add(damGayKhuc2DVec27 + num11 * damGayKhuc2DVec28);
			}
			return list;
		}
		double num12 = Math.Max(35.0, num);
		DamGayKhuc2DVec2 damGayKhuc2DVec29 = damGayKhuc2DVec2_0 + num12 * damGayKhuc2DVec2_1;
		list.Add(damGayKhuc2DVec29);
		double num13 = Math.Max(220.0, double_0 - num12);
		DamGayKhuc2DVec2 damGayKhuc2DVec210 = damGayKhuc2DVec29;
		if (!bool_0)
		{
			int num14 = num2;
			while (num14 >= 0 && num13 > 1.0)
			{
				DamGayKhuc2DVec2 damGayKhuc2DVec211 = list3[num14];
				double num15 = damGayKhuc2DVec210.QXyeJ3dOjwH(damGayKhuc2DVec211);
				if (num15 >= 2.0)
				{
					if (!(num13 > num15))
					{
						DamGayKhuc2DVec2 damGayKhuc2DVec212 = (damGayKhuc2DVec211 - damGayKhuc2DVec210).V10eJTTfZ6g();
						list.Add(damGayKhuc2DVec210 + num13 * damGayKhuc2DVec212);
						num13 = 0.0;
						break;
					}
					list.Add(damGayKhuc2DVec211);
					num13 -= num15;
					damGayKhuc2DVec210 = damGayKhuc2DVec211;
				}
				else
				{
					damGayKhuc2DVec210 = damGayKhuc2DVec211;
				}
				num14--;
			}
		}
		else
		{
			for (int j = num2; j + 1 < list3.Count; j++)
			{
				if (num13 <= 1.0)
				{
					break;
				}
				DamGayKhuc2DVec2 damGayKhuc2DVec213 = list3[j + 1];
				double num16 = damGayKhuc2DVec210.QXyeJ3dOjwH(damGayKhuc2DVec213);
				if (num16 >= 2.0)
				{
					if (!(num13 > num16))
					{
						DamGayKhuc2DVec2 damGayKhuc2DVec214 = (damGayKhuc2DVec213 - damGayKhuc2DVec210).V10eJTTfZ6g();
						list.Add(damGayKhuc2DVec210 + num13 * damGayKhuc2DVec214);
						num13 = 0.0;
						break;
					}
					list.Add(damGayKhuc2DVec213);
					num13 -= num16;
					damGayKhuc2DVec210 = damGayKhuc2DVec213;
				}
				else
				{
					damGayKhuc2DVec210 = damGayKhuc2DVec213;
				}
			}
		}
		return list;
	}

	private static void zYYePwE7eEH(PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0, ref int int_0, string string_0, string string_1, bool bool_0, int int_1, int int_2, List<DamGayKhuc2DVec2> list_0, int int_3)
	{
		List<DamGayKhuc2DVec2> list = new List<DamGayKhuc2DVec2>();
		foreach (DamGayKhuc2DVec2 item in list_0)
		{
			if (list.Count == 0 || list[list.Count - 1].QXyeJ3dOjwH(item) > 2.0)
			{
				list.Add(item);
			}
		}
		if (list.Count >= 2)
		{
			List<double> list2 = new List<double>();
			double num = 0.0;
			for (int i = 0; i + 1 < list.Count; i++)
			{
				double num2 = b7BePXcPb7G(list[i].QXyeJ3dOjwH(list[i + 1]));
				list2.Add(num2);
				num += num2;
			}
			mkMtV9eDO7Y2053Mysc3_0.PulloutBars.Add(new PolylineBeamBarPath
			{
				BarMark = int_0++,
				RoleLabel = string_0,
				LayerGroup = string_1,
				IsTop = bool_0,
				IsStirrup = false,
				SegmentIndex = int_3,
				DiameterMm = int_1,
				CountPerBeam = int_2,
				Points2D = list,
				SegmentLengthsMm = list2,
				TotalLengthMm = qdIeP0blU9U(num)
			});
		}
	}

	private static void FsYePQ0xYni(PolylineBeamModel ilfscAebLjMWyAgdBfn7_0, PolylineBeamContour mkMtV9eDO7Y2053Mysc3_0)
	{
		int count = ilfscAebLjMWyAgdBfn7_0.Segments.Count;
		for (int i = 0; i < count; i++)
		{
			PolylineBeamSegment polylineBeamSegment2 = ilfscAebLjMWyAgdBfn7_0.Segments[i];
			PolylineBeamStirrupZone yjKXnyeDDjuqmu4HZ1Q8 = new PolylineBeamStirrupZone
			{
				SegmentIndex = i
			};
			DamGayKhuc2DVec2 damGayKhuc2DVec22 = mkMtV9eDO7Y2053Mysc3_0.SpineNodes[i];
			DamGayKhuc2DVec2 damGayKhuc2DVec23 = mkMtV9eDO7Y2053Mysc3_0.SegmentDirVectors[i];
			DamGayKhuc2DVec2 pkroWreJN4ddHaeVfuwU_ = mkMtV9eDO7Y2053Mysc3_0.SegmentDownNormals[i];
			double slopeLengthMm = polylineBeamSegment2.SlopeLengthMm;
			if (polylineBeamSegment2.HorizontalLengthMm >= 50.0 || !(slopeLengthMm <= polylineBeamSegment2.HeightMm * 1.8))
			{
				PolylineBeamNode polylineBeamNode2 = ilfscAebLjMWyAgdBfn7_0.Nodes[i];
				PolylineBeamNode polylineBeamNode3 = ilfscAebLjMWyAgdBfn7_0.Nodes[i + 1];
				double num = Math.Max(0.25, Math.Abs(damGayKhuc2DVec23.X));
				double num2 = DamGayKhuc2DVec2.Dot(mkMtV9eDO7Y2053Mysc3_0.TopRebarLinePts[i] - damGayKhuc2DVec22, damGayKhuc2DVec23);
				double val = DamGayKhuc2DVec2.Dot(mkMtV9eDO7Y2053Mysc3_0.BotRebarLinePts[i] - damGayKhuc2DVec22, damGayKhuc2DVec23);
				bool flag = i > 0 && ilfscAebLjMWyAgdBfn7_0.Segments[i - 1].HorizontalLengthMm < 50.0 && ilfscAebLjMWyAgdBfn7_0.Segments[i - 1].ElevationDeltaMm < -10.0;
				double val2;
				if (i <= 0)
				{
					val2 = 50.0;
				}
				else
				{
					val2 = ((!flag) ? (Math.Max(num2, val) + 15.0) : Math.Min(Math.Max(num2, val) + 15.0, num2 + 45.0));
				}
				double num3 = DamGayKhuc2DVec2.Dot(mkMtV9eDO7Y2053Mysc3_0.TopRebarLinePts[i + 1] - damGayKhuc2DVec22, damGayKhuc2DVec23);
				double val3 = DamGayKhuc2DVec2.Dot(mkMtV9eDO7Y2053Mysc3_0.BotRebarLinePts[i + 1] - damGayKhuc2DVec22, damGayKhuc2DVec23);
				bool flag2 = i + 1 < count && ilfscAebLjMWyAgdBfn7_0.Segments[i + 1].HorizontalLengthMm < 50.0 && ilfscAebLjMWyAgdBfn7_0.Segments[i + 1].ElevationDeltaMm < -10.0;
				double val4;
				if (i >= count - 1)
				{
					val4 = slopeLengthMm - 50.0;
				}
				else
				{
					val4 = ((!flag2) ? (Math.Min(num3, val3) - 15.0) : Math.Max(Math.Min(num3, val3) - 15.0, num3 - 45.0));
				}
				double num4 = ((!polylineBeamNode2.HasSupport) ? Math.Max(40.0, val2) : Math.Max(0.5 * polylineBeamNode2.EffectiveSupportWidthMm / num + 50.0, val2));
				double num5 = ((!polylineBeamNode3.HasSupport) ? Math.Min(slopeLengthMm - 40.0, val4) : Math.Min(slopeLengthMm - (0.5 * polylineBeamNode3.EffectiveSupportWidthMm / num + 50.0), val4));
				if (!(num5 > num4 + 100.0))
				{
					num4 = 50.0;
					num5 = Math.Max(150.0, slopeLengthMm - 50.0);
				}
				double num6 = num5 - num4;
				double num7 = Math.Max(0.1, Math.Min(0.45, polylineBeamNode2.TopAddReachRatio));
				double num8 = Math.Max(0.1, Math.Min(0.45, polylineBeamNode3.TopAddReachRatio));
				double val5 = Math.Round(num6 * num7 / 50.0) * 50.0;
				double val6 = Math.Round(num6 * num8 / 50.0) * 50.0;
				val5 = Math.Max(250.0, Math.Min(num6 * 0.45, val5));
				val6 = Math.Max(250.0, Math.Min(num6 * 0.45, val6));
				yjKXnyeDDjuqmu4HZ1Q8.LeftClearStartMm = num4;
				yjKXnyeDDjuqmu4HZ1Q8.RightClearEndMm = num5;
				yjKXnyeDDjuqmu4HZ1Q8.LeftSupportZoneLenMm = val5;
				yjKXnyeDDjuqmu4HZ1Q8.RightSupportZoneLenMm = val6;
				double num9 = ilfscAebLjMWyAgdBfn7_0.CoverMm + 4.0;
				double double_ = Math.Max(num9 + 50.0, polylineBeamSegment2.HeightMm - ilfscAebLjMWyAgdBfn7_0.CoverMm - 4.0);
				if (polylineBeamSegment2.StirrupMode == PolylineBeamStirrupMode.Uniform || !(num6 >= 900.0))
				{
					double num10 = Math.Max(50.0, polylineBeamSegment2.SpacingMidMm);
					int int_ = aFmeP6Q3ihd(yjKXnyeDDjuqmu4HZ1Q8, damGayKhuc2DVec22, damGayKhuc2DVec23, pkroWreJN4ddHaeVfuwU_, num4, num5, num10, num9, double_);
					yjKXnyeDDjuqmu4HZ1Q8.SubZones.Add(auuePrcRIm1(damGayKhuc2DVec22, damGayKhuc2DVec23, pkroWreJN4ddHaeVfuwU_, polylineBeamSegment2.HeightMm, num4, num5, num10, int_, polylineBeamSegment2.StirrupDiameter));
				}
				else
				{
					double num11 = num4 + val5;
					double num12 = num5 - val6;
					if (num12 <= num11 + 100.0)
					{
						double num13 = 0.5 * (num4 + num5);
						num11 = num13 - 50.0;
						num12 = num13 + 50.0;
					}
					double num14 = Math.Max(50.0, polylineBeamSegment2.SpacingSupportMm);
					double num15 = Math.Max(50.0, polylineBeamSegment2.SpacingMidMm);
					int int_2 = aFmeP6Q3ihd(yjKXnyeDDjuqmu4HZ1Q8, damGayKhuc2DVec22, damGayKhuc2DVec23, pkroWreJN4ddHaeVfuwU_, num4, num11, num14, num9, double_);
					yjKXnyeDDjuqmu4HZ1Q8.SubZones.Add(auuePrcRIm1(damGayKhuc2DVec22, damGayKhuc2DVec23, pkroWreJN4ddHaeVfuwU_, polylineBeamSegment2.HeightMm, num4, num11, num14, int_2, polylineBeamSegment2.StirrupDiameter));
					int int_3 = aFmeP6Q3ihd(yjKXnyeDDjuqmu4HZ1Q8, damGayKhuc2DVec22, damGayKhuc2DVec23, pkroWreJN4ddHaeVfuwU_, num11 + num15 * 0.5, num12 - num15 * 0.5, num15, num9, double_);
					yjKXnyeDDjuqmu4HZ1Q8.SubZones.Add(auuePrcRIm1(damGayKhuc2DVec22, damGayKhuc2DVec23, pkroWreJN4ddHaeVfuwU_, polylineBeamSegment2.HeightMm, num11, num12, num15, int_3, polylineBeamSegment2.StirrupDiameter));
					int int_4 = aFmeP6Q3ihd(yjKXnyeDDjuqmu4HZ1Q8, damGayKhuc2DVec22, damGayKhuc2DVec23, pkroWreJN4ddHaeVfuwU_, num12, num5, num14, num9, double_);
					yjKXnyeDDjuqmu4HZ1Q8.SubZones.Add(auuePrcRIm1(damGayKhuc2DVec22, damGayKhuc2DVec23, pkroWreJN4ddHaeVfuwU_, polylineBeamSegment2.HeightMm, num12, num5, num14, int_4, polylineBeamSegment2.StirrupDiameter));
				}
				yjKXnyeDDjuqmu4HZ1Q8.TotalStirrupCount = yjKXnyeDDjuqmu4HZ1Q8.StirrupLines.Count;
				mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups.Add(yjKXnyeDDjuqmu4HZ1Q8);
			}
			else
			{
				yjKXnyeDDjuqmu4HZ1Q8.TotalStirrupCount = 0;
				mkMtV9eDO7Y2053Mysc3_0.SegmentStirrups.Add(yjKXnyeDDjuqmu4HZ1Q8);
			}
		}
	}

	private static int aFmeP6Q3ihd(PolylineBeamStirrupZone polylineBeamStirrupZone_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1, DamGayKhuc2DVec2 damGayKhuc2DVec2_2, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		int num = 0;
		for (double num2 = double_0; num2 <= double_1 + 1.0; num2 += double_2)
		{
			DamGayKhuc2DVec2 damGayKhuc2DVec22 = damGayKhuc2DVec2_0 + num2 * damGayKhuc2DVec2_1;
			DamGayKhuc2DVec2 item = damGayKhuc2DVec22 + double_3 * damGayKhuc2DVec2_2;
			DamGayKhuc2DVec2 item2 = damGayKhuc2DVec22 + double_4 * damGayKhuc2DVec2_2;
			polylineBeamStirrupZone_0.StirrupLines.Add(Tuple.Create(item, item2));
			num++;
		}
		return num;
	}

	private static PolylineBeamStirrupSubZone auuePrcRIm1(DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1, DamGayKhuc2DVec2 damGayKhuc2DVec2_2, double double_0, double double_1, double double_2, double double_3, int int_0, int int_1)
	{
		DamGayKhuc2DVec2 damGayKhuc2DVec22 = damGayKhuc2DVec2_0 + double_1 * damGayKhuc2DVec2_1;
		DamGayKhuc2DVec2 damGayKhuc2DVec23 = damGayKhuc2DVec2_0 + double_2 * damGayKhuc2DVec2_1;
		return new PolylineBeamStirrupSubZone
		{
			StartDistAlongSpanMm = b7BePXcPb7G(double_1),
			EndDistAlongSpanMm = b7BePXcPb7G(double_2),
			SpacingMm = double_3,
			Count = int_0,
			DiameterMm = int_1,
			ZoneStartTop = damGayKhuc2DVec22,
			ZoneEndTop = damGayKhuc2DVec23,
			ZoneStartBot = damGayKhuc2DVec22 + double_0 * damGayKhuc2DVec2_2,
			ZoneEndBot = damGayKhuc2DVec23 + double_0 * damGayKhuc2DVec2_2
		};
	}

	private static double b7BePXcPb7G(double double_0)
	{
		return Math.Round(double_0 / 5.0) * 5.0;
	}

	private static double qdIeP0blU9U(double double_0)
	{
		return Math.Round(double_0 / 10.0) * 10.0;
	}

	internal static bool G32OduQxYHB9nBXx16G4()
	{
		return D3ynMDQxFPjvCJ1j2y64 == null;
	}
}
