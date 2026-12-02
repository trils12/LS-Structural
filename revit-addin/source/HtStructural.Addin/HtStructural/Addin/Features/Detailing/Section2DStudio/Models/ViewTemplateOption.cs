using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class ViewTemplateOption
{
	[CompilerGenerated]
	private ElementId xAgCPnN7c7w = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string IdwCPslVFRn = "<Không áp dụng>";

	private static object tXtx2SwE5Z3nLp6MK53E;

	public ElementId ViewId
	{
		[CompilerGenerated]
		get
		{
			return xAgCPnN7c7w;
		}
		[CompilerGenerated]
		set
		{
			xAgCPnN7c7w = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return IdwCPslVFRn;
		}
		[CompilerGenerated]
		set
		{
			IdwCPslVFRn = value;
		}
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool VHoAiTwEu1kJHVBy7YMf()
	{
		return tXtx2SwE5Z3nLp6MK53E == null;
	}
}
