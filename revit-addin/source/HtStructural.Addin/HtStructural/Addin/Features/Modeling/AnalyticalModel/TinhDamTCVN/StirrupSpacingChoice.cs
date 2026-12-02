using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class StirrupSpacingChoice : INotifyPropertyChanged
{
	[CompilerGenerated]
	private int usVjyEG5Tcu;

	private bool XsSjy4o0xtN;

	private static object Ehstxh65h43V42xxuXtC;

	public int Spacing
	{
		[CompilerGenerated]
		get
		{
			return usVjyEG5Tcu;
		}
		[CompilerGenerated]
		set
		{
			usVjyEG5Tcu = value;
		}
	}

	public string Label => "a" + Spacing;

	public bool IsSelected
	{
		get
		{
			return XsSjy4o0xtN;
		}
		set
		{
			XsSjy4o0xtN = value;
			yDljyKwTGT2("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void yDljyKwTGT2([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool Ij2B1m65wQpBuqZCvtkh()
	{
		return Ehstxh65h43V42xxuXtC == null;
	}
}
