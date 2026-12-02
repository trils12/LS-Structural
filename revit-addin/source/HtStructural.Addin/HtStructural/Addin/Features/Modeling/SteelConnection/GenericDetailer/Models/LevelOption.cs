using System.Globalization;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class LevelOption
{
	[CompilerGenerated]
	private readonly string sjkMPg41lUP;

	[CompilerGenerated]
	private readonly double GW5MPa5E3st;

	private static object B1IjN5QWEM9DEiWU8oNf;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return sjkMPg41lUP;
		}
	}

	public double Elevation
	{
		[CompilerGenerated]
		get
		{
			return GW5MPa5E3st;
		}
	}

	public string DisplayName => string.Format(CultureInfo.InvariantCulture, "{0}  ({1}{2:0})", Name, (Elevation < 0.0) ? string.Empty : "+", Elevation);

	public LevelOption(string string_1, double double_1)
	{
		sjkMPg41lUP = string_1;
		GW5MPa5E3st = double_1;
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool COQ5aVQW4YVHsZDE1sXc()
	{
		return B1IjN5QWEM9DEiWU8oNf == null;
	}
}
