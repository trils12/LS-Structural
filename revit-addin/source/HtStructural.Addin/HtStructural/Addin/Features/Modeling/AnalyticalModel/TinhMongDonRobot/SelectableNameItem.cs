using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

public class SelectableNameItem : INotifyPropertyChanged
{
	private string UKh9Xq1vE04;

	private bool TZe9XgDgHTg;

	internal static object CqXkmEQtoXEhcCfeRXIm;

	public string Name
	{
		get
		{
			return UKh9Xq1vE04;
		}
		set
		{
			UKh9Xq1vE04 = value;
			JCg9XONiSZQ("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return TZe9XgDgHTg;
		}
		set
		{
			TZe9XgDgHTg = value;
			JCg9XONiSZQ("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void JCg9XONiSZQ([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool p6j3dKQtkMAEsdPXHHWy()
	{
		return CqXkmEQtoXEhcCfeRXIm == null;
	}
}
