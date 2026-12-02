using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public class MongDonSheetOption
{
	[CompilerGenerated]
	private ElementId SD6iJmeZBJl = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string bmjiJjGIDfD = "";

	private static object jZFDY9QVoZtuH9jyWuai;

	public ElementId SheetId
	{
		[CompilerGenerated]
		get
		{
			return SD6iJmeZBJl;
		}
		[CompilerGenerated]
		set
		{
			SD6iJmeZBJl = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return bmjiJjGIDfD;
		}
		[CompilerGenerated]
		set
		{
			bmjiJjGIDfD = value;
		}
	}

	public bool IsCreateNew
	{
		get
		{
			if (SheetId == null)
			{
				return true;
			}
			return SheetId == ElementId.InvalidElementId;
		}
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool NJZvqAQVk7MTxysJc9tM()
	{
		return jZFDY9QVoZtuH9jyWuai == null;
	}
}
