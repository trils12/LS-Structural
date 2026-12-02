using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtBeam
{
	private static object ecjjNH6oSu3RjdJS9HOf;

	public int Id { get; set; }

	public int RevitId { get; set; }

	public int PhysicalId { get; set; }

	public string PhysicalUniqueId { get; set; } = string.Empty;

	public string PhysicalMark { get; set; } = string.Empty;

	public string Name { get; set; } = string.Empty;

	public string OriginalName { get; set; } = string.Empty;

	public HtNode? N1 { get; set; }

	public HtNode? N2 { get; set; }

	public int Story { get; set; }

	public string Dir { get; set; } = "X";

	public string AxisName { get; set; } = "A";

	public int SpanIdx { get; set; }

	public int AxisIdx { get; set; }

	public bool IsStairBeam { get; set; }

	public bool IsNullSection { get; set; }

	public HtVec LocalY { get; set; } = new HtVec(0.0, 0.0, 1.0);

	public double L { get; set; }

	public double Width { get; set; } = 0.2;

	public double Height { get; set; } = 0.35;

	public double E { get; set; } = 27500000.0;

	public double I => Width * Math.Pow(Height, 3.0) / 12.0;

	public double QSelfWeight { get; set; }

	public double QWall { get; set; }

	public double QSlab { get; set; }

	public double QTotal { get; set; }

	public Dictionary<string, double> CaseLineLoads { get; } = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, double> CaseSlabLoads { get; } = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public List<HtPointLoad> PointLoads { get; set; } = new List<HtPointLoad>();

	public List<HtBeamPartialLoad> PartialLoads { get; set; } = new List<HtBeamPartialLoad>();

	public List<HtFrameLoadAssignment> FrameLoads { get; set; } = new List<HtFrameLoadAssignment>();

	public bool[] Releases { get; set; } = new bool[12];

	public double Mleft { get; set; }

	public double Mmid { get; set; }

	public double Mright { get; set; }

	public double MleftCenter { get; set; }

	public double MrightCenter { get; set; }

	public double MleftFace => Mleft;

	public double MrightFace => Mright;

	public double Vleft { get; set; }

	public double Vright { get; set; }

	public double ClipStart { get; set; }

	public double ClipEnd { get; set; }

	public double N { get; set; }

	public double Mmax { get; set; }

	public double Vmax { get; set; }

	public double DesignMleft { get; set; }

	public double DesignMmid { get; set; }

	public double DesignMright { get; set; }

	public double DesignVleft { get; set; }

	public double DesignVright { get; set; }

	public double DesignVmax { get; set; }

	public string DesignGoverningCombo { get; set; } = string.Empty;

	public List<HtStationForce> Stations { get; set; } = new List<HtStationForce>();

	public List<(HtVec P, HtVec U)> DeformedPoints { get; set; } = new List<(HtVec, HtVec)>();

	public string RebarTopLeft { get; set; } = string.Empty;

	public string RebarTopMid { get; set; } = string.Empty;

	public string RebarTopRight { get; set; } = string.Empty;

	public string RebarBottomLeft { get; set; } = string.Empty;

	public string RebarBottomMid { get; set; } = string.Empty;

	public string RebarBottomRight { get; set; } = string.Empty;

	public string RebarStirrup { get; set; } = string.Empty;

	public string RebarStirrupLeft { get; set; } = string.Empty;

	public string RebarStirrupMid { get; set; } = string.Empty;

	public string RebarStirrupRight { get; set; } = string.Empty;

	public double AsReqLeft { get; set; }

	public double AsReqMid { get; set; }

	public double AsReqRight { get; set; }

	public string MleftDisplay => $"{Mleft:F2} kNm";

	public string MmidDisplay => $"+{Mmid:F2} kNm";

	public string MrightDisplay => $"{Mright:F2} kNm";

	public string SectionName { get; set; } = string.Empty;

	public HtSectionCatalogItem? SectionItem { get; set; }

	public string SectionDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(SectionName))
			{
				return SectionName;
			}
			if (!IsNullSection)
			{
				return $"{Math.Round(Width * 1000.0)}x{Math.Round(Height * 1000.0)}";
			}
			return "None (đường tải)";
		}
	}

	public string LengthDisplay => $"{L:F2} m";

	public string GroupName { get; set; } = string.Empty;

	public string WindBoundaryGroup { get; set; } = string.Empty;

	public string BeamType { get; set; } = "DẦM KHUNG";

	public string RebarSummaryDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(RebarTopLeft))
			{
				return $"Gối T: {RebarTopLeft} | Nhịp: {RebarBottomMid} | Gối P: {RebarTopRight} | Đai: {RebarStirrup}";
			}
			return "Chưa tính thép";
		}
	}

	public bool IsManualOverride { get; set; }

	internal static bool YBM1aA6oWRKjsxZHjeal()
	{
		return ecjjNH6oSu3RjdJS9HOf == null;
	}
}
