using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairPlanViewBuilder
{
	internal static object TwKdx9Q32OYcn55ih5kT;

	public static string PQ8e51N0blb(int int_0)
	{
		return "PLAN|S" + int_0.ToString(CultureInfo.InvariantCulture);
	}

	public static StairDrawingView oYMe57FSaeQ(StairDrawingContext stairDrawingContext_0, int int_0, int int_1)
	{
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		string text = PQ8e51N0blb(int_0);
		StairDrawingView stairDrawingView = new StairDrawingView
		{
			Key = text,
			Kind = StairViewKind.Plan,
			Scale = int_1,
			Order = 100 + int_0,
			Title = "MẶT BẰNG CẦU THANG",
			Subtitle = stairDrawingContext_0.dCBe5f94JYZ(int_0)
		};
		StairViewDrawer stairViewDrawer = new StairViewDrawer(stairDrawingView, stairDrawingContext_0.Edit(text));
		SteelStairDesign design = stairDrawingContext_0.Design;
		SteelStairGeometry geometry = stairDrawingContext_0.Geometry;
		double totalLengthMm = geometry.TotalLengthMm;
		double QTxJeBgxWZL = geometry.TotalWidthMm;
		StairFlightGeometry stairFlightGeometry = stairDrawingContext_0.SFJe5h0O7Ui(int_0 * 2);
		StairFlightGeometry stairFlightGeometry2 = stairDrawingContext_0.SFJe5h0O7Ui(int_0 * 2 + 1);
		StairLandingGeometry stairLandingGeometry2 = stairDrawingContext_0.Landing(int_0 * 2);
		StairLandingGeometry stairLandingGeometry3 = stairDrawingContext_0.Landing(int_0 * 2 + 1);
		if (stairFlightGeometry == null || stairFlightGeometry2 == null || stairLandingGeometry2 == null || stairLandingGeometry3 == null)
		{
			return stairDrawingView;
		}
		StairSolidModel model = stairDrawingContext_0.Model;
		StairLandingGeometry stairLandingGeometry4 = stairDrawingContext_0.Landing(int_0 * 2 + 2);
		double num = ((!design.CreateTreadsAndLandings) ? 0.0 : design.LandingPlateThicknessMm);
		double num2 = Math.Max(20.0, design.LandingBeamProfile.SectionHeightMm);
		int treadCount = stairFlightGeometry.TreadCount;
		double num3 = stairViewDrawer.P(28.0);
		double num4 = ((model.GridY.Count <= 0) ? 0.0 : model.GridY[0]);
		double num5 = ((model.GridY.Count <= 1) ? QTxJeBgxWZL : model.GridY[model.GridY.Count - 1]);
		stairViewDrawer.Axis("AX|X0", 0.0, QTxJeBgxWZL + stairViewDrawer.P(4.0), 0.0, 0.0 - num3, "1");
		stairViewDrawer.Axis("AX|X1", totalLengthMm, QTxJeBgxWZL + stairViewDrawer.P(4.0), totalLengthMm, 0.0 - num3, "2");
		stairViewDrawer.Axis("AX|Y0", totalLengthMm + stairViewDrawer.P(4.0), num4, 0.0 - num3, num4, "A");
		stairViewDrawer.Axis("AX|Y1", totalLengthMm + stairViewDrawer.P(4.0), num5, 0.0 - num3, num5, "B");
		double d3nJebyXgUF = (stairLandingGeometry2.IsGround ? (-1.0) : (stairLandingGeometry2.TopZ - num - num2 - 60.0));
		double C4NJevf5bWW = ((stairLandingGeometry4 == null) ? (stairLandingGeometry2.TopZ + 1500.0) : (stairLandingGeometry4.TopZ - num - num2 - 30.0));
		ViewProjectionFrame dtZql0TDrji3ljh9Mvi6 = new ViewProjectionFrame(V3.UnitX, V3.UnitY, -V3.UnitZ);
		bool LedJeDt5K4w = design.CreateRailing && stairDrawingContext_0.Settings.ShowRailingOnPlan;
		StairViewProjection vasuWeukqephL4tgRqf = new StairViewProjection
		{
			Frame = dtZql0TDrji3ljh9Mvi6,
			Cut = ClipPlane.f61euoDCOGF(new V3(0.0, 0.0, C4NJevf5bWW), -V3.UnitZ),
			HiddenFor = (PartKind kind) => kind == PartKind.Member,
			Filter = (StairPart part) => (LedJeDt5K4w || !StairViewAnnotationHelper.Jkoe1ZTgxTb.Contains(part.Role)) && part.Role != StairPartRole.AnchorBolt && StairViewAnnotationHelper.j1He1MpMxrJ(part, d3nJebyXgUF, C4NJevf5bWW)
		};
		vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(0.0, 0.0, d3nJebyXgUF), V3.UnitZ));
		StairSolidProjector.F9Se1n34Y0K(stairViewDrawer, model, vasuWeukqephL4tgRqf);
		foreach (double[] wallRect in model.WallRects)
		{
			StairViewAnnotationHelper.ioMe1cAepj6(stairViewDrawer, wallRect[0], wallRect[1], wallRect[2], wallRect[3], "TƯỜNG BTCT");
		}
		foreach (double[] item in from b in model.SlabBoxes
			where !(b[5] < d3nJebyXgUF - 1.0) && b[4] <= C4NJevf5bWW
			group b by Math.Round(b[0]) + "|" + Math.Round(b[2]) into g
			select g.First())
		{
			StairViewAnnotationHelper.ioMe1cAepj6(stairViewDrawer, item[0], item[1], item[2], item[3], "SÀN BTCT");
		}
		if (stairDrawingContext_0.Settings.ShowStepNumbers)
		{
			FOqe5O4XlJA(stairViewDrawer, stairDrawingContext_0, stairFlightGeometry, stairFlightGeometry2);
		}
		double num6 = Math.Max(1.0, stairFlightGeometry.ActualTreadMm);
		double num7 = (stairLandingGeometry3.MinX + stairLandingGeometry3.MaxX) / 2.0;
		double num8 = (stairFlightGeometry.LaneMinY + stairFlightGeometry.LaneMaxY) / 2.0;
		double num9 = (stairFlightGeometry2.LaneMinY + stairFlightGeometry2.LaneMaxY) / 2.0;
		List<Point> ilist_ = new List<Point>
		{
			new Point(stairFlightGeometry.StartX + stairFlightGeometry.Direction * num6 * 0.5, num8),
			new Point(num7, num8),
			new Point(num7, num9),
			new Point(stairFlightGeometry2.EndX - stairFlightGeometry2.Direction * Math.Max(1.0, stairFlightGeometry2.ActualTreadMm) * 0.5, num9)
		};
		stairViewDrawer.pEie5ipP1t8(ilist_, "LÊN");
		stairViewDrawer.NEPe5jW5pOl("LV|FLOOR", (stairLandingGeometry2.MinX + stairLandingGeometry2.MaxX) / 2.0 - stairViewDrawer.P(6.0), QTxJeBgxWZL * 0.25, stairDrawingContext_0.Elevation(stairLandingGeometry2.TopZ));
		stairViewDrawer.NEPe5jW5pOl("LV|MID", (stairLandingGeometry3.MinX + stairLandingGeometry3.MaxX) / 2.0 - stairViewDrawer.P(6.0), QTxJeBgxWZL * 0.25, stairDrawingContext_0.Elevation(stairLandingGeometry3.TopZ));
		double num10 = (stairFlightGeometry.StringerYA + stairFlightGeometry.StringerYB) / 2.0 + stairViewDrawer.P(2.0) + (stairDrawingContext_0.Edit(StairSectionViewBuilder.A6ue5E5bAii(stairFlightGeometry.FlightIndex))?.SectionCutOffsetMm ?? 0.0);
		double num11 = (stairFlightGeometry2.StringerYA + stairFlightGeometry2.StringerYB) / 2.0 + stairViewDrawer.P(2.0) + (stairDrawingContext_0.Edit(StairSectionViewBuilder.A6ue5E5bAii(stairFlightGeometry2.FlightIndex))?.SectionCutOffsetMm ?? 0.0);
		string string_ = (stairFlightGeometry.FlightIndex + 1).ToString(CultureInfo.InvariantCulture);
		string string_2 = (stairFlightGeometry2.FlightIndex + 1).ToString(CultureInfo.InvariantCulture);
		if (stairDrawingContext_0.Settings.IncludeFlightSections)
		{
			stairViewDrawer.NvJe5NFIlB7("SM|F" + stairFlightGeometry.FlightIndex, 0.0 - stairViewDrawer.P(4.0), num10, totalLengthMm + stairViewDrawer.P(4.0), num10, string_, 0.0, 1.0);
			stairViewDrawer.NvJe5NFIlB7("SM|F" + stairFlightGeometry2.FlightIndex, 0.0 - stairViewDrawer.P(4.0), num11, totalLengthMm + stairViewDrawer.P(4.0), num11, string_2, 0.0, 1.0);
		}
		if (int_0 == 0 && stairDrawingContext_0.Settings.IncludeCrossSection && treadCount > 0)
		{
			double num12 = StairSectionViewBuilder.hcwe5ojkv5t(stairDrawingContext_0, stairFlightGeometry) - (stairDrawingContext_0.Edit("XSEC|A")?.SectionCutOffsetMm ?? 0.0);
			stairViewDrawer.NvJe5NFIlB7("SM|A", num12, 0.0 - stairViewDrawer.P(4.0), num12, QTxJeBgxWZL + stairViewDrawer.P(4.0), "A", -1.0, 0.0);
		}
		double double_ = 0.0 - stairViewDrawer.P(12.0);
		double num13 = 0.0 - stairViewDrawer.P(19.0);
		double landingDepthMm = design.LandingDepthMm;
		string text2 = ((treadCount <= 0) ? string.Empty : (treadCount.ToString(CultureInfo.InvariantCulture) + "x" + StairDrawingContext.fcee5B731GT(stairFlightGeometry.ActualTreadMm) + "=" + StairDrawingContext.fcee5B731GT(design.FlightRunMm)));
		stairViewDrawer.J6Ce5lUYal0("DIM|X1", new double[4]
		{
			0.0,
			landingDepthMm,
			landingDepthMm + design.FlightRunMm,
			totalLengthMm
		}, 0.0, double_, new string[3]
		{
			string.Empty,
			text2,
			string.Empty
		});
		stairViewDrawer.DimH("DIM|X2", 0.0, 0.0, totalLengthMm, 0.0, num13);
		stairViewDrawer.iiAe5M2E9Se("DIM|Y1", new double[4]
		{
			0.0,
			design.StairWidthMm,
			design.StairWidthMm + design.FlightGapMm,
			QTxJeBgxWZL
		}, 0.0, double_);
		stairViewDrawer.DimV("DIM|Y2", 0.0, 0.0, 0.0, QTxJeBgxWZL, num13);
		StairViewAnnotationHelper.TVwe1xah5rv(stairViewDrawer, dtZql0TDrji3ljh9Mvi6, model.Parts.Where((StairPart part) => StairViewAnnotationHelper.vvMe13pdoOn.Contains(part.Role) && StairViewAnnotationHelper.j1He1MpMxrJ(part, d3nJebyXgUF, C4NJevf5bWW) && (part.Role != StairPartRole.Column || part.Mark.Length > 0)), (StairPart part) => JIKe5qU7JbT(part, QTxJeBgxWZL));
		stairViewDrawer.bPXe5xkyYDW(QTxJeBgxWZL + stairViewDrawer.P(9.0), stairViewDrawer.P(6.5));
		StairViewAnnotationHelper.USLe1NjEZWV(stairViewDrawer, dtZql0TDrji3ljh9Mvi6, StairViewAnnotationHelper.tmCe1joTZj0(stairDrawingContext_0, model.Joints.Where((StairJoint joint) => joint.Type != StairJointType.TreadCleat && joint.Type != StairJointType.PostBase && joint.Location.Z >= d3nJebyXgUF && joint.Location.Z <= C4NJevf5bWW), bool_0: true, stairDrawingView.Key), 6.0, -6.0);
		double num14 = 0.0 - num3;
		stairViewDrawer.Title(totalLengthMm / 2.0, num14 - stairViewDrawer.P(12.0), stairDrawingView.Title, stairDrawingView.Subtitle);
		stairViewDrawer.F1Ne5cmS9vn(stairDrawingContext_0.Model);
		CMXe5gCG0Ae(stairDrawingView, stairDrawingContext_0, stairFlightGeometry, stairFlightGeometry2, stairLandingGeometry3);
		return stairDrawingView;
	}

	private static void FOqe5O4XlJA(StairViewDrawer stairViewDrawer_0, object object_1, object object_2, object object_3)
	{
		int num = 1;
		StairFlightGeometry[] array = new StairFlightGeometry[2]
		{
			(StairFlightGeometry)object_2,
			(StairFlightGeometry)object_3
		};
		foreach (StairFlightGeometry stairFlightGeometry in array)
		{
			double y = (stairFlightGeometry.StringerYA + stairFlightGeometry.StringerYB) / 2.0 - stairViewDrawer_0.P(3.0);
			for (int j = 1; j <= stairFlightGeometry.TreadCount; j++)
			{
				double x = stairFlightGeometry.StartX + stairFlightGeometry.Direction * stairFlightGeometry.ActualTreadMm * ((double)j - 0.5);
				stairViewDrawer_0.Text("STEP|" + stairFlightGeometry.FlightIndex + "|" + j, x, y, num.ToString(CultureInfo.InvariantCulture), StairViewDrawer.SmallMm);
				num++;
			}
		}
	}

	private static V3 JIKe5qU7JbT(StairPart stairPart_0, double double_0)
	{
		V3 result = StairSolidProjector.Anchor(stairPart_0);
		if (stairPart_0.Kind == PartKind.Member && (stairPart_0.AxisEnd - stairPart_0.AxisStart).Length > 1.0)
		{
			result = stairPart_0.AxisStart + (stairPart_0.AxisEnd - stairPart_0.AxisStart) * 0.3;
		}
		return result;
	}

	private static void CMXe5gCG0Ae(StairDrawingView gofOiBe8fRvqOlKSW217_0, StairDrawingContext stairDrawingContext_0, object object_1, object object_2, object object_3)
	{
		SteelStairDesign design = stairDrawingContext_0.Design;
		double totalWidthMm = stairDrawingContext_0.Geometry.TotalWidthMm;
		double totalLengthMm = stairDrawingContext_0.Geometry.TotalLengthMm;
		double x = design.LandingDepthMm + design.FlightRunMm;
		gofOiBe8fRvqOlKSW217_0.Grips.Add(new StairDrawingGrip
		{
			Parameter = "FlightRunMm",
			X = x,
			Y = totalWidthMm / 2.0,
			DirX = 1.0,
			DirY = 0.0,
			Factor = 1.0,
			BaseValue = design.FlightRunMm,
			Label = "Chiếu bằng vế"
		});
		gofOiBe8fRvqOlKSW217_0.Grips.Add(new StairDrawingGrip
		{
			Parameter = "LandingDepthMm",
			X = totalLengthMm,
			Y = totalWidthMm / 2.0,
			DirX = 1.0,
			DirY = 0.0,
			Factor = 0.5,
			BaseValue = design.LandingDepthMm,
			Label = "Sâu chiếu nghỉ"
		});
		gofOiBe8fRvqOlKSW217_0.Grips.Add(new StairDrawingGrip
		{
			Parameter = "StairWidthMm",
			X = totalLengthMm / 2.0,
			Y = totalWidthMm,
			DirX = 0.0,
			DirY = 1.0,
			Factor = 0.5,
			BaseValue = design.StairWidthMm,
			Label = "Rộng mỗi vế"
		});
		gofOiBe8fRvqOlKSW217_0.Grips.Add(new StairDrawingGrip
		{
			Parameter = "FlightGapMm",
			X = design.LandingDepthMm + design.FlightRunMm / 2.0,
			Y = design.StairWidthMm + design.FlightGapMm / 2.0,
			DirX = 0.0,
			DirY = 1.0,
			Factor = 1.0,
			BaseValue = design.FlightGapMm,
			Label = "Khe giữa hai vế"
		});
	}

	internal static bool c2ub4GQ3fBWUu0jbfGDV()
	{
		return TwKdx9Q32OYcn55ih5kT == null;
	}
}
