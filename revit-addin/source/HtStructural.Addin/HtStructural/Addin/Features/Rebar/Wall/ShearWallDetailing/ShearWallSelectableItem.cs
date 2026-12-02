using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class ShearWallSelectableItem : ObservableObject
{
	private bool kiiUHEx6v3P;

	[CompilerGenerated]
	private string p6ZUH4t7mUD;

	private static object ExQ5EPwcArs1RvdvvuTP;

	public bool IsSelected
	{
		get
		{
			return kiiUHEx6v3P;
		}
		set
		{
			kiiUHEx6v3P = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return p6ZUH4t7mUD;
		}
		[CompilerGenerated]
		set
		{
			p6ZUH4t7mUD = value;
		}
	}

	internal static bool jV9MhVwcFE2jatWJNXB4()
	{
		return ExQ5EPwcArs1RvdvvuTP == null;
	}
}
