using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class EdgeBarLimit : INotifyPropertyChanged
{
	private double Bxim3FYMy4Q;

	private int IFvm3YRo0mP;

	private static object ER4IIM6DEH5I6SFa2Vs7;

	public double EdgeLimit
	{
		get
		{
			return Bxim3FYMy4Q;
		}
		set
		{
			Bxim3FYMy4Q = value;
			Y5Rm3A4EIqI("EdgeLimit");
		}
	}

	public int MaxBars
	{
		get
		{
			return IFvm3YRo0mP;
		}
		set
		{
			IFvm3YRo0mP = value;
			Y5Rm3A4EIqI("MaxBars");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void Y5Rm3A4EIqI([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool bfiXKE6D4reJMRbkELia()
	{
		return ER4IIM6DEH5I6SFa2Vs7 == null;
	}
}
