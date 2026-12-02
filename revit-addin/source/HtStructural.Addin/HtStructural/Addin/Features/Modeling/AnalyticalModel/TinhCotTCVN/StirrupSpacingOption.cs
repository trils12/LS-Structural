using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public class StirrupSpacingOption : INotifyPropertyChanged
{
	private bool kf6mcYljYc0 = true;

	private int IDmmcdpW3RN = 100;

	private int k7lmcp2eK2y = 200;

	private static object I7xAH26DQTRxL5ovWvv4;

	public bool IsSelected
	{
		get
		{
			return kf6mcYljYc0;
		}
		set
		{
			kf6mcYljYc0 = value;
			NZUmcFwCY6D("IsSelected");
		}
	}

	public int StepSupport
	{
		get
		{
			return IDmmcdpW3RN;
		}
		set
		{
			IDmmcdpW3RN = value;
			NZUmcFwCY6D("StepSupport");
			NZUmcFwCY6D("Display");
		}
	}

	public int StepSpan
	{
		get
		{
			return k7lmcp2eK2y;
		}
		set
		{
			k7lmcp2eK2y = value;
			NZUmcFwCY6D("StepSpan");
			NZUmcFwCY6D("Display");
		}
	}

	public string Display => $"a{StepSupport}/{StepSpan}";

	public event PropertyChangedEventHandler PropertyChanged;

	protected void NZUmcFwCY6D([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool qlVHm96D6Xy3QkQ6NwfN()
	{
		return I7xAH26DQTRxL5ovWvv4 == null;
	}
}
