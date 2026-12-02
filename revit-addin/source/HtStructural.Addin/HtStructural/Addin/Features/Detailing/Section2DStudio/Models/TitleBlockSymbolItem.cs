using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class TitleBlockSymbolItem
{
	[CompilerGenerated]
	private ElementId pYgCPLI17gH = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string OIPCPCNoACc = "";

	internal static object RN09JvwE7gXZvNcPIIQO;

	public ElementId SymbolId
	{
		[CompilerGenerated]
		get
		{
			return pYgCPLI17gH;
		}
		[CompilerGenerated]
		set
		{
			pYgCPLI17gH = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return OIPCPCNoACc;
		}
		[CompilerGenerated]
		set
		{
			OIPCPCNoACc = value;
		}
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool mFaylNwEOAvUjV0eHLOj()
	{
		return RN09JvwE7gXZvNcPIIQO == null;
	}
}
