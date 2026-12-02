using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class ThemeColorItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string uZRmxa27Rtg;

	[CompilerGenerated]
	private string dB1mxKEMO1J;

	[CompilerGenerated]
	private string i7CmxE1daPD;

	private string bhWmx4y8mTl;

	private static object t2ny3X6JT8bOjHkTe23t;

	public string Category
	{
		[CompilerGenerated]
		get
		{
			return uZRmxa27Rtg;
		}
		[CompilerGenerated]
		set
		{
			uZRmxa27Rtg = value;
		}
	}

	public string PropertyName
	{
		[CompilerGenerated]
		get
		{
			return dB1mxKEMO1J;
		}
		[CompilerGenerated]
		set
		{
			dB1mxKEMO1J = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return i7CmxE1daPD;
		}
		[CompilerGenerated]
		set
		{
			i7CmxE1daPD = value;
		}
	}

	public string HexValue
	{
		get
		{
			return bhWmx4y8mTl;
		}
		set
		{
			if (bhWmx4y8mTl != value)
			{
				bhWmx4y8mTl = value;
				pLkmxgNeDVw("HexValue");
				pLkmxgNeDVw("SwatchBrush");
			}
		}
	}

	public Brush SwatchBrush => ColumnThemePalette.OC4mmWe9KVc(bhWmx4y8mTl, "#646E85");

	public event PropertyChangedEventHandler PropertyChanged;

	protected void pLkmxgNeDVw([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool C7KF226J3xUVbEGRrFEp()
	{
		return t2ny3X6JT8bOjHkTe23t == null;
	}
}
