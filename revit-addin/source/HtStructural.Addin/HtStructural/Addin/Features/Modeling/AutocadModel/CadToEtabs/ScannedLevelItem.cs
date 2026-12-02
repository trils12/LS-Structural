using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;

public class ScannedLevelItem : INotifyPropertyChanged
{
	private string zrkcQ5PODg4;

	private double A98cQutHCEj;

	internal static object oLgfJ7rVEAfCbku3bMGR;

	public string Name
	{
		get
		{
			return zrkcQ5PODg4;
		}
		set
		{
			zrkcQ5PODg4 = value;
			xDMcQ8wuVkK("Name");
		}
	}

	public double Elevation
	{
		get
		{
			return A98cQutHCEj;
		}
		set
		{
			A98cQutHCEj = value;
			xDMcQ8wuVkK("Elevation");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void xDMcQ8wuVkK([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	internal static bool x86m16rV4TpbULkht87E()
	{
		return oLgfJ7rVEAfCbku3bMGR == null;
	}
}
