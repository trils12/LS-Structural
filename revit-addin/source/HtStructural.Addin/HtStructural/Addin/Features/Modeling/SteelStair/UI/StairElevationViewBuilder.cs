using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairElevationViewBuilder
{
	public const string Key = "ELEV|FRONT";

	private static object M5rxrHQ385yFbA7e7Js7;

	public static StairDrawingView Ns5e5d7yfhy(StairDrawingContext stairDrawingContext_0, int int_0)
	{
		StairDrawingView stairDrawingView = new StairDrawingView
		{
			Key = "ELEV|FRONT",
			Kind = StairViewKind.Elevation,
			Scale = int_0,
			Order = 400,
			Title = "MẶT ĐỨNG CẦU THANG",
			Subtitle = "TRỤC A"
		};
		StairViewDrawer stairViewDrawer = new StairViewDrawer(stairDrawingView, stairDrawingContext_0.Edit("ELEV|FRONT"));
		SteelStairDesign design = stairDrawingContext_0.Design;
		SteelStairGeometry geometry = stairDrawingContext_0.Geometry;
		double totalLengthMm = geometry.TotalLengthMm;
		double totalHeightMm = geometry.TotalHeightMm;
		Math.Max(20.0, design.LandingBeamProfile.SectionHeightMm);
		stairViewDrawer.Line(0.0 - stairViewDrawer.P(10.0), 0.0, totalLengthMm + stairViewDrawer.P(10.0), 0.0, "HT_net khung");
		for (double num = 0.0 - stairViewDrawer.P(8.0); num < totalLengthMm + stairViewDrawer.P(8.0); num += stairViewDrawer.P(3.0))
		{
			stairViewDrawer.Line(num, 0.0, num - stairViewDrawer.P(1.6), 0.0 - stairViewDrawer.P(1.6), "HT_Hatch");
		}
		ViewProjectionFrame frame = new ViewProjectionFrame(V3.UnitX, V3.UnitZ, V3.UnitY);
		StairSolidProjector.F9Se1n34Y0K(stairViewDrawer, stairDrawingContext_0.Model, new StairViewProjection
		{
			Frame = frame,
			Filter = (StairPart part) => part.Role != StairPartRole.AnchorBolt
		});
		if (design.CreateColumns)
		{
			double[] array = new double[2] { 0.0, totalLengthMm };
			foreach (double num3 in array)
			{
				stairViewDrawer.Line(num3, 0.0 - stairViewDrawer.P(4.0), num3, totalHeightMm + stairViewDrawer.P(4.0), "HT_grid", "CENTER");
			}
		}
		List<double> list = (from z in geometry.Landings.Select((StairLandingGeometry item) => item.TopZ).Distinct()
			orderby z
			select z).ToList();
		if (!list.Contains(0.0))
		{
			list.Insert(0, 0.0);
		}
		foreach (StairLandingGeometry landing in geometry.Landings)
		{
			string text = stairDrawingContext_0.Elevation(landing.TopZ);
			if (landing.IsFloorLevel && !string.IsNullOrWhiteSpace(landing.LevelName))
			{
				text = text + " (" + landing.LevelName + ")";
			}
			stairViewDrawer.NEPe5jW5pOl("LV|" + landing.StationIndex.ToString(CultureInfo.InvariantCulture), totalLengthMm + stairViewDrawer.P(6.0), landing.TopZ, text);
		}
		double double_ = 0.0 - stairViewDrawer.P(10.0);
		double posX = 0.0 - stairViewDrawer.P(17.0);
		stairViewDrawer.iiAe5M2E9Se("DIM|Z1", list, 0.0, double_);
		stairViewDrawer.DimV("DIM|Z2", 0.0, 0.0, 0.0, totalHeightMm, posX);
		double double_2 = 0.0 - stairViewDrawer.P(8.0);
		double num4 = 0.0 - stairViewDrawer.P(15.0);
		stairViewDrawer.J6Ce5lUYal0("DIM|X1", new double[4]
		{
			0.0,
			design.LandingDepthMm,
			design.LandingDepthMm + design.FlightRunMm,
			totalLengthMm
		}, 0.0, double_2);
		stairViewDrawer.DimH("DIM|X2", 0.0, 0.0, totalLengthMm, 0.0, num4);
		stairViewDrawer.Axis("AX|X0", 0.0, 0.0 - stairViewDrawer.P(4.0), 0.0, num4 - stairViewDrawer.P(8.0), "1");
		stairViewDrawer.Axis("AX|X1", totalLengthMm, 0.0 - stairViewDrawer.P(4.0), totalLengthMm, num4 - stairViewDrawer.P(8.0), "2");
		stairViewDrawer.Title(totalLengthMm / 2.0, num4 - stairViewDrawer.P(20.0), stairDrawingView.Title, stairDrawingView.Subtitle);
		stairViewDrawer.F1Ne5cmS9vn(stairDrawingContext_0.Model);
		return stairDrawingView;
	}

	internal static bool F7iFCcQ35tqmKgpech7Q()
	{
		return M5rxrHQ385yFbA7e7Js7 == null;
	}
}
