using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairDrawingContext
{
	[CompilerGenerated]
	private readonly StairSolidModel dLce5IOBRbq;

	[CompilerGenerated]
	private readonly SteelStairDesign LPve5yMaHSH;

	[CompilerGenerated]
	private readonly SteelStairGeometry TO6e5SxfALd;

	[CompilerGenerated]
	private readonly SteelStairDrawingSettings e0Ae5WoAbqD;

	public const string ColumnMark = "C1";

	public const string BeamMark = "D1";

	[CompilerGenerated]
	private readonly Dictionary<string, string> CU2e58MDmab = new Dictionary<string, string>(StringComparer.Ordinal);

	internal static object Qnd1VtQ3rjjV9oXVc42o;

	public StairSolidModel Model
	{
		[CompilerGenerated]
		get
		{
			return dLce5IOBRbq;
		}
	}

	public SteelStairDesign Design
	{
		[CompilerGenerated]
		get
		{
			return LPve5yMaHSH;
		}
	}

	public SteelStairGeometry Geometry
	{
		[CompilerGenerated]
		get
		{
			return TO6e5SxfALd;
		}
	}

	public SteelStairDrawingSettings Settings
	{
		[CompilerGenerated]
		get
		{
			return e0Ae5WoAbqD;
		}
	}

	public int StoryCount => Math.Max(0, Geometry.Flights.Count / 2);

	public Dictionary<string, string> JointMarkOwner
	{
		[CompilerGenerated]
		get
		{
			return CU2e58MDmab;
		}
	}

	public string ColumnTag => "C1 - " + StairProfileSectionReader.ShortName(Design.ColumnProfile);

	public string BeamTag => "D1 - " + StairProfileSectionReader.ShortName(Design.LandingBeamProfile);

	public string StringerTag => "X1 - " + StairProfileSectionReader.ShortName(Design.StringerProfile);

	public string TreadTag
	{
		get
		{
			if (Design.TreadProfile == null)
			{
				return "B1 - TẤM BẬC DÀY " + fcee5B731GT(Design.TreadPlateThicknessMm);
			}
			return "B1 - BẬC THÉP " + (Design.TreadProfile.Name ?? "PROFILE");
		}
	}

	public string LandingPlateTag => "S1 - TẤM CHIẾU NGHỈ DÀY " + fcee5B731GT(Design.LandingPlateThicknessMm);

	public string PostTag => "LC1 - TRỤ LAN CAN " + xUQe5vuQaEB(Design.RailingPostProfile);

	public string HandrailTag => "LC2 - TAY VỊN " + xUQe5vuQaEB(Design.HandrailProfile);

	public StairDrawingContext(SteelStairDesign steelStairDesign_1, SteelStairGeometry steelStairGeometry_1, StairSolidModel stairSolidModel_1 = null)
	{
		LPve5yMaHSH = steelStairDesign_1 ?? throw new ArgumentNullException("design");
		TO6e5SxfALd = steelStairGeometry_1 ?? throw new ArgumentNullException("geometry");
		e0Ae5WoAbqD = steelStairDesign_1.Drawing ?? new SteelStairDrawingSettings();
		dLce5IOBRbq = stairSolidModel_1 ?? StairSolidModelBuilder.YMveoZlSj5t(steelStairDesign_1, steelStairGeometry_1);
	}

	public StairViewEdit Edit(string viewKey)
	{
		return Design.pbYetkjicJl(viewKey);
	}

	public string Elevation(double relativeZ)
	{
		double num = (Geometry.BaseElevationMm + relativeZ) / 1000.0;
		if (Math.Abs(num) >= 0.0005)
		{
			return ((num <= 0.0) ? "-" : "+") + Math.Abs(num).ToString("0.000", CultureInfo.InvariantCulture);
		}
		return "±0.000";
	}

	private string xUQe5vuQaEB(ProfileDefinition profileDefinition_0)
	{
		if (profileDefinition_0 != null)
		{
			if (!string.IsNullOrWhiteSpace(profileDefinition_0.Name))
			{
				return profileDefinition_0.Name;
			}
			return fcee5B731GT(profileDefinition_0.Width) + "x" + fcee5B731GT(profileDefinition_0.Height);
		}
		return fcee5B731GT(Design.RailingBarSizeMm) + "x" + fcee5B731GT(Design.RailingBarSizeMm);
	}

	public static string fcee5B731GT(double double_0)
	{
		if (!(Math.Abs(double_0 - Math.Round(double_0)) >= 0.05))
		{
			return Math.Round(double_0).ToString("0", CultureInfo.InvariantCulture);
		}
		return double_0.ToString("0.#", CultureInfo.InvariantCulture);
	}

	public double RY8e5G0fOSj(SteelStairMemberRole steelStairMemberRole_0)
	{
		ProfileDefinition profileDefinition = ((steelStairMemberRole_0 != SteelStairMemberRole.RailingPost) ? Design.HandrailProfile : Design.RailingPostProfile);
		if (profileDefinition == null)
		{
			return Math.Max(10.0, Design.RailingBarSizeMm);
		}
		return Math.Max(10.0, Math.Max(profileDefinition.Width, profileDefinition.Height));
	}

	public StairFlightGeometry SFJe5h0O7Ui(int int_0)
	{
		return Geometry.Flights.FirstOrDefault((StairFlightGeometry item) => item.FlightIndex == int_0);
	}

	public StairLandingGeometry Landing(int stationIndex)
	{
		return Geometry.Landings.FirstOrDefault((StairLandingGeometry item) => item.StationIndex == stationIndex);
	}

	public IEnumerable<StairPlateGeometry> GiNe5wA6vMw(int int_0)
	{
		return from plate in Geometry.Plates
			where plate.Role == SteelStairPlateRole.Tread && plate.FlightIndex == int_0
			orderby plate.StepIndex
			select plate;
	}

	public StairPlateGeometry Tkce5QhUJu2(StairLandingGeometry stairLandingGeometry_0)
	{
		if (stairLandingGeometry_0 != null)
		{
			return Geometry.Plates.FirstOrDefault((StairPlateGeometry plate) => plate.Role == SteelStairPlateRole.Landing && Math.Abs(plate.TopZ - stairLandingGeometry_0.TopZ) < 1.0 && Math.Abs(plate.MinX - stairLandingGeometry_0.MinX) < 1.0);
		}
		return null;
	}

	public IEnumerable<StairMemberLine> J2oe56YnOcE(double double_0, double double_1, double double_2)
	{
		return Geometry.StructuralMembers.Where((StairMemberLine member) => member.Role == SteelStairMemberRole.LandingBeam && Math.Abs(member.Start.Z - double_0) < 1.0 && Math.Min(member.Start.X, member.End.X) >= double_1 - 1.0 && Math.Max(member.Start.X, member.End.X) <= double_2 + 1.0);
	}

	public IEnumerable<StairMemberLine> Columns()
	{
		return Geometry.StructuralMembers.Where((StairMemberLine member) => member.Role == SteelStairMemberRole.Column);
	}

	public List<StairMemberLine> zNre5ruGObE(int int_0, bool bool_0)
	{
		string udGJeTDal7I = ((!bool_0) ? "-B" : "-A");
		return (from member in Geometry.StructuralMembers
			where member.Role == SteelStairMemberRole.Stringer && member.FlightIndex == int_0 && (member.ContinuousPathId ?? string.Empty).EndsWith(udGJeTDal7I, StringComparison.Ordinal)
			orderby member.SegmentIndex
			select member).ToList();
	}

	public double ynJe5X8wm1X(StairFlightGeometry stairFlightGeometry_0)
	{
		SteelStairConstructionSettings construction = Design.Construction;
		if (construction == null || construction.TreadPosition != StairTreadPosition.OnTopBrackets)
		{
			return 0.0;
		}
		double val;
		if (construction.TreadKind == StairTreadKind.Grating)
		{
			val = Math.Max(20.0, construction.GratingBarHeightMm);
		}
		else
		{
			val = ((construction.TreadKind != StairTreadKind.ConcretePan) ? Math.Max(2.0, Design.TreadPlateThicknessMm) : Math.Max(25.0, construction.PanDepthMm));
		}
		double val2 = (Design.CreateTreadsAndLandings ? Math.Max(0.0, Design.LandingPlateThicknessMm) : 0.0);
		return stairFlightGeometry_0.ActualRiserMm + Math.Max(val2, val);
	}

	public double CQce50gvvYs(StairFlightGeometry stairFlightGeometry_0, double double_0)
	{
		double num = ynJe5X8wm1X(stairFlightGeometry_0);
		double num2 = stairFlightGeometry_0.BottomZ + stairFlightGeometry_0.ActualRiserMm - num;
		double num3 = stairFlightGeometry_0.TopZ - num;
		double num4 = stairFlightGeometry_0.EndX - stairFlightGeometry_0.StartX;
		if (Math.Abs(num4) >= 1E-06)
		{
			double val = (double_0 - stairFlightGeometry_0.StartX) / num4;
			return num2 + (num3 - num2) * Math.Max(0.0, Math.Min(1.0, val));
		}
		return num2;
	}

	public double p6ee526QVib(StairFlightGeometry stairFlightGeometry_0)
	{
		double y = stairFlightGeometry_0.TopZ - (stairFlightGeometry_0.BottomZ + stairFlightGeometry_0.ActualRiserMm);
		double val = Math.Abs(stairFlightGeometry_0.EndX - stairFlightGeometry_0.StartX);
		return Math.Atan2(y, Math.Max(1.0, val));
	}

	public string dCBe5f94JYZ(int int_0)
	{
		StairLandingGeometry stairLandingGeometry2 = Landing(int_0 * 2);
		StairLandingGeometry stairLandingGeometry3 = Landing(int_0 * 2 + 2);
		string obj = ((stairLandingGeometry2 != null && !string.IsNullOrWhiteSpace(stairLandingGeometry2.LevelName)) ? stairLandingGeometry2.LevelName : ("TẦNG " + (int_0 + 1)));
		string text = ((stairLandingGeometry3 == null || string.IsNullOrWhiteSpace(stairLandingGeometry3.LevelName)) ? ("TẦNG " + (int_0 + 2)) : stairLandingGeometry3.LevelName);
		return obj + " - " + text;
	}

	internal static bool pbbqIvQ3XUxNe63c4oh1()
	{
		return Qnd1VtQ3rjjV9oXVc42o == null;
	}
}
