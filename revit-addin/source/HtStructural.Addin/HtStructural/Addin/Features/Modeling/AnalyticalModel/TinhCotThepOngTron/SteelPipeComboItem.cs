using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public sealed class SteelPipeComboItem : INotifyPropertyChanged
{
	private bool JUD9L35u8ZK;

	private string OSJ9LZrwVUA = string.Empty;

	private static object lm8RoKQAlPSfEtqRHdnT;

	public string Name
	{
		get
		{
			return OSJ9LZrwVUA;
		}
		set
		{
			OSJ9LZrwVUA = value;
			ec79LTkVGSl("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return JUD9L35u8ZK;
		}
		set
		{
			JUD9L35u8ZK = value;
			ec79LTkVGSl("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void ec79LTkVGSl([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool uxsnXoQAM3uD4Dn9pFhr()
	{
		return lm8RoKQAlPSfEtqRHdnT == null;
	}
}
