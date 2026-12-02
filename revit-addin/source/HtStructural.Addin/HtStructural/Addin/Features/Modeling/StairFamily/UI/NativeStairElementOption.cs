using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class NativeStairElementOption
{
	[CompilerGenerated]
	private ElementId bitTnZ4kE7B = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string uyYTnPtXpnk = string.Empty;

	[CompilerGenerated]
	private double lgmTnRAYfXk;

	[CompilerGenerated]
	private ElementId VfiTnJEW152 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId gSrTnDGW6AR = ElementId.InvalidElementId;

	internal static object iuI6vKrinJetZhvUjI9j;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return bitTnZ4kE7B;
		}
		[CompilerGenerated]
		set
		{
			bitTnZ4kE7B = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return uyYTnPtXpnk;
		}
		[CompilerGenerated]
		set
		{
			uyYTnPtXpnk = value;
		}
	}

	public double ElevationInternal
	{
		[CompilerGenerated]
		get
		{
			return lgmTnRAYfXk;
		}
		[CompilerGenerated]
		set
		{
			lgmTnRAYfXk = value;
		}
	}

	public ElementId RelatedRunTypeId
	{
		[CompilerGenerated]
		get
		{
			return VfiTnJEW152;
		}
		[CompilerGenerated]
		set
		{
			VfiTnJEW152 = value;
		}
	}

	public ElementId RelatedLandingTypeId
	{
		[CompilerGenerated]
		get
		{
			return gSrTnDGW6AR;
		}
		[CompilerGenerated]
		set
		{
			gSrTnDGW6AR = value;
		}
	}

	public override string ToString()
	{
		return Name ?? string.Empty;
	}

	internal static bool SCrtyMrisvUjKIWM4gsb()
	{
		return iuI6vKrinJetZhvUjI9j == null;
	}
}
