using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public class SlabRebarSummaryRow : INotifyPropertyChanged
{
	private bool wxdn7spYxIq;

	[CompilerGenerated]
	private SlabDetailingSlab ILHn7HOa4hH;

	[CompilerGenerated]
	private string BOIn7U3MZ22;

	[CompilerGenerated]
	private string wOKn7LUJUOW;

	[CompilerGenerated]
	private string ffSn7CXmYYW;

	[CompilerGenerated]
	private string dgSn7ifga6I;

	[CompilerGenerated]
	private string VIGn7eYoQ0e;

	[CompilerGenerated]
	private string p8Kn7l49mWe;

	[CompilerGenerated]
	private string GvVn7MHsuAO;

	[CompilerGenerated]
	private string A23n790qfuX;

	[CompilerGenerated]
	private string lWrn7xoXPkM;

	[CompilerGenerated]
	private double aeen7mlSgwa;

	[CompilerGenerated]
	private string kdhn7j887pB;

	private static object E1Fy4dhdrwvGY43Yi2ly;

	public bool IsSelected
	{
		get
		{
			return wxdn7spYxIq;
		}
		set
		{
			if (wxdn7spYxIq != value)
			{
				wxdn7spYxIq = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
			}
		}
	}

	public SlabDetailingSlab Slab
	{
		[CompilerGenerated]
		get
		{
			return ILHn7HOa4hH;
		}
		[CompilerGenerated]
		set
		{
			ILHn7HOa4hH = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return BOIn7U3MZ22;
		}
		[CompilerGenerated]
		set
		{
			BOIn7U3MZ22 = value;
		}
	}

	public string BottomRebarX
	{
		[CompilerGenerated]
		get
		{
			return wOKn7LUJUOW;
		}
		[CompilerGenerated]
		set
		{
			wOKn7LUJUOW = value;
		}
	}

	public string BottomRebarY
	{
		[CompilerGenerated]
		get
		{
			return ffSn7CXmYYW;
		}
		[CompilerGenerated]
		set
		{
			ffSn7CXmYYW = value;
		}
	}

	public string TopRebarX
	{
		[CompilerGenerated]
		get
		{
			return dgSn7ifga6I;
		}
		[CompilerGenerated]
		set
		{
			dgSn7ifga6I = value;
		}
	}

	public string TopRebarY
	{
		[CompilerGenerated]
		get
		{
			return VIGn7eYoQ0e;
		}
		[CompilerGenerated]
		set
		{
			VIGn7eYoQ0e = value;
		}
	}

	public string TopAddRebarX
	{
		[CompilerGenerated]
		get
		{
			return p8Kn7l49mWe;
		}
		[CompilerGenerated]
		set
		{
			p8Kn7l49mWe = value;
		}
	}

	public string TopAddRebarY
	{
		[CompilerGenerated]
		get
		{
			return GvVn7MHsuAO;
		}
		[CompilerGenerated]
		set
		{
			GvVn7MHsuAO = value;
		}
	}

	public string DistributionRebar
	{
		[CompilerGenerated]
		get
		{
			return A23n790qfuX;
		}
		[CompilerGenerated]
		set
		{
			A23n790qfuX = value;
		}
	}

	public string SpacerRebar
	{
		[CompilerGenerated]
		get
		{
			return lWrn7xoXPkM;
		}
		[CompilerGenerated]
		set
		{
			lWrn7xoXPkM = value;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return aeen7mlSgwa;
		}
		[CompilerGenerated]
		set
		{
			aeen7mlSgwa = value;
		}
	}

	public string HatFactor
	{
		[CompilerGenerated]
		get
		{
			return kdhn7j887pB;
		}
		[CompilerGenerated]
		set
		{
			kdhn7j887pB = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	internal static bool x5Sq2ZhdXEcVVTiHAS8q()
	{
		return E1Fy4dhdrwvGY43Yi2ly == null;
	}
}
