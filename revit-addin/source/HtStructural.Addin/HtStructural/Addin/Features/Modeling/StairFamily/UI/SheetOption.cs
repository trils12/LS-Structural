using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public class SheetOption
{
	[CompilerGenerated]
	private ElementId qmgHhQScAbv = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string iWqHh6dO20G = "<Không chèn Sheet>";

	private static object dXLu2fwj10ZTpAdrgZiM;

	public ElementId SheetId
	{
		[CompilerGenerated]
		get
		{
			return qmgHhQScAbv;
		}
		[CompilerGenerated]
		set
		{
			qmgHhQScAbv = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return iWqHh6dO20G;
		}
		[CompilerGenerated]
		set
		{
			iWqHh6dO20G = value;
		}
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool J0qMWFwj7DikihVCyIJw()
	{
		return dXLu2fwj10ZTpAdrgZiM == null;
	}
}
