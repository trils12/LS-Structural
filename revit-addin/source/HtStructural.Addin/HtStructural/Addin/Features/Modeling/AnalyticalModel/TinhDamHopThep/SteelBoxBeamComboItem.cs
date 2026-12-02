using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

public class SteelBoxBeamComboItem : INotifyPropertyChanged
{
	private bool S9uxapebNXD = true;

	private string HBnxat86yI1 = string.Empty;

	internal static object IhYx0L6TgA2JK5gVKJXG;

	public string Name
	{
		get
		{
			return HBnxat86yI1;
		}
		set
		{
			HBnxat86yI1 = value;
			ce9xadMObvd("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return S9uxapebNXD;
		}
		set
		{
			S9uxapebNXD = value;
			ce9xadMObvd("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void ce9xadMObvd([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool P9H2qu6TaO3e99FiDfLD()
	{
		return IhYx0L6TgA2JK5gVKJXG == null;
	}
}
