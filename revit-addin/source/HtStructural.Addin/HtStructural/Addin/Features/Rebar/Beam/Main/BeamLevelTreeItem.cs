using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamLevelTreeItem : ObservableObject
{
	private string ej2nBlMg97w;

	private bool A7AnBMA21gb = true;

	private bool VtZnB9WrJiK = true;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamGroupTreeItem> PKonBxmR9qL = new ObservableCollection<BeamGroupTreeItem>();

	private static object P3T6kkhkdTXkdPqAYIf8;

	public string LevelName
	{
		get
		{
			return ej2nBlMg97w;
		}
		set
		{
			ej2nBlMg97w = value;
			OnPropertyChanged("LevelName");
		}
	}

	public bool IsChecked
	{
		get
		{
			return A7AnBMA21gb;
		}
		set
		{
			if (A7AnBMA21gb == value)
			{
				return;
			}
			A7AnBMA21gb = value;
			OnPropertyChanged("IsChecked");
			if (BeamGroups == null)
			{
				return;
			}
			foreach (BeamGroupTreeItem beamGroup in BeamGroups)
			{
				beamGroup.IsChecked = value;
			}
		}
	}

	public bool IsExpanded
	{
		get
		{
			return VtZnB9WrJiK;
		}
		set
		{
			VtZnB9WrJiK = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	public ObservableCollection<BeamGroupTreeItem> BeamGroups
	{
		[CompilerGenerated]
		get
		{
			return PKonBxmR9qL;
		}
	}

	internal static bool oX93CFhkpnqQs7Zn9EEv()
	{
		return P3T6kkhkdTXkdPqAYIf8 == null;
	}
}
