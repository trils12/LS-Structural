using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class Stair2DDrawingResult
{
	[CompilerGenerated]
	private DrawingScene VnATVVsrO2l = new DrawingScene();

	[CompilerGenerated]
	private List<CadBlockInsertData> maBTVnLYTlx = new List<CadBlockInsertData>();

	[CompilerGenerated]
	private List<DrawingBlockFrame> iZ9TVsOVGFk = new List<DrawingBlockFrame>();

	[CompilerGenerated]
	private List<RebarTagPlacement> PaqTVHlrSM0 = new List<RebarTagPlacement>();

	[CompilerGenerated]
	private List<DimensionHandle> U4hTVUF82s9 = new List<DimensionHandle>();

	[CompilerGenerated]
	private List<PlanElementHandle> dY4TVLCvfC4 = new List<PlanElementHandle>();

	[CompilerGenerated]
	private List<StairRebarTagAnchor> mV1TVCsESMR = new List<StairRebarTagAnchor>();

	[CompilerGenerated]
	private List<StairRebarDefinition> r8gTViPjEiA = new List<StairRebarDefinition>();

	[CompilerGenerated]
	private List<StairSectionData> htBTVeVFFbC = new List<StairSectionData>();

	[CompilerGenerated]
	private List<StairRebarScheduleRow> G6QTVlG2PoL = new List<StairRebarScheduleRow>();

	[CompilerGenerated]
	private Dictionary<int, Rect> rQLTVMAf5EJ = new Dictionary<int, Rect>();

	[CompilerGenerated]
	private double EafTV9i0kxy;

	[CompilerGenerated]
	private double gxuTVx3C2Mj = 10500.0;

	[CompilerGenerated]
	private double TDqTVmpQeRt = 7425.0;

	[CompilerGenerated]
	private int nNdTVjomnRj = 25;

	private static object h1vWQerCNZeHrUiRpexZ;

	public DrawingScene Scene
	{
		[CompilerGenerated]
		get
		{
			return VnATVVsrO2l;
		}
		[CompilerGenerated]
		set
		{
			VnATVVsrO2l = value;
		}
	}

	public List<CadBlockInsertData> CadBlocks
	{
		[CompilerGenerated]
		get
		{
			return maBTVnLYTlx;
		}
		[CompilerGenerated]
		set
		{
			maBTVnLYTlx = value;
		}
	}

	public List<DrawingBlockFrame> BlockHandles
	{
		[CompilerGenerated]
		get
		{
			return iZ9TVsOVGFk;
		}
		[CompilerGenerated]
		set
		{
			iZ9TVsOVGFk = value;
		}
	}

	public List<RebarTagPlacement> TagHandles
	{
		[CompilerGenerated]
		get
		{
			return PaqTVHlrSM0;
		}
		[CompilerGenerated]
		set
		{
			PaqTVHlrSM0 = value;
		}
	}

	public List<DimensionHandle> DimHandles
	{
		[CompilerGenerated]
		get
		{
			return U4hTVUF82s9;
		}
		[CompilerGenerated]
		set
		{
			U4hTVUF82s9 = value;
		}
	}

	public List<PlanElementHandle> PlanElementHandles
	{
		[CompilerGenerated]
		get
		{
			return dY4TVLCvfC4;
		}
		[CompilerGenerated]
		set
		{
			dY4TVLCvfC4 = value;
		}
	}

	public List<StairRebarTagAnchor> RebarTargets
	{
		[CompilerGenerated]
		get
		{
			return mV1TVCsESMR;
		}
		[CompilerGenerated]
		set
		{
			mV1TVCsESMR = value;
		}
	}

	public List<StairRebarDefinition> SelectableRebars
	{
		[CompilerGenerated]
		get
		{
			return r8gTViPjEiA;
		}
		[CompilerGenerated]
		set
		{
			r8gTViPjEiA = value;
		}
	}

	public List<StairSectionData> Sections
	{
		[CompilerGenerated]
		get
		{
			return htBTVeVFFbC;
		}
		[CompilerGenerated]
		set
		{
			htBTVeVFFbC = value;
		}
	}

	public List<StairRebarScheduleRow> ScheduleRows
	{
		[CompilerGenerated]
		get
		{
			return G6QTVlG2PoL;
		}
		[CompilerGenerated]
		set
		{
			G6QTVlG2PoL = value;
		}
	}

	public Dictionary<int, Rect> ScheduleRowBoundsByMark
	{
		[CompilerGenerated]
		get
		{
			return rQLTVMAf5EJ;
		}
		[CompilerGenerated]
		set
		{
			rQLTVMAf5EJ = value;
		}
	}

	public double TotalWeightKg
	{
		[CompilerGenerated]
		get
		{
			return EafTV9i0kxy;
		}
		[CompilerGenerated]
		set
		{
			EafTV9i0kxy = value;
		}
	}

	public double OuterWidthMm
	{
		[CompilerGenerated]
		get
		{
			return gxuTVx3C2Mj;
		}
		[CompilerGenerated]
		set
		{
			gxuTVx3C2Mj = value;
		}
	}

	public double OuterHeightMm
	{
		[CompilerGenerated]
		get
		{
			return TDqTVmpQeRt;
		}
		[CompilerGenerated]
		set
		{
			TDqTVmpQeRt = value;
		}
	}

	public int BaseScale
	{
		[CompilerGenerated]
		get
		{
			return nNdTVjomnRj;
		}
		[CompilerGenerated]
		set
		{
			nNdTVjomnRj = value;
		}
	}

	internal static bool jhxigDrCcd3unL0bVlWy()
	{
		return h1vWQerCNZeHrUiRpexZ == null;
	}
}
