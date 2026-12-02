using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

public class FootingLoadComboItem : INotifyPropertyChanged
{
	private string QZr9WZMt6qw;

	private bool Tdi9WPU8FGG;

	private bool WBe9WRe932F;

	private static object tebchq6VJG0dcSeEtvHc;

	public string Name
	{
		get
		{
			return QZr9WZMt6qw;
		}
		set
		{
			QZr9WZMt6qw = value;
			wD39W3tv50L("Name");
		}
	}

	public bool IsULS
	{
		get
		{
			return Tdi9WPU8FGG;
		}
		set
		{
			Tdi9WPU8FGG = value;
			wD39W3tv50L("IsULS");
		}
	}

	public bool IsSLS
	{
		get
		{
			return WBe9WRe932F;
		}
		set
		{
			WBe9WRe932F = value;
			wD39W3tv50L("IsSLS");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void wD39W3tv50L([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool Qg5oyv6VDo3mkKDaHvav()
	{
		return tebchq6VJG0dcSeEtvHc == null;
	}
}
