using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public sealed class Cad2dSyncResult
{
	[CompilerGenerated]
	private int NAWcIDXfFKe;

	[CompilerGenerated]
	private List<string> iVCcIbc4EEF = new List<string>();

	private static object gCr13vrsFAMWwuofxJ9u;

	public int Succeeded
	{
		[CompilerGenerated]
		get
		{
			return NAWcIDXfFKe;
		}
		[CompilerGenerated]
		set
		{
			NAWcIDXfFKe = value;
		}
	}

	public List<string> Messages
	{
		[CompilerGenerated]
		get
		{
			return iVCcIbc4EEF;
		}
		[CompilerGenerated]
		set
		{
			iVCcIbc4EEF = value;
		}
	}

	internal static bool TQ4usWrsYfopqUCKfCm3()
	{
		return gCr13vrsFAMWwuofxJ9u == null;
	}
}
