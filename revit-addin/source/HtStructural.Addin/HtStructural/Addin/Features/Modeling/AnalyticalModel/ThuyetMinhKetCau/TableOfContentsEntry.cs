using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class TableOfContentsEntry : INotifyPropertyChanged
{
	private string JR7m2g3mBh3 = "H2";

	private string DNpm2aLqHLv = "";

	internal static object HtnKDU6BQY261NDK7ICe;

	public string Level
	{
		get
		{
			return JR7m2g3mBh3;
		}
		set
		{
			JR7m2g3mBh3 = value;
			rCDm2qGVv1h("Level");
		}
	}

	public string Title
	{
		get
		{
			return DNpm2aLqHLv;
		}
		set
		{
			DNpm2aLqHLv = value;
			rCDm2qGVv1h("Title");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void rCDm2qGVv1h([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool eo07xP6B6wq4ttivi0GH()
	{
		return HtnKDU6BQY261NDK7ICe == null;
	}
}
