using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class StorySelectionItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string VLns6IS6e9D;

	private bool Q4vs6yirnxM;

	[CompilerGenerated]
	private bool Yrgs6SJlTIY;

	private static object JXxUplwMm5kvV4d5S9tI;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return VLns6IS6e9D;
		}
		[CompilerGenerated]
		set
		{
			VLns6IS6e9D = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return Q4vs6yirnxM;
		}
		set
		{
			Q4vs6yirnxM = value;
			BFLs6fyiySg("IsSelected");
		}
	}

	public bool IsCurrent
	{
		[CompilerGenerated]
		get
		{
			return Yrgs6SJlTIY;
		}
		[CompilerGenerated]
		set
		{
			Yrgs6SJlTIY = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void BFLs6fyiySg(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool MEotwjwMjH6VWpoboIqf()
	{
		return JXxUplwMm5kvV4d5S9tI == null;
	}
}
