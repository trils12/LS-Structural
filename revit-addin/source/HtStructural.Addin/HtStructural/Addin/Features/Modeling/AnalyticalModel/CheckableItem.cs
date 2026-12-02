using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class CheckableItem : INotifyPropertyChanged
{
	private string Ft4xnREREPC;

	private bool LgOxnJlQOlO = true;

	private static object SUIDaW6LSHh937cASW0V;

	public string Name
	{
		get
		{
			return Ft4xnREREPC;
		}
		set
		{
			Ft4xnREREPC = value;
			OnPropertyChanged("Name");
		}
	}

	public bool IsChecked
	{
		get
		{
			return LgOxnJlQOlO;
		}
		set
		{
			LgOxnJlQOlO = value;
			OnPropertyChanged("IsChecked");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool lpLBis6LWkY9rgQxXwf0()
	{
		return SUIDaW6LSHh937cASW0V == null;
	}
}
