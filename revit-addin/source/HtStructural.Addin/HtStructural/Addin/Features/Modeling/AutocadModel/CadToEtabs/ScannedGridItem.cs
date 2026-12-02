using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;

public class ScannedGridItem : INotifyPropertyChanged
{
	private string FwQcQqCiaVe;

	private string KffcQghbKQI;

	private double WdWcQa1Y7NC;

	private static object vIUVn4rVkssFBKtbkStD;

	public string Direction
	{
		get
		{
			return FwQcQqCiaVe;
		}
		set
		{
			FwQcQqCiaVe = value;
			sUFcQO2oVOJ("Direction");
		}
	}

	public string Name
	{
		get
		{
			return KffcQghbKQI;
		}
		set
		{
			KffcQghbKQI = value;
			sUFcQO2oVOJ("Name");
		}
	}

	public double CoordinateValue
	{
		get
		{
			return WdWcQa1Y7NC;
		}
		set
		{
			WdWcQa1Y7NC = value;
			sUFcQO2oVOJ("CoordinateValue");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void sUFcQO2oVOJ([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool HbhsSNrVAZx0Xw4R82W2()
	{
		return vIUVn4rVkssFBKtbkStD == null;
	}
}
