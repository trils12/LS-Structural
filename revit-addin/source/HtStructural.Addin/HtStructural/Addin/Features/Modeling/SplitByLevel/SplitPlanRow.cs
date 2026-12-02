using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

public sealed class SplitPlanRow : ObservableObject
{
	private string tEhlvLH0NPs = string.Empty;

	private bool zrTlvCdnW8q;

	[CompilerGenerated]
	private int j1Dlvi732xg;

	[CompilerGenerated]
	private string qDplveLhHW3 = string.Empty;

	[CompilerGenerated]
	private string lN8lvlDRE3r = string.Empty;

	[CompilerGenerated]
	private string IZClvMhTtWM = string.Empty;

	[CompilerGenerated]
	private string PJhlv90L909 = string.Empty;

	[CompilerGenerated]
	private string QXElvxZ2PtN = "—";

	private static object i2MZlgQwIOVNQxfjeEq8;

	public int ElementIdValue
	{
		[CompilerGenerated]
		get
		{
			return j1Dlvi732xg;
		}
		[CompilerGenerated]
		set
		{
			j1Dlvi732xg = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return qDplveLhHW3;
		}
		[CompilerGenerated]
		set
		{
			qDplveLhHW3 = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return lN8lvlDRE3r;
		}
		[CompilerGenerated]
		set
		{
			lN8lvlDRE3r = value;
		}
	}

	public string CurrentRange
	{
		[CompilerGenerated]
		get
		{
			return IZClvMhTtWM;
		}
		[CompilerGenerated]
		set
		{
			IZClvMhTtWM = value;
		}
	}

	public string SegmentCountText
	{
		[CompilerGenerated]
		get
		{
			return PJhlv90L909;
		}
		[CompilerGenerated]
		set
		{
			PJhlv90L909 = value;
		}
	}

	public string DependentSummary
	{
		[CompilerGenerated]
		get
		{
			return QXElvxZ2PtN;
		}
		[CompilerGenerated]
		set
		{
			QXElvxZ2PtN = value;
		}
	}

	public string StatusText
	{
		get
		{
			return tEhlvLH0NPs;
		}
		set
		{
			tEhlvLH0NPs = value;
			OnPropertyChanged("StatusText");
		}
	}

	public bool IsSkipped
	{
		get
		{
			return zrTlvCdnW8q;
		}
		set
		{
			zrTlvCdnW8q = value;
			OnPropertyChanged("IsSkipped");
		}
	}

	internal static bool mRTu6NQwyW5Lj6cwpO5D()
	{
		return i2MZlgQwIOVNQxfjeEq8 == null;
	}
}
