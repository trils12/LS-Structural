using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class RebarDiameterOption : INotifyPropertyChanged
{
	[CompilerGenerated]
	private int guujyO1mfaI;

	private bool hP8jyqvACDk;

	internal static object A8OGFy65vYRi51gRg0iG;

	public int Diameter
	{
		[CompilerGenerated]
		get
		{
			return guujyO1mfaI;
		}
		[CompilerGenerated]
		set
		{
			guujyO1mfaI = value;
		}
	}

	public string Label => "d" + Diameter;

	public bool IsSelected
	{
		get
		{
			return hP8jyqvACDk;
		}
		set
		{
			hP8jyqvACDk = value;
			y7ejy7JCA3J("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void y7ejy7JCA3J([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool AEicyj65Bni4PS8XPKGt()
	{
		return A8OGFy65vYRi51gRg0iG == null;
	}
}
