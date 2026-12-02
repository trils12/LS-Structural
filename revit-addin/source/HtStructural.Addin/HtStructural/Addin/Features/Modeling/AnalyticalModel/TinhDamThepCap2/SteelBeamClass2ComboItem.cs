using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public class SteelBeamClass2ComboItem : INotifyPropertyChanged
{
	private bool uQXxoo0b0Hr = true;

	private string XOaxokCELX4 = string.Empty;

	internal static object D0cwu263aUbOD43ne49r;

	public string Name
	{
		get
		{
			return XOaxokCELX4;
		}
		set
		{
			XOaxokCELX4 = value;
			oTexo4DUgG4("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return uQXxoo0b0Hr;
		}
		set
		{
			uQXxoo0b0Hr = value;
			oTexo4DUgG4("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void oTexo4DUgG4([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool fLVjbw63KiGoSlfyXdXX()
	{
		return D0cwu263aUbOD43ne49r == null;
	}
}
