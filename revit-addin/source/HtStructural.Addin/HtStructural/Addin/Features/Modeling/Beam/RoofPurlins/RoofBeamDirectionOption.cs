using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.Beam.RoofPurlins;

public class RoofBeamDirectionOption
{
	[CompilerGenerated]
	private RoofBeamDirectionType nnVnUajkLIu;

	[CompilerGenerated]
	private string vW5nUKpmZLB;

	private static object DjjpBEhaeRB3MjORVdy8;

	public RoofBeamDirectionType Value
	{
		[CompilerGenerated]
		get
		{
			return nnVnUajkLIu;
		}
		[CompilerGenerated]
		set
		{
			nnVnUajkLIu = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return vW5nUKpmZLB;
		}
		[CompilerGenerated]
		set
		{
			vW5nUKpmZLB = value;
		}
	}

	public RoofBeamDirectionOption(RoofBeamDirectionType roofBeamDirectionType_1, string string_1)
	{
		Value = roofBeamDirectionType_1;
		DisplayName = string_1;
	}

	internal static bool rP6WZWhal8YZBBJkQdwt()
	{
		return DjjpBEhaeRB3MjORVdy8 == null;
	}
}
