using System;
using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.Truss.UI;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

public class ProfileDefinition
{
	private static object P7Sm2xQbPJIpN4Dv5IAr;

	public string Name { get; set; } = string.Empty;

	public string Category { get; set; } = "H_BEAM";

	public string Standard { get; set; } = "HT Custom";

	public string SteelGrade { get; set; } = "SS400";

	public string Source { get; set; } = "Template";

	public double Height { get; set; }

	public double Width { get; set; }

	public double WebThickness { get; set; }

	public double FlangeThickness { get; set; }

	public double Radius { get; set; }

	public double AreaCm2 { get; set; }

	public double WeightKgM { get; set; }

	public string RfaPath { get; set; } = string.Empty;

	public bool IsTrussCompatible { get; set; }

	public bool CreateProfileRfa { get; set; } = true;

	public bool CreateBeamType { get; set; } = true;

	public bool CreateColumnType { get; set; } = true;

	public bool PlaceAfterCreate { get; set; } = true;

	public string PlacementTarget { get; set; } = "Beam";

	public string BeamFamilyName { get; set; } = string.Empty;

	public string BeamTypeName { get; set; } = string.Empty;

	public string BeamSymbolUniqueId { get; set; } = string.Empty;

	public string ColumnFamilyName { get; set; } = string.Empty;

	public string ColumnTypeName { get; set; } = string.Empty;

	public string ColumnSymbolUniqueId { get; set; } = string.Empty;

	public List<ProfileCurveLoopDefinition> CurveLoops { get; set; } = new List<ProfileCurveLoopDefinition>();

	public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

	public SteelProfile ToSteelProfile()
	{
		return new SteelProfile
		{
			Name = Name,
			Category = Category,
			Standard = Standard,
			Height = Height,
			Width = Width,
			WebThickness = WebThickness,
			FlangeThickness = FlangeThickness,
			Radius = Radius,
			AreaCm2 = AreaCm2,
			WeightKgM = WeightKgM,
			IsCustom = true
		};
	}

	public override string ToString()
	{
		if (!string.IsNullOrWhiteSpace(Name))
		{
			return Name;
		}
		return "Profile không tên";
	}

	internal static bool w1DTa4QbRprGh81jFMFO()
	{
		return P7Sm2xQbPJIpN4Dv5IAr == null;
	}
}
