using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class BeamGroupTreeItemV2 : ObservableObject
{
	[CompilerGenerated]
	private BeamListItemType T1LnkPmkMHu;

	[CompilerGenerated]
	private int pRrnkRHDPbE;

	private string FDAnkJcRwmX;

	private string c4snkDbouVK;

	private string egcnkbM103P;

	private string CJhnkvqjeft;

	private string qOYnkBJ5VpD;

	private string spsnkGUnJP1;

	private string OZ5nkhP6fj1;

	private string SNonkwQ4BLe;

	private string vDOnkQHoI3l;

	[CompilerGenerated]
	private string qKknk6UMRrO;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSpanTreeItemV2> N7ZnkrdjMj0 = new ObservableCollection<BeamSpanTreeItemV2>();

	private bool HobnkXydM0B = true;

	private bool s4hnk04YBR1;

	internal static object Pnm6fthzKq5TMFQBQNEL;

	public BeamListItemType ItemType
	{
		[CompilerGenerated]
		get
		{
			return T1LnkPmkMHu;
		}
		[CompilerGenerated]
		set
		{
			T1LnkPmkMHu = value;
		}
	}

	public int GroupIndex
	{
		[CompilerGenerated]
		get
		{
			return pRrnkRHDPbE;
		}
		[CompilerGenerated]
		set
		{
			pRrnkRHDPbE = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return FDAnkJcRwmX;
		}
		set
		{
			FDAnkJcRwmX = value;
			OnPropertyChanged("DisplayName");
		}
	}

	public string Section
	{
		get
		{
			return c4snkDbouVK;
		}
		set
		{
			c4snkDbouVK = value;
			OnPropertyChanged("Section");
		}
	}

	public string SpanInfo
	{
		get
		{
			return egcnkbM103P;
		}
		set
		{
			egcnkbM103P = value;
			OnPropertyChanged("SpanInfo");
		}
	}

	public string TopMainInfo
	{
		get
		{
			return CJhnkvqjeft;
		}
		set
		{
			CJhnkvqjeft = value;
			OnPropertyChanged("TopMainInfo");
		}
	}

	public string BottomMainInfo
	{
		get
		{
			return qOYnkBJ5VpD;
		}
		set
		{
			qOYnkBJ5VpD = value;
			OnPropertyChanged("BottomMainInfo");
		}
	}

	public string TopAddInfo
	{
		get
		{
			return spsnkGUnJP1;
		}
		set
		{
			spsnkGUnJP1 = value;
			OnPropertyChanged("TopAddInfo");
		}
	}

	public string BottomAddInfo
	{
		get
		{
			return OZ5nkhP6fj1;
		}
		set
		{
			OZ5nkhP6fj1 = value;
			OnPropertyChanged("BottomAddInfo");
		}
	}

	public string StirrupInfo
	{
		get
		{
			return SNonkwQ4BLe;
		}
		set
		{
			SNonkwQ4BLe = value;
			OnPropertyChanged("StirrupInfo");
		}
	}

	public string SideBarInfo
	{
		get
		{
			return vDOnkQHoI3l;
		}
		set
		{
			vDOnkQHoI3l = value;
			OnPropertyChanged("SideBarInfo");
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return qKknk6UMRrO;
		}
		[CompilerGenerated]
		set
		{
			qKknk6UMRrO = value;
		}
	}

	public ObservableCollection<BeamSpanTreeItemV2> SpanItems
	{
		[CompilerGenerated]
		get
		{
			return N7ZnkrdjMj0;
		}
	}

	public bool IsExpanded
	{
		get
		{
			return HobnkXydM0B;
		}
		set
		{
			HobnkXydM0B = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	public bool IsSelected
	{
		get
		{
			return s4hnk04YBR1;
		}
		set
		{
			s4hnk04YBR1 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	internal static bool dXB3ebhzEEsgtyk0WCtr()
	{
		return Pnm6fthzKq5TMFQBQNEL == null;
	}
}
