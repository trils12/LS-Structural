using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnLevelBoundary : ObservableObject
{
	[CompilerGenerated]
	private int HuSn6MW7nx8;

	[CompilerGenerated]
	private string Qngn69JIFes = string.Empty;

	[CompilerGenerated]
	private double rsrn6xtR8vx;

	[CompilerGenerated]
	private double omMn6moblXr;

	[CompilerGenerated]
	private double grjn6j8XYmw;

	private double vMgn6Nl9ssn;

	private double yq7n6ccPJB1;

	private bool aBgn6TZ7YSN;

	private bool rSgn63Nwign;

	private bool MHgn6ZcH3MB;

	[CompilerGenerated]
	private Action KChn6PB0sPm;

	internal static object C4RuShhAFDfVL1CUSRWZ;

	public int BoundaryIndex
	{
		[CompilerGenerated]
		get
		{
			return HuSn6MW7nx8;
		}
		[CompilerGenerated]
		set
		{
			HuSn6MW7nx8 = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return Qngn69JIFes;
		}
		[CompilerGenerated]
		set
		{
			Qngn69JIFes = value;
		}
	}

	public double Elevation
	{
		[CompilerGenerated]
		get
		{
			return rsrn6xtR8vx;
		}
		[CompilerGenerated]
		set
		{
			rsrn6xtR8vx = value;
		}
	}

	public double CanvasX
	{
		[CompilerGenerated]
		get
		{
			return omMn6moblXr;
		}
		[CompilerGenerated]
		set
		{
			omMn6moblXr = value;
		}
	}

	public double CanvasY
	{
		[CompilerGenerated]
		get
		{
			return grjn6j8XYmw;
		}
		[CompilerGenerated]
		set
		{
			grjn6j8XYmw = value;
		}
	}

	public double ScreenX
	{
		get
		{
			return vMgn6Nl9ssn;
		}
		set
		{
			vMgn6Nl9ssn = value;
			OnPropertyChanged("ScreenX");
		}
	}

	public double ScreenY
	{
		get
		{
			return yq7n6ccPJB1;
		}
		set
		{
			yq7n6ccPJB1 = value;
			OnPropertyChanged("ScreenY");
		}
	}

	public bool IsIgnored
	{
		get
		{
			return aBgn6TZ7YSN;
		}
		set
		{
			if (aBgn6TZ7YSN != value)
			{
				aBgn6TZ7YSN = value;
				OnPropertyChanged("IsIgnored");
				OnIgnoredChanged?.Invoke();
			}
		}
	}

	public bool IsDirectRebar
	{
		get
		{
			return rSgn63Nwign;
		}
		set
		{
			if (rSgn63Nwign != value)
			{
				rSgn63Nwign = value;
				OnPropertyChanged("IsDirectRebar");
				OnIgnoredChanged?.Invoke();
			}
		}
	}

	public bool IsNoStagger
	{
		get
		{
			return MHgn6ZcH3MB;
		}
		set
		{
			if (MHgn6ZcH3MB != value)
			{
				MHgn6ZcH3MB = value;
				OnPropertyChanged("IsNoStagger");
				OnIgnoredChanged?.Invoke();
			}
		}
	}

	public Action OnIgnoredChanged
	{
		[CompilerGenerated]
		get
		{
			return KChn6PB0sPm;
		}
		[CompilerGenerated]
		set
		{
			KChn6PB0sPm = value;
		}
	}

	internal static bool fJRtNLhAYQi4iPSusAFM()
	{
		return C4RuShhAFDfVL1CUSRWZ == null;
	}
}
