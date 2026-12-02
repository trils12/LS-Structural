using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Models;
using HtStructural.Addin.ViewModels;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class FloorPlanNodeHit
{
	[CompilerGenerated]
	private FloorPlanNodeHitKind EKSHDNHOxia;

	[CompilerGenerated]
	private BeamGroupModel KVIHDc9TS9h;

	[CompilerGenerated]
	private Point JdoHDT8ISo0;

	[CompilerGenerated]
	private double QReHD3YKO9o = 12.0;

	[CompilerGenerated]
	private int PtuHDZ2fWAx = -1;

	[CompilerGenerated]
	private BeamDetailSupportType GjEHDPdaMZJ;

	[CompilerGenerated]
	private SecondaryBeamInfo EXfHDRWvDNo;

	[CompilerGenerated]
	private int dVBHDJAsS9a = -1;

	[CompilerGenerated]
	private string YDhHDDWW7JL = "";

	private int gPPHDb6rxvU = -1;

	internal static object bv0UWewjwGNORCIQicN6;

	public FloorPlanNodeHitKind Kind
	{
		[CompilerGenerated]
		get
		{
			return EKSHDNHOxia;
		}
		[CompilerGenerated]
		set
		{
			EKSHDNHOxia = value;
		}
	}

	public BeamGroupModel Group
	{
		[CompilerGenerated]
		get
		{
			return KVIHDc9TS9h;
		}
		[CompilerGenerated]
		set
		{
			KVIHDc9TS9h = value;
		}
	}

	public Point CenterPx
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return JdoHDT8ISo0;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			JdoHDT8ISo0 = value;
		}
	}

	public double RadiusPx
	{
		[CompilerGenerated]
		get
		{
			return QReHD3YKO9o;
		}
		[CompilerGenerated]
		set
		{
			QReHD3YKO9o = value;
		}
	}

	public int SupportIndex
	{
		[CompilerGenerated]
		get
		{
			return PtuHDZ2fWAx;
		}
		[CompilerGenerated]
		set
		{
			PtuHDZ2fWAx = value;
		}
	}

	public BeamDetailSupportType SupportType
	{
		[CompilerGenerated]
		get
		{
			return GjEHDPdaMZJ;
		}
		[CompilerGenerated]
		set
		{
			GjEHDPdaMZJ = value;
		}
	}

	public SecondaryBeamInfo SecondaryBeam
	{
		[CompilerGenerated]
		get
		{
			return EXfHDRWvDNo;
		}
		[CompilerGenerated]
		set
		{
			EXfHDRWvDNo = value;
		}
	}

	public int SpanIndex
	{
		[CompilerGenerated]
		get
		{
			return dVBHDJAsS9a;
		}
		[CompilerGenerated]
		set
		{
			dVBHDJAsS9a = value;
		}
	}

	public string DisplayLabel
	{
		[CompilerGenerated]
		get
		{
			return YDhHDDWW7JL;
		}
		[CompilerGenerated]
		set
		{
			YDhHDDWW7JL = value;
		}
	}

	public int Index
	{
		get
		{
			if (Kind == FloorPlanNodeHitKind.Support)
			{
				return SupportIndex;
			}
			if (Kind != FloorPlanNodeHitKind.Span)
			{
				return gPPHDb6rxvU;
			}
			return SpanIndex;
		}
		set
		{
			gPPHDb6rxvU = value;
			if (Kind == FloorPlanNodeHitKind.Support)
			{
				SupportIndex = value;
			}
			else if (Kind == FloorPlanNodeHitKind.Span)
			{
				SpanIndex = value;
			}
		}
	}

	public string Label
	{
		get
		{
			return DisplayLabel;
		}
		set
		{
			DisplayLabel = value;
		}
	}

	internal static bool nUqBR3wjQIgUXcMpx5rw()
	{
		return bv0UWewjwGNORCIQicN6 == null;
	}
}
