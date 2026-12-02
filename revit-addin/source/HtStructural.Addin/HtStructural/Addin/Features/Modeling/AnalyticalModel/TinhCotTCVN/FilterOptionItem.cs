using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class FilterOptionItem : INotifyPropertyChanged
{
	private bool YeumcQTSW6e = true;

	[CompilerGenerated]
	private string ONJmc6J8oUs;

	private static object mLGIHn6DRFKBVeReyLy5;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return ONJmc6J8oUs;
		}
		[CompilerGenerated]
		set
		{
			ONJmc6J8oUs = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return YeumcQTSW6e;
		}
		set
		{
			YeumcQTSW6e = value;
			ycZmcwjMkTv("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public override string ToString()
	{
		return Name ?? "[Lọc nhiều...]";
	}

	protected void ycZmcwjMkTv([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool vO08xs6DJqUQOjSWpXZG()
	{
		return mLGIHn6DRFKBVeReyLy5 == null;
	}
}
