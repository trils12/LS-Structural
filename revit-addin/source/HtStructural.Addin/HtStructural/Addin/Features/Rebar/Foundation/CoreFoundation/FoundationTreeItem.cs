using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationTreeItem : ObservableObject
{
	[CompilerGenerated]
	private FoundationItemModel I9wny0yDlmx;

	[CompilerGenerated]
	private string Y8Ony2GUEEP;

	private string jonnyfubloJ;

	private string EqfnyIcoyyi;

	private string oebnyyvE3Uo;

	private string y0hnySD0Lx0;

	private string y5KnyW7fFQp;

	private string XBwny8ugqZX;

	private string gJlny509slU;

	private string UYHnyu3imUP;

	private string cGxny1UNsLg;

	private string ElUny7PBL5L;

	private string l9wnyOGq5Ep;

	private string IrLnyq1qeIp;

	private string jpHnyg2jb6I;

	private bool KqPnyar2HjY;

	[CompilerGenerated]
	private FoundationTreeItem gyjnyKHxyiL;

	[CompilerGenerated]
	private Action<FoundationTreeItem> xOJnyEbbXWE;

	private bool R3Eny4xUl19 = true;

	internal static object EBEEmmhYMZ8yNeY8J0Nd;

	public FoundationItemModel Parent
	{
		[CompilerGenerated]
		get
		{
			return I9wny0yDlmx;
		}
		[CompilerGenerated]
		set
		{
			I9wny0yDlmx = value;
		}
	}

	public string Direction
	{
		[CompilerGenerated]
		get
		{
			return Y8Ony2GUEEP;
		}
		[CompilerGenerated]
		set
		{
			Y8Ony2GUEEP = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return jonnyfubloJ;
		}
		set
		{
			jonnyfubloJ = value;
			OnPropertyChanged("DisplayName");
		}
	}

	public string Section
	{
		get
		{
			return EqfnyIcoyyi;
		}
		set
		{
			EqfnyIcoyyi = value;
			OnPropertyChanged("Section");
		}
	}

	public string Mark
	{
		get
		{
			return oebnyyvE3Uo;
		}
		set
		{
			oebnyyvE3Uo = value;
			OnPropertyChanged("Mark");
		}
	}

	public string GroupBadgeText
	{
		get
		{
			return y0hnySD0Lx0;
		}
		set
		{
			y0hnySD0Lx0 = value;
			OnPropertyChanged("GroupBadgeText");
		}
	}

	public string CompactRebarSummary
	{
		get
		{
			return y5KnyW7fFQp;
		}
		set
		{
			y5KnyW7fFQp = value;
			OnPropertyChanged("CompactRebarSummary");
		}
	}

	public string TopInfo
	{
		get
		{
			return XBwny8ugqZX;
		}
		set
		{
			XBwny8ugqZX = value;
			OnPropertyChanged("TopInfo");
		}
	}

	public string BottomInfo
	{
		get
		{
			return gJlny509slU;
		}
		set
		{
			gJlny509slU = value;
			OnPropertyChanged("BottomInfo");
		}
	}

	public string ReinforceInfo
	{
		get
		{
			return UYHnyu3imUP;
		}
		set
		{
			UYHnyu3imUP = value;
			OnPropertyChanged("ReinforceInfo");
		}
	}

	public string SideVerticalInfo
	{
		get
		{
			return cGxny1UNsLg;
		}
		set
		{
			cGxny1UNsLg = value;
			OnPropertyChanged("SideVerticalInfo");
		}
	}

	public string SideHorizontalInfo
	{
		get
		{
			return ElUny7PBL5L;
		}
		set
		{
			ElUny7PBL5L = value;
			OnPropertyChanged("SideHorizontalInfo");
		}
	}

	public string ConstructionInfo
	{
		get
		{
			return l9wnyOGq5Ep;
		}
		set
		{
			l9wnyOGq5Ep = value;
			OnPropertyChanged("ConstructionInfo");
		}
	}

	public string OtherConstructionInfo
	{
		get
		{
			return IrLnyq1qeIp;
		}
		set
		{
			IrLnyq1qeIp = value;
			OnPropertyChanged("OtherConstructionInfo");
		}
	}

	public string SideInfo
	{
		get
		{
			return jpHnyg2jb6I;
		}
		set
		{
			jpHnyg2jb6I = value;
			OnPropertyChanged("SideInfo");
		}
	}

	internal FoundationTreeItem PairedRow
	{
		[CompilerGenerated]
		get
		{
			return gyjnyKHxyiL;
		}
		[CompilerGenerated]
		set
		{
			gyjnyKHxyiL = value;
		}
	}

	internal Action<FoundationTreeItem> SelectionToggledCallback
	{
		[CompilerGenerated]
		get
		{
			return xOJnyEbbXWE;
		}
		[CompilerGenerated]
		set
		{
			xOJnyEbbXWE = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return R3Eny4xUl19;
		}
		set
		{
			if (R3Eny4xUl19 == value)
			{
				return;
			}
			R3Eny4xUl19 = value;
			OnPropertyChanged("IsSelected");
			if (!KqPnyar2HjY && PairedRow != null && PairedRow.R3Eny4xUl19 != value)
			{
				try
				{
					KqPnyar2HjY = true;
					PairedRow.hfGnyXawWYe(value);
				}
				finally
				{
					KqPnyar2HjY = false;
				}
			}
			if (!KqPnyar2HjY)
			{
				SelectionToggledCallback?.Invoke(this);
			}
		}
	}

	public bool IsPrimaryRow => string.Equals(Direction, "X", StringComparison.OrdinalIgnoreCase);

	internal void hfGnyXawWYe(bool bool_2)
	{
		if (R3Eny4xUl19 == bool_2)
		{
			return;
		}
		KqPnyar2HjY = true;
		try
		{
			R3Eny4xUl19 = bool_2;
			OnPropertyChanged("IsSelected");
		}
		finally
		{
			KqPnyar2HjY = false;
		}
	}

	internal static bool tpSXlIhY9HlGZiqXaNYO()
	{
		return EBEEmmhYMZ8yNeY8J0Nd == null;
	}
}
