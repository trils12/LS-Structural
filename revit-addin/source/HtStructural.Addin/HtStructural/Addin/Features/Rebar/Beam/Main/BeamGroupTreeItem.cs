using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamGroupTreeItem : ObservableObject
{
	[CompilerGenerated]
	private BeamListItemType rknnBN0K7Ol;

	[CompilerGenerated]
	private int bZGnBcqJekO;

	private string bdWnBTx1JG3;

	private string pwfnB3QE017;

	private string HrEnBZnN4XM;

	private string PZynBPEQPFu;

	private string ExynBRnWa3M;

	private string lmgnBJ2UM2e;

	private string YNpnBD5lyV6;

	private string nCRnBb3fQYy;

	private string fPPnBvMrmPk;

	[CompilerGenerated]
	private string ai5nBBNRbAF;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSpanTreeItem> BRGnBGlqtbF = new ObservableCollection<BeamSpanTreeItem>();

	private bool gYpnBhV8qgD = true;

	private bool Hy1nBw4ej3b = true;

	private BeamShopDetailMode JrbnBQeBd7k;

	private bool lqxnB64dn3c = true;

	private bool uipnBrM2HsJ;

	internal static object V3mCcbhkzQ8PuTJTQyvP;

	public BeamListItemType ItemType
	{
		[CompilerGenerated]
		get
		{
			return rknnBN0K7Ol;
		}
		[CompilerGenerated]
		set
		{
			rknnBN0K7Ol = value;
		}
	}

	public int GroupIndex
	{
		[CompilerGenerated]
		get
		{
			return bZGnBcqJekO;
		}
		[CompilerGenerated]
		set
		{
			bZGnBcqJekO = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return bdWnBTx1JG3;
		}
		set
		{
			bdWnBTx1JG3 = value;
			OnPropertyChanged("DisplayName");
		}
	}

	public string Section
	{
		get
		{
			return pwfnB3QE017;
		}
		set
		{
			pwfnB3QE017 = value;
			OnPropertyChanged("Section");
		}
	}

	public string SpanInfo
	{
		get
		{
			return HrEnBZnN4XM;
		}
		set
		{
			HrEnBZnN4XM = value;
			OnPropertyChanged("SpanInfo");
		}
	}

	public string TopMainInfo
	{
		get
		{
			return PZynBPEQPFu;
		}
		set
		{
			PZynBPEQPFu = value;
			OnPropertyChanged("TopMainInfo");
		}
	}

	public string BottomMainInfo
	{
		get
		{
			return ExynBRnWa3M;
		}
		set
		{
			ExynBRnWa3M = value;
			OnPropertyChanged("BottomMainInfo");
		}
	}

	public string TopAddInfo
	{
		get
		{
			return lmgnBJ2UM2e;
		}
		set
		{
			lmgnBJ2UM2e = value;
			OnPropertyChanged("TopAddInfo");
		}
	}

	public string BottomAddInfo
	{
		get
		{
			return YNpnBD5lyV6;
		}
		set
		{
			YNpnBD5lyV6 = value;
			OnPropertyChanged("BottomAddInfo");
		}
	}

	public string StirrupInfo
	{
		get
		{
			return nCRnBb3fQYy;
		}
		set
		{
			nCRnBb3fQYy = value;
			OnPropertyChanged("StirrupInfo");
		}
	}

	public string SideBarInfo
	{
		get
		{
			return fPPnBvMrmPk;
		}
		set
		{
			fPPnBvMrmPk = value;
			OnPropertyChanged("SideBarInfo");
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return ai5nBBNRbAF;
		}
		[CompilerGenerated]
		set
		{
			ai5nBBNRbAF = value;
		}
	}

	public ObservableCollection<BeamSpanTreeItem> SpanItems
	{
		[CompilerGenerated]
		get
		{
			return BRGnBGlqtbF;
		}
	}

	public bool IsChecked
	{
		get
		{
			return gYpnBhV8qgD;
		}
		set
		{
			if (gYpnBhV8qgD != value)
			{
				gYpnBhV8qgD = value;
				OnPropertyChanged("IsChecked");
			}
		}
	}

	public bool ShowSpanItems
	{
		get
		{
			return Hy1nBw4ej3b;
		}
		set
		{
			if (Hy1nBw4ej3b != value)
			{
				Hy1nBw4ej3b = value;
				OnPropertyChanged("ShowSpanItems");
				OnPropertyChanged("VisibleSpanItems");
			}
		}
	}

	public BeamShopDetailMode ShopDetailMode
	{
		get
		{
			return JrbnBQeBd7k;
		}
		set
		{
			if (JrbnBQeBd7k != value)
			{
				JrbnBQeBd7k = value;
				OnPropertyChanged("ShopDetailMode");
				OnPropertyChanged("ShopDetailModeShortText");
				OnPropertyChanged("ShopDetailModeBadgeBg");
				OnPropertyChanged("ShopDetailModeBadgeFg");
			}
		}
	}

	public string ShopDetailModeShortText
	{
		get
		{
			if (JrbnBQeBd7k == BeamShopDetailMode.McnOnly)
			{
				return "Chỉ MCN";
			}
			if (JrbnBQeBd7k == BeamShopDetailMode.None)
			{
				return "Bỏ qua";
			}
			return "MCD+MCN";
		}
	}

	public string ShopDetailModeBadgeBg
	{
		get
		{
			if (JrbnBQeBd7k == BeamShopDetailMode.McnOnly)
			{
				return "#3A2E18";
			}
			if (JrbnBQeBd7k != BeamShopDetailMode.None)
			{
				return "#1A3848";
			}
			return "#252834";
		}
	}

	public string ShopDetailModeBadgeFg
	{
		get
		{
			if (JrbnBQeBd7k == BeamShopDetailMode.McnOnly)
			{
				return "#FFB74D";
			}
			if (JrbnBQeBd7k == BeamShopDetailMode.None)
			{
				return "#7C8498";
			}
			return "#4FC3F7";
		}
	}

	public ObservableCollection<BeamSpanTreeItem> VisibleSpanItems
	{
		get
		{
			if (Hy1nBw4ej3b)
			{
				return SpanItems;
			}
			return null;
		}
	}

	public bool IsExpanded
	{
		get
		{
			return lqxnB64dn3c;
		}
		set
		{
			lqxnB64dn3c = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	public bool IsSelected
	{
		get
		{
			return uipnBrM2HsJ;
		}
		set
		{
			uipnBrM2HsJ = value;
			OnPropertyChanged("IsSelected");
		}
	}

	internal static bool NKqPeghAVmBbCuQ7WgES()
	{
		return V3mCcbhkzQ8PuTJTQyvP == null;
	}
}
