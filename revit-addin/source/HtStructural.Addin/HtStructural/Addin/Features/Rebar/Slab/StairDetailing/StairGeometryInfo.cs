using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public class StairGeometryInfo
{
	[CompilerGenerated]
	private readonly ObservableCollection<StairSectionInfo> R8gHtrcK4Hr = new ObservableCollection<StairSectionInfo>();

	internal static object L5qg4wwcJbgWKMDkFCX4;

	public ObservableCollection<StairSectionInfo> Sections
	{
		[CompilerGenerated]
		get
		{
			return R8gHtrcK4Hr;
		}
	}

	public bool HasPickedSection => Sections.Any();

	public void Clear()
	{
		Sections.Clear();
	}

	internal static bool BWfjGhwcDy8gTAKi2GKY()
	{
		return L5qg4wwcJbgWKMDkFCX4 == null;
	}
}
