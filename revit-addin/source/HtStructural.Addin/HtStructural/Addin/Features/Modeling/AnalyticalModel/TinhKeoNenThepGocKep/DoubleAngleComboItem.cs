using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;

public sealed class DoubleAngleComboItem : INotifyPropertyChanged
{
	private bool XNGMFymtiNN;

	private string IGtMFS9YjFy = string.Empty;

	internal static object xScRYlQ4R7hKtA7LXF82;

	public string Name
	{
		get
		{
			return IGtMFS9YjFy;
		}
		set
		{
			IGtMFS9YjFy = value;
			CsSMFIr9ZCG("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return XNGMFymtiNN;
		}
		set
		{
			XNGMFymtiNN = value;
			CsSMFIr9ZCG("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void CsSMFIr9ZCG([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool tq7N8QQ4JnvvYY1sNjaW()
	{
		return xScRYlQ4R7hKtA7LXF82 == null;
	}
}
