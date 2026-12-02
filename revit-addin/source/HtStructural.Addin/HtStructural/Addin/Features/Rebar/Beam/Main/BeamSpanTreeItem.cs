using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamSpanTreeItem : ObservableObject
{
	[CompilerGenerated]
	private int yXonB2j6jke;

	[CompilerGenerated]
	private int GhRnBfIgQrY;

	private string B7nnBIZhIXZ;

	private string IpynBy3pfar;

	private string vZwnBS9Z49n;

	private string yhQnBWFflEb;

	private string bMhnB86gn5Z;

	private string VhwnB5PW2Ei;

	private string z2snBu5q9cg;

	private string m2WnB1H1o9Q;

	private string mYVnB73NdDA;

	private string HGQnBOWprNf;

	private bool O7LnBqTGpbX;

	private static object QdpLQThAssylwF0ygQOs;

	public int SpanIndex
	{
		[CompilerGenerated]
		get
		{
			return yXonB2j6jke;
		}
		[CompilerGenerated]
		set
		{
			yXonB2j6jke = value;
		}
	}

	public int GroupIndex
	{
		[CompilerGenerated]
		get
		{
			return GhRnBfIgQrY;
		}
		[CompilerGenerated]
		set
		{
			GhRnBfIgQrY = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return B7nnBIZhIXZ;
		}
		set
		{
			B7nnBIZhIXZ = value;
			OnPropertyChanged("DisplayName");
		}
	}

	public string Section
	{
		get
		{
			return IpynBy3pfar;
		}
		set
		{
			IpynBy3pfar = value;
			OnPropertyChanged("Section");
		}
	}

	public string Length
	{
		get
		{
			return vZwnBS9Z49n;
		}
		set
		{
			vZwnBS9Z49n = value;
			OnPropertyChanged("Length");
		}
	}

	public string TopMainInfo
	{
		get
		{
			return yhQnBWFflEb;
		}
		set
		{
			yhQnBWFflEb = value;
			OnPropertyChanged("TopMainInfo");
		}
	}

	public string BottomMainInfo
	{
		get
		{
			return bMhnB86gn5Z;
		}
		set
		{
			bMhnB86gn5Z = value;
			OnPropertyChanged("BottomMainInfo");
		}
	}

	public string TopAddInfo
	{
		get
		{
			return VhwnB5PW2Ei;
		}
		set
		{
			VhwnB5PW2Ei = value;
			OnPropertyChanged("TopAddInfo");
		}
	}

	public string BottomAddInfo
	{
		get
		{
			return z2snBu5q9cg;
		}
		set
		{
			z2snBu5q9cg = value;
			OnPropertyChanged("BottomAddInfo");
		}
	}

	public string StirrupInfo
	{
		get
		{
			return m2WnB1H1o9Q;
		}
		set
		{
			m2WnB1H1o9Q = value;
			OnPropertyChanged("StirrupInfo");
		}
	}

	public string StructuralStirrupInfo
	{
		get
		{
			return mYVnB73NdDA;
		}
		set
		{
			mYVnB73NdDA = value;
			OnPropertyChanged("StructuralStirrupInfo");
		}
	}

	public string SideBarInfo
	{
		get
		{
			return HGQnBOWprNf;
		}
		set
		{
			HGQnBOWprNf = value;
			OnPropertyChanged("SideBarInfo");
		}
	}

	public bool IsSelected
	{
		get
		{
			return O7LnBqTGpbX;
		}
		set
		{
			O7LnBqTGpbX = value;
			OnPropertyChanged("IsSelected");
		}
	}

	internal static bool vYvJPihAHUeXfeCmWxnH()
	{
		return QdpLQThAssylwF0ygQOs == null;
	}
}
