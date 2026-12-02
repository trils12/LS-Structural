using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public sealed class CodeDisplayItem
{
	[CompilerGenerated]
	private readonly string DcKMPJNHU1w;

	[CompilerGenerated]
	private readonly string JmUMPDcd2RA;

	private static object EFruBcQWSU3BkvIsuEnb;

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return DcKMPJNHU1w;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return JmUMPDcd2RA;
		}
	}

	public CodeDisplayItem(string string_2, string string_3)
	{
		DcKMPJNHU1w = string_2;
		JmUMPDcd2RA = string_3;
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool NEPXsDQWWx0kqL2mjdnK()
	{
		return EFruBcQWSU3BkvIsuEnb == null;
	}
}
