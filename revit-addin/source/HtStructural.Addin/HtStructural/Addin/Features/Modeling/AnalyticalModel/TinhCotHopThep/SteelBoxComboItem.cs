using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public sealed class SteelBoxComboItem : INotifyPropertyChanged
{
	private bool NbR9eKwUT9k;

	private string zGo9eEa58kl = string.Empty;

	private static object eDDDqDQFUppItYZFtj6F;

	public string Name
	{
		get
		{
			return zGo9eEa58kl;
		}
		set
		{
			zGo9eEa58kl = value;
			tRp9eaGhBN0("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return NbR9eKwUT9k;
		}
		set
		{
			NbR9eKwUT9k = value;
			tRp9eaGhBN0("IsSelected");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void tRp9eaGhBN0([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool NiZbbjQFLmGMr2V1WGmm()
	{
		return eDDDqDQFUppItYZFtj6F == null;
	}
}
