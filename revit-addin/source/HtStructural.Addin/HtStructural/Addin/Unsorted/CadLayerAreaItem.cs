using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace HtStructural.Addin.Unsorted;

public class CadLayerAreaItem : INotifyPropertyChanged
{
	private bool mDGn3lvd4AM;

	[CompilerGenerated]
	private int miDn3MeBw8K;

	[CompilerGenerated]
	private string lnEn39gheut;

	[CompilerGenerated]
	private double e7Qn3x4IKrr;

	[CompilerGenerated]
	private SolidColorBrush rhjn3mRkxJg;

	internal static object FM0ixMhEUeTbZdPMcC1J;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return miDn3MeBw8K;
		}
		[CompilerGenerated]
		set
		{
			miDn3MeBw8K = value;
		}
	}

	public string LayerName
	{
		[CompilerGenerated]
		get
		{
			return lnEn39gheut;
		}
		[CompilerGenerated]
		set
		{
			lnEn39gheut = value;
		}
	}

	public double AreaM2
	{
		[CompilerGenerated]
		get
		{
			return e7Qn3x4IKrr;
		}
		[CompilerGenerated]
		set
		{
			e7Qn3x4IKrr = value;
		}
	}

	public SolidColorBrush ColorBrush
	{
		[CompilerGenerated]
		get
		{
			return rhjn3mRkxJg;
		}
		[CompilerGenerated]
		set
		{
			rhjn3mRkxJg = value;
		}
	}

	public bool IsChecked
	{
		get
		{
			return mDGn3lvd4AM;
		}
		set
		{
			if (mDGn3lvd4AM != value)
			{
				mDGn3lvd4AM = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsChecked"));
			}
		}
	}

	public string DisplayText => $"#{Index + 1}: {LayerName}";

	public event PropertyChangedEventHandler? PropertyChanged;

	public CadLayerAreaItem()
	{
		Index = 0;
		LayerName = string.Empty;
		AreaM2 = 0.0;
		ColorBrush = new SolidColorBrush(Colors.HotPink);
		mDGn3lvd4AM = true;
	}

	internal static bool QXaDPZhELPrvoL95Xado()
	{
		return FM0ixMhEUeTbZdPMcC1J == null;
	}
}
