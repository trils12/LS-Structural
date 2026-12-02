using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class FoundationFamilyFilterItem : ObservableObject
{
	[CompilerGenerated]
	private string v2uHMX2Krgg;

	[CompilerGenerated]
	private int drhHM0sVXoG;

	private bool OR4HM2ixliw = true;

	private static object ba3DtHwmciHbBtjbXEmn;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return v2uHMX2Krgg;
		}
		[CompilerGenerated]
		set
		{
			v2uHMX2Krgg = value;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return drhHM0sVXoG;
		}
		[CompilerGenerated]
		set
		{
			drhHM0sVXoG = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return OR4HM2ixliw;
		}
		set
		{
			OR4HM2ixliw = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public string DisplayName => $"{Name} ({Count})";

	internal static bool irgNFAwmT4M3jxY2xD2A()
	{
		return ba3DtHwmciHbBtjbXEmn == null;
	}
}
