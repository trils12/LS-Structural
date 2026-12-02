using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class StoryPrefixMapping : INotifyPropertyChanged
{
	private string L9fjQGpWyOc;

	private string oLojQhLvjcE;

	internal static object sWif386Ws7YS50vnt48a;

	public string StoryName
	{
		get
		{
			return L9fjQGpWyOc;
		}
		set
		{
			L9fjQGpWyOc = value;
			InujQBUd9aw("StoryName");
		}
	}

	public string Prefix
	{
		get
		{
			return oLojQhLvjcE;
		}
		set
		{
			oLojQhLvjcE = value;
			InujQBUd9aw("Prefix");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void InujQBUd9aw([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool HPbiZA6WH2FbNuYwtaLG()
	{
		return sWif386Ws7YS50vnt48a == null;
	}
}
