using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam;

public class SlopedBeamLevelGroupItem : ObservableObject
{
	[CompilerGenerated]
	private string FFleNf1mXwQ;

	[CompilerGenerated]
	private readonly ObservableCollection<SlopedBeamGroupItem> OdAeNIXiJmi = new ObservableCollection<SlopedBeamGroupItem>();

	private bool pOVeNy9gutm;

	private bool BlKeNSohKwU = true;

	private static object eNF49BQx9EAlCgUrxIpU;

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return FFleNf1mXwQ;
		}
		[CompilerGenerated]
		set
		{
			FFleNf1mXwQ = value;
		}
	}

	public ObservableCollection<SlopedBeamGroupItem> Groups
	{
		[CompilerGenerated]
		get
		{
			return OdAeNIXiJmi;
		}
	}

	public bool IsSelected
	{
		get
		{
			return pOVeNy9gutm;
		}
		set
		{
			pOVeNy9gutm = value;
			foreach (SlopedBeamGroupItem group in Groups)
			{
				group.IsSelected = value;
			}
			OnPropertyChanged("IsSelected");
		}
	}

	public bool IsExpanded
	{
		get
		{
			return BlKeNSohKwU;
		}
		set
		{
			BlKeNSohKwU = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	internal static bool y7GZYQQxxrxDcvZSbFiQ()
	{
		return eNF49BQx9EAlCgUrxIpU == null;
	}
}
