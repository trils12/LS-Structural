using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam;

public class SlopedBeamLevelNode : ObservableObject
{
	private string p0wnDioSV2H;

	private bool Nm0nDe12yXj = true;

	[CompilerGenerated]
	private readonly ObservableCollection<SlopedBeamGroupNode> xNgnDl3YCZv = new ObservableCollection<SlopedBeamGroupNode>();

	private static object shY1tcho7SM04WvbLPpa;

	public string LevelName
	{
		get
		{
			return p0wnDioSV2H;
		}
		set
		{
			p0wnDioSV2H = value;
			OnPropertyChanged("LevelName");
		}
	}

	public bool IsExpanded
	{
		get
		{
			return Nm0nDe12yXj;
		}
		set
		{
			Nm0nDe12yXj = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	public ObservableCollection<SlopedBeamGroupNode> BeamGroups
	{
		[CompilerGenerated]
		get
		{
			return xNgnDl3YCZv;
		}
	}

	internal static bool aohbvLhoOl3Nn0tH2S6y()
	{
		return shY1tcho7SM04WvbLPpa == null;
	}
}
