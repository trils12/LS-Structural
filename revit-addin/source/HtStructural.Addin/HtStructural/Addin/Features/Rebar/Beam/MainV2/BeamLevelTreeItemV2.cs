using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class BeamLevelTreeItemV2 : ObservableObject
{
	private string e9GnkN7TALe;

	private bool EjenkcYd3dS = true;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamGroupTreeItemV2> ffXnkT8DMmo = new ObservableCollection<BeamGroupTreeItemV2>();

	private static object kqWGSuhzq95F0p2srdyj;

	public string LevelName
	{
		get
		{
			return e9GnkN7TALe;
		}
		set
		{
			e9GnkN7TALe = value;
			OnPropertyChanged("LevelName");
		}
	}

	public bool IsExpanded
	{
		get
		{
			return EjenkcYd3dS;
		}
		set
		{
			EjenkcYd3dS = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	public ObservableCollection<BeamGroupTreeItemV2> BeamGroups
	{
		[CompilerGenerated]
		get
		{
			return ffXnkT8DMmo;
		}
	}

	internal static bool WPFvoYhzgMscgJqcAmGw()
	{
		return kqWGSuhzq95F0p2srdyj == null;
	}
}
