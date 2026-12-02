using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class LoadCombinationDefinition
{
	[CompilerGenerated]
	private string G7HmFKPn5b9;

	[CompilerGenerated]
	private LoadCombinationType KWCmFE0NOjj;

	[CompilerGenerated]
	private LoadCombinationState MegmF4y168n = LoadCombinationState.Ultimate;

	[CompilerGenerated]
	private List<LoadCombinationComponent> yURmFoPISHD = new List<LoadCombinationComponent>();

	private static object TSqxEH6QAPfdwFWnY7ff;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return G7HmFKPn5b9;
		}
		[CompilerGenerated]
		set
		{
			G7HmFKPn5b9 = value;
		}
	}

	public LoadCombinationType Type
	{
		[CompilerGenerated]
		get
		{
			return KWCmFE0NOjj;
		}
		[CompilerGenerated]
		set
		{
			KWCmFE0NOjj = value;
		}
	}

	public LoadCombinationState State
	{
		[CompilerGenerated]
		get
		{
			return MegmF4y168n;
		}
		[CompilerGenerated]
		set
		{
			MegmF4y168n = value;
		}
	}

	public List<LoadCombinationComponent> Components
	{
		[CompilerGenerated]
		get
		{
			return yURmFoPISHD;
		}
		[CompilerGenerated]
		set
		{
			yURmFoPISHD = value;
		}
	}

	internal static bool zCN2Pm6QFFm3MGEpTHpV()
	{
		return TSqxEH6QAPfdwFWnY7ff == null;
	}
}
