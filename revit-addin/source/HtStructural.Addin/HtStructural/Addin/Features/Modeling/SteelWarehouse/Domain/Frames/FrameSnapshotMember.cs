using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class FrameSnapshotMember
{
	[CompilerGenerated]
	private readonly FrameMemberId BylMuXiB8qA;

	[CompilerGenerated]
	private readonly string QVIMu0NHo66;

	[CompilerGenerated]
	private readonly FrameMemberRole oILMu2tP1kx;

	[CompilerGenerated]
	private readonly SectionId ryLMufraxjc;

	[CompilerGenerated]
	private readonly FramePoint2 DTJMuIxG9RK;

	[CompilerGenerated]
	private readonly FramePoint2 DlOMuyP4HEv;

	[CompilerGenerated]
	private readonly int pR5MuSwAO8H;

	[CompilerGenerated]
	private readonly int Of4MuWC9otr;

	[CompilerGenerated]
	private readonly double IABMu840xSN;

	[CompilerGenerated]
	private readonly double ekMMu5DeiRe;

	[CompilerGenerated]
	private readonly double G1CMuuC3Zf5;

	[CompilerGenerated]
	private readonly double UoSMu11AgRJ;

	internal static object zEg9t8QqaDbEnnpJu2Gt;

	public FrameMemberId MemberId
	{
		[CompilerGenerated]
		get
		{
			return BylMuXiB8qA;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return QVIMu0NHo66;
		}
	}

	public FrameMemberRole Role
	{
		[CompilerGenerated]
		get
		{
			return oILMu2tP1kx;
		}
	}

	public SectionId SectionId
	{
		[CompilerGenerated]
		get
		{
			return ryLMufraxjc;
		}
	}

	public FramePoint2 Start
	{
		[CompilerGenerated]
		get
		{
			return DTJMuIxG9RK;
		}
	}

	public FramePoint2 End
	{
		[CompilerGenerated]
		get
		{
			return DlOMuyP4HEv;
		}
	}

	public int FabricationSegmentIndex
	{
		[CompilerGenerated]
		get
		{
			return pR5MuSwAO8H;
		}
	}

	public int FabricationSegmentCount
	{
		[CompilerGenerated]
		get
		{
			return Of4MuWC9otr;
		}
	}

	public double StartDepthMm
	{
		[CompilerGenerated]
		get
		{
			return IABMu840xSN;
		}
	}

	public double EndDepthMm
	{
		[CompilerGenerated]
		get
		{
			return ekMMu5DeiRe;
		}
	}

	public double StartFlangeWidthMm
	{
		[CompilerGenerated]
		get
		{
			return G1CMuuC3Zf5;
		}
	}

	public double EndFlangeWidthMm
	{
		[CompilerGenerated]
		get
		{
			return UoSMu11AgRJ;
		}
	}

	public double LengthMm => Start.RPVMusGe8xZ(End);

	public FrameSnapshotMember(FrameMember rtsExTMudMWBwVWFDmX9_0, FramePoint2 framePoint2_2, FramePoint2 framePoint2_3, SectionDefinition? section)
	{
		BylMuXiB8qA = rtsExTMudMWBwVWFDmX9_0.Id;
		QVIMu0NHo66 = rtsExTMudMWBwVWFDmX9_0.Mark;
		oILMu2tP1kx = rtsExTMudMWBwVWFDmX9_0.Role;
		ryLMufraxjc = rtsExTMudMWBwVWFDmX9_0.SectionId;
		DTJMuIxG9RK = framePoint2_2;
		DlOMuyP4HEv = framePoint2_3;
		pR5MuSwAO8H = rtsExTMudMWBwVWFDmX9_0.FabricationSegmentIndex;
		Of4MuWC9otr = rtsExTMudMWBwVWFDmX9_0.FabricationSegmentCount;
		CB3MurcLB0Y(section, out var double_, out var double_2, out var double_3, out var double_4);
		IABMu840xSN = double_;
		ekMMu5DeiRe = double_2;
		G1CMuuC3Zf5 = double_3;
		UoSMu11AgRJ = double_4;
	}

	private static void CB3MurcLB0Y(object? object_1, out double double_4, out double double_5, out double double_6, out double double_7)
	{
		if (!(object_1 is WeldedSectionDefinition weldedSectionDefinition))
		{
			if (object_1 is RolledSectionDefinition rolledSectionDefinition)
			{
				double_4 = rolledSectionDefinition.DepthMm;
				double_5 = rolledSectionDefinition.DepthMm;
				double_6 = rolledSectionDefinition.FlangeWidthMm;
				double_7 = rolledSectionDefinition.FlangeWidthMm;
			}
			else
			{
				double_4 = 0.0;
				double_5 = 0.0;
				double_6 = 0.0;
				double_7 = 0.0;
			}
		}
		else
		{
			double_4 = weldedSectionDefinition.Start.DepthMm;
			double_5 = weldedSectionDefinition.End.DepthMm;
			double_6 = weldedSectionDefinition.Start.TopFlangeWidthMm;
			double_7 = weldedSectionDefinition.End.TopFlangeWidthMm;
		}
	}

	internal static bool EtlAZEQqKGprxDQmE5j4()
	{
		return zEg9t8QqaDbEnnpJu2Gt == null;
	}
}
