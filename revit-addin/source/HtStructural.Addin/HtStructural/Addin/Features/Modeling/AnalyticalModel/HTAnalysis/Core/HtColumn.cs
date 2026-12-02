using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtColumn
{
	internal static object y2FtQ56o5K3XEZLcoXQi;

	public int Id { get; set; }

	public int RevitId { get; set; }

	public int PhysicalId { get; set; }

	public string PhysicalUniqueId { get; set; } = string.Empty;

	public string PhysicalMark { get; set; } = string.Empty;

	public string Name { get; set; } = string.Empty;

	public string OriginalName { get; set; } = string.Empty;

	public HtNode? NBot { get; set; }

	public HtNode? NTop { get; set; }

	public int Story { get; set; }

	public int GridI { get; set; }

	public int GridJ { get; set; }

	public double Width { get; set; } = 0.22;

	public double Height { get; set; } = 0.35;

	public double B
	{
		get
		{
			return Width * 1000.0;
		}
		set
		{
			Width = ((value <= 5.0) ? value : (value / 1000.0));
		}
	}

	public double H
	{
		get
		{
			return Height * 1000.0;
		}
		set
		{
			Height = ((value <= 5.0) ? value : (value / 1000.0));
		}
	}

	public double RotationDeg { get; set; }

	public double L { get; set; } = 3.42;

	public double E { get; set; } = 27500000.0;

	public double I_strong => Width * Math.Pow(Height, 3.0) / 12.0;

	public double I_weak => Height * Math.Pow(Width, 3.0) / 12.0;

	public double N { get; set; }

	public double M3_top { get; set; }

	public double M3_bot { get; set; }

	public double M2_top { get; set; }

	public double M2_bot { get; set; }

	public double Mtop { get; set; }

	public double Mbot { get; set; }

	public double V { get; set; }

	public double V2 { get; set; }

	public double V3 { get; set; }

	public double N_bot { get; set; }

	public double N_top { get; set; }

	public List<HtStationForce> Stations { get; set; } = new List<HtStationForce>();

	public double TopBeamH { get; set; }

	public List<(HtVec P, HtVec U)> DeformedPoints { get; set; } = new List<(HtVec, HtVec)>();

	public int RebarNx { get; set; } = 2;

	public int RebarNy { get; set; } = 2;

	public int RebarDiameter { get; set; } = 18;

	public int TotalRebarBars => 2 * (RebarNx + RebarNy) - 4;

	public double AstTotalCm2 => (double)TotalRebarBars * (Math.PI * (double)RebarDiameter * (double)RebarDiameter / 400.0);

	public double SteelRatio => AstTotalCm2 * 100.0 / (Width * 1000.0 * (Height * 1000.0)) * 100.0;

	public double SafetyFactor { get; set; } = 1.0;

	public double AsRequiredCm2 { get; set; }

	public bool IsDesigned { get; set; }

	public string GroupName { get; set; } = string.Empty;

	public string FsDisplay => $"{SafetyFactor:F2}";

	public string AsDisplay => $"As={AstTotalCm2:F2} cm²";

	public string RebarDisplay => $"{TotalRebarBars}d{RebarDiameter}";

	public string RebarSummaryDisplay => $"{TotalRebarBars}d{RebarDiameter} (Ast = {AstTotalCm2:F2} cm², μ = {SteelRatio:F2}%, FS = {SafetyFactor:F2})";

	public string NDisplay => $"{N:F1} kN";

	public string VDisplay => $"{V:F1} kN";

	public string V2Display => $"{V2:F1} kN";

	public string V3Display => $"{V3:F1} kN";

	public string M3TopDisplay => $"{M3_top:F2} kNm";

	public string M3BotDisplay => $"{M3_bot:F2} kNm";

	public string M2TopDisplay => $"{M2_top:F2} kNm";

	public string M2BotDisplay => $"{M2_bot:F2} kNm";

	public string StirrupAsw { get; set; } = "d8a100/200";

	public int StirrupBranches { get; set; } = 2;

	public int StirrupSpacingSupport { get; set; } = 100;

	public int StirrupSpacingSpan { get; set; } = 200;

	public int StirrupDiameter { get; set; } = 8;

	public string StirrupRecommendation { get; set; } = string.Empty;

	public string SectionName { get; set; } = string.Empty;

	public HtSectionCatalogItem? SectionItem { get; set; }

	public string SectionDisplay
	{
		get
		{
			if (string.IsNullOrEmpty(SectionName))
			{
				return $"{Math.Round(Width * 1000.0)}x{Math.Round(Height * 1000.0)}";
			}
			return SectionName;
		}
	}

	public List<HtFrameLoadAssignment> FrameLoads { get; set; } = new List<HtFrameLoadAssignment>();

	public bool[] Releases { get; set; } = new bool[12];

	public bool IsManualOverride { get; set; }

	public string ColumnRole { get; set; } = "Cột giữa";

	internal static bool s3pgrs6ouHLLYDWE82w3()
	{
		return y2FtQ56o5K3XEZLcoXQi == null;
	}
}
