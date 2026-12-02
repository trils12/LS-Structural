using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class ViewFamilyTypeItem
{
	[CompilerGenerated]
	private ElementId vkCCZdRUaZP = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string KmjCZpJ4WGt = "";

	[CompilerGenerated]
	private ViewFamily pa2CZtCfNZA = ViewFamily.Detail;

	internal static object nFBe2NwESCs9MUTDlD0V;

	public ElementId TypeId
	{
		[CompilerGenerated]
		get
		{
			return vkCCZdRUaZP;
		}
		[CompilerGenerated]
		set
		{
			vkCCZdRUaZP = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return KmjCZpJ4WGt;
		}
		[CompilerGenerated]
		set
		{
			KmjCZpJ4WGt = value;
		}
	}

	public ViewFamily Family
	{
		[CompilerGenerated]
		get
		{
			return pa2CZtCfNZA;
		}
		[CompilerGenerated]
		set
		{
			pa2CZtCfNZA = value;
		}
	}

	public string DisplayName
	{
		get
		{
			if (Family == ViewFamily.Detail)
			{
				return "[Detail] " + Name;
			}
			return "[Section] " + Name;
		}
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool gCZCPMwEWbkZTTLSMBBs()
	{
		return nFBe2NwESCs9MUTDlD0V == null;
	}
}
