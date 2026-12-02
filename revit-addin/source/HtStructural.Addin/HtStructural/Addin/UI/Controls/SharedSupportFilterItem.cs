using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.UI.Controls;

public class SharedSupportFilterItem : INotifyPropertyChanged
{
	private bool cPQiSzIabpD;

	[CompilerGenerated]
	private string egqiWVyd0JV;

	[CompilerGenerated]
	private string gTeiWnR9ei3;

	[CompilerGenerated]
	private string wOXiWsorYSt;

	[CompilerGenerated]
	private double H6UiWHj3UrK;

	[CompilerGenerated]
	private DimensionAnchorPoint KAtiWUCIH2k;

	private static object lDhlHTQHTZ46L3pnUVvq;

	public bool IsSelected
	{
		get
		{
			return cPQiSzIabpD;
		}
		set
		{
			cPQiSzIabpD = value;
			xgsiStOksdJ("IsSelected");
		}
	}

	public string ElementId
	{
		[CompilerGenerated]
		get
		{
			return egqiWVyd0JV;
		}
		[CompilerGenerated]
		set
		{
			egqiWVyd0JV = value;
		}
	}

	public string Category
	{
		[CompilerGenerated]
		get
		{
			return gTeiWnR9ei3;
		}
		[CompilerGenerated]
		set
		{
			gTeiWnR9ei3 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return wOXiWsorYSt;
		}
		[CompilerGenerated]
		set
		{
			wOXiWsorYSt = value;
		}
	}

	public double PositionU
	{
		[CompilerGenerated]
		get
		{
			return H6UiWHj3UrK;
		}
		[CompilerGenerated]
		set
		{
			H6UiWHj3UrK = value;
		}
	}

	public DimensionAnchorPoint AnchorPoint
	{
		[CompilerGenerated]
		get
		{
			return KAtiWUCIH2k;
		}
		[CompilerGenerated]
		set
		{
			KAtiWUCIH2k = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void xgsiStOksdJ(string string_3)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_3));
	}

	internal static bool ynanouQH3235B8iIiehT()
	{
		return lDhlHTQHTZ46L3pnUVvq == null;
	}
}
