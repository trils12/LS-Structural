using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Revit.Families;

internal sealed class WeldedFamilyManifest
{
	private static object rpkARJQ1dy9esMn5v0tv;

	public int SchemaVersion { get; set; }

	public List<WeldedFamilyAssetDefinition> Assets { get; set; } = new List<WeldedFamilyAssetDefinition>();

	public List<string> RequiredTypeParameters { get; set; } = new List<string>();

	public List<string> OptionalTypeParameters { get; set; } = new List<string>();

	internal static bool ccMTIZQ1pRRwwLpusuU8()
	{
		return rpkARJQ1dy9esMn5v0tv == null;
	}
}
