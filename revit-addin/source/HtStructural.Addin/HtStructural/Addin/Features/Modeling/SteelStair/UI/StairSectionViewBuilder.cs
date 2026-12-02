using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairSectionViewBuilder
{
	private sealed class RNVuruJehCRNDyWUOqNx
	{
		public StairFlightGeometry C4HJewp5iKg;

		public double Il9JeQKA8pn;

		public double CutDepth;

		public double Bottom;

		public double otoJe659Tey;

		public double OuOJerVc7Qr;

		public double UBoJeXfE3UJ;

		public double jqcJe01O9JK;

		private static object gF8KnU27HYQCSrSAIdgE;

		internal static bool sLHQko27UKqZeBfBbfra()
		{
			return gF8KnU27HYQCSrSAIdgE == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public StairFlightGeometry zBrJe7L9UTU;

		public StairDrawingContext dUEJeOXLCko;

		public double BcyJeqtys0B;

		public double eakJeghMEPt;

		public int gSeJea9XO9K;

		public StairLandingGeometry top;

		public double pmNJeKq2wI3;

		public double PWBJeEtwJxG;

		public double gsNJe4FCPqk;

		public double u78JeotCMf6;

		internal static _003C_003Ec__DisplayClass2_0 YE64FZ27l8xQStZEWBu9;

		internal double EnZJe2aoOJ8(double t)
		{
			return zBrJe7L9UTU.StartX + (zBrJe7L9UTU.EndX - zBrJe7L9UTU.StartX) * t;
		}

		internal double IUgJefeEhPF(double x)
		{
			return dUEJeOXLCko.CQce50gvvYs(zBrJe7L9UTU, x) - BcyJeqtys0B / eakJeghMEPt;
		}

		internal bool VnXJeIitRAK(StairPart p)
		{
			if (p.Role != StairPartRole.Stringer || p.FlightIndex != gSeJea9XO9K)
			{
				return false;
			}
			return Math.Abs(p.AxisStart.Y - zBrJe7L9UTU.StringerYB) < 1.0;
		}

		internal bool keWJeyNQ1BJ(StairPart p)
		{
			if (p.Role != StairPartRole.Tread)
			{
				return false;
			}
			return p.FlightIndex == gSeJea9XO9K;
		}

		internal bool ulcJeS1RunK(StairPart p)
		{
			if (p.Role != StairPartRole.InnerBeam)
			{
				return false;
			}
			return p.LandingIndex == top.StationIndex;
		}

		internal bool NEkJeWWWodA(StairPart p)
		{
			if ((p.Role != StairPartRole.MidBeam && p.Role != StairPartRole.EdgeBeam) || p.LandingIndex != top.StationIndex || !(p.AxisStart.Y >= pmNJeKq2wI3 - 1.0))
			{
				return false;
			}
			return p.AxisStart.Y <= PWBJeEtwJxG;
		}

		internal bool eDHJe8ECp9T(StairPart p)
		{
			if (p.Role == StairPartRole.Column)
			{
				return p.AxisStart.Y > pmNJeKq2wI3;
			}
			return false;
		}

		internal bool OYKJe5DZvbX(StairPart p)
		{
			if (p.Role != StairPartRole.RailingPost)
			{
				return false;
			}
			return p.FlightIndex == gSeJea9XO9K;
		}

		internal double RsdJeuDG3pQ(StairPlateGeometry item)
		{
			return Math.Abs((item.MinX + item.MaxX) / 2.0 - EnZJe2aoOJ8(0.6));
		}

		internal bool B4vJe1d96ZE(StairJoint joint)
		{
			if (joint.Type == StairJointType.TreadCleat || joint.Type == StairJointType.PostBase || !(joint.Location.Y >= pmNJeKq2wI3 - 1.0) || !(joint.Location.Y <= PWBJeEtwJxG) || !(joint.Location.Z >= gsNJe4FCPqk - 1.0) || !(joint.Location.Z <= u78JeotCMf6))
			{
				return false;
			}
			if (joint.FlightIndex == gSeJea9XO9K)
			{
				return true;
			}
			return joint.FlightIndex < 0;
		}

		internal static bool e2SBtM27M1hCy1YSlQZv()
		{
			return YE64FZ27l8xQStZEWBu9 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public StairDrawingContext y8aJeYCH6jD;

		public double wGcJed8HRRc;

		public StairSolidModel model;

		private static _003C_003Ec__DisplayClass4_0 YDrItO27xYQNFbkXA7IN;

		internal double zTdJekmnJ8P(StairFlightGeometry f)
		{
			return y8aJeYCH6jD.CQce50gvvYs(f, wGcJed8HRRc);
		}

		internal double moPJeAncJGx(StairFlightGeometry f)
		{
			return y8aJeYCH6jD.CQce50gvvYs(f, wGcJed8HRRc);
		}

		internal StairPart jYXJeFAplP8(StairPartRole role, int flightIndex)
		{
			return model.Parts.FirstOrDefault((StairPart p) =>
			{
				if (p.Role != role)
				{
					return false;
				}
				return flightIndex < 0 || p.FlightIndex == flightIndex;
			});
		}

		internal static bool dDxGcW27mKqrUYC2OCqH()
		{
			return YDrItO27xYQNFbkXA7IN == null;
		}
	}

	private static object fvXRoiQ3yptQPE4tdhSZ;

	public static string A6ue5E5bAii(int int_0)
	{
		return "SEC|F" + int_0.ToString(CultureInfo.InvariantCulture);
	}

	public static StairDrawingView M92e54LiTaX(StairDrawingContext stairDrawingContext_0, int int_0, int int_1)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals123 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals123.dUEJeOXLCko = stairDrawingContext_0;
		CS_0024_003C_003E8__locals123.gSeJea9XO9K = int_0;
		string text = A6ue5E5bAii(CS_0024_003C_003E8__locals123.gSeJea9XO9K);
		string text2 = (CS_0024_003C_003E8__locals123.gSeJea9XO9K + 1).ToString(CultureInfo.InvariantCulture);
		CS_0024_003C_003E8__locals123.zBrJe7L9UTU = CS_0024_003C_003E8__locals123.dUEJeOXLCko.SFJe5h0O7Ui(CS_0024_003C_003E8__locals123.gSeJea9XO9K);
		StairDrawingView stairDrawingView = new StairDrawingView
		{
			Key = text,
			Kind = StairViewKind.FlightSection,
			Scale = int_1,
			Order = 200 + CS_0024_003C_003E8__locals123.gSeJea9XO9K,
			Title = "MẶT CẮT " + text2 + "-" + text2,
			Subtitle = ((CS_0024_003C_003E8__locals123.zBrJe7L9UTU == null) ? string.Empty : ("VẾ " + text2 + " - " + CS_0024_003C_003E8__locals123.dUEJeOXLCko.dCBe5f94JYZ(CS_0024_003C_003E8__locals123.zBrJe7L9UTU.StoryIndex)))
		};
		if (CS_0024_003C_003E8__locals123.zBrJe7L9UTU != null)
		{
			StairViewDrawer stairViewDrawer = new StairViewDrawer(stairDrawingView, CS_0024_003C_003E8__locals123.dUEJeOXLCko.Edit(text));
			SteelStairDesign design = CS_0024_003C_003E8__locals123.dUEJeOXLCko.Design;
			SteelStairGeometry geometry = CS_0024_003C_003E8__locals123.dUEJeOXLCko.Geometry;
			double totalLengthMm = geometry.TotalLengthMm;
			StairLandingGeometry stairLandingGeometry2 = CS_0024_003C_003E8__locals123.dUEJeOXLCko.Landing(CS_0024_003C_003E8__locals123.zBrJe7L9UTU.FromLandingIndex);
			CS_0024_003C_003E8__locals123.top = CS_0024_003C_003E8__locals123.dUEJeOXLCko.Landing(CS_0024_003C_003E8__locals123.zBrJe7L9UTU.ToLandingIndex);
			double num = Math.Max(20.0, design.LandingBeamProfile.SectionHeightMm);
			CS_0024_003C_003E8__locals123.BcyJeqtys0B = Math.Max(20.0, design.StringerProfile.SectionHeightMm);
			double num2 = (design.CreateRailing ? design.RailingHeightMm : 0.0);
			double num3 = CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ - Math.Max(num, CS_0024_003C_003E8__locals123.BcyJeqtys0B) - stairViewDrawer.P(6.0);
			double num4 = CS_0024_003C_003E8__locals123.zBrJe7L9UTU.TopZ + Math.Max(num2, num) + stairViewDrawer.P(6.0);
			bool num5 = stairLandingGeometry2?.IsGround ?? false;
			bool flag = num5;
			if (num5)
			{
				num3 = CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ - stairViewDrawer.P(8.0);
			}
			if (flag)
			{
				stairViewDrawer.Line(0.0 - stairViewDrawer.P(8.0), CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ, totalLengthMm + stairViewDrawer.P(8.0), CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ, "HT_net khung");
				for (double num6 = 0.0 - stairViewDrawer.P(6.0); num6 < totalLengthMm + stairViewDrawer.P(6.0); num6 += stairViewDrawer.P(3.0))
				{
					stairViewDrawer.Line(num6, CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ, num6 - stairViewDrawer.P(1.6), CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ - stairViewDrawer.P(1.6), "HT_Hatch");
				}
			}
			StairSolidModel model = CS_0024_003C_003E8__locals123.dUEJeOXLCko.Model;
			StairViewEdit edit = stairViewDrawer.Edit;
			CS_0024_003C_003E8__locals123.pmNJeKq2wI3 = (CS_0024_003C_003E8__locals123.zBrJe7L9UTU.StringerYA + CS_0024_003C_003E8__locals123.zBrJe7L9UTU.StringerYB) / 2.0 + (edit?.SectionCutOffsetMm ?? 0.0);
			bool flag2 = CS_0024_003C_003E8__locals123.zBrJe7L9UTU.FlightIndex % 2 == 0;
			CS_0024_003C_003E8__locals123.PWBJeEtwJxG = ((!flag2) ? (geometry.TotalWidthMm + 2000.0) : (CS_0024_003C_003E8__locals123.zBrJe7L9UTU.LaneMaxY + design.FlightGapMm / 2.0));
			if (edit != null && edit.SectionDepthMm > 1.0)
			{
				CS_0024_003C_003E8__locals123.PWBJeEtwJxG = CS_0024_003C_003E8__locals123.pmNJeKq2wI3 + edit.SectionDepthMm;
			}
			CS_0024_003C_003E8__locals123.PWBJeEtwJxG = Math.Max(CS_0024_003C_003E8__locals123.PWBJeEtwJxG, CS_0024_003C_003E8__locals123.pmNJeKq2wI3 + 20.0);
			ViewProjectionFrame dtZql0TDrji3ljh9Mvi6 = new ViewProjectionFrame(V3.UnitX, V3.UnitZ, V3.UnitY);
			CS_0024_003C_003E8__locals123.gsNJe4FCPqk = (flag ? (-1.0) : (num3 + stairViewDrawer.P(2.0)));
			CS_0024_003C_003E8__locals123.u78JeotCMf6 = num4 - stairViewDrawer.P(2.0);
			if (edit != null && edit.HasCrop)
			{
				CS_0024_003C_003E8__locals123.gsNJe4FCPqk = Math.Max(CS_0024_003C_003E8__locals123.gsNJe4FCPqk, edit.CropMinY.Value);
				CS_0024_003C_003E8__locals123.u78JeotCMf6 = Math.Min(CS_0024_003C_003E8__locals123.u78JeotCMf6, edit.CropMaxY.Value);
			}
			StairViewProjection vasuWeukqephL4tgRqf = new StairViewProjection
			{
				Frame = dtZql0TDrji3ljh9Mvi6,
				Cut = ClipPlane.f61euoDCOGF(new V3(0.0, CS_0024_003C_003E8__locals123.pmNJeKq2wI3, 0.0), V3.UnitY),
				Filter = (StairPart part) => part.Role != StairPartRole.AnchorBolt
			};
			vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(0.0, CS_0024_003C_003E8__locals123.PWBJeEtwJxG, 0.0), -V3.UnitY));
			vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(0.0, 0.0, CS_0024_003C_003E8__locals123.gsNJe4FCPqk), V3.UnitZ));
			vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(0.0, 0.0, CS_0024_003C_003E8__locals123.u78JeotCMf6), -V3.UnitZ));
			if (edit != null && edit.HasCrop)
			{
				vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(edit.CropMinX.Value, 0.0, 0.0), V3.UnitX));
				vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(edit.CropMaxX.Value, 0.0, 0.0), -V3.UnitX));
			}
			StairSolidProjector.F9Se1n34Y0K(stairViewDrawer, model, vasuWeukqephL4tgRqf);
			if (design.CreateColumns && !flag2)
			{
				double num7 = Math.Max(20.0, design.ColumnProfile.SectionHeightMm);
				double[] array = new double[2] { 0.0, totalLengthMm };
				foreach (double num9 in array)
				{
					stairViewDrawer.Line(num9, Math.Max(0.0, CS_0024_003C_003E8__locals123.gsNJe4FCPqk), num9, CS_0024_003C_003E8__locals123.u78JeotCMf6, "HT_grid", "CENTER");
					if (!(CS_0024_003C_003E8__locals123.gsNJe4FCPqk <= 1.0))
					{
						stairViewDrawer.BreakLine(num9 - num7, CS_0024_003C_003E8__locals123.gsNJe4FCPqk, num9 + num7, CS_0024_003C_003E8__locals123.gsNJe4FCPqk);
					}
					if (!(CS_0024_003C_003E8__locals123.u78JeotCMf6 >= geometry.TotalHeightMm - 1.0))
					{
						stairViewDrawer.BreakLine(num9 - num7, CS_0024_003C_003E8__locals123.u78JeotCMf6, num9 + num7, CS_0024_003C_003E8__locals123.u78JeotCMf6);
					}
				}
			}
			stairViewDrawer.NEPe5jW5pOl("LV|BOT", CS_0024_003C_003E8__locals123.zBrJe7L9UTU.StartX - CS_0024_003C_003E8__locals123.zBrJe7L9UTU.Direction * stairViewDrawer.P(10.0), CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ, CS_0024_003C_003E8__locals123.dUEJeOXLCko.Elevation(CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ), 0.0 - CS_0024_003C_003E8__locals123.zBrJe7L9UTU.Direction);
			stairViewDrawer.NEPe5jW5pOl("LV|TOP", CS_0024_003C_003E8__locals123.zBrJe7L9UTU.EndX + CS_0024_003C_003E8__locals123.zBrJe7L9UTU.Direction * stairViewDrawer.P(10.0), CS_0024_003C_003E8__locals123.zBrJe7L9UTU.TopZ, CS_0024_003C_003E8__locals123.dUEJeOXLCko.Elevation(CS_0024_003C_003E8__locals123.zBrJe7L9UTU.TopZ), CS_0024_003C_003E8__locals123.zBrJe7L9UTU.Direction);
			double num10 = ((CS_0024_003C_003E8__locals123.zBrJe7L9UTU.Direction <= 0.0) ? 1.0 : (-1.0)) * stairViewDrawer.P(12.0) + ((CS_0024_003C_003E8__locals123.zBrJe7L9UTU.Direction <= 0.0) ? totalLengthMm : 0.0);
			double num11 = ((CS_0024_003C_003E8__locals123.zBrJe7L9UTU.Direction <= 0.0) ? 1.0 : (-1.0)) * stairViewDrawer.P(19.0) + ((CS_0024_003C_003E8__locals123.zBrJe7L9UTU.Direction <= 0.0) ? totalLengthMm : 0.0);
			double double_ = CS_0024_003C_003E8__locals123.zBrJe7L9UTU.TopZ - CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ;
			string text3 = CS_0024_003C_003E8__locals123.zBrJe7L9UTU.RiserCount.ToString(CultureInfo.InvariantCulture) + "x" + StairDrawingContext.fcee5B731GT(CS_0024_003C_003E8__locals123.zBrJe7L9UTU.ActualRiserMm) + "=" + StairDrawingContext.fcee5B731GT(double_);
			stairViewDrawer.DimV("DIM|RISE", num10, CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ, num10, CS_0024_003C_003E8__locals123.zBrJe7L9UTU.TopZ, num10, text3);
			if (!flag && stairLandingGeometry2 != null)
			{
				stairViewDrawer.DimV("DIM|BEAM", num11, stairLandingGeometry2.TopZ - num, num11, stairLandingGeometry2.TopZ, num11);
			}
			double double_2 = num3 - stairViewDrawer.P(4.0);
			double num12 = num3 - stairViewDrawer.P(11.0);
			double landingDepthMm = design.LandingDepthMm;
			string text4 = CS_0024_003C_003E8__locals123.zBrJe7L9UTU.TreadCount.ToString(CultureInfo.InvariantCulture) + "x" + StairDrawingContext.fcee5B731GT(CS_0024_003C_003E8__locals123.zBrJe7L9UTU.ActualTreadMm) + "=" + StairDrawingContext.fcee5B731GT(design.FlightRunMm);
			stairViewDrawer.J6Ce5lUYal0("DIM|X1", new double[4]
			{
				0.0,
				landingDepthMm,
				landingDepthMm + design.FlightRunMm,
				totalLengthMm
			}, num3, double_2, new string[3]
			{
				string.Empty,
				text4,
				string.Empty
			});
			stairViewDrawer.DimH("DIM|X2", 0.0, num3, totalLengthMm, num3, num12);
			CS_0024_003C_003E8__locals123.eakJeghMEPt = Math.Max(0.2, Math.Cos(CS_0024_003C_003E8__locals123.dUEJeOXLCko.p6ee526QVib(CS_0024_003C_003E8__locals123.zBrJe7L9UTU)));
			double direction = CS_0024_003C_003E8__locals123.zBrJe7L9UTU.Direction;
			double num13 = CS_0024_003C_003E8__locals123.dUEJeOXLCko.p6ee526QVib(CS_0024_003C_003E8__locals123.zBrJe7L9UTU) * 180.0 / Math.PI;
			double x = CS_0024_003C_003E8__locals123.EnZJe2aoOJ8(0.82);
			stairViewDrawer.Text("TXT|SLOPE", x, CS_0024_003C_003E8__locals123.IUgJefeEhPF(x) - stairViewDrawer.P(5.0), "α = " + num13.ToString("0.0", CultureInfo.InvariantCulture) + "°", StairViewDrawer.TextMm);
			StairPart stairPart2 = model.Parts.FirstOrDefault((StairPart p) => p.Role == StairPartRole.Stringer && p.FlightIndex == CS_0024_003C_003E8__locals123.gSeJea9XO9K && Math.Abs(p.AxisStart.Y - CS_0024_003C_003E8__locals123.zBrJe7L9UTU.StringerYB) < 1.0);
			StairPart stairPart3 = model.Parts.FirstOrDefault((StairPart p) => p.Role == StairPartRole.Tread && p.FlightIndex == CS_0024_003C_003E8__locals123.gSeJea9XO9K);
			StairPart stairPart4 = ((CS_0024_003C_003E8__locals123.top != null) ? model.Parts.FirstOrDefault((StairPart p) => p.Role == StairPartRole.InnerBeam && p.LandingIndex == CS_0024_003C_003E8__locals123.top.StationIndex) : null);
			StairPart stairPart5 = ((CS_0024_003C_003E8__locals123.top != null) ? model.Parts.FirstOrDefault((StairPart p) => (p.Role == StairPartRole.MidBeam || p.Role == StairPartRole.EdgeBeam) && p.LandingIndex == CS_0024_003C_003E8__locals123.top.StationIndex && p.AxisStart.Y >= CS_0024_003C_003E8__locals123.pmNJeKq2wI3 - 1.0 && p.AxisStart.Y <= CS_0024_003C_003E8__locals123.PWBJeEtwJxG) : null);
			StairPart stairPart6 = (flag2 ? null : model.Parts.FirstOrDefault((StairPart p) => p.Role == StairPartRole.Column && p.AxisStart.Y > CS_0024_003C_003E8__locals123.pmNJeKq2wI3));
			StairPart stairPart7 = model.Parts.FirstOrDefault((StairPart p) => p.Role == StairPartRole.RailingPost && p.FlightIndex == CS_0024_003C_003E8__locals123.gSeJea9XO9K);
			double num14 = CS_0024_003C_003E8__locals123.EnZJe2aoOJ8(0.35);
			double num15 = (flag ? (CS_0024_003C_003E8__locals123.zBrJe7L9UTU.BottomZ + stairViewDrawer.P(3.5)) : double.MinValue);
			if (stairPart2 != null)
			{
				stairViewDrawer.Tag("TAG|STR", num14, CS_0024_003C_003E8__locals123.IUgJefeEhPF(num14) + stairViewDrawer.P(0.4), StairSolidProjector.PWle1Cke2YS(stairPart2), 0.0, 0.0, isManual: false, string.Empty, num14 + direction * stairViewDrawer.P(6.0), Math.Max(num15, CS_0024_003C_003E8__locals123.IUgJefeEhPF(num14) - stairViewDrawer.P(9.0)));
			}
			StairPlateGeometry stairPlateGeometry = (from item in CS_0024_003C_003E8__locals123.dUEJeOXLCko.GiNe5wA6vMw(CS_0024_003C_003E8__locals123.gSeJea9XO9K)
				orderby Math.Abs((item.MinX + item.MaxX) / 2.0 - CS_0024_003C_003E8__locals123.EnZJe2aoOJ8(0.6))
				select item).FirstOrDefault();
			if (stairPlateGeometry != null && stairPart3 != null)
			{
				double num16 = (stairPlateGeometry.MinX + stairPlateGeometry.MaxX) / 2.0;
				stairViewDrawer.Tag("TAG|TREAD", num16, stairPlateGeometry.TopZ - stairPlateGeometry.ThicknessMm / 2.0, StairSolidProjector.PWle1Cke2YS(stairPart3), 0.0, 0.0, isManual: false, string.Empty, num16 + direction * stairViewDrawer.P(4.0), Math.Max(num15 + stairViewDrawer.P(6.0), CS_0024_003C_003E8__locals123.IUgJefeEhPF(num16) - stairViewDrawer.P(18.0)));
			}
			if (stairPart4 != null)
			{
				stairViewDrawer.Tag("TAG|BEAM", CS_0024_003C_003E8__locals123.zBrJe7L9UTU.EndX, CS_0024_003C_003E8__locals123.top.TopZ - num / 2.0, StairSolidProjector.PWle1Cke2YS(stairPart4), direction * 8.0, -10.0);
			}
			if (stairPart5 != null)
			{
				double ax = (stairPart5.AxisStart.X + stairPart5.AxisEnd.X) / 2.0;
				stairViewDrawer.Tag("TAG|EDGE", ax, CS_0024_003C_003E8__locals123.top.TopZ - num * 0.7, StairSolidProjector.PWle1Cke2YS(stairPart5), direction * 4.0, -16.0);
			}
			if (stairPart6 != null)
			{
				double ax2 = ((direction <= 0.0) ? 0.0 : totalLengthMm);
				stairViewDrawer.Tag("TAG|COL", ax2, (num3 + num4) / 2.0 - stairViewDrawer.P(10.0), StairSolidProjector.PWle1Cke2YS(stairPart6), direction * 8.0, -6.0);
			}
			if (stairPart7 != null)
			{
				double num17 = CS_0024_003C_003E8__locals123.EnZJe2aoOJ8(0.55);
				double ay = CS_0024_003C_003E8__locals123.dUEJeOXLCko.CQce50gvvYs(CS_0024_003C_003E8__locals123.zBrJe7L9UTU, num17) + num2 * 0.6;
				stairViewDrawer.Tag("TAG|RAIL", num17, ay, StairSolidProjector.PWle1Cke2YS(stairPart7), (0.0 - direction) * 6.0, 10.0);
			}
			StairViewAnnotationHelper.USLe1NjEZWV(stairViewDrawer, dtZql0TDrji3ljh9Mvi6, StairViewAnnotationHelper.tmCe1joTZj0(CS_0024_003C_003E8__locals123.dUEJeOXLCko, model.Joints.Where((StairJoint joint) =>
			{
				if (joint.Type == StairJointType.TreadCleat || joint.Type == StairJointType.PostBase || !(joint.Location.Y >= CS_0024_003C_003E8__locals123.pmNJeKq2wI3 - 1.0) || !(joint.Location.Y <= CS_0024_003C_003E8__locals123.PWBJeEtwJxG) || !(joint.Location.Z >= CS_0024_003C_003E8__locals123.gsNJe4FCPqk - 1.0) || !(joint.Location.Z <= CS_0024_003C_003E8__locals123.u78JeotCMf6))
				{
					return false;
				}
				return joint.FlightIndex == CS_0024_003C_003E8__locals123.gSeJea9XO9K || joint.FlightIndex < 0;
			}), bool_0: false, stairDrawingView.Key), -5.0, -7.0);
			stairViewDrawer.Title(totalLengthMm / 2.0, num12 - stairViewDrawer.P(12.0), stairDrawingView.Title, stairDrawingView.Subtitle);
			stairViewDrawer.F1Ne5cmS9vn(CS_0024_003C_003E8__locals123.dUEJeOXLCko.Model);
			return stairDrawingView;
		}
		return stairDrawingView;
	}

	public static double hcwe5ojkv5t(object object_1, StairFlightGeometry stairFlightGeometry_0)
	{
		int num = Math.Max(1, (stairFlightGeometry_0.TreadCount + 1) / 2);
		return stairFlightGeometry_0.StartX + stairFlightGeometry_0.Direction * stairFlightGeometry_0.ActualTreadMm * ((double)num - 0.5);
	}

	public static StairDrawingView kEMe5kQR6Ix(StairDrawingContext stairDrawingContext_0, int int_0, int int_1)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals35 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals35.y8aJeYCH6jD = stairDrawingContext_0;
		StairFlightGeometry stairFlightGeometry = CS_0024_003C_003E8__locals35.y8aJeYCH6jD.SFJe5h0O7Ui(int_0 * 2);
		StairFlightGeometry stairFlightGeometry2 = CS_0024_003C_003E8__locals35.y8aJeYCH6jD.SFJe5h0O7Ui(int_0 * 2 + 1);
		StairDrawingView stairDrawingView = new StairDrawingView
		{
			Key = "XSEC|A",
			Kind = StairViewKind.CrossSection,
			Scale = int_1,
			Order = 300,
			Title = "MẶT CẮT A-A",
			Subtitle = "CẤU TẠO VẾ THANG"
		};
		if (stairFlightGeometry != null && stairFlightGeometry.TreadCount > 0)
		{
			StairViewDrawer stairViewDrawer = new StairViewDrawer(stairDrawingView, CS_0024_003C_003E8__locals35.y8aJeYCH6jD.Edit("XSEC|A"));
			SteelStairDesign design = CS_0024_003C_003E8__locals35.y8aJeYCH6jD.Design;
			StairViewEdit edit = stairViewDrawer.Edit;
			CS_0024_003C_003E8__locals35.wGcJed8HRRc = hcwe5ojkv5t(CS_0024_003C_003E8__locals35.y8aJeYCH6jD, stairFlightGeometry) - (edit?.SectionCutOffsetMm ?? 0.0);
			double num = ((edit != null && !(edit.SectionDepthMm <= 1.0)) ? edit.SectionDepthMm : 600.0);
			List<StairFlightGeometry> list = new List<StairFlightGeometry> { stairFlightGeometry };
			if (stairFlightGeometry2 != null && stairFlightGeometry2.TreadCount > 0)
			{
				list.Add(stairFlightGeometry2);
			}
			CS_0024_003C_003E8__locals35.model = CS_0024_003C_003E8__locals35.y8aJeYCH6jD.Model;
			ViewProjectionFrame frame = new ViewProjectionFrame(V3.UnitY, V3.UnitZ, -V3.UnitX);
			double num2 = list.Max((StairFlightGeometry f) => CS_0024_003C_003E8__locals35.y8aJeYCH6jD.CQce50gvvYs(f, CS_0024_003C_003E8__locals35.wGcJed8HRRc)) + (design.CreateRailing ? design.RailingHeightMm : 0.0) + 200.0;
			double num3 = list.Min((StairFlightGeometry f) => CS_0024_003C_003E8__locals35.y8aJeYCH6jD.CQce50gvvYs(f, CS_0024_003C_003E8__locals35.wGcJed8HRRc)) - 600.0;
			if (edit != null && edit.HasCrop)
			{
				num3 = Math.Max(num3, edit.CropMinY.Value);
				num2 = Math.Min(num2, edit.CropMaxY.Value);
			}
			StairViewProjection vasuWeukqephL4tgRqf = new StairViewProjection
			{
				Frame = frame,
				Cut = ClipPlane.f61euoDCOGF(new V3(CS_0024_003C_003E8__locals35.wGcJed8HRRc, 0.0, 0.0), -V3.UnitX),
				Filter = (StairPart part) => part.Role != StairPartRole.AnchorBolt && part.Role != StairPartRole.Column
			};
			vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(CS_0024_003C_003E8__locals35.wGcJed8HRRc - num, 0.0, 0.0), V3.UnitX));
			vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(0.0, 0.0, num3), V3.UnitZ));
			vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(0.0, 0.0, num2), -V3.UnitZ));
			if (edit != null && edit.HasCrop)
			{
				vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(0.0, edit.CropMinX.Value, 0.0), V3.UnitY));
				vasuWeukqephL4tgRqf.Limits.Add(ClipPlane.f61euoDCOGF(new V3(0.0, edit.CropMaxX.Value, 0.0), -V3.UnitY));
			}
			StairSolidProjector.F9Se1n34Y0K(stairViewDrawer, CS_0024_003C_003E8__locals35.model, vasuWeukqephL4tgRqf);
			double num4 = double.MaxValue;
			List<RNVuruJehCRNDyWUOqNx> list2 = new List<RNVuruJehCRNDyWUOqNx>();
			foreach (StairFlightGeometry item in list)
			{
				RNVuruJehCRNDyWUOqNx rNVuruJehCRNDyWUOqNx = beoe5Asd5Sv(stairViewDrawer, CS_0024_003C_003E8__locals35.y8aJeYCH6jD, item, CS_0024_003C_003E8__locals35.wGcJed8HRRc);
				list2.Add(rNVuruJehCRNDyWUOqNx);
				num4 = Math.Min(num4, rNVuruJehCRNDyWUOqNx.Bottom);
			}
			double totalWidthMm = CS_0024_003C_003E8__locals35.y8aJeYCH6jD.Geometry.TotalWidthMm;
			double double_ = num4 - stairViewDrawer.P(7.0);
			double num5 = num4 - stairViewDrawer.P(14.0);
			List<double> list3 = new List<double> { 0.0, totalWidthMm };
			foreach (StairFlightGeometry item2 in list)
			{
				list3.AddRange(new double[4] { item2.LaneMinY, item2.StringerYA, item2.StringerYB, item2.LaneMaxY });
			}
			stairViewDrawer.J6Ce5lUYal0("DIM|Y1", (from v in list3.Select((double v) => Math.Round(v, 1)).Distinct()
				orderby v
				select v).ToList(), num4, double_);
			stairViewDrawer.DimH("DIM|Y2", 0.0, num4, totalWidthMm, num4, num5);
			RNVuruJehCRNDyWUOqNx rNVuruJehCRNDyWUOqNx2 = list2[0];
			double posX = 0.0 - stairViewDrawer.P(10.0);
			stairViewDrawer.DimV("DIM|H0", rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.StringerYA, rNVuruJehCRNDyWUOqNx2.Bottom, rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.StringerYA, rNVuruJehCRNDyWUOqNx2.Il9JeQKA8pn, posX);
			if (design.CreateRailing)
			{
				stairViewDrawer.DimV("DIM|R0", rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.StringerYA, rNVuruJehCRNDyWUOqNx2.Il9JeQKA8pn, rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.StringerYA, rNVuruJehCRNDyWUOqNx2.Il9JeQKA8pn + design.RailingHeightMm, posX);
			}
			if (design.CreateTreadsAndLandings)
			{
				stairViewDrawer.DimH("DIM|CLEAR", rNVuruJehCRNDyWUOqNx2.UBoJeXfE3UJ, rNVuruJehCRNDyWUOqNx2.otoJe659Tey, rNVuruJehCRNDyWUOqNx2.jqcJe01O9JK, rNVuruJehCRNDyWUOqNx2.otoJe659Tey, rNVuruJehCRNDyWUOqNx2.otoJe659Tey + stairViewDrawer.P(8.0), "THÔNG THỦY " + StairDrawingContext.fcee5B731GT(rNVuruJehCRNDyWUOqNx2.jqcJe01O9JK - rNVuruJehCRNDyWUOqNx2.UBoJeXfE3UJ));
			}
			if (list2.Count > 1)
			{
				RNVuruJehCRNDyWUOqNx rNVuruJehCRNDyWUOqNx3 = list2[1];
				double posX2 = totalWidthMm + stairViewDrawer.P(10.0);
				stairViewDrawer.DimV("DIM|H1", rNVuruJehCRNDyWUOqNx3.C4HJewp5iKg.StringerYB, rNVuruJehCRNDyWUOqNx3.Bottom, rNVuruJehCRNDyWUOqNx3.C4HJewp5iKg.StringerYB, rNVuruJehCRNDyWUOqNx3.Il9JeQKA8pn, posX2);
				if (design.CreateRailing)
				{
					stairViewDrawer.DimV("DIM|R1", rNVuruJehCRNDyWUOqNx3.C4HJewp5iKg.StringerYB, rNVuruJehCRNDyWUOqNx3.Il9JeQKA8pn, rNVuruJehCRNDyWUOqNx3.C4HJewp5iKg.StringerYB, rNVuruJehCRNDyWUOqNx3.Il9JeQKA8pn + design.RailingHeightMm, posX2);
				}
				stairViewDrawer.NEPe5jW5pOl("LV|T1", (rNVuruJehCRNDyWUOqNx3.UBoJeXfE3UJ + rNVuruJehCRNDyWUOqNx3.jqcJe01O9JK) / 2.0, rNVuruJehCRNDyWUOqNx3.otoJe659Tey, CS_0024_003C_003E8__locals35.y8aJeYCH6jD.Elevation(rNVuruJehCRNDyWUOqNx3.otoJe659Tey));
				stairViewDrawer.Tag("TAG|RAIL", rNVuruJehCRNDyWUOqNx3.C4HJewp5iKg.StringerYB, rNVuruJehCRNDyWUOqNx3.Il9JeQKA8pn + design.RailingHeightMm - CS_0024_003C_003E8__locals35.y8aJeYCH6jD.RY8e5G0fOSj(SteelStairMemberRole.Handrail) / 2.0, (CS_0024_003C_003E8__locals35.jYXJeFAplP8(StairPartRole.Handrail, rNVuruJehCRNDyWUOqNx3.C4HJewp5iKg.FlightIndex) == null) ? string.Empty : StairSolidProjector.PWle1Cke2YS(CS_0024_003C_003E8__locals35.jYXJeFAplP8(StairPartRole.Handrail, rNVuruJehCRNDyWUOqNx3.C4HJewp5iKg.FlightIndex)), 8.0, 6.0);
			}
			stairViewDrawer.NEPe5jW5pOl("LV|T0", (rNVuruJehCRNDyWUOqNx2.UBoJeXfE3UJ + rNVuruJehCRNDyWUOqNx2.jqcJe01O9JK) / 2.0, rNVuruJehCRNDyWUOqNx2.otoJe659Tey, CS_0024_003C_003E8__locals35.y8aJeYCH6jD.Elevation(rNVuruJehCRNDyWUOqNx2.otoJe659Tey));
			stairViewDrawer.Tag("TAG|STR", rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.StringerYA, rNVuruJehCRNDyWUOqNx2.Il9JeQKA8pn - rNVuruJehCRNDyWUOqNx2.CutDepth * 0.75, (CS_0024_003C_003E8__locals35.jYXJeFAplP8(StairPartRole.Stringer, rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.FlightIndex) != null) ? StairSolidProjector.PWle1Cke2YS(CS_0024_003C_003E8__locals35.jYXJeFAplP8(StairPartRole.Stringer, rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.FlightIndex)) : CS_0024_003C_003E8__locals35.y8aJeYCH6jD.StringerTag, -12.0, -10.0);
			if (design.CreateTreadsAndLandings)
			{
				stairViewDrawer.Tag("TAG|TREAD", rNVuruJehCRNDyWUOqNx2.UBoJeXfE3UJ + (rNVuruJehCRNDyWUOqNx2.jqcJe01O9JK - rNVuruJehCRNDyWUOqNx2.UBoJeXfE3UJ) * 0.3, rNVuruJehCRNDyWUOqNx2.otoJe659Tey - rNVuruJehCRNDyWUOqNx2.OuOJerVc7Qr / 2.0, (CS_0024_003C_003E8__locals35.jYXJeFAplP8(StairPartRole.Tread, rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.FlightIndex) == null) ? CS_0024_003C_003E8__locals35.y8aJeYCH6jD.TreadTag : StairSolidProjector.PWle1Cke2YS(CS_0024_003C_003E8__locals35.jYXJeFAplP8(StairPartRole.Tread, rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.FlightIndex)), 8.0, 16.0);
			}
			StairPart stairPart2 = CS_0024_003C_003E8__locals35.jYXJeFAplP8(StairPartRole.TreadCleat, rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.FlightIndex);
			if (stairPart2 != null)
			{
				stairViewDrawer.Tag("TAG|CLEAT", rNVuruJehCRNDyWUOqNx2.jqcJe01O9JK - 30.0, rNVuruJehCRNDyWUOqNx2.otoJe659Tey - rNVuruJehCRNDyWUOqNx2.OuOJerVc7Qr - 25.0, StairSolidProjector.PWle1Cke2YS(stairPart2), 6.0, -12.0);
			}
			if (design.CreateRailing)
			{
				stairViewDrawer.Tag("TAG|POST", rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.StringerYA, rNVuruJehCRNDyWUOqNx2.Il9JeQKA8pn + design.RailingHeightMm * 0.5, (CS_0024_003C_003E8__locals35.jYXJeFAplP8(StairPartRole.RailingPost, rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.FlightIndex) != null) ? StairSolidProjector.PWle1Cke2YS(CS_0024_003C_003E8__locals35.jYXJeFAplP8(StairPartRole.RailingPost, rNVuruJehCRNDyWUOqNx2.C4HJewp5iKg.FlightIndex)) : CS_0024_003C_003E8__locals35.y8aJeYCH6jD.PostTag, -12.0, 4.0);
			}
			stairViewDrawer.Title(totalWidthMm / 2.0, num5 - stairViewDrawer.P(12.0), stairDrawingView.Title, stairDrawingView.Subtitle);
			stairViewDrawer.F1Ne5cmS9vn(CS_0024_003C_003E8__locals35.y8aJeYCH6jD.Model);
			return stairDrawingView;
		}
		return stairDrawingView;
	}

	private static RNVuruJehCRNDyWUOqNx beoe5Asd5Sv(StairViewDrawer stairViewDrawer_0, StairDrawingContext stairDrawingContext_0, StairFlightGeometry stairFlightGeometry_0, double double_0)
	{
		SteelStairDesign design = stairDrawingContext_0.Design;
		SteelStairProfileReference stringerProfile = design.StringerProfile;
		double num = Math.Max(0.2, Math.Cos(stairDrawingContext_0.p6ee526QVib(stairFlightGeometry_0)));
		double num2 = Math.Max(20.0, stringerProfile.SectionHeightMm) / num;
		double num3 = Math.Max(20.0, stringerProfile.SectionWidthMm);
		double num4 = stairDrawingContext_0.CQce50gvvYs(stairFlightGeometry_0, double_0);
		StairPlateGeometry? stairPlateGeometry = (from item in stairDrawingContext_0.GiNe5wA6vMw(stairFlightGeometry_0.FlightIndex)
			orderby Math.Abs((item.MinX + item.MaxX) / 2.0 - double_0)
			select item).FirstOrDefault();
		int num5 = stairPlateGeometry?.StepIndex ?? Math.Max(1, (int)Math.Round(Math.Abs(double_0 - stairFlightGeometry_0.StartX) / Math.Max(1.0, stairFlightGeometry_0.ActualTreadMm) + 0.5));
		double otoJe659Tey = stairPlateGeometry?.TopZ ?? (stairFlightGeometry_0.BottomZ + stairFlightGeometry_0.ActualRiserMm * (double)num5);
		double ouOJerVc7Qr = stairPlateGeometry?.ThicknessMm ?? design.TreadPlateThicknessMm;
		ProfileDefinition treadProfile = design.TreadProfile;
		if (treadProfile?.CurveLoops != null && treadProfile.CurveLoops.Count > 0)
		{
			ProfileCurveLoopHelper.qRblnHgW8Vb(treadProfile, design.TreadProfileRotationDeg, design.MirrorTreadProfile, out var _, out var _, out var double_3, out var double_4);
			ouOJerVc7Qr = Math.Max(1.0, double_4 - double_3);
		}
		double uBoJeXfE3UJ = stairPlateGeometry?.MinY ?? (stairFlightGeometry_0.StringerYA + num3 / 2.0);
		double jqcJe01O9JK = stairPlateGeometry?.MaxY ?? (stairFlightGeometry_0.StringerYB - num3 / 2.0);
		double num6 = (design.CreateRailing ? design.RailingHeightMm : 0.0);
		double[] array = new double[2] { stairFlightGeometry_0.StringerYA, stairFlightGeometry_0.StringerYB };
		foreach (double num8 in array)
		{
			stairViewDrawer_0.Line(num8, num4 - num2 - stairViewDrawer_0.P(2.0), num8, num4 + num6 + stairViewDrawer_0.P(2.0), "HT_grid", "CENTER");
		}
		return new RNVuruJehCRNDyWUOqNx
		{
			C4HJewp5iKg = stairFlightGeometry_0,
			Il9JeQKA8pn = num4,
			CutDepth = num2,
			Bottom = num4 - num2,
			otoJe659Tey = otoJe659Tey,
			OuOJerVc7Qr = ouOJerVc7Qr,
			UBoJeXfE3UJ = uBoJeXfE3UJ,
			jqcJe01O9JK = jqcJe01O9JK
		};
	}

	internal static bool teiQvRQ3SpwtYUuoyivL()
	{
		return fvXRoiQ3yptQPE4tdhSZ == null;
	}
}
