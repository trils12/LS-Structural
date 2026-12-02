using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamRobotTCVN;

public class RobotFilterItem : INotifyPropertyChanged
{
	private bool jNRmsvTxV4E;

	private string bdymsBrGtNK;

	internal static object E3omqY6PYZ5WSHM7O4kD;

	public bool IsSelected
	{
		get
		{
			return jNRmsvTxV4E;
		}
		set
		{
			jNRmsvTxV4E = value;
			AVKmsbZEuY4("IsSelected");
		}
	}

	public string Name
	{
		get
		{
			return bdymsBrGtNK;
		}
		set
		{
			bdymsBrGtNK = value;
			AVKmsbZEuY4("Name");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void AVKmsbZEuY4([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool NlmtvC6PdVcXvHaXEyOD()
	{
		return E3omqY6PYZ5WSHM7O4kD == null;
	}
}
