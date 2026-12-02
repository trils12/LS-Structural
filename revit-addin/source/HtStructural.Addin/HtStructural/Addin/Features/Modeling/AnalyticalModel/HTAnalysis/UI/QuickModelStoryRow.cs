using System;
using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public class QuickModelStoryRow : INotifyPropertyChanged
{
	private string kNENuFPIYWQ = "";

	private double ijANuY5TAO5;

	private double YoDNudVgC7S;

	internal static object XFSkUp6YvovoXqBiN5eU;

	public string Name
	{
		get
		{
			return kNENuFPIYWQ;
		}
		set
		{
			if (kNENuFPIYWQ != value)
			{
				kNENuFPIYWQ = value;
				Rx0NuARAcII("Name");
			}
		}
	}

	public double Height
	{
		get
		{
			return ijANuY5TAO5;
		}
		set
		{
			if (Math.Abs(ijANuY5TAO5 - value) > 1E-09)
			{
				ijANuY5TAO5 = value;
				Rx0NuARAcII("Height");
			}
		}
	}

	public double Elevation
	{
		get
		{
			return YoDNudVgC7S;
		}
		set
		{
			if (Math.Abs(YoDNudVgC7S - value) > 1E-09)
			{
				YoDNudVgC7S = value;
				Rx0NuARAcII("Elevation");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void Rx0NuARAcII(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool LM8aKN6YB8nYieQXDcwN()
	{
		return XFSkUp6YvovoXqBiN5eU == null;
	}
}
